using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Systems.Bwon;
using XCommonLib.Common;
using XCommonLib.Drivers;

namespace XCommonLib.Forms
{
    public partial class Login_Form : Form
    {
        private string m_strDBPath = null;
        public Login_Form(string strDBPath)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;                         
            m_strDBPath = strDBPath;
            Rck.Initialize();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string strUserID = txtUserID.Text.Trim();
            int nLevel = cbLevel.SelectedIndex;
            string strPassword = txtPassword.Text;

            if (string.IsNullOrEmpty(strUserID))
            {
                MessageBox.Show("UserID를 입력하세요.");
                txtUserID.Focus();
                return;
            }
            if (nLevel < 0)
            {
                MessageBox.Show("Level을 선택하세요.");
                cbLevel.Focus();
                return;
            }

            bool bIsCertified = false;
            var z = new XSqlite();
            try
            {
                z.Open(m_strDBPath);

                // User 테이블에서 해당 UserID만 가져오기
                DataTable dt = z.ExecQuery(
                    @"SELECT UserID, Level, ""Password"" FROM ""User"" WHERE UserID = @uid",
                    XSqlite.P("@uid", strUserID)
                );

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int nDBLevel = Convert.ToInt32(row["Level"]);
                    string strDBPassword = Convert.ToString(row["Password"]);

                    if (nDBLevel == nLevel && strDBPassword == strPassword)
                    {
                        bIsCertified = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("로그인 중 오류 발생:\r\n" + ex.Message);
            }
            finally
            {
                z.Close();
            }

            if (bIsCertified)
            {
                XCommon.USER_LEVEL = nLevel;
                Close();
            }
            else
            {
                MessageBox.Show("Login failed. Check UserID/Password/Level.");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
