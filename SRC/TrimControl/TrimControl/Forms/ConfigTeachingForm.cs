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
    public partial class ConfigTeachingForm : Form
    {
        public ConfigTeachingForm()
        {
            InitializeComponent();
        }
        private void DisplayConfigTeaching()
        {
            txtLdPicker_StagePos.Text = ZConfig.Instance.Teaching.LdPicker_StandbyPosX.ToString();
            txtLdPicker_InletPos.Text = ZConfig.Instance.Teaching.LdPicker_InletPosX.ToString();
            txtLdPicker_StandbyPos.Text = ZConfig.Instance.Teaching.LdPicker_StagePosX.ToString();
        }

        private void btnSaveLoadPicker_Click(object sender, EventArgs e)
        {
            if (TnbDefine.ShowConfirmMsg("Do you want to save?") != DialogResult.Yes) return;

            ZConfig.Instance.Teaching.LdPicker_StandbyPosX = double.Parse(txtLdPicker_StagePos.Text);
            ZConfig.Instance.Teaching.LdPicker_InletPosX = double.Parse(txtLdPicker_InletPos.Text);
            ZConfig.Instance.Teaching.LdPicker_StagePosX = double.Parse(txtLdPicker_StandbyPos.Text);
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            ZConfig.Instance.Teaching.ReadFileData();
            DisplayConfigTeaching();
            TnbDefine.SetGuiLog("ConfigTeachingForm::Click Undo Button.");
        }

        private void ConfigTeachingForm_Shown(object sender, EventArgs e)
        {
            ZConfig.Instance.Teaching.ReadFileData();
            DisplayConfigTeaching();
        }
    }
}
