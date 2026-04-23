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
    public partial class Show_Msg_ModalessForm : Form
    {
        #region Private Variables
        private delegate void UpdateDelegate(string message);
        private UpdateDelegate m_UpdateDelegate;
        private delegate void HideMsgDelegate();
        private HideMsgDelegate m_HideMsgDelegate;
        #endregion

        public void ShowNotifyMessage(string message)
        {
            if (lblMsg.InvokeRequired)
            {
                m_UpdateDelegate = new UpdateDelegate(ShowNotifyMessage);
                this.Invoke(m_UpdateDelegate, new object[] { message });
            }
            else
            {
                lblMsg.Text = message;
                Show();
            }
        }
        public Show_Msg_ModalessForm()
        {
            InitializeComponent();
            TopMost = true;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
