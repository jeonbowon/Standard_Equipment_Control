using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrimControl.Common;
using XCommonLib.Common;
using XCommonLib.Drivers;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;

namespace TrimControl.Sequence
{
	public class ZMainSequence : XSequence
	{
		enum SEQ_NO
		{
			Init = 0,
			Manual,
			PortButton,
			Max,
		};

		#region Variables		
		private XLog m_zMainLog = new XLog();
		private XLog m_zSecLog = new XLog();

		private int[] m_nSeqNo = new int[(int)SEQ_NO.Max];
		private Stopwatch[] m_Stopwatch = new Stopwatch[(int)SEQ_NO.Max];

		int m_nOldColor = 0;		
		#endregion

		public ZMainSequence()
        {			
			for (int i = 0; i < (int)SEQ_NO.Max; i++)
			{
				m_Stopwatch[i] = new Stopwatch();
			}			
			
			m_zMainLog.OpenText(TnbDefine.Log_Path, "Main");			
			m_zSecLog.OpenCsv(TnbDefine.Log_Path, "Sec");
		}

		public void SetSecLog(TnbDefine.LOG_TYPE nLogType, string strDevice = "CuttingStage", string strModule = "CuttingStage_Z", string strStart = "Start", string strKey = "Key", double dValue = 0.0)
		{
			string strLogMsg = String.Format("{0},{1},{2},{3},{4},{5:.3}", nLogType.ToString(), strDevice, strModule, strStart, strKey, dValue);

			m_zSecLog.CsvOut(strLogMsg);
		}

		public void SetLog(string strMsg, int nSeqNo = 0, int nRet = 0)
		{
			//string strFunction = System.Reflection.MethodBase.GetCurrentMethod().Name;
			string strLogMsg = String.Format("{0}, {1}, {2}", strMsg, nSeqNo, nRet);

			m_zMainLog.TextOut(strLogMsg);
		}				

		public void ResetAllSeqNo()
		{

		}
        public void InitSequence()
		{

		}
        public void CheckInitialEnd()
        {
			bool bIsNotInit = false;

			for(int i=1;i < (int)TnbDefine.ZSUB_UNIT_ID.MAX;i++)
            {
				if(ZMainData.Instance.GetSubUnit((TnbDefine.ZSUB_UNIT_ID)i).IsInitialized == false)
				{
					bIsNotInit = true;
					break;
				}
			}

			if(bIsNotInit == false)
            {
				ZMainData.Instance.zEquipment.IsInitialized = true;
				ZMainData.Instance.zEquipment.RunMode = RUN_MODE.MANUAL;
				ZMainData.Instance.zEquipment.RunStatus = RUN_STATUS.STOP;

				ResetAllSeqNo();

				TnbDefine.ShowNotifyMsg("Initialize Completed!!");
			}
		}
		private void CheckInterlock()
        {
			
		}

		private int FindManualSeqNo(ZEquipmentUnit.MANUAL_CMD_ID nCmdID)
		{
			int nRet = 0;

			switch (nCmdID)
			{
				case ZEquipmentUnit.MANUAL_CMD_ID.SCANNER_CALIBRATION_MOVE:
					nRet = 100;
					break;
				case ZEquipmentUnit.MANUAL_CMD_ID.VISION_CHANGE_RECIPE:
					nRet = 200;
					break;
				case ZEquipmentUnit.MANUAL_CMD_ID.SCANNER_WARM_UP:
					nRet = 300;
					break;
				default:
					nRet = 0;
					break;
			}
			return nRet;
		}

		private int Sequence_Manual()
        {
			int nRet = -1;
			int nSubRet = -1;

			int nSeqIndex = (int)SEQ_NO.Manual;
			int nSeqNo = m_nSeqNo[nSeqIndex];

			switch (nSeqNo)
			{
				case 0:
					ZEquipmentUnit.MANUAL_CMD_ID nCmdID = ZMainData.Instance.zEquipment.Manual_CmdID;
					if (nCmdID != ZEquipmentUnit.MANUAL_CMD_ID.NONE)
					{
						nSeqNo = FindManualSeqNo(nCmdID);

						SetLog("Find  SeqNo Ok", nSeqNo, nRet);
					}
					break;
				
				default:
					nRet = 1;
					nSeqNo = 0;
					break;
			}
			m_nSeqNo[nSeqIndex] = nSeqNo;

			return nRet;
        }


		protected override int Sequence()
		{
			try
			{
				CheckInterlock();

				if (ZMainData.Instance.zEquipment.RunMode == RUN_MODE.AUTO)
				{
				}
                else if (ZMainData.Instance.zEquipment.RunMode == RUN_MODE.INITIALIZE_START)
				{

				}
                else if (ZMainData.Instance.zEquipment.RunMode == RUN_MODE.MANUAL)
                {
                    if (ZMainData.Instance.zEquipment.RunStatus == RUN_STATUS.STOP)
                    {   
                        Sequence_Manual();
                    }
                }
            }
			catch (Exception e)
			{
				MessageBox.Show(e.ToString());
			}

			Thread.Sleep(10);
			return 1;
		}
	}
}
