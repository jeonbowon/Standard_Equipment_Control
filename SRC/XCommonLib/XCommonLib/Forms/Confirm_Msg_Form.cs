using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XCommonLib.Forms
{
    public partial class Confirm_Msg_Form : Form
    {
        private delegate DialogResult ShowMessageDelegate(string message);
        private ShowMessageDelegate m_ShowMessageDelegate;

        public Confirm_Msg_Form()
        {
            InitializeComponent();
            TopMost = true;
        }
        public DialogResult ShowConfirmMessage(string strMsg)
        {
            if (lblMsg.InvokeRequired)
            {
                m_ShowMessageDelegate = new ShowMessageDelegate(ShowConfirmMessage);
                return (DialogResult)this.Invoke(m_ShowMessageDelegate, new object[] { });
            }
            else
            {
                lblMsg.Text = strMsg;
                return this.ShowDialog();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
        }
    }
}
