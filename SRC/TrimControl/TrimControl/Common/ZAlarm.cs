using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XCommonLib.Forms;
using XCommonLib.Drivers;
using TrimControl.Forms;
using System.IO;
using XCommonLib.Common;

namespace TrimControl.Common
{
    public class ZAlarm : ZSingletonProvider<ZAlarm>
    {
        #region
        private Dictionary<int, XAlarmItem> m_zAlarmMap = new Dictionary<int, XAlarmItem>();        
        private ZAlarmForm m_zAlarm_Form = null;
        //private ZCCLinkDIO m_zCCLinkDIO = null;
        #endregion

        //public XCCLinkDIO zCCLinkDIO
        //{
        //    get { return m_zCCLinkDIO; }
        //    set { m_zCCLinkDIO = value; }
        //}

        public ZAlarm() { }

        public int AlarmCount => ZMainData.Instance.zEquipment.zAlarmList.Count;
        public int WarningCount => ZMainData.Instance.zEquipment.zWarningList.Count;
        public bool LoadAlarm(string openFileName = "AlarmMap.csv")  
        {
            m_zAlarmMap.Clear();

            string strFullPathName = openFileName;

            string line;
            int index = 0;

            if (!File.Exists(strFullPathName))
            {
                return false;
            }

            using (System.IO.StreamReader streamReader = new System.IO.StreamReader(strFullPathName))
            {
                while ((line = streamReader.ReadLine()) != null)
                {
                    int nID = 0;
                    string[] result = line.Split(new char[] { ',' });

                    if (Int32.TryParse(result[0], out nID) == false)
                    {
                        continue;
                    }

                    XAlarmItem zAlarmItem = new XAlarmItem();
                    zAlarmItem.Code = nID;
                    zAlarmItem.Level = result[1];
                    zAlarmItem.Unit = result[2];
                    zAlarmItem.Define = result[3];
                    zAlarmItem.Message = result[4];
                    zAlarmItem.Solution = result[5];

                    m_zAlarmMap.Add(nID, zAlarmItem);
                    result = null;
                    index++;
                }
            }
            return true;
        }

        public XAlarmItem GetAlarmItem(int nIndex)
        {
            if(nIndex < 0 || nIndex >= AlarmCount)
            {
                return null;
            }
            return ZMainData.Instance.zEquipment.zAlarmList[nIndex];
        }

        public XAlarmItem GetWarningItem(int nIndex)
        {
            if (nIndex < 0 || nIndex >= WarningCount)
            {
                return null;
            }
            return ZMainData.Instance.zEquipment.zWarningList[nIndex];
        }

        public void AddAlarm(int nID)
        {
            XAlarmItem zAlarmItem;
            if(m_zAlarmMap.TryGetValue(nID, out zAlarmItem) == false)
            {
                zAlarmItem = new XAlarmItem();
                zAlarmItem.Code = nID;
                zAlarmItem.Level = "S";
                zAlarmItem.Message = "Unknown Alarm ID";
                zAlarmItem.Solution = "Unknown Solved Msg";                
            }
            
            if (zAlarmItem.Level == "S")
            {
                ZMainData.Instance.zEquipment.zAlarmList.Add(zAlarmItem);
            }
            else
            {
                ZMainData.Instance.zEquipment.zWarningList.Add(zAlarmItem);
            }

            // --- SQLite 저장 ---
            string dbPath = TnbDefine.DataBase_Path;
            var zSqlite = new XSqlite();
            zSqlite.Open(dbPath);            
            zSqlite.InsertAlarm(zAlarmItem.Code, zAlarmItem.Level, zAlarmItem.Unit, zAlarmItem.Define, zAlarmItem.Message);
            zSqlite.Close();
        }

        public void ResetAlarm()
        {
            ZMainData.Instance.zEquipment.ResetAlarm();
        }

        public void ShowAlarmForm()
        {
            if(m_zAlarm_Form == null)
            {
                m_zAlarm_Form = new ZAlarmForm();
                m_zAlarm_Form.Show();
            }
            else
            {
                if (m_zAlarm_Form.Visible == false)
                {
                    m_zAlarm_Form = new ZAlarmForm();
                    m_zAlarm_Form.Show();
                }
                else
                {
                    m_zAlarm_Form.UpdateAlarms();
                }
            }
        }
    }
}
