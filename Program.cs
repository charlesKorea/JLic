using System;
using System.Windows.Forms;

namespace JLicManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                LicenseSelfCheck.Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show("라이선스 엔진 자체 검사에 실패했습니다.\n" + ex.Message, "jLM",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
