using System;
using System.IO;
using System.Security.Cryptography;
using System.Xml.Linq;
using JLic;

namespace JLicManager
{
    public sealed class LicenseIssuerKeys
    {
        public LicenseClientKeys Client { get; set; }
        public string RsaPrivateXml { get; set; }
        public string SourcePath { get; set; }
    }

    public static class LicenseKeyStore
    {
        public const string IssuerFileName = "issuer.keys";

        public static LicenseIssuerKeys Load()
        {
            foreach (var path in Candidates())
            {
                if (File.Exists(path))
                    return LoadFromFile(path);
            }

            throw new FileNotFoundException(
                "Keys\\issuer.keys 가 없습니다. 발급기를 실행하면 C#이 키를 만듭니다. Python은 필요 없습니다.");
        }

        public static LicenseIssuerKeys LoadOrCreate()
        {
            foreach (var path in Candidates())
            {
                if (File.Exists(path))
                    return LoadFromFile(path);
            }

            LicenseIssuerKeys keys = CreateNew();
            string issuerPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Keys", IssuerFileName);
            Save(keys, issuerPath);
            keys.SourcePath = issuerPath;
            return keys;
        }

        public static LicenseIssuerKeys CreateNew()
        {
            var aes = new byte[32];
            var pepper = new byte[32];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(aes);
                rng.GetBytes(pepper);
            }

            string privateXml;
            string publicXml;
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.PersistKeyInCsp = false;
                privateXml = rsa.ToXmlString(true);
                publicXml = rsa.ToXmlString(false);
            }

            return new LicenseIssuerKeys
            {
                Client = LicenseClientKeys.FromParts(aes, pepper, publicXml),
                RsaPrivateXml = privateXml
            };
        }

        public static void Save(LicenseIssuerKeys keys, string issuerPath)
        {
            if (keys == null)
                throw new ArgumentNullException("keys");
            if (string.IsNullOrWhiteSpace(issuerPath))
                throw new ArgumentException("키 경로가 비어 있습니다.");

            string directory = Path.GetDirectoryName(issuerPath);
            if (string.IsNullOrEmpty(directory))
                directory = Environment.CurrentDirectory;
            Directory.CreateDirectory(directory);

            string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine
                + "<JLicKeys version=\"1\">" + Environment.NewLine
                + "  <AesKey>" + Convert.ToBase64String(keys.Client.AesKey) + "</AesKey>" + Environment.NewLine
                + "  <HmacPepper>" + Convert.ToBase64String(keys.Client.HmacPepper) + "</HmacPepper>" + Environment.NewLine
                + "  <RsaPrivateXml><![CDATA[" + keys.RsaPrivateXml + "]]></RsaPrivateXml>" + Environment.NewLine
                + "  <RsaPublicXml><![CDATA[" + keys.Client.RsaPublicXml + "]]></RsaPublicXml>" + Environment.NewLine
                + "</JLicKeys>" + Environment.NewLine;
            File.WriteAllText(issuerPath, xml);
            ExportClientKeys(keys, Path.Combine(directory, LicensePaths.ClientKeyFileName));
        }

        public static LicenseIssuerKeys LoadFromFile(string path)
        {
            XDocument doc = XDocument.Parse(File.ReadAllText(path));
            XElement root = doc.Root;
            if (root == null)
                throw new FormatException("issuer.keys 루트가 없습니다.");

            byte[] aes = Convert.FromBase64String(Require(root, "AesKey"));
            byte[] pepper = Convert.FromBase64String(Require(root, "HmacPepper"));
            string publicXml = Require(root, "RsaPublicXml");
            string privateXml = Require(root, "RsaPrivateXml");

            return new LicenseIssuerKeys
            {
                Client = LicenseClientKeys.FromParts(aes, pepper, publicXml),
                RsaPrivateXml = privateXml,
                SourcePath = path
            };
        }

        public static byte[] Sign(byte[] data, string rsaPrivateXml)
        {
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.PersistKeyInCsp = false;
                rsa.FromXmlString(rsaPrivateXml);
                return rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
        }

        public static void ExportClientKeys(LicenseIssuerKeys keys, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
            File.WriteAllText(path, keys.Client.ToClientXml());
        }

        private static string Require(XElement root, string name)
        {
            XElement el = root.Element(name);
            if (el == null || string.IsNullOrWhiteSpace(el.Value))
                throw new FormatException("issuer.keys 필드가 없습니다: " + name);
            return el.Value.Trim();
        }

        private static string[] Candidates()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            return new[]
            {
                Path.Combine(baseDir, "Keys", IssuerFileName),
                Path.Combine(baseDir, IssuerFileName),
                Path.Combine(Directory.GetCurrentDirectory(), "Keys", IssuerFileName)
            };
        }
    }
}
