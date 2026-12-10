using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using JLic;
using MaterialSkin;
using MaterialSkin.Controls;

namespace JLicManager
{
    public partial class MainForm : MaterialForm
    {
        private readonly MaterialSkinManager materialSkinManager;
        private readonly List<LicenseRecord> records = new List<LicenseRecord>();
        private string sourcePath = "";

        public MainForm()
        {
            InitializeComponent();

            materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.EnforceBackcolorOnAllComponents = false;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.LightBlue400,
                Primary.DeepPurple500,
                Primary.Indigo500,
                Accent.LightGreen400,
                TextShade.BLACK);

            Text = "jLM License Generator";
            txtOutput.Text = Path.Combine(Application.StartupPath, "output", "jlab.lic");
            cmbGroup.Items.AddRange(LicenseCatalog.KnownGroups);
            cmbGroup.SelectedIndex = 1;
            dtpExpire.Value = DateTime.Today.AddYears(1);
            BindGrid();
            UpdateStatus();
            Shown += MainForm_Shown;
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            TryLoadOpenExcel(false);
        }

        private void btnFromExcel_Click(object sender, EventArgs e)
        {
            TryLoadOpenExcel(true);
        }

        private void TryLoadOpenExcel(bool showErrors)
        {
            try
            {
                OpenExcelReadResult loaded = OpenExcelWorkbookReader.ReadActive();
                ApplyRecords(loaded.Records, loaded.SourceLabel);
            }
            catch (Exception ex)
            {
                if (showErrors)
                {
                    MessageBox.Show(this, "열린 엑셀에서 읽지 못했습니다.\n" + ex.Message, "엑셀 취합 오류",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ApplyRecords(IList<LicenseRecord> loaded, string source)
        {
            records.Clear();
            records.AddRange(loaded);
            sourcePath = source ?? "";
            lblSource.Text = sourcePath;
            BindGrid();
            UpdateStatus();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "사용자 목록 (*.csv;*.xlsx;*.tsv;*.txt)|*.csv;*.xlsx;*.tsv;*.txt|모든 파일 (*.*)|*.*";
                dialog.Title = "라이선스 사용자 목록 열기";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    ApplyRecords(LicenseUserFileReader.Read(dialog.FileName), dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "파일을 읽지 못했습니다.\n" + ex.Message, "불러오기 오류",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTemplate_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV (*.csv)|*.csv";
                dialog.FileName = "license-users.csv";
                dialog.Title = "입력 템플릿 저장";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    LicenseUserFileReader.WriteTemplate(dialog.FileName);
                    MessageBox.Show(this, "템플릿을 저장했습니다.\nMAC / 이름 / 권한 / 앱 / 만료일 열을 채운 뒤 다시 불러오세요.",
                        "템플릿", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "템플릿 저장 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var record = new LicenseRecord
            {
                SourceRow = records.Count + 1,
                MacAddress = txtMac.Text,
                UserName = txtName.Text,
                AuthorizedGroup = cmbGroup.Text,
                AccessApps = txtApps.Text,
                ExpireDate = chkExpire.Checked ? dtpExpire.Value.Date : (DateTime?)null
            };

            LicenseValidator.ValidateOne(record, BuildMacCounts(record));
            records.Add(record);
            LicenseValidator.ValidateAll(records);
            BindGrid();
            UpdateStatus();
            txtMac.Clear();
            txtName.Clear();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "라이선스 (*.lic)|*.lic|모든 파일 (*.*)|*.*";
                dialog.FileName = "jlab.lic";
                dialog.Title = "라이선스 파일 저장 위치";
                if (!string.IsNullOrWhiteSpace(txtOutput.Text))
                {
                    try
                    {
                        dialog.InitialDirectory = Path.GetDirectoryName(txtOutput.Text);
                        dialog.FileName = Path.GetFileName(txtOutput.Text);
                    }
                    catch (ArgumentException)
                    {
                    }
                }
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    txtOutput.Text = dialog.FileName;
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            LicenseValidator.ValidateAll(records);
            BindGrid();
            UpdateStatus();

            if (records.Count == 0)
            {
                MessageBox.Show(this, "생성할 사용자가 없습니다. 목록을 불러오거나 한 명을 추가하세요.",
                    "생성 불가", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int invalid = records.Count(r => !r.IsValid);
            if (invalid > 0)
            {
                MessageBox.Show(this,
                    invalid + "건의 오류가 있어 생성하지 않았습니다.\nMAC, 이름, 권한, 앱, 만료일을 수정한 뒤 다시 시도하세요.",
                    "검증 실패", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LicenseSelfCheck.Run();
                var result = LicenseFileWriter.Write(records, txtOutput.Text.Trim());
                string backup = string.IsNullOrEmpty(result.BackupPath)
                    ? "이전 파일 없음"
                    : "백업: " + result.BackupPath;
                MessageBox.Show(this,
                    result.Count + "건의 서명된 라이선스를 생성했습니다.\n" + result.OutputPath + "\n" + backup
                    + "\n앱 배포: JLic.Core.dll + Lic\\jlab.lic\n"
                    + "각 앱은 LicenseApi.Verify(\"BAM\") 또는 VerifyAnyApp(PT,AL) 만 호출하면 됩니다.\n"
                    + "이 생성기와 Keys\\issuer.keys 는 SVDI 공용 폴더에 두지 마세요.",
                    "생성 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "라이선스 파일을 쓰지 못했습니다.\n" + ex.Message, "생성 오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Dictionary<string, int> BuildMacCounts(LicenseRecord extra)
        {
            var macs = records.Select(r => LicensePayload.NormalizeMac(r.MacAddress)).ToList();
            macs.Add(LicensePayload.NormalizeMac(extra.MacAddress));
            return macs.Where(m => m.Length > 0)
                .GroupBy(m => m)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        private void BindGrid()
        {
            dgvUsers.Rows.Clear();
            foreach (var record in records)
            {
                int index = dgvUsers.Rows.Add(
                    record.SourceRow,
                    record.MacAddress,
                    record.UserName,
                    record.AuthorizedGroup,
                    record.AccessApps,
                    record.ExpireDateText,
                    record.ValidationMessage);
                dgvUsers.Rows[index].DefaultCellStyle.ForeColor = record.IsValid
                    ? Color.FromArgb(220, 237, 200)
                    : Color.FromArgb(255, 205, 210);
            }
        }

        private void UpdateStatus()
        {
            int valid = records.Count(r => r.IsValid);
            lblStatus.Text = string.Format("총 {0}명 / 유효 {1} / 오류 {2}",
                records.Count, valid, records.Count - valid);
        }

        private void chkExpire_CheckedChanged(object sender, EventArgs e)
        {
            dtpExpire.Enabled = chkExpire.Checked;
        }
    }
}
