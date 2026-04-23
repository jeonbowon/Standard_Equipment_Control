using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TrimControl.Common;
using XCommonLib.Drivers;

namespace TrimControl.Forms
{
    public partial class MaintenanceMotionForm : Form
    {
        private int _selectedAxis = 0;
        private bool _useMiddleSpeed = false;
        private const double MiddleSpeedRate = 1.2;

        public MaintenanceMotionForm()
        {
            InitializeComponent();
            InitGrid();
            InitButtons();            
        }
        private void InitButtons()
        {
            // 표준 WinForms 버튼 스타일
            void StyleButton(Button b, Color back, Color fore)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.UseVisualStyleBackColor = false;
                b.BackColor = back;
                b.ForeColor = fore;
            }

            // 초기 상태: 저속 선택
            StyleButton(btnJogLowSpeed, Color.Navy, Color.White);
            StyleButton(btnJogMiddleSpeed, Color.White, Color.Black);
        }

        private void InitGrid()
        {
            // 폰트/선택/더블버퍼
            gridMotion.RowHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            gridMotion.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            gridMotion.DefaultCellStyle.Font = new Font("Tahoma", 10);
            gridMotion.MultiSelect = false;
            gridMotion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridMotion.RowHeadersDefaultCellStyle.SelectionBackColor = Color.Transparent;
            gridMotion.AllowUserToAddRows = false;
            gridMotion.AllowUserToDeleteRows = false;

            foreach (DataGridViewColumn c in gridMotion.Columns)
                c.SortMode = DataGridViewColumnSortMode.NotSortable;

            // DoubleBuffered 설정(리플렉션)
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null, gridMotion, new object[] { true });

            // 첫 로드 시 한 번 채우기
            FillGridOnce();
        }
        private void FillGridOnce()
        {
            gridMotion.Rows.Clear();

            XAjinMotionQI xMotions = ZMainController.Instance.xMotion;
            for (int i = 0; i < xMotions.MotorCount; i++)
            {
                var it = xMotions.Items[i];
                gridMotion.Rows.Add(
                    it.Index.ToString(),
                    it.Name,
                    it.IsServoOn.ToString(),
                    it.ActualPos.ToString(),
                    it.HomeSensor.ToString(),
                    it.NLimitSensor.ToString(),
                    it.PLimitSensor.ToString(),
                    it.InPos.ToString(),
                    it.HomeStatusString,
                    it.ServoAlarm.ToString(),
                    it.IsBusy.ToString()
                );
            }
        }
        #region Helpers
        private bool ValidateAxisSelected()
        {
            var xMotions = ZMainController.Instance.xMotion;
            if (_selectedAxis < 0 || _selectedAxis >= xMotions.MotorCount)
            {
                TnbDefine.ShowNotifyMsg("축이 선택되지 않았거나 범위를 벗어났습니다.");
                return false;
            }
            return true;
        }

        private void GetSpeedProfileForJog(int axis, out double vel, out double acc, out double dec)
        {
            var z = ZMainController.Instance.xMotion[axis];
            vel = z.JogVel;
            acc = z.JogAcc;
            dec = z.JogDec;

            if (_useMiddleSpeed)
            {
                vel *= MiddleSpeedRate;
                acc *= MiddleSpeedRate;
                dec *= MiddleSpeedRate;
            }
        }

        private void GetSpeedProfileForManual(int axis, out double vel, out double acc, out double dec)
        {
            var z = ZMainController.Instance.xMotion[axis];
            vel = z.ManualVel;
            acc = z.ManualAcc;
            dec = z.ManualDec;

            if (_useMiddleSpeed)
            {
                vel *= MiddleSpeedRate;
                acc *= MiddleSpeedRate;
                dec *= MiddleSpeedRate;
            }
        }

        private void GetSpeedProfileForHome(int axis, out double vel, out double acc, out double dec, out double revVel)
        {
            var z = ZMainController.Instance.xMotion[axis];
            vel = z.HomeVel;
            acc = z.HomeAcc;
            dec = z.HomeDec;
            revVel = z.HomeReverseVel;
        }

        /// <summary>
        /// Master/Slave 이동 가능 여부 검사.
        /// moveWithConfirm=true 이면 비활성(분리) 상태에서도 확인 후 진행 가능.
        /// </summary>
        private bool EnsureGantryMovable(int axis, bool moveWithConfirm)
        {
            var xMotions = ZMainController.Instance.xMotion;

            if (xMotions[axis].IsSlave == 1)
            {
                TnbDefine.ShowNotifyMsg("이 축은 Gantry Slave 입니다. 단독 이동 불가!");
                return false;
            }

            if (xMotions[axis].IsMaster == 1)
            {
                // GetGantryEnable == 0 → 연결 OK 로 가정
                // (기존 코드가 부정확하게 비교되어 있었음)
                var enabled = (xMotions.GetGantryEnable(axis) == 0);
                if (!enabled)
                {
                    if (!moveWithConfirm)
                    {
                        TnbDefine.ShowNotifyMsg("Gantry가 미연결 상태입니다. Master/Slave를 링크하세요.");
                        return false;
                    }
                    else
                    {
                        if (TnbDefine.ShowConfirmMsg("Gantry 미연결 상태입니다. 단독 이동하시겠습니까?") != DialogResult.Yes)
                            return false;
                    }
                }
            }
            return true;
        }

        private bool TryParseTargetPosition(out double pos)
        {
            if (!double.TryParse(txtPosition.Text, out pos))
            {
                TnbDefine.ShowNotifyMsg("목표 위치 입력값이 올바르지 않습니다.");
                return false;
            }
            return true;
        }
        #endregion

        #region Grid & Timer
        private void timer_Display_Tick(object sender, EventArgs e)
        {
            UpdateGrid();
        }

        private void UpdateGrid()
        {
            var zMotions = ZMainController.Instance.xMotion;

            // 컬럼/행 개수 불일치 시 초기화
            if (gridMotion.Rows.Count != zMotions.MotorCount)
            {
                FillGridOnce();
                return;
            }

            for (int i = 0; i < zMotions.MotorCount; i++)
            {
                var it = zMotions.Items[i];
                gridMotion.Rows[i].SetValues(
                    it.Index.ToString(),
                    it.Name,
                    it.IsServoOn.ToString(),
                    it.ActualPos.ToString(),
                    it.HomeSensor.ToString(),
                    it.NLimitSensor.ToString(),
                    it.PLimitSensor.ToString(),
                    it.InPos.ToString(),
                    it.HomeStatusString,
                    it.ServoAlarm.ToString(),
                    it.IsBusy.ToString()
                );
            }
        }

        private void gridMotion_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            _selectedAxis = e.RowIndex;
            label_Ajin_Axis.Text = Convert.ToString(gridMotion.Rows[e.RowIndex].Cells[1].Value);
        }
        #endregion

        #region Servo/Alarm
        private void btnServoOn_Click(object sender, EventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            var z = ZMainController.Instance.xMotion;
            z.Items[_selectedAxis].ServoOnOff(true);
            TnbDefine.SetGuiLog("MaintenanceAjinForm::ServoOn");
        }

        private void btnServoOff_Click(object sender, EventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            var z = ZMainController.Instance.xMotion;
            z.Items[_selectedAxis].ServoOnOff(false);
            TnbDefine.SetGuiLog("MaintenanceAjinForm::ServoOff");
        }

        private void btnAlarmReset_Click(object sender, EventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            var z = ZMainController.Instance.xMotion;
            z.Items[_selectedAxis].ResetAlarm();
            TnbDefine.SetGuiLog("MaintenanceAjinForm::AlarmReset");
        }

        private void btnServoOnAll_Click(object sender, EventArgs e)
        {
            var z = ZMainController.Instance.xMotion;
            z.SetAllServoOn();
            TnbDefine.SetGuiLog("MaintenanceAjinForm::ServoOnAll");
        }
        #endregion

        #region Jog
        private void btnJogNMove_MouseDown(object sender, MouseEventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            if (!EnsureGantryMovable(_selectedAxis, moveWithConfirm: false)) return;

            GetSpeedProfileForJog(_selectedAxis, out var vel, out var acc, out var dec);
            ZMainController.Instance.xMotion[_selectedAxis].JogMoveStart(-1, vel, acc, dec);
            TnbDefine.SetGuiLog("MaintenanceAjinForm::JogNegativeDown");
        }

        private void btnJogNMove_MouseUp(object sender, MouseEventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            ZMainController.Instance.xMotion[_selectedAxis].MotorStop();
            TnbDefine.SetGuiLog("MaintenanceAjinForm::JogNegativeUp");
        }

        private void btnJogPMove_MouseDown(object sender, MouseEventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            if (!EnsureGantryMovable(_selectedAxis, moveWithConfirm: false)) return;

            GetSpeedProfileForJog(_selectedAxis, out var vel, out var acc, out var dec);
            ZMainController.Instance.xMotion[_selectedAxis].JogMoveStart(1, vel, acc, dec);
            TnbDefine.SetGuiLog("MaintenanceAjinForm::JogPositiveDown");
        }

        private void btnJogPMove_MouseUp(object sender, MouseEventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            ZMainController.Instance.xMotion[_selectedAxis].MotorStop();
            TnbDefine.SetGuiLog("MaintenanceAjinForm::JogPositiveUp");
        }
        #endregion

        #region Home/Stop
        private void btnHome_Click(object sender, EventArgs e)
        {
            if (!ValidateAxisSelected()) return;

            //// 특수 인터락: IN_PORT_Z 축인 경우 트레이 존재 시 홈 금지
            //if (_selectedAxis == (int)TnbDefine.MOTION_ID.IN_PORT_Z)
            //{
            //    var io = ZMainController.Instance.zDIO;
            //    if (io[(int)TnbDefine.DioIndex.I_IN_TRAY_LOADING1] ||
            //        io[(int)TnbDefine.DioIndex.I_IN_TRAY_LOADING2])
            //    {
            //        TnbDefine.ShowNotifyMsg("In Port에 Tray가 감지되었습니다. 제거 후 시도하세요.");
            //        return;
            //    }
            //}

            if (!EnsureGantryMovable(_selectedAxis, moveWithConfirm: false))
                return;

            GetSpeedProfileForHome(_selectedAxis, out var vel, out var acc, out var dec, out var revVel);
            ZMainController.Instance.xMotion[_selectedAxis].HomeMoveStart(vel, acc, dec, revVel);
            TnbDefine.SetGuiLog("MaintenanceAjinForm::HomeStart");
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            ZMainController.Instance.xMotion[_selectedAxis].MotorStop();
            TnbDefine.SetGuiLog("MaintenanceAjinForm::Stop");
        }
        #endregion

        #region Relative / Absolute Move
        private void btnNRelMove_Click(object sender, EventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            if (!TryParseTargetPosition(out var pos)) return;

            // Master/Slave 분리 상태 이동은 사용자 확인 받고 진행
            if (!EnsureGantryMovable(_selectedAxis, moveWithConfirm: true)) return;

            GetSpeedProfileForManual(_selectedAxis, out var vel, out var acc, out var dec);
            double target = -1 * pos;
            ZMainController.Instance.xMotion[_selectedAxis].RelMoveStart(target, vel, acc, dec);
            TnbDefine.SetGuiLog("MaintenanceAjinForm::RelMoveNegative");
        }

        private void btnPRelMove_Click(object sender, EventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            if (!TryParseTargetPosition(out var pos)) return;

            if (!EnsureGantryMovable(_selectedAxis, moveWithConfirm: true)) return;

            GetSpeedProfileForManual(_selectedAxis, out var vel, out var acc, out var dec);
            ZMainController.Instance.xMotion[_selectedAxis].RelMoveStart(pos, vel, acc, dec);
            TnbDefine.SetGuiLog("MaintenanceAjinForm::RelMovePositive");
        }

        private void btnAbsMove_Click(object sender, EventArgs e)
        {
            if (!ValidateAxisSelected()) return;
            if (!TryParseTargetPosition(out var pos)) return;

            if (!EnsureGantryMovable(_selectedAxis, moveWithConfirm: true)) return;

            GetSpeedProfileForManual(_selectedAxis, out var vel, out var acc, out var dec);
            ZMainController.Instance.xMotion[_selectedAxis].AbsMoveStart(pos, vel, acc, dec);
            TnbDefine.SetGuiLog("MaintenanceAjinForm::AbsMove");
        }
        #endregion

        #region Speed Toggle / Position Step
        private void btnJogLowSpeed_Click(object sender, EventArgs e)
        {
            // 시각 상태 토글
            btnJogLowSpeed.BackColor = Color.Navy;
            btnJogLowSpeed.ForeColor = Color.White;
            btnJogMiddleSpeed.BackColor = Color.White;
            btnJogMiddleSpeed.ForeColor = Color.Black;

            _useMiddleSpeed = false;
            TnbDefine.SetGuiLog("MaintenanceAjinForm::Speed=Low");
        }

        private void btnJogMiddleSpeed_Click(object sender, EventArgs e)
        {
            btnJogLowSpeed.BackColor = Color.White;
            btnJogLowSpeed.ForeColor = Color.Black;
            btnJogMiddleSpeed.BackColor = Color.Navy;
            btnJogMiddleSpeed.ForeColor = Color.White;

            _useMiddleSpeed = true;
            TnbDefine.SetGuiLog("MaintenanceAjinForm::Speed=Middle");
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtPosition.Text, out double v)) v = 0;
            v += 1;
            txtPosition.Text = v.ToString();
            TnbDefine.SetGuiLog("MaintenanceAjinForm::Pos+1");
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtPosition.Text, out double v)) v = 0;
            v -= 1;
            // 필요 시 하한선(예: 1) 적용
            // if (v < 1) v = 1;
            txtPosition.Text = v.ToString();
            TnbDefine.SetGuiLog("MaintenanceAjinForm::Pos-1");
        }
        #endregion        
    }
}
