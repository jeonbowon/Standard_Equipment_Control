using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XCommonLib.Common
{
    public enum INTERFACE_STATUS
    {
        NONE = 0,
        SAFETY_POS,
        BUSY,

        // Inport
        LOADING_READY,
        LOADING,
        LOADING_COMPLETE,
        //LOADING_COMPLETE_CONFIRM,

        // Outport
        UNLOAD_POS,
        UNLOADING_READY,
        UNLOADING,
        //UNLOADING_WAIT,
        UNLOADING_COMPLETE,
        //UNLOADING_COMPLETE_CONFIRM,

        // SCRAPPER
        GRIP_OPEN,
        GRIP_CLOSE,
    }
    public class XUnit
    {
        #region Variables
        private const int m_nMaxInterfaceCount = 5;
        private object m_SyncLock = new object();
        private string m_strName = String.Empty;
        private bool m_bInitialized = false;
        private RUN_MODE m_nRunMode = RUN_MODE.MANUAL;
        private RUN_STATUS m_nRunStatus = RUN_STATUS.STOP;

        private List<XAlarmItem> m_zAlarmList = new List<XAlarmItem>();
        private List<XAlarmItem> m_zWarningList = new List<XAlarmItem>();

        //private ZAlarmItem m_zAlarmItem = new ZAlarmItem();
        //private ZAlarmItem m_zWarningItem = new ZAlarmItem();
        private XCellData m_zCellData = new XCellData();

        // For Interface
        private INTERFACE_STATUS[] m_zInterface_Status = null;
        #endregion

        public XUnit()
        {
            m_zInterface_Status = new INTERFACE_STATUS[MAX_INTERFACE_COUNT];
            for (int i = 0; i < MAX_INTERFACE_COUNT; i++)
            {
                m_zInterface_Status[i] = new INTERFACE_STATUS();
            }
        }

        public int MAX_INTERFACE_COUNT
        {
            get { return m_nMaxInterfaceCount; }
        }
        public INTERFACE_STATUS GetInterface(int nIndex)
        {
            if (nIndex < 0 || nIndex >= MAX_INTERFACE_COUNT)
            {
                return INTERFACE_STATUS.NONE;
            }
            return m_zInterface_Status[nIndex];
        }

        public void SetInterface(int nIndex, INTERFACE_STATUS nStatus)
        {
            if (nIndex < 0 || nIndex >= MAX_INTERFACE_COUNT)
            {
                return;
            }
            m_zInterface_Status[nIndex] = nStatus;
        }

        public XCellData zCellData
        {
            get { return m_zCellData; }
            set
            {
                m_zCellData = value;
                //m_zCellData.SlotNo = value.SlotNo;
                //m_zCellData.CellID = value.CellID;
                //m_zCellData.LotID = value.LotID;
                //m_zCellData.RecipeID = value.RecipeID;
            }
        }

        public object SyncLock
        {
            get { return m_SyncLock; }
        }

        public string Name
        {
            get { return m_strName; }
            set { m_strName = value; }
        }

        public RUN_MODE RunMode
        {
            get
            {
                RUN_MODE nRet = new RUN_MODE();

                lock (SyncLock)
                {
                    nRet = m_nRunMode;
                }

                return nRet;
            }
            set
            {
                lock (SyncLock)
                {
                    m_nRunMode = value;
                }
            }
        }

        public RUN_STATUS RunStatus
        {
            get
            {
                RUN_STATUS nRet = new RUN_STATUS();
                lock (SyncLock)
                {
                    nRet = m_nRunStatus;
                }

                return nRet;
            }
            set
            {
                lock (SyncLock)
                {
                    m_nRunStatus = value;
                }
            }
        }

        public bool IsInitialized
        {
            get
            {
                bool bRet = false;

                lock (SyncLock)
                {
                    bRet = m_bInitialized;
                }

                return bRet;
            }
            set
            {
                lock (SyncLock)
                {
                    m_bInitialized = value;
                }
            }
        }

        public bool IsAlarm
        {
            get
            {
                bool bRet = false;

                lock (SyncLock)
                {
                    bRet = zAlarmList.Count > 0 ? true : false;
                }
                return bRet;
            }
        }

        public List<XAlarmItem> zAlarmList
        {
            get
            {
                return m_zAlarmList;
            }
            //set
            //{
            //    lock (SyncLock)
            //    {
            //        m_zAlarmItem.ID = value.ID;
            //        m_zAlarmItem.Level = value.Level;
            //        m_zAlarmItem.Message = value.Message;
            //        m_zAlarmItem.SolveMessage = value.SolveMessage;
            //    }
            //}
        }

        public List<XAlarmItem> zWarningList
        {
            get
            {
                return m_zWarningList;
            }
            //set
            //{
            //    lock (SyncLock)
            //    {
            //        m_zWarningItem.ID = value.ID;
            //        m_zWarningItem.Level = value.Level;
            //        m_zWarningItem.Message = value.Message;
            //        m_zWarningItem.SolveMessage = value.SolveMessage;
            //    }
            //}
        }

        public void ResetAlarm()
        {
            lock (SyncLock)
            {
                m_zAlarmList.Clear();
                m_zWarningList.Clear();
            }
        }
    }
}
