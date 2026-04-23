using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
using TrimControl.Common;
using XCommonLib.Common;
using XCommonLib.Drivers;

namespace TrimControl.Forms
{
    public partial class ZAlarmForm : Form
    {
        public ZAlarmForm()
        {
            InitializeComponent();
            InitGrid();
        }
        private void InitGrid()
        {
            // dataGridViewInput
            gridAlarm.RowHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            gridAlarm.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            gridAlarm.DefaultCellStyle.Font = new Font("Tahoma", 10);

            // Disable auto sorting mode.
            foreach (DataGridViewColumn column in gridAlarm.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            gridAlarm.MultiSelect = false;
            gridAlarm.RowHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.Transparent;

            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                gridAlarm,
                new object[] { true });


            int nTotalCount = ZAlarm.Instance.AlarmCount;
            string[] rowItems;
            for (int i = 0; i < nTotalCount; i++)
            {
                XAlarmItem zAlarmItem = ZAlarm.Instance.GetAlarmItem(i);
                if (zAlarmItem == null) break;

                rowItems = new string[4]
                {
                    (i+1).ToString(),
                    zAlarmItem.Code.ToString(),
                    zAlarmItem.Level.ToString(),
                    zAlarmItem.Message.ToString()
                };

                gridAlarm.Rows.Add(rowItems);
                rowItems = null;
            }
        }

        public void UpdateAlarms()
        {
            gridAlarm.Rows.Clear();

            int nTotalCount = ZAlarm.Instance.AlarmCount;
            string[] rowItems;
            for (int i = 0; i < nTotalCount; i++)
            {
                XAlarmItem zAlarmItem = ZAlarm.Instance.GetAlarmItem(i);
                if (zAlarmItem == null) break;

                rowItems = new string[4]
                {
                    (i+1).ToString(),
                    zAlarmItem.Code.ToString(),
                    zAlarmItem.Level.ToString(),
                    zAlarmItem.Message.ToString()
                };

                gridAlarm.Rows.Add(rowItems);
                rowItems = null;
            }
        }

        public void UpdateWarnings()
        {
            gridAlarm.Rows.Clear();

            int nTotalCount = ZAlarm.Instance.WarningCount;
            string[] rowItems;
            for (int i = 0; i < nTotalCount; i++)
            {
                XAlarmItem zWarningItem = ZAlarm.Instance.GetWarningItem(i);
                if (zWarningItem == null) break;

                rowItems = new string[4]
                {
                    (i+1).ToString(),
                    zWarningItem.Code.ToString(),
                    zWarningItem.Level.ToString(),
                    zWarningItem.Message.ToString()
                };

                gridAlarm.Rows.Add(rowItems);
                rowItems = null;
            }
        }

        /// <summary>
        /// ClearTime이 NULL인 알람의 해제시간을 현재시간으로 일괄 업데이트
        /// (스키마: ClearTime 컬럼 사용, SQLite 로컬타임)
        /// </summary>
        private void DB_Update_AlarmReleaseTime()
        {
            var zSqlite = new XSqlite();
            try
            {
                zSqlite.Open(TnbDefine.DataBase_Path);

                // 스키마에 맞게 ClearTime으로 통일
                const string sql = @"
                    UPDATE AlarmHistory
                       SET ClearTime = datetime('now','localtime')
                     WHERE ClearTime IS NULL;";

                // 파라미터 없음
                bool ok = zSqlite.Update(sql);
                if (!ok)
                    TnbDefine.SetGuiLog("ZAlarmForm::DB_Update_AlarmReleaseTime failed.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                zSqlite.Close();
            }
        }

        private void btnAlarmReset_Click(object sender, EventArgs e)
        {
            gridAlarm.Rows.Clear();
            ZAlarm.Instance.ResetAlarm();

            var zSqlite = new XSqlite();
            string dbPath = TnbDefine.DataBase_Path;

            try
            {
                zSqlite.Open(dbPath);
                zSqlite.Update_AlarmClearTime();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                zSqlite.Close();
            }

            string strLog = $"ZAlarm_Form::{System.Reflection.MethodBase.GetCurrentMethod().Name}()";
            TnbDefine.SetGuiLog(strLog);
        }

        private void btnBuzzerOff_Click(object sender, EventArgs e)
        {
            string strLog = string.Format("ZAlarm_Form::{0}()", System.Reflection.MethodBase.GetCurrentMethod().Name);
            TnbDefine.SetGuiLog(strLog);
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            Close();
            string strLog = string.Format("ZAlarm_Form::{0}()", System.Reflection.MethodBase.GetCurrentMethod().Name);
            TnbDefine.SetGuiLog(strLog);
        }
        private void gridAlarm_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= ZAlarm.Instance.AlarmCount)
                return;

            XAlarmItem zAlarmItem = ZAlarm.Instance.GetAlarmItem(e.RowIndex);
            if (zAlarmItem == null) return;

            txtSolveMessage.Text = zAlarmItem.Solution;
        }
    }
}
