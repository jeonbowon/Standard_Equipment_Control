using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using TrimControl.Common;
using TrimControl.Forms;
using TrimControl.Sequence;
using XCommonLib.Common;
using XCommonLib.Forms;

namespace TrimControl
{
    public partial class MainFrame : Form
    {
        private enum MainFormId
        {
            Main = 0,
            Recipe,
            Maintenance,
            Config,
            History,
            Pm,
            Alarm,
        }
        #region Fields
        private DateTime _currentTime;
        private AutoMainForm _mainForm;
        private RecipeForm _recipeForm;
        private MaintenanceForm _maintenanceForm;
        private ConfigForm _configForm;
        private HistoryForm _historyForm;
        private ZMainSequence _mainSequence;

        // 화면 전환 버튼 팔레트
        private readonly Color BtnIdleBack = Color.FromArgb(240, 240, 250); // White보다 부드러운 밝은 회색
        private readonly Color BtnIdleFore = Color.Black;
        private readonly Color BtnActiveBack = Color.FromArgb(42, 92, 170);   // Navy 대신 Blue 톤
        private readonly Color BtnActiveFore = Color.White;
        private readonly Color BtnHoverBack = Color.FromArgb(230, 230, 240); // 살짝 강조
        private readonly Color BtnPressBack = Color.FromArgb(210, 210, 225); // 누름 강조
        #endregion
        public AutoMainForm MainForm => _mainForm;
        public ZMainSequence zMainSequence => _mainSequence;
        public MainFrame()
        {
            InitializeComponent();

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            UpdateStyles();

            string strPath = TnbDefine.AlarmMap_Path;
            ZAlarm.Instance.LoadAlarm(strPath);
            ZRecipe zRecipe = ZRecipe.Instance;
            ZConfig.Instance.Read();

            TnbDefine.SetMainForm(this);

            if (!XCommon.SetLogPath(ZConfig.Instance.System.LogPath))
                TnbDefine.ShowNotifyMsg(
                    $"[설정 오류] 로그 경로를 찾을 수 없습니다.\n" +
                    $"지정 경로: {ZConfig.Instance.System.LogPath}\n" +
                    $"기본 경로를 사용합니다: {XCommon.Log_Path}");

            Directory.CreateDirectory(XCommon.Log_Path);

            Thread.Sleep(1000);

            _mainSequence = new ZMainSequence();
            _mainSequence.SetParentForm(this);
            _mainSequence.InitSequence();
            _mainSequence.Start();

            InitButtons();
            InitDrivers();
            InitChildPages();

            InitDIO();
            InitReadConfigFile();

            //LogIn();
            TnbDefine.InitGuiLog();
        }

        private void SetupButtonStyle(Button btn, string text, Image icon)
        {
            Size iconSize = new Size(32, 32);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            //btn.FlatAppearance.MouseOverBackColor = BtnHoverBack;
            //btn.FlatAppearance.MouseDownBackColor = BtnPressBack;
            btn.UseVisualStyleBackColor = false; // BackColor 적용되도록

            btn.Text = text;
            btn.Image = new Bitmap(icon, iconSize);            
            btn.TextImageRelation = TextImageRelation.Overlay;
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(4, 0, 4, 0);
            btn.Cursor = Cursors.Hand;
        }
                
        private void ApplyButtonState(Button btn, bool active)
        {
            if (active) { btn.BackColor = BtnActiveBack; btn.ForeColor = BtnActiveFore; }
            else { btn.BackColor = BtnIdleBack; btn.ForeColor = BtnIdleFore; }
        }

        private void InitButtons()
        {
            SetupButtonStyle(btnMain,        "Main",         Properties.Resources.Main);
            SetupButtonStyle(btnRecipe,      "Recipe",       Properties.Resources.Recipe);
            SetupButtonStyle(btnMaintenance, "Maintenance",  Properties.Resources.Maint);
            SetupButtonStyle(btnConfig,      "Configure",    Properties.Resources.Config);
            SetupButtonStyle(btnHistory,     "History",      Properties.Resources.History);

            // 초기 활성 상태만 지정
            ApplyButtonState(btnMain,       true);
            ApplyButtonState(btnRecipe,     false);
            ApplyButtonState(btnMaintenance, false);
            ApplyButtonState(btnConfig,     false);
            ApplyButtonState(btnHistory,    false);

            pbLogo.SizeMode = PictureBoxSizeMode.CenterImage;
        }
        private void InitChildPages()
        {
            _mainForm = new AutoMainForm();
            _recipeForm = new RecipeForm();
            _maintenanceForm = new MaintenanceForm();
            _configForm = new ConfigForm();
            _historyForm = new HistoryForm();

            pnlChildView.SuspendLayout();

            AddPageToHost(_mainForm, true);
            AddPageToHost(_recipeForm, false);
            AddPageToHost(_maintenanceForm, false);
            AddPageToHost(_configForm, false);
            AddPageToHost(_historyForm, false);

            pnlChildView.ResumeLayout(true);

            //_mainForm.SetZMainSequence(_zMainSequence);
            //_MaintenanceForm.SetZMainSequence(_zMainSequence);
            //_RecipeForm.SetMainForm(this);
        }

        private void AddPageToHost(Form childForm, bool visible, AutoScaleMode autoScaleMode = AutoScaleMode.None)
        {
            childForm.TopLevel = false;
            childForm.AutoScaleMode = autoScaleMode;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlChildView.Controls.Add(childForm);

            if (visible)
                childForm.Show();
            else
                childForm.Hide();
        }

        private void InitDrivers()
        {
            ZMainController.Instance.Initialize(this.Handle);
        }

        private void InitDIO()
        {
            //if (XCommon.Simulation_CCLink) return;
            // DIO 초기화 추가
        }

        private void InitReadConfigFile()
        {
            ZConfig.Instance.Teaching.ReadFileData();
        }

        private void LogIn()
        {
            string strDBPath = TnbDefine.DataBase_Path;
            Login_Form login_Form = new Login_Form(strDBPath);
            login_Form.ShowDialog(this);

            btnMain.Enabled         = true;
            btnMaintenance.Enabled  = true;
            btnRecipe.Enabled       = true;
            btnConfig.Enabled       = true;
            btnHistory.Enabled      = true;

            if (XCommon.USER_LEVEL == 1)
                lblUserLevel.Text = "Engineer";
            else if (XCommon.USER_LEVEL == 2)
                lblUserLevel.Text = "Master";
            else
                lblUserLevel.Text = "Operator";
        }

        private void ChangeForm(MainFormId nID)
        {
            _mainForm.Hide();
            _maintenanceForm.Hide();
            _recipeForm.Hide();
            _configForm.Hide();
            _historyForm.Hide();

            switch (nID)
            {
                case MainFormId.Main: _mainForm.Show(); break;
                case MainFormId.Recipe: _recipeForm.Show(); break;
                case MainFormId.Maintenance: _maintenanceForm.Show(); break;
                case MainFormId.Config: _configForm.Show(); break;
                case MainFormId.History: _historyForm.Show(); break;
            }
                        
            ApplyButtonState(btnMain, nID == MainFormId.Main);
            ApplyButtonState(btnRecipe, nID == MainFormId.Recipe);
            ApplyButtonState(btnMaintenance, nID == MainFormId.Maintenance);
            ApplyButtonState(btnConfig, nID == MainFormId.Config);
            ApplyButtonState(btnHistory, nID == MainFormId.History);
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            ChangeForm(MainFormId.Main);
            TnbDefine.SetGuiLog("MainFrame::btnMain_Click");
        }

        private void btnRecipe_Click(object sender, EventArgs e)
        {
            ChangeForm(MainFormId.Recipe);
            TnbDefine.SetGuiLog("MainFrame::btnRecipe_Click");
        }

        private void btnMaintenance_Click(object sender, EventArgs e)
        {
            if (ZMainData.Instance.zEquipment.RunStatus == RUN_STATUS.RUN)
            {
                TnbDefine.ShowNotifyMsg("Auto Process Running!");
                return;
            }
            ChangeForm(MainFormId.Maintenance);
            TnbDefine.SetGuiLog("MainFrame::btnMaint_Click");
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            ChangeForm(MainFormId.Config);
            TnbDefine.SetGuiLog("MainFrame::btnConfig_Click");
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ChangeForm(MainFormId.History);
            TnbDefine.SetGuiLog("MainFrame::btnHistory_Click");
        }

        private void MainFrame_FormClosing(object sender, FormClosingEventArgs e)
        {
            _mainSequence.Exit();
            //ZMainController.Instance.Dio.Dispose();

            // 자식 폼 리소스 정리
            _mainForm?.Dispose();
            _recipeForm?.Dispose();
            _maintenanceForm?.Dispose();
            _configForm?.Dispose();
            _historyForm?.Dispose();
        }
    }
}
