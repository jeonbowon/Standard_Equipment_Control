using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrimControl.Sequence;
using XCommonLib.Common;

namespace TrimControl.Forms
{
    public partial class MaintenanceForm : Form
    {
        private MaintenanceDioForm _MaintDioForm;
        private MaintenanceMotionForm _MaintMotionForm;
        private ZMainSequence _MainSequence;
                
        private static readonly Color ActiveBack = Color.Navy;
        private static readonly Color ActiveFore = Color.White;
        private static readonly Color InactiveBack = Color.White;
        private static readonly Color InactiveFore = Color.Black;

        public MaintenanceForm()
        {
            InitializeComponent();
            InitButtons();
            InitChildForms();
        }

        public void SetMainSequence(ZMainSequence seq)
        {
            _MainSequence = seq;            
        }

        private void InitButtons()
        {            
            SetupTabButton(btnDIO, true);
            SetupTabButton(btnAxis);
        }
        private static void SetupTabButton(Button btn, bool active = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;
            btn.BackColor = active ? ActiveBack : InactiveBack;
            btn.ForeColor = active ? ActiveFore : InactiveFore;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 60, 120);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 100, 200);
            //btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(active ? ActiveBack : InactiveBack);
            //btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(active ? ActiveBack : InactiveBack);

            btn.Image = new Bitmap(Properties.Resources.System, new Size(24, 24));
            btn.TextImageRelation = TextImageRelation.Overlay;
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(6, 0, 6, 0);
        }
        private void InitChildForms()
        {
            _MaintDioForm = new MaintenanceDioForm();
            InitializeAndAddFormToPanel(_MaintDioForm, visible: true);

            _MaintMotionForm = new MaintenanceMotionForm();
            InitializeAndAddFormToPanel(_MaintMotionForm, visible: false);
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
       
        public void Change_Form(string strForm)
        {
            // 레벨 체크: 일부 탭은 관리자만
            if (XCommon.USER_LEVEL == -1 && (strForm == "DIO" || strForm == "AXIS" || strForm == "VISION" || strForm == "HEATER"))
                return;
                        
            HideAllChildren();            
            DeactivateAllButtons();
                        
            switch (strForm)
            {
                case "DIO":
                    ShowChild(_MaintDioForm);
                    ActivateButton(btnDIO);
                    break;

                case "AXIS":
                    ShowChild(_MaintMotionForm);
                    ActivateButton(btnAxis);
                    break;
            }
        }

        private void ShowChild(Form child)
        {
            if (child == null) return;
            child.Visible = true;
            child.BringToFront();
        }

        private void HideAllChildren()
        {
            foreach (Control c in panelChild.Controls)
            {
                if (c is Form f) f.Visible = false;
            }
        }

        private void ActivateButton(Button btn)
        {
            btn.BackColor = ActiveBack;
            btn.ForeColor = ActiveFore;
        }

        private void DeactivateAllButtons()
        {
            var all = new[] { btnDIO, btnAxis };
            foreach (var b in all)
            {
                b.BackColor = InactiveBack;
                b.ForeColor = InactiveFore;
            }
        }

        private void btnDIO_Click(object sender, EventArgs e) => Change_Form("DIO");
        private void btnAxis_Click(object sender, EventArgs e) => Change_Form("AXIS");
    }
}
