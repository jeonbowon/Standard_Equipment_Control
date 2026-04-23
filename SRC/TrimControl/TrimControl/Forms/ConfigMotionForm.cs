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
    public partial class ConfigMotionForm : Form
    {
        public ConfigMotionForm()
        {
            InitializeComponent();
            InitMotionGrid();
            InitButtons();
            UpdateMotions();
        }

        private void InitMotionGrid()
        {
            // 폰트/기본 옵션
            gridMotion.RowHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            gridMotion.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            gridMotion.DefaultCellStyle.Font = new Font("Tahoma", 10);
            gridMotion.AllowUserToAddRows = false;
            gridMotion.AllowUserToDeleteRows = false;

            // 편집 UX
            //gridMotion.EditMode = DataGridViewEditMode.EditOnEnter;
            gridMotion.MultiSelect = false;

            
            gridMotion.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.Transparent;

            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                gridMotion,
                new object[] { true });

            // Add Rows
            XAjinMotionQI motion = ZMainController.Instance.xMotion;
            if (motion == null || motion.MotorCount <= 0)
            {
                gridMotion.Columns.Clear();
                gridMotion.Rows.Clear();
                gridMotion.Columns.Add(new DataGridViewTextBoxColumn { Name = "Items", Width = 200, ReadOnly = true });
                return;
            }
            int nMotionCount = motion.MotorCount;
            int nParameterCount = Enum.GetNames(typeof(XAjinMotionQIItem.ParameterIndex)).Length;

            gridMotion.ColumnCount = nMotionCount + 1;
            gridMotion.Columns[0].Name = "Items";
            gridMotion.Columns[0].Width = 200;
            gridMotion.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;

            string strHeader;
            for (int i = 0; i < nMotionCount; i++)
            {
                strHeader = String.Format("Axis_{0}", i);
                gridMotion.Columns[1 + i].Name = strHeader;
                gridMotion.Columns[1 + i].SortMode = DataGridViewColumnSortMode.NotSortable;
                gridMotion.Columns[1 + i].Width = 120;
            }

            for (int i = 0; i < nParameterCount; i++)
            {
                gridMotion.Rows.Add();
                gridMotion.Rows[i].Cells["Items"].Value = ((XAjinMotionQIItem.ParameterIndex)(i)).ToString();

                for (int k = 0; k < nMotionCount; k++)
                {
                    DataGridViewTextBoxCell editCell = new DataGridViewTextBoxCell();
                    editCell.Value = "";
                    gridMotion[1 + k, i] = editCell;
                }
            }

            gridMotion.Columns[0].Frozen = true;
            gridMotion.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void InitButtons()
        {
            SetupButtonStyle(btnSave, "Save", Properties.Resources.Save);
            SetupButtonStyle(btnUndo, "Undo", Properties.Resources.Undo);
        }
        private void SetupButtonStyle(Button btn, string text, Image icon)
        {
            Size iconSize = new Size(32, 32);
            btn.Text = text;
            btn.Image = new Bitmap(icon, iconSize);
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextAlign = ContentAlignment.MiddleRight;
            btn.TextImageRelation = TextImageRelation.Overlay;  // ImageBeforeText;
            btn.Padding = new Padding(4, 0, 20, 0);
        }

        void UpdateMotions()
        {
            XAjinMotionQI zAjinMotion = ZMainController.Instance.xMotion;
            int nMotionCount = zAjinMotion.MotorCount;
            int nParameterCount = Enum.GetNames(typeof(XAjinMotionQIItem.ParameterIndex)).Length;

            for (int i = 0; i < nMotionCount; i++)
            {
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.Name].Cells[1 + i].Value = zAjinMotion.Items[i].Name;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.EncoderType].Cells[1 + i].Value = zAjinMotion.Items[i].EncoderType;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeLogic].Cells[1 + i].Value = zAjinMotion.Items[i].HomeLogic;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.PLimitLogic].Cells[1 + i].Value = zAjinMotion.Items[i].PLimitLogic;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.NLimitLogic].Cells[1 + i].Value = zAjinMotion.Items[i].NLimitLogic;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.AlarmLogic].Cells[1 + i].Value = zAjinMotion.Items[i].AlarmLogic;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeDir].Cells[1 + i].Value = zAjinMotion.Items[i].HomeDir;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeMode].Cells[1 + i].Value = zAjinMotion.Items[i].HomeMode;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.UseHomeZPhase].Cells[1 + i].Value = zAjinMotion.Items[i].UseHomeZPhase;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeOffset].Cells[1 + i].Value = zAjinMotion.Items[i].HomeOffset;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.Unit].Cells[1 + i].Value = zAjinMotion.Items[i].Unit;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.Pulse].Cells[1 + i].Value = zAjinMotion.Items[i].Pulse;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.MinVel].Cells[1 + i].Value = zAjinMotion.Items[i].MinVel;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.MaxVel].Cells[1 + i].Value = zAjinMotion.Items[i].MaxVel;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.UseSWInterlock].Cells[1 + i].Value = zAjinMotion.Items[i].UseSWInterlock;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.MaxPos].Cells[1 + i].Value = zAjinMotion.Items[i].MaxPos;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.MinPos].Cells[1 + i].Value = zAjinMotion.Items[i].MinPos;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeVel].Cells[1 + i].Value = zAjinMotion.Items[i].HomeVel;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeAcc].Cells[1 + i].Value = zAjinMotion.Items[i].HomeAcc;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeDec].Cells[1 + i].Value = zAjinMotion.Items[i].HomeDec;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeReverseVel].Cells[1 + i].Value = zAjinMotion.Items[i].HomeReverseVel;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.JogVel].Cells[1 + i].Value = zAjinMotion.Items[i].JogVel;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.JogAcc].Cells[1 + i].Value = zAjinMotion.Items[i].JogAcc;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.JogDec].Cells[1 + i].Value = zAjinMotion.Items[i].JogDec;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.ManualVel].Cells[1 + i].Value = zAjinMotion.Items[i].ManualVel;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.ManualAcc].Cells[1 + i].Value = zAjinMotion.Items[i].ManualAcc;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.ManualDec].Cells[1 + i].Value = zAjinMotion.Items[i].ManualDec;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.RunVel].Cells[1 + i].Value = zAjinMotion.Items[i].RunVel;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.RunAcc].Cells[1 + i].Value = zAjinMotion.Items[i].RunAcc;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.RunDec].Cells[1 + i].Value = zAjinMotion.Items[i].RunDec;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.IsMaster].Cells[1 + i].Value = zAjinMotion.Items[i].IsMaster;
                gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.IsSlave].Cells[1 + i].Value = zAjinMotion.Items[i].IsSlave;
            }
        }
        void SaveAjinMotions()
        {
            XAjinMotionQI zAjinMotion = ZMainController.Instance.xMotion;
            int nMotionCount = zAjinMotion.MotorCount;
            //int nParameterCount = Enum.GetNames(typeof(XAjinMotionQIItem.ParameterIndex)).Length;

            for (int i = 0; i < nMotionCount; i++)
            {
                zAjinMotion.Items[i].Name = (string)gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.Name].Cells[1 + i].Value;
                zAjinMotion.Items[i].EncoderType = Convert.ToBoolean(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.EncoderType].Cells[1 + i].Value);
                zAjinMotion.Items[i].HomeLogic = Convert.ToBoolean(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeLogic].Cells[1 + i].Value);
                zAjinMotion.Items[i].PLimitLogic = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.PLimitLogic].Cells[1 + i].Value);
                zAjinMotion.Items[i].NLimitLogic = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.NLimitLogic].Cells[1 + i].Value);
                zAjinMotion.Items[i].AlarmLogic = Convert.ToBoolean(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.AlarmLogic].Cells[1 + i].Value);
                zAjinMotion.Items[i].HomeDir = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeDir].Cells[1 + i].Value);
                zAjinMotion.Items[i].HomeMode = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeMode].Cells[1 + i].Value);
                zAjinMotion.Items[i].UseHomeZPhase = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.UseHomeZPhase].Cells[1 + i].Value);
                zAjinMotion.Items[i].HomeOffset = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeOffset].Cells[1 + i].Value);
                zAjinMotion.Items[i].Unit = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.Unit].Cells[1 + i].Value);
                zAjinMotion.Items[i].Pulse = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.Pulse].Cells[1 + i].Value);
                zAjinMotion.Items[i].MinVel = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.MinVel].Cells[1 + i].Value);
                zAjinMotion.Items[i].MaxVel = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.MaxVel].Cells[1 + i].Value);
                zAjinMotion.Items[i].UseSWInterlock = Convert.ToBoolean(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.UseSWInterlock].Cells[1 + i].Value);
                zAjinMotion.Items[i].MaxPos = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.MaxPos].Cells[1 + i].Value);
                zAjinMotion.Items[i].MinPos = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.MinPos].Cells[1 + i].Value);
                zAjinMotion.Items[i].HomeVel = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeVel].Cells[1 + i].Value);
                zAjinMotion.Items[i].HomeAcc = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeAcc].Cells[1 + i].Value);
                zAjinMotion.Items[i].HomeDec = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeDec].Cells[1 + i].Value);
                zAjinMotion.Items[i].HomeReverseVel = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.HomeReverseVel].Cells[1 + i].Value);
                zAjinMotion.Items[i].JogVel = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.JogVel].Cells[1 + i].Value);
                zAjinMotion.Items[i].JogAcc = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.JogAcc].Cells[1 + i].Value);
                zAjinMotion.Items[i].JogDec = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.JogDec].Cells[1 + i].Value);
                zAjinMotion.Items[i].ManualVel = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.ManualVel].Cells[1 + i].Value);
                zAjinMotion.Items[i].ManualAcc = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.ManualAcc].Cells[1 + i].Value);
                zAjinMotion.Items[i].ManualDec = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.ManualDec].Cells[1 + i].Value);
                zAjinMotion.Items[i].RunVel = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.RunVel].Cells[1 + i].Value);
                zAjinMotion.Items[i].RunAcc = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.RunAcc].Cells[1 + i].Value);
                zAjinMotion.Items[i].RunDec = Convert.ToDouble(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.RunDec].Cells[1 + i].Value);
                zAjinMotion.Items[i].IsMaster = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.IsMaster].Cells[1 + i].Value);
                zAjinMotion.Items[i].IsSlave = Convert.ToInt32(gridMotion.Rows[(int)XAjinMotionQIItem.ParameterIndex.IsSlave].Cells[1 + i].Value);

                zAjinMotion.Items[i].SaveData();
            }
        }

        private void gridMotion_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex > 0 && e.RowIndex >= 0)
            {
                gridMotion.ReadOnly = false;
                DataGridViewCell cell = gridMotion[e.ColumnIndex, e.RowIndex];
                cell.ReadOnly = false;
                gridMotion.CurrentCell = cell;
                gridMotion.BeginEdit(true);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (TnbDefine.ShowConfirmMsg("Do you want to save?") != DialogResult.Yes) return;

            SaveAjinMotions();

            XAjinMotionQI ajinMotion = ZMainController.Instance.xMotion;
            ajinMotion.AllMotor_ApplyToBoard_Common();

            TnbDefine.SetGuiLog("Config_Motion_Other_Form::Cick Save Button.");
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            UpdateMotions();
        }
    }
}
