#!/usr/bin/env python3
"""JLIC v1 format helpers. Must stay aligned with JLic.Core LicenseContainer."""
from __future__ import annotations

import base64
import hashlib
import hmac
import json
import os
import struct

from cryptography.hazmat.primitives import hashes, serialization
from cryptography.hazmat.primitives.asymmetric import padding, rsa
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes
from cryptography.hazmat.primitives.padding import PKCS7

MAGIC = b"JLIC"
VERSION = 1
HEADER_LEN = 42
HMAC_LEN = 32
RSA_SIG_LEN = 256
INFO_AES = b"JLIC-AES-v1"
INFO_MAC = b"JLIC-MAC-v1"
MAC_PREFIX = "MAC|"


def _int_to_b64(n: int, size: int) -> str:
    return base64.b64encode(n.to_bytes(size, "big")).decode("ascii")


def rsa_to_xml(key: rsa.RSAPrivateKey) -> tuple[str, str]:
    priv = key.private_numbers()
    pub = priv.public_numbers
    private_xml = (
        "<RSAKeyValue>"
        f"<Modulus>{_int_to_b64(pub.n, 256)}</Modulus>"
        f"<Exponent>{_int_to_b64(pub.e, 3)}</Exponent>"
        f"<P>{_int_to_b64(priv.p, 128)}</P>"
        f"<Q>{_int_to_b64(priv.q, 128)}</Q>"
        f"<DP>{_int_to_b64(priv.dmp1, 128)}</DP>"
        f"<DQ>{_int_to_b64(priv.dmq1, 128)}</DQ>"
        f"<InverseQ>{_int_to_b64(priv.iqmp, 128)}</InverseQ>"
        f"<D>{_int_to_b64(priv.d, 256)}</D>"
        "</RSAKeyValue>"
    )
    public_xml = (
        "<RSAKeyValue>"
        f"<Modulus>{_int_to_b64(pub.n, 256)}</Modulus>"
        f"<Exponent>{_int_to_b64(pub.e, 3)}</Exponent>"
        "</RSAKeyValue>"
    )
    return private_xml, public_xml


def write_key_files(issuer_path: str, client_path: str) -> None:
    key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
    aes = os.urandom(32)
    pepper = os.urandom(32)
    private_xml, public_xml = rsa_to_xml(key)
    issuer = (
        '<?xml version="1.0" encoding="utf-8"?>\n'
        '<JLicKeys version="1">\n'
        f"  <AesKey>{base64.b64encode(aes).decode()}</AesKey>\n"
        f"  <HmacPepper>{base64.b64encode(pepper).decode()}</HmacPepper>\n"
        f"  <RsaPrivateXml><![CDATA[{private_xml}]]></RsaPrivateXml>\n"
        f"  <RsaPublicXml><![CDATA[{public_xml}]]></RsaPublicXml>\n"
        "</JLicKeys>\n"
    )
    client = (
        '<?xml version="1.0" encoding="utf-8"?>\n'
        '<JLicClientKeys version="1">\n'
        f"  <AesKey>{base64.b64encode(aes).decode()}</AesKey>\n"
        f"  <HmacPepper>{base64.b64encode(pepper).decode()}</HmacPepper>\n"
        f"  <RsaPublicXml><![CDATA[{public_xml}]]></RsaPublicXml>\n"
        "</JLicClientKeys>\n"
    )
    os.makedirs(os.path.dirname(issuer_path), exist_ok=True)
    os.makedirs(os.path.dirname(client_path), exist_ok=True)
    with open(issuer_path, "w", encoding="utf-8") as f:
        f.write(issuer)
    with open(client_path, "w", encoding="utf-8") as f:
        f.write(client)


def hkdf(ikm: bytes, salt: bytes, info: bytes, length: int = 32) -> bytes:
    prk = hmac.new(salt, ikm, hashlib.sha256).digest()
    return hmac.new(prk, info + b"\x01", hashlib.sha256).digest()[:length]


def normalize_mac(mac: str) -> str:
    chars = [c.upper() for c in (mac or "") if c.upper() in "0123456789ABCDEF"]
    return "".join(chars)


def hash_mac(pepper: bytes, mac: str) -> str:
    normalized = normalize_mac(mac)
    return hmac.new(pepper, (MAC_PREFIX + normalized).encode("utf-8"), hashlib.sha256).hexdigest()


def load_issuer_keys(path: str) -> dict:
    import xml.etree.ElementTree as ET

    root = ET.parse(path).getroot()
    private_xml = root.findtext("RsaPrivateXml")
    public_xml = root.findtext("RsaPublicXml")
    return {
        "aes": base64.b64decode(root.findtext("AesKey")),
        "pepper": base64.b64decode(root.findtext("HmacPepper")),
        "private_xml": private_xml,
        "public_xml": public_xml,
        "private_key": serialization.load_der_private_key(
            _rsa_xml_to_der(private_xml, private=True), password=None
        ),
        "public_key": serialization.load_der_public_key(_rsa_xml_to_der(public_xml, private=False)),
    }


def _rsa_xml_to_der(xml: str, private: bool) -> bytes:
    import xml.etree.ElementTree as ET
    from cryptography.hazmat.primitives.asymmetric.rsa import (
        RSAPrivateNumbers,
        RSAPublicNumbers,
        rsa_crt_dmp1,
        rsa_crt_dmq1,
        rsa_crt_iqmp,
    )

    root = ET.fromstring(xml)
    def n(tag: str) -> int:
        return int.from_bytes(base64.b64decode(root.findtext(tag)), "big")

    pub = RSAPublicNumbers(n("Exponent"), n("Modulus"))
    if not private:
        return pub.public_key().public_bytes(
            serialization.Encoding.DER,
            serialization.PublicFormat.SubjectPublicKeyInfo,
        )
    p, q, d = n("P"), n("Q"), n("D")
    priv = RSAPrivateNumbers(
        p=p,
        q=q,
        d=d,
        dmp1=n("DP") if root.findtext("DP") else rsa_crt_dmp1(d, p),
        dmq1=n("DQ") if root.findtext("DQ") else rsa_crt_dmq1(d, q),
        iqmp=n("InverseQ") if root.findtext("InverseQ") else rsa_crt_iqmp(p, q),
        public_numbers=pub,
    )
    return priv.private_key().private_bytes(
        serialization.Encoding.DER,
        serialization.PrivateFormat.PKCS8,
        serialization.NoEncryption(),
    )


def seal_and_sign(plaintext: bytes, keys: dict) -> bytes:
    salt = os.urandom(16)
    iv = os.urandom(16)
    aes_key = hkdf(keys["aes"], salt, INFO_AES)
    hmac_key = hkdf(keys["pepper"], salt, INFO_MAC)
    padder = PKCS7(128).padder()
    padded = padder.update(plaintext) + padder.finalize()
    encryptor = Cipher(algorithms.AES(aes_key), modes.CBC(iv)).encryptor()
    ciphertext = encryptor.update(padded) + encryptor.finalize()
    header = MAGIC + bytes([VERSION, 0]) + salt + iv + struct.pack("<I", len(ciphertext))
    body = header + ciphertext
    tag = hmac.new(hmac_key, body, hashlib.sha256).digest()
    unsigned = body + tag
    signature = keys["private_key"].sign(unsigned, padding.PKCS1v15(), hashes.SHA256())
    if len(signature) != RSA_SIG_LEN:
        raise ValueError("unexpected RSA signature length")
    return unsigned + signature


def open_and_verify(blob: bytes, keys: dict) -> dict:
    if len(blob) < HEADER_LEN + HMAC_LEN + RSA_SIG_LEN:
        raise ValueError("file too short")
    if blob[:4] != MAGIC:
        raise ValueError("bad magic")
    if blob[4] != VERSION:
        raise ValueError("unsupported version")
    salt = blob[6:22]
    iv = blob[22:38]
    cipher_len = struct.unpack_from("<I", blob, 38)[0]
    need = HEADER_LEN + cipher_len + HMAC_LEN + RSA_SIG_LEN
    if len(blob) != need:
        raise ValueError("length mismatch")
    ciphertext = blob[HEADER_LEN : HEADER_LEN + cipher_len]
    tag = blob[HEADER_LEN + cipher_len : HEADER_LEN + cipher_len + HMAC_LEN]
    signature = blob[-RSA_SIG_LEN:]
    unsigned = blob[: HEADER_LEN + cipher_len + HMAC_LEN]
    keys["public_key"].verify(signature, unsigned, padding.PKCS1v15(), hashes.SHA256())
    hmac_key = hkdf(keys["pepper"], salt, INFO_MAC)
    expected = hmac.new(hmac_key, unsigned[:-HMAC_LEN], hashlib.sha256).digest()
    if not hmac.compare_digest(tag, expected):
        raise ValueError("hmac mismatch")
    aes_key = hkdf(keys["aes"], salt, INFO_AES)
    decryptor = Cipher(algorithms.AES(aes_key), modes.CBC(iv)).decryptor()
    padded = decryptor.update(ciphertext) + decryptor.finalize()
    unpadder = PKCS7(128).unpadder()
    plain = unpadder.update(padded) + unpadder.finalize()
    return json.loads(plain.decode("utf-8"))


def issue_document(users: list[dict], pepper: bytes) -> dict:
    entries = []
    for user in users:
        entries.append(
            {
                "macHash": hash_mac(pepper, user["mac"]),
                "userName": user["name"],
                "group": user["group"],
                "apps": user["apps"],
                "expireDate": user.get("expire"),
            }
        )
    return {
        "format": 1,
        "issuedAt": "2026-10-02T00:00:00Z",
        "issuer": "JLicManager",
        "users": entries,
    }
