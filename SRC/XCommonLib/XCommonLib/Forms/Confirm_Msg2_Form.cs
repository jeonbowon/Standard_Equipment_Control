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
    public partial class Confirm_Msg2_Form : Form
    {
        private delegate DialogResult ShowMessageDelegate(string headline, string message, string ok, string cancel);
        private ShowMessageDelegate m_ShowMessageDelegate;
        public DialogResult ShowConfirmMessage(string headline, string message, string ok, string cancel)
        {
            if (lblMsg.InvokeRequired)
            {
                m_ShowMessageDelegate = new ShowMessageDelegate(ShowConfirmMessage);
                return (DialogResult)this.Invoke(m_ShowMessageDelegate, new object[] { headline, message, ok, cancel });
            }
            else
            {
                lblHeadline.Text = headline;
                lblMsg.Text = message;
                btnOk.Text = ok;
                btnCancel.Text = cancel;
                return ShowDialog();
            }
        }
        public Confirm_Msg2_Form()
        {
            InitializeComponent();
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
