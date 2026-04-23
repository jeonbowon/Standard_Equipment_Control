using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XCommonLib.Common;

namespace XCommonLib.Forms
{
    public partial class Confirm_Msg_ModalessForm : Form
    {
        private delegate void ShowMessageDelegate(string message);
        private ShowMessageDelegate m_ShowMessageDelegate;
        private DialogResult m_DlgResultMsg = DialogResult.None;
        public DialogResult DlgResultMsg
        {
            get { return m_DlgResultMsg; }
            set { m_DlgResultMsg = value; }
        }

        public Confirm_Msg_ModalessForm()
        {
            InitializeComponent();
            TopMost = true;
        }
        public void ShowConfirmMessage(string strMsg)
        {
            if (lblMsg.InvokeRequired)
            {
                m_ShowMessageDelegate = new ShowMessageDelegate(ShowConfirmMessage);
                this.Invoke(m_ShowMessageDelegate, new object[] { strMsg });
            }
            else
            {
                lblMsg.Text = strMsg;
                this.Show();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            XCommon.ConfirmDlgResultMsg = DialogResult.Yes;
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            XCommon.ConfirmDlgResultMsg = DialogResult.No;
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
