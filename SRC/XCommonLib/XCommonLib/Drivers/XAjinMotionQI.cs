using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using XCommonLib.Common;

namespace XCommonLib.Drivers
{
    public class XAjinMotionQI
    {
        #region Constants
        private const int m_nTimeoutFromSecond = 60;
        #endregion

        #region Enumerables
        #endregion

        #region Variables
        private int m_nBoardNo = 0;
        private bool m_bDisposed;
        private List<XAjinMotionQIItem> m_Items = new List<XAjinMotionQIItem>();
        private XIniFile m_IniFile;
        private readonly string m_strIniDirectory = XCommon.Motion_Path;    //@"D:\Project_ND_Film\Config\Motion\";
        private const string m_strIniFileName = @"Motion_Config.ini";
        private readonly string m_strFullPathName;
        private readonly string m_strSection;
        #endregion

        #region Properties
        public int MotorCount { get; private set; }
        public bool IsSimulationMode { get; set; }
        public XAjinMotionQIItem this[int index] => m_Items.Count > 0 ? m_Items[index] : null;
        public List<XAjinMotionQIItem> Items => m_Items;
        public bool IsInitialized { get; private set; }
        #endregion

        #region Constructors
        public XAjinMotionQI(IntPtr handle, int nBoardNo)
        {
            string strDirectory = m_strIniDirectory;
            m_strFullPathName = strDirectory + m_strIniFileName;
            m_IniFile = new XIniFile(m_strFullPathName);

            m_strSection = "Common";

            if (XCommon.CheckFileExist(m_strFullPathName) == false)
            {
                m_IniFile.SetInt(m_strSection, "AxisCount", 1, m_strFullPathName);
                m_IniFile.SetInt(m_strSection, "SimulationMode", 1, m_strFullPathName);
            }

            int nMotorCount = m_IniFile.GetInt(m_strSection, "AxisCount", 0, m_strFullPathName);
            MotorCount = nMotorCount;

            //IsSimulationMode = m_IniFile.GetInt(m_strSection, "SimulationMode", 0, m_strFullPathName) == 1;
            if (XCommon.Simulation_Ajin == false)
            {
                _Open_EtherCAT(handle, nBoardNo);
                //_Open_SSCNET(handle, nBoardNo);
            }

            XAjinMotionQIItem item;
            string name = string.Empty;
            int nMaxCnt = MotorCount;
            int[] nRet = new int[nMaxCnt];
            for (short n = 0; n < MotorCount; n++)
            {
                name = m_IniFile.GetString($"Axis{n}", "Name", "");
                item = new XAjinMotionQIItem(n) { Name = name };
                item.LoadData();
                //item.ServoOnOff(true);
                nRet[n] = item.ApplyToBoard_Common();
                m_Items.Add(item);
            }

            // 에러 메시지 처리(필요 시 활성화)
            //for (short n = 0; n < MotorCount; n++)
            //{
            //    if (nRet[n] > 0)
            //    {
            //        MessageBox.Show($"Apply error(Axis:{n}) rc={nRet[n]}");
            //        return;
            //    }
            //}           
        }

        /// <summary>
        /// [ECAT][ADD] 외부에서 ECAT(공용) 초기화를 트리거하는 헬퍼
        /// </summary>
        public void SetOpen()
        {
            _Open_EtherCAT((IntPtr)0, 0);
        }

        /// <summary>
        /// [ECAT][ADD] 모든 축에 대해 INI 파라미터 재로드 + ApplyToBoard_Common()
        /// </summary>
        public void AllMotor_ApplyToBoard_Common()
        {
            int[] nRet = new int[MotorCount];

            for (short n = 0; n < MotorCount; n++)
            {
                m_Items[n].LoadData();
                nRet[n] = m_Items[n].ApplyToBoard_Common();
            }

            //for (short n = 0; n < MotorCount; n++)
            //{
            //    if (nRet[n] > 0)
            //    {
            //        MessageBox.Show($"Apply error(Axis:{n}) rc={nRet[n]}");
            //        return;
            //    }
            //}
        }

        /// 겐트리(마스터-슬레이브) 동기 구동 활성화. 마스터축과 마스터+1 축을 페어로 묶는다.
        public int SetGantryEnable(int nMasterAxis)
        {
            int nRet = 0;
            nRet = (int)CAXM.AxmGantrySetEnable(nMasterAxis, nMasterAxis + 1, 0, 0, 10);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;
            return nRet;
        }

        /// <summary>
        /// 겐트리 Enable 상태 질의. 슬레이브축 InMotion 검사 포함.
        /// 반환 0=OK, 900/910=현장 점검 필요.
        /// </summary>
        public int GetGantryEnable(int nMasterAxis)
        {
            int nRet = 0;
            uint[] nTemp = new uint[2];
            double[] dTemp = new double[2];
            uint upStatus = 0;

            nRet = (int)CAXM.AxmStatusReadInMotion(nMasterAxis + 1, ref upStatus);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;
            if (upStatus != 1) return 910;

            nRet = (int)CAXM.AxmGantryGetEnable(nMasterAxis, ref nTemp[0], ref dTemp[0], ref dTemp[1], ref nTemp[1]);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            return (nTemp[1] == 1) ? 0 : 900;
        }

        /// <summary>
        /// 겐트리 Disable
        /// </summary>
        public int SetGantryDisable(int nMasterAxis)
        {
            int nRet = (int)CAXM.AxmGantrySetDisable(nMasterAxis, nMasterAxis + 1);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;
            return nRet;
        }

        /// <summary>
        /// 모든 축 Servo On
        /// </summary>
        public void SetAllServoOn()
        {
            for (int i = 0; i < MotorCount; i++)
                m_Items[i].ServoOnOff(true);
        }

        /// <summary>
        /// 모든 축 일반정지
        /// </summary>
        public void MotionAllStop()
        {
            for (int i = 0; i < MotorCount; i++)
            {
                m_Items[i].MotorStop();
            }
        }

        /// <summary>
        /// 모니터링 스레드 안전 종료 후 AXL 닫기.
        /// </summary>
        protected virtual void Dispose(bool bDisposing)
        {
            if (!m_bDisposed)
            {
                if (bDisposing)
                {
                    // managed 리소스 정리
                }

                foreach (var item in m_Items)
                {
                    item.IsMonitoringTerminated = true;
                    try { item.MonitoringThread?.Join(); } catch { /* ignore */ }
                }

                Thread.Sleep(200); // 여유 대기
                _Close();

                m_bDisposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion


        #region Private Methods
        /// <summary>
        /// [ECAT][ADD] 버스-중립 AXL 오픈 + 축 카운트 검증
        /// (SSCNET 재스캔 로직 제거, ECAT/SSCNET 공용)
        /// </summary>
        private bool _Open_EtherCAT(IntPtr handle, int nBoardNo)
        {
            m_nBoardNo = nBoardNo;

            // 모니터링 스레드 일시 정지
            foreach (var it in m_Items)
                it.IsMonitoringTerminated = true;

            // AXL 재오픈
            CAXL.AxlClose();

            // 7: 보드 검색/초기화 옵션(기존 유지)
            int nRet = (int)CAXL.AxlOpenNoReset(7);
            if (!(nRet == (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS ||
                  nRet == (int)AXT_FUNC_RESULT.AXT_RT_OPEN_ALREADY))
            {
                return false;
            }

            // 보드 인식, 상태 확인
            nRet = (int)CAXL.AxlGetBoardStatus(nBoardNo);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                return false;

            // 축 수 검증: INI에서 읽어온 MotorCount와 실제 보드 축 수가 같아야 함
            // 불일치 시 false 반환하여 상위에서 초기화 실패로 처리
            int nGetMtrCnt = 0;
            nRet = (int)CAXM.AxmInfoGetAxisCount(ref nGetMtrCnt);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                return false;

            if (MotorCount != nGetMtrCnt)
                return false;

            IsInitialized = true;

            // 모니터링 스레드 재개
            foreach (var it in m_Items)
                it.IsMonitoringTerminated = false;

            return true;
        }

        /// <summary>
        /// IsInitialized 시에만 AXL 닫기. 플래그 초기화.
        /// </summary>
        private bool _Close()
        {
            if (IsInitialized)
            {
                CAXL.AxlClose();
            }
            IsInitialized = false;

            return true;
        }

        private bool _Open(IntPtr handle, int nBoardNo)
        {
            m_nBoardNo = nBoardNo;
            int nRet = (int)CAXL.AxlOpenNoReset(7);
            if (nRet == (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS || nRet == (int)AXT_FUNC_RESULT.AXT_RT_OPEN_ALREADY)
            {
                nRet = (int)CAXL.AxlGetBoardStatus((int)nBoardNo);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    return false;
                }
                // DIO 확인
                //int nTotalIOCnt = m_Items.Count;
                //int nGetDIOMoudleCnt = 0;
                //if (nTotalIOCnt > 0)
                //{
                //    nRet = (int)CAXD.AxdInfoGetModuleCount(ref nGetDIOMoudleCnt);
                //    if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                //    {
                //        return false;
                //    }

                //    if (nTotalIOCnt < 1 || nTotalIOCnt != nGetDIOMoudleCnt)
                //    {
                //        return false;
                //    }
                //}

                // Motion 확인
                int nMotionTotalCnt = m_Items.Count;
                int nGetMtrCnt = 0;
                nRet = (int)CAXM.AxmInfoGetAxisCount(ref nGetMtrCnt);
                if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    return false;
                }
                if (nMotionTotalCnt != nGetMtrCnt)
                {
                    return false;
                }
            }
            IsInitialized = true;
            return true;
        }

        /// <summary>
        /// SSCNET 전용 초기화 루틴. 모듈 상태 확인 실패 시 SIIIH 재스캔(0x74) 명령 후 10초 대기 → 재오픈.
        /// 보드 ID가 SSCNET 계열일 때만 스캔 명령을 발사하므로 EtherCAT 복구는 포함되지 않는다.
        /// </summary>
        public bool _Open_SSCNET(IntPtr handle, int nBoardNo)
        {
            foreach (var item in m_Items)
            {
                item.IsMonitoringTerminated = true;
                //item.MonitoringThread.Join();
            }

            int nRet = (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS;
            //AxlClose 및 AxlOpen 재실행.
            m_nBoardNo = nBoardNo;
            IsInitialized = false;

            CAXL.AxlClose();

            /* ----------------------------------------------------------------------
             * AXL 오픈(리셋 없음)
             * - 7: 보드 검색/초기화 옵션(환경에 맞게 유지)
             * - AXT_RT_SUCCESS 또는 AXT_RT_OPEN_ALREADY면 정상으로 간주
             * 주의: 오픈 직후에는 보드/모듈 상태를 반드시 점검해야 함
             * ------------------------------------------------------------------- */
            nRet = (int)CAXL.AxlOpenNoReset(7);
            if (!(nRet == (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS || nRet == (int)AXT_FUNC_RESULT.AXT_RT_OPEN_ALREADY))
            {
                return false;
            }

            bool bRescanCheck = false;
            uint DPRAM_COMMON_CMD_SIIIH_SCAN = 0x74;
            int nBoardCnt = 0;
            uint nBoardID = 0;
            uint nLength = 0;

            //int nMotionCount = m_Items.Count;
            int nMotionCount = MotorCount;
            for (int m = 0; m < nMotionCount; m++)
            {
                /* ----------------------------------------------------------------------
                 * 모듈 노드 상태 확인
                 * - nBoardNo, module index 별로 상태를 점검
                 * - 실패 시: 이후 SSCNET 보드만 대상으로 SIIIH 스캔(0x74) 수행
                 * ------------------------------------------------------------------- */
                nRet = (int)CAXL.AxlGetModuleNodeStatus((int)nBoardNo, m);
                if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    break;
                }
            }

            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                nRet = (int)CAXL.AxlGetBoardCount(ref nBoardCnt);

                //Rescan 명령.
                for (int i = 0; i < nBoardCnt; i++)
                {
                    /* ----------------------------------------------------------------------
                     * 보드 ID 확인
                     * - EtherCAT/SSCNET/MLIII 등 네트워크 타입을 판별
                     * - 본 로직은 SSCNET 계열 ID일 때만 스캔 명령을 전송함
                     * ------------------------------------------------------------------- */
                    nRet = (int)CAXDev.AxlGetBoardID(i, ref nBoardID);
                    if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    {
                        return false;
                    }

                    switch (nBoardID)
                    {
                        case (uint)AXT_BASE_BOARD.AXT_PCI_R1604SIIIH:
                        case (uint)AXT_BASE_BOARD.AXT_PCIE_Rxx04SIIIH:
                        case (uint)AXT_BASE_BOARD.AXT_PCIE_Rxx05SIIIH:
                            /* ----------------------------------------------------------------------
                             * SIIIH 재스캔 명령 전송 (SSCNET 전용)
                             * - 코드 0x74: DPRAM_COMMON_CMD_SIIIH_SCAN
                             * - 전송 후 링크 안정화를 위해 10초 대기 → AXL 재오픈
                             * ------------------------------------------------------------------- */
                            nRet = (int)CAXDev.AxlSetSendBoardCommand(i, DPRAM_COMMON_CMD_SIIIH_SCAN, ref nLength, 0);
                            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                            {
                                return false;
                            }
                            bRescanCheck = true;
                            break;
                    }
                }


                if (bRescanCheck)
                {
                    //10초 대기코드 삽입 필요.
                    Thread.Sleep(10000);

                    CAXL.AxlClose();
                    /* ----------------------------------------------------------------------
                     * AXL 오픈(리셋 없음)
                     * - 7: 보드 검색/초기화 옵션(환경에 맞게 유지)
                     * - AXT_RT_SUCCESS 또는 AXT_RT_OPEN_ALREADY면 정상으로 간주
                     * 주의: 오픈 직후에는 보드/모듈 상태를 반드시 점검해야 함
                     * ------------------------------------------------------------------- */
                    CAXL.AxlOpenNoReset(7);
                }
            }

            IsInitialized = true;

            //for (int i = 0; i < nMotionCount; i++)
            //{
            //    m_Items[i].EmergencyMotorStop();
            //    //m_Items[i].Set
            //    //SetProperty_SSCNET(i);
            //}

            foreach (var item in m_Items)
            {
                item.IsMonitoringTerminated = false;
                //item.MonitoringThread.Join();
            }

            return true;
        }
        #endregion
    }
}
