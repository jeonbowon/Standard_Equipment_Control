using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrimControl.Common;

namespace TrimControl.Forms
{
    public partial class ConfigSystemForm : Form
    {
        public ConfigSystemForm()
        {
            InitializeComponent();
            Displsy();
        }

        private void Displsy()
        {
            ZSystem sys = ZConfig.Instance.System;

            txtLogPeriods.Text = sys.LogDeletePeriods.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (TnbDefine.ShowConfirmMsg("Do you want to save?") == DialogResult.Yes)
            {
                ZConfig.Instance.System.Save();
                TnbDefine.SetGuiLog("Config_System_Form::Cick Save Button.");
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (TnbDefine.ShowConfirmMsg("Do you want to undo?") == DialogResult.Yes)
            {
                Displsy();
                string strLog = string.Format("Config_System_Form::{0}()", System.Reflection.MethodBase.GetCurrentMethod().Name);
                TnbDefine.SetGuiLog(strLog);
            }
        }

        private void btnUseVac_Click(object sender, EventArgs e)
        {
            ZConfig.Instance.System.UsePadVac = checkBox_UsePadVac.Checked;
            ZConfig.Instance.System.UseHoleVac = checkBox_UseHoleVac.Checked;
            ZConfig.Instance.System.UseLargeVac = checkBox_UseLargeVac.Checked;

            string strLog = string.Format("Config_System_Form::{0}({1}, {2})", 
                System.Reflection.MethodBase.GetCurrentMethod().Name,
                ZConfig.Instance.System.UsePadVac,
                ZConfig.Instance.System.UseHoleVac,
                ZConfig.Instance.System.UseLargeVac
                );
            TnbDefine.SetGuiLog(strLog);
        }
    }
}
