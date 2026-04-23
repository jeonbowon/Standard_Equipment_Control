using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrimControl.Forms
{
    public partial class ConfigForm : Form
    {
        ConfigSystemForm _ConfigSystemForm;
        ConfigMotionForm _ConfigMotionForm;
        ConfigDriverForm _ConfigDriverForm;
        ConfigUserForm _ConfigUserForm;

        private static readonly Color ActiveBack = Color.Navy;
        private static readonly Color ActiveFore = Color.White;
        private static readonly Color InactiveBack = Color.White;
        private static readonly Color InactiveFore = Color.Black;

        public ConfigForm()
        {
            InitializeComponent();
            InitChildForm();
            InitButtons();
        }
        
        private void InitChildForm()
        {
            _ConfigSystemForm = new ConfigSystemForm();
            InitializeAndAddFormToPanel(_ConfigSystemForm, visible: true);

            _ConfigMotionForm = new ConfigMotionForm();
            InitializeAndAddFormToPanel(_ConfigMotionForm, visible: false);

            _ConfigDriverForm = new ConfigDriverForm();
            InitializeAndAddFormToPanel(_ConfigDriverForm, visible: false);

            _ConfigUserForm = new ConfigUserForm();
            InitializeAndAddFormToPanel(_ConfigUserForm, visible: false);
        }
                
        private void InitializeAndAddFormToPanel(Form formInstance, bool visible)
        {
            formInstance.TopLevel = false;
            formInstance.FormBorderStyle = FormBorderStyle.None;
            formInstance.AutoScaleMode = AutoScaleMode.None;
            formInstance.Dock = DockStyle.Fill;

            if (visible) formInstance.Show();
            else formInstance.Hide();

            panelChild.Controls.Add(formInstance);            
        }
                
        private void InitButtons()
        {
            // 공통 Flat 스타일
            ConfigureButtonAsTab(btnSystem);
            ConfigureButtonAsTab(btnUser);
            ConfigureButtonAsTab(btnMotion);
            ConfigureButtonAsTab(btnDriver);

            // 초기 활성 탭(System)
            SetActive(btnSystem);
            SetInactive(btnUser);
            SetInactive(btnMotion);
            SetInactive(btnDriver);
        }

        private void ConfigureButtonAsTab(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 60, 120);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 100, 200);
            btn.BackColor = InactiveBack;
            btn.ForeColor = InactiveFore;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;

            btn.Image = new Bitmap(Properties.Resources.System, new Size(24, 24));
            btn.TextImageRelation = TextImageRelation.Overlay;
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextAlign = ContentAlignment.MiddleCenter;            
            btn.Padding = new Padding(6, 0, 6, 0);
        }

        private void SetActive(Button btn)
        {
            btn.BackColor = ActiveBack;
            btn.ForeColor = ActiveFore;
        }

        private void SetInactive(Button btn)
        {
            btn.BackColor = InactiveBack;
            btn.ForeColor = InactiveFore;
        }
                
        private void ChangeForm(string strForm)
        {
            _ConfigSystemForm.Hide();
            _ConfigMotionForm.Hide();
            _ConfigDriverForm.Hide();
            _ConfigUserForm.Hide();

            SetInactive(btnSystem);
            SetInactive(btnUser);
            SetInactive(btnMotion);
            SetInactive(btnDriver);

            switch (strForm)
            {
                case "System":
                    _ConfigSystemForm.Show();
                    SetActive(btnSystem);
                    break;

                case "User":
                    _ConfigUserForm.Show();
                    SetActive(btnUser);
                    break;

                case "Motion":
                    _ConfigMotionForm.Show();
                    SetActive(btnMotion);
                    break;

                case "Driver":
                    _ConfigDriverForm.Show();
                    SetActive(btnDriver);
                    break;
            }
        }

        private void btnSystem_Click(object sender, EventArgs e) => ChangeForm("System");
        private void btnUser_Click(object sender, EventArgs e) => ChangeForm("User");
        private void btnMotion_Click(object sender, EventArgs e) => ChangeForm("Motion");
        private void btnDriver_Click(object sender, EventArgs e) => ChangeForm("Driver");
    }
}
