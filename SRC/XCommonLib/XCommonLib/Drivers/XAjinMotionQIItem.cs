using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using XCommonLib.Common;

namespace XCommonLib.Drivers
{
    /// <summary>
    /// 개별 축(AXIS)에 대한 상태 폴링/신호 읽기/파라미터 적용/서보 제어를 담당.
    /// 생성 시 백그라운드 스레드를 열어 2ms 주기로 GetStatusAll()을 호출한다(부하 고려 필요).
    /// </summary>
    public class XAjinMotionQIItem
    {
        #region Constants
        private const int m_nTimeout = 60;
        private readonly string m_strIniDirectory = XCommon.Motion_Path;    //@"D:\Project_ND_Film\Config\Motion\";
        private const string m_strIniFileName = @"Motion_Config.ini";
        private readonly string m_strFullPathName;
        private readonly string m_strSection;
        private const uint m_uiAbsoluteMode = 0;
        private const uint m_uiRelativeMode = 1;
        #endregion

        #region SeqNo
        private int m_nSeqNo = 0;
        #endregion

        #region Enumerables
        /// <summary>
        /// 모션 파라미터 인덱스
        /// </summary>
        public enum ParameterIndex
        {
            Name,
            EncoderType,
            HomeLogic,
            PLimitLogic,
            NLimitLogic,
            AlarmLogic,
            HomeDir,
            HomeMode,
            UseHomeZPhase,
            HomeOffset,
            Unit,
            Pulse,
            MinVel,
            MaxVel,
            UseSWInterlock,
            MaxPos,
            MinPos,
            HomeVel,
            HomeAcc,
            HomeDec,
            HomeReverseVel,
            JogVel,
            JogAcc,
            JogDec,
            ManualVel,
            ManualAcc,
            ManualDec,
            RunVel,
            RunAcc,
            RunDec,
            IsMaster,
            IsSlave,
        }

        public enum MotionDirection
        {
            Minus = 0,
            Plus,
        }

        //public enum MechanicalStatusIndex
        //{
        //    HwPositiveLimit = 0,
        //    HwNegativeLimit,
        //    Alarm = 4,
        //    Inposition,
        //    EmergencyStop,
        //    HomeSensor,
        //    ZPhase,
        //}

        public enum SpeedMode
        {
            Jog,
            Manual,
            Run,
        }
        #endregion

        #region Variables
        private Func<bool> m_MovingPreCheckFunc;
        private Func<bool> m_HomingPreCheckFunc;
        private Stopwatch m_Stopwatch = new Stopwatch();
        private XIniFile m_zIniFile = null;
        private Thread m_MonitoringThread;
        private bool m_bIsMonitoringTerminated = false;
        private int m_nIndex;

        // Motion Status
        private bool m_bIsServoOn;
        private int m_nHomeDone;
        private bool m_bIsBusy;
        private bool m_bInPos;
        private double m_dActualPos;
        private double m_dCmdPos;
        private bool m_bPLimitSensor;
        private bool m_bNLimitSensor;
        private bool m_bHomeSensor;
        private bool m_bServoAlarm;
        private double m_dErrorPos;


        public Thread MonitoringThread
        {
            get { return m_MonitoringThread; }
            set { m_MonitoringThread = value; }
        }

        public bool IsServoOn
        {
            get
            {
                return m_bIsServoOn;
            }
            set
            {
                m_bIsServoOn = value;
            }
        }

        public int HomeDone
        {
            get
            {
                return m_nHomeDone;
            }
            set
            {
                m_nHomeDone = value;
            }
        }

        public bool IsBusy
        {
            get
            {
                return m_bIsBusy;
            }
            set
            {
                m_bIsBusy = value;
            }
        }

        public bool IsStop
        {
            get
            {
                return !m_bIsBusy;
            }
        }

        public bool InPos
        {
            get
            {
                return m_bInPos;
            }
            set
            {
                m_bInPos = value;
            }
        }
        public string HomeStatusString
        {
            get
            {
                if (HomeDone == 1)
                {
                    return "Done";
                }
                else if (HomeDone == 2)
                {
                    return "Searching";
                }
                return "None";
            }
        }

        public double ActualPos
        {
            get
            {
                return m_dActualPos;
            }
            private set
            {
                m_dActualPos = value;
            }
        }

        public double CmdPos
        {
            get
            {
                return m_dCmdPos;
            }
            private set
            {
                m_dCmdPos = value;
            }
        }

        public bool PLimitSensor
        {
            get
            {
                return m_bPLimitSensor;
            }
            set
            {
                m_bPLimitSensor = value;
            }
        }

        public bool NLimitSensor
        {
            get
            {
                return m_bNLimitSensor;
            }
            set
            {
                m_bNLimitSensor = value;
            }
        }

        public bool HomeSensor
        {
            get
            {
                return m_bHomeSensor;
            }
            set
            {
                m_bHomeSensor = value;
            }
        }

        public bool ServoAlarm
        {
            get
            {
                return m_bServoAlarm;
            }
            set
            {
                m_bServoAlarm = value;
            }
        }

        public double ErrorPos
        {
            get
            {
                return m_dErrorPos;
            }
            set
            {
                m_dErrorPos = value;
            }
        }


        // Motion Config
        private string m_strName;
        private bool m_bEncoderType;
        private bool m_bHomeLogic;
        private int m_nPLimitLogic;
        private int m_nNLimitLogic;
        private bool m_bAlarmLogic;
        private int m_nHomeDir;
        private int m_nHomeMode;
        private int m_nUseHomeZPhase;
        private double m_dHomeOffSet;
        private int m_nUnit;
        private int m_nPulse;
        private double m_dMinVel;
        private double m_dMaxVel;
        private bool m_bUseSWInterlock;
        private double m_dMaxPos;
        private double m_dMinPos;

        private double m_dHomeVel;
        private double m_dHomeAcc;
        private double m_dHomeDec;
        private double m_dHomeReverseVel;


        private double m_dJogVel;
        private double m_dJogAcc;
        private double m_dJogDec;

        private double m_dManualVel;
        private double m_dManualAcc;
        private double m_dManualDec;

        private double m_dRunVel;
        private double m_dRunAcc;
        private double m_dRunDec;

        private int m_nIsMaster;
        private int m_nIsSlave;
        #endregion

        #region Properties
        /// <summary>
        /// 모션 인덱스
        /// </summary>
        public int Index
        {
            get
            {
                return m_nIndex;
            }
            private set
            {
                m_nIndex = value;
            }
        }
        /// <summary>
        /// 모션 명칭
        /// </summary>
        public string Name
        {
            get
            {
                return m_strName;
            }
            set
            {
                m_strName = value;
            }
        }

        public bool IsMonitoringTerminated
        {
            get
            {
                return m_bIsMonitoringTerminated;
            }
            set
            {
                m_bIsMonitoringTerminated = value;
            }
        }

        public bool EncoderType
        {
            get
            {
                return m_bEncoderType;
            }
            set
            {
                m_bEncoderType = value;
            }
        }

        public bool HomeLogic
        {
            get
            {
                return m_bHomeLogic;
            }
            set
            {
                m_bHomeLogic = value;
            }
        }
        public int PLimitLogic
        {
            get
            {
                return m_nPLimitLogic;
            }
            set
            {
                m_nPLimitLogic = value;
            }
        }

        public int NLimitLogic
        {
            get
            {
                return m_nNLimitLogic;
            }
            set
            {
                m_nNLimitLogic = value;
            }
        }

        public bool AlarmLogic
        {
            get
            {
                return m_bAlarmLogic;
            }
            set
            {
                m_bAlarmLogic = value;
            }
        }

        public int HomeDir
        {
            get
            {
                return m_nHomeDir;
            }
            set
            {
                m_nHomeDir = value;
            }
        }

        public int HomeMode
        {
            get
            {
                return m_nHomeMode;
            }
            set
            {
                m_nHomeMode = value;
            }
        }

        public int UseHomeZPhase
        {
            get
            {
                return m_nUseHomeZPhase;
            }
            set
            {
                m_nUseHomeZPhase = value;
            }
        }

        public double HomeOffset
        {
            get
            {
                return m_dHomeOffSet;
            }
            set
            {
                m_dHomeOffSet = value;
            }
        }

        public int Unit
        {
            get
            {
                return m_nUnit;
            }
            set
            {
                m_nUnit = value;
            }
        }


        public int Pulse
        {
            get
            {
                return m_nPulse;
            }
            set
            {
                m_nPulse = value;
            }
        }


        public double MinVel
        {
            get
            {
                return m_dMinVel;
            }
            set
            {
                m_dMinVel = value;
            }
        }
        public double MaxVel
        {
            get
            {
                return m_dMaxVel;
            }
            set
            {
                m_dMaxVel = value;
            }
        }

        public bool UseSWInterlock
        {
            get
            {
                return m_bUseSWInterlock;
            }
            set
            {
                m_bUseSWInterlock = value;
            }
        }
        public double MaxPos
        {
            get
            {
                return m_dMaxPos;
            }
            set
            {
                m_dMaxPos = value;
            }
        }

        public double MinPos
        {
            get
            {
                return m_dMinPos;
            }
            set
            {
                m_dMinPos = value;
            }
        }

        public double HomeVel
        {
            get
            {
                return m_dHomeVel;
            }
            set
            {
                m_dHomeVel = value;
            }
        }

        public double HomeAcc
        {
            get
            {
                return m_dHomeAcc;
            }
            set
            {
                m_dHomeAcc = value;
            }
        }

        public double HomeDec
        {
            get
            {
                return m_dHomeDec;
            }
            set
            {
                m_dHomeDec = value;
            }
        }

        public double HomeReverseVel
        {
            get
            {
                return m_dHomeReverseVel;
            }
            set
            {
                m_dHomeReverseVel = value;
            }
        }

        public double JogVel
        {
            get
            {
                return m_dJogVel;
            }
            set
            {
                m_dJogVel = value;
            }
        }

        public double JogAcc
        {
            get
            {
                return m_dJogAcc;
            }
            set
            {
                m_dJogAcc = value;
            }
        }
        public double JogDec
        {
            get
            {
                return m_dJogDec;
            }
            set
            {
                m_dJogDec = value;
            }
        }

        public double ManualVel
        {
            get
            {
                return m_dManualVel;
            }
            set
            {
                m_dManualVel = value;
            }
        }


        public double ManualAcc
        {
            get
            {
                return m_dManualAcc;
            }
            set
            {
                m_dManualAcc = value;
            }
        }

        public double ManualDec
        {
            get
            {
                return m_dManualDec;
            }
            set
            {
                m_dManualDec = value;
            }
        }

        public double RunVel
        {
            get
            {
                return m_dRunVel;
            }
            set
            {
                m_dRunVel = value;
            }
        }
        public double RunAcc
        {
            get
            {
                return m_dRunAcc;
            }
            set
            {
                m_dRunAcc = value;
            }
        }
        public double RunDec
        {
            get
            {
                return m_dRunDec;
            }
            set
            {
                m_dRunDec = value;
            }
        }

        public int IsMaster
        {
            get
            {
                return m_nIsMaster;
            }
            set
            {
                m_nIsMaster = value;
            }
        }

        public int IsSlave
        {
            get
            {
                return m_nIsSlave;
            }
            set
            {
                m_nIsSlave = value;
            }
        }


        /// <summary>
        /// Pulse Count / Revolution
        /// </summary>
        /// <summary>
        /// 호밍 전 호출하는 함수
        /// </summary>
        public Func<bool> PreHomingMethod;
        /// <summary>
        /// 호밍 완료 후 호출하는 함수
        /// </summary>
        public Func<bool> PostHomingMethod;
        #endregion

        #region Constructors
        public XAjinMotionQIItem(short index)
        {
            m_strFullPathName = m_strIniDirectory + m_strIniFileName;
            m_zIniFile = new XIniFile(m_strFullPathName);

            Index = index;
            m_strSection = $"Axis_{Index}";

            m_MonitoringThread = new Thread(() =>
            {
                /* ----------------------------------------------------------------------
                 * 모니터링 루프(2ms 주기)
                 * ------------------------------------------------------------------- */
                while (IsMonitoringTerminated == false)
                {
                    GetStatusAll();
                    Thread.Sleep(TimeSpan.FromMilliseconds(2));
                }
            });

            m_MonitoringThread.IsBackground = true;
            m_MonitoringThread.Start();
        }
        #endregion


        /// <summary>
        /// 홈 시작
        /// </summary>
        /// <param name="isWaitable"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>

        /// <summary>
        /// 명령어 위치 확인
        /// </summary>
        /// <returns></returns>
        private double _GetCmdPosition()
        {
            double dCmdPos = 0.0;

            CAXM.AxmStatusGetCmdPos(Index, ref dCmdPos);

            return dCmdPos;
        }

        /// <summary>
        /// 실제 위치 확인
        /// </summary>
        /// <returns></returns>
        private double _GetActualPosition()
        {
            double dActualPos = 0.0;

            CAXM.AxmStatusGetActPos(Index, ref dActualPos);

            return dActualPos;
        }


        /// <summary>
        /// 인포지션 확인
        /// </summary>
        /// <returns></returns>
        private bool _GetInposition()
        {
            uint nStatus = 0;

            /* ----------------------------------------------------------------------
             * Inposition 신호 읽기
             * - 기계 정지 후 내부 정준 상태(오차 범위 내)를 의미
             * - InMotion과 독립적일 수 있음(정지->정준까지 지연 존재)
             * ------------------------------------------------------------------- */
            CAXM.AxmSignalReadInpos(Index, ref nStatus);
            if (nStatus == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 커맨드가 나가고 있는지 확인
        /// </summary>
        /// <returns></returns>
        private bool _GetInMotion()
        {
            uint nStatus = 0;
            /* ----------------------------------------------------------------------
             * InMotion/Stop 상태 판정
             * - AxmStatusReadInMotion == 1 -> 동작 중으로 간주
             * - Stop/Busy 판정은 설비 운영 로직(인터락/타이밍)과 일치시킬 것
             * ------------------------------------------------------------------- */
            CAXM.AxmStatusReadInMotion(Index, ref nStatus);
            if (nStatus == 1)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 알람 확인
        /// </summary>
        /// <returns></returns>
        private bool _GetAlarm()
        {
            uint nStatus = 0;
            CAXM.AxmSignalReadServoAlarm(Index, ref nStatus);

            if (nStatus == 1)
            {
                return true;
            }
            return false;
        }


        #region Public Methods
        /// <summary>
        /// 저장하기
        /// </summary>
        public void SaveData()
        {
            m_zIniFile.SetString(m_strSection, XAjinMotionQIItem.ParameterIndex.Name.ToString(), Name);
            m_zIniFile.SetBool(m_strSection, XAjinMotionQIItem.ParameterIndex.EncoderType.ToString(), EncoderType);

            m_zIniFile.SetBool(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeLogic.ToString(), HomeLogic);
            m_zIniFile.SetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.PLimitLogic.ToString(), PLimitLogic);
            m_zIniFile.SetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.NLimitLogic.ToString(), NLimitLogic);
            m_zIniFile.SetBool(m_strSection, XAjinMotionQIItem.ParameterIndex.AlarmLogic.ToString(), AlarmLogic);
            m_zIniFile.SetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeDir.ToString(), HomeDir);
            m_zIniFile.SetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeMode.ToString(), HomeMode);
            m_zIniFile.SetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.UseHomeZPhase.ToString(), UseHomeZPhase);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeOffset.ToString(), HomeOffset);
            m_zIniFile.SetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.Unit.ToString(), Unit);
            m_zIniFile.SetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.Pulse.ToString(), Pulse);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.MinVel.ToString(), MinVel);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.MaxVel.ToString(), MaxVel);
            m_zIniFile.SetBool(m_strSection, XAjinMotionQIItem.ParameterIndex.UseSWInterlock.ToString(), UseSWInterlock);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.MaxPos.ToString(), MaxPos);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.MinPos.ToString(), MinPos);

            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeVel.ToString(), HomeVel);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeAcc.ToString(), HomeAcc);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeDec.ToString(), HomeDec);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeReverseVel.ToString(), HomeReverseVel);

            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.JogVel.ToString(), JogVel);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.JogAcc.ToString(), JogAcc);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.JogDec.ToString(), JogDec);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.ManualVel.ToString(), ManualVel);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.ManualAcc.ToString(), ManualAcc);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.ManualDec.ToString(), ManualDec);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.RunVel.ToString(), RunVel);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.RunAcc.ToString(), RunAcc);
            m_zIniFile.SetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.RunDec.ToString(), RunDec);

            //// 마지막 키, 값에 NewLine 적용
            //if (m_bFileRowDataEmpty == true)
            //{
            //    m_zIniFile.SetString(m_strSection, XAjinMotionQIItem.ParameterIndex.RunDeceleration.ToString(), $"{RunDeceleration}" + Environment.NewLine);
            //}
        }

        /// <summary>
        /// 불러오기
        /// </summary>
        public void LoadData()
        {
            // 섹션 안에 키가 하나도 없으면 데이터를 생성, 저장한다.
            IEnumerable<string> enumerable = m_zIniFile.ReadKeys(m_strSection, m_strFullPathName);
            if (enumerable == null)
            {
                SaveData();
            }

            Name = m_zIniFile.GetString(m_strSection, XAjinMotionQIItem.ParameterIndex.Name.ToString(), "DefaultName");

            EncoderType = m_zIniFile.GetBool(m_strSection, XAjinMotionQIItem.ParameterIndex.EncoderType.ToString(), EncoderType);
            HomeLogic = m_zIniFile.GetBool(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeLogic.ToString(), HomeLogic);
            PLimitLogic = m_zIniFile.GetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.PLimitLogic.ToString(), PLimitLogic);
            NLimitLogic = m_zIniFile.GetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.NLimitLogic.ToString(), NLimitLogic);
            AlarmLogic = m_zIniFile.GetBool(m_strSection, XAjinMotionQIItem.ParameterIndex.AlarmLogic.ToString(), AlarmLogic);
            HomeDir = m_zIniFile.GetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeDir.ToString(), HomeDir);
            HomeMode = m_zIniFile.GetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeMode.ToString(), HomeMode);
            UseHomeZPhase = m_zIniFile.GetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.UseHomeZPhase.ToString(), UseHomeZPhase);
            HomeOffset = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeOffset.ToString(), HomeOffset);
            Unit = m_zIniFile.GetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.Unit.ToString(), Unit);
            Pulse = m_zIniFile.GetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.Pulse.ToString(), Pulse);
            MinVel = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.MinVel.ToString(), MinVel);
            MaxVel = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.MaxVel.ToString(), MaxVel);
            UseSWInterlock = m_zIniFile.GetBool(m_strSection, XAjinMotionQIItem.ParameterIndex.UseSWInterlock.ToString(), UseSWInterlock);
            MaxPos = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.MaxPos.ToString(), MaxPos);
            MinPos = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.MinPos.ToString(), MinPos);

            HomeVel = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeVel.ToString(), HomeVel);
            HomeAcc = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeAcc.ToString(), HomeAcc);
            HomeDec = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeDec.ToString(), HomeDec);
            HomeReverseVel = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.HomeReverseVel.ToString(), HomeReverseVel);

            JogVel = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.JogVel.ToString(), JogVel);
            JogAcc = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.JogAcc.ToString(), JogAcc);
            JogDec = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.JogDec.ToString(), JogDec);
            ManualVel = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.ManualVel.ToString(), ManualVel);
            ManualAcc = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.ManualAcc.ToString(), ManualAcc);
            ManualDec = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.ManualDec.ToString(), ManualDec);
            RunVel = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.RunVel.ToString(), RunVel);
            RunAcc = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.RunAcc.ToString(), RunAcc);
            RunDec = m_zIniFile.GetDouble(m_strSection, XAjinMotionQIItem.ParameterIndex.RunDec.ToString(), RunDec);

            IsMaster = m_zIniFile.GetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.IsMaster.ToString(), IsMaster);
            IsSlave = m_zIniFile.GetInt(m_strSection, XAjinMotionQIItem.ParameterIndex.IsSlave.ToString(), IsSlave);
        }

        public int ApplyToBoard_Common()
        {
            if (XCommon.Simulation_Ajin) return 0;

            int nRet;
            uint u;

            // Home Sensor Level
            // (0 / LOW) : B접 센서, Normal Close Type.
            // (1 / HIGH) : A접 센서, Normal Open Type.
            u = HomeLogic ? 1u : 0u;
            nRet = (int)CAXM.AxmHomeSetSignalLevel(Index, u);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            // 리미트 / 알람
            uint posLevel = (uint)PLimitLogic;
            uint negLevel = (uint)NLimitLogic;
            nRet = (int)CAXM.AxmSignalSetLimit(Index, (uint)AXT_MOTION_STOPMODE.EMERGENCY_STOP, posLevel, negLevel);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            u = AlarmLogic ? 1u : 0u;
            nRet = (int)CAXM.AxmSignalSetServoAlarm(Index, u);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            // 홈 방식
            nRet = (int)CAXM.AxmHomeSetMethod(Index, HomeDir, (uint)HomeMode, (uint)UseHomeZPhase, 1000, HomeOffset);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            // 유닛/펄스, 속도/가감속, 프로파일
            nRet = (int)CAXM.AxmMotSetMoveUnitPerPulse(Index, (double)Unit, Pulse);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            nRet = (int)CAXM.AxmMotSetMinVel(Index, MinVel);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            nRet = (int)CAXM.AxmMotSetMaxVel(Index, MaxVel);
            //if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            nRet = (int)CAXM.AxmMotSetAccelUnit(Index, 0);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            nRet = (int)CAXM.AxmMotSetProfileMode(Index, (uint)AXT_MOTION_PROFILE_MODE.SYM_S_CURVE_MODE);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            // 소프트 리미트
            u = UseSWInterlock ? 1u : 0u;
            nRet = (int)CAXM.AxmSignalSetSoftLimit(Index, u, (uint)AXT_MOTION_STOPMODE.EMERGENCY_STOP,
                                                   (uint)AXT_MOTION_SELECTION.COMMAND, MaxPos, MinPos);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return nRet;

            return 0;
        }

        /// <summary>
        /// SSCNET 기준의 안전 파라미터 적용 루틴.
        /// 리미트/알람/홈/유닛/펄스/최대속도/프로파일/소프트리미트 등을 순서대로 설정한다.
        /// 각 API가 실패하면 해당 코드(AXT_FUNC_RESULT) 그대로 반환하여 상위에서 처리.
        /// </summary>
        public int ApplyToBoard_SSCNET()
        {
            if (XCommon.Simulation_Ajin)
            {
                return 0;
            }

            int nRet = 0;
            uint nValue = 0;
            // Encoder type을 설정한다.
            // 기본값은 0(TYPE_INCREMENTAL)로 설정되어 있습니다.
            // 설정값은 0 ~ 1까지 설정 할 수 있습니다.
            // 설정값 : 0(TYPE_INCREMENTAL), 1(TYPE_ABSOLUTE).
            //if (EncoderType) nValue = 1;
            //else nValue = 0;                
            //nRet = (int)CAXDev.AxmSignalSetEncoderType(Index, nValue);
            //if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //{
            //    return nRet;
            //}

            //+ Home Sensor의 Level을 설정 합니다.
            // ( 0 / LOW) : B접 센서, Normal Close Type.
            // ( 1 / HIGH) : A접 센서, Normal Open Type.
            //if (HomeLogic) nValue = 1;
            //else nValue = 0;
            //nRet = (int)CAXM.AxmHomeSetSignalLevel(Index, nValue);
            //if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //{
            //    return nRet;
            //}

            /* ----------------------------------------------------------------------
            * 하드웨어 리미트 레벨/정지 모드 설정
            * - StopMode: EMERGENCY_STOP(급정지) vs SLOWDOWN_STOP(감속정지)
            * - +Limit, -Limit 레벨: 0(LOW/B접), 1(HIGH/A접), 2(UNUSED)
            * - 현장 배선 로직과 반드시 일치해야 오동작(역상/미검출)을 방지
            * ------------------------------------------------------------------- */
            //+ End Limit Sensor의 Level을 설정 합니다.
            // AxmSignalSetLimit(long lAxisNo, DWORD uStopMode, DWORD uPositiveLevel, DWORD uNegativeLevel);
            // uStopMode : Limit Sensor 검출 후 정지 방법.
            // ( 0x0 / EMERGENCY_STOP) : 급 정지 모드
            // ( 0x1 / SLOWDOWN_STOP) : 감속 정지 모드
            // uPositiveLevel : + End Limit Sensor Level
            // uNegativeLevel : - End Limit Sensor Level
            // ( 0 / LOW) : B 접점.
            // ( 1 / HIGH) : A 접점.
            // ( 2 / UNUSED) : 사용하지 않음. 
            uint nPLimit = 0;
            nPLimit = (uint)PLimitLogic;
            uint nNLimit = 0;
            nNLimit = (uint)NLimitLogic;
            nRet = (int)CAXM.AxmSignalSetLimit(Index, (uint)AXT_MOTION_STOPMODE.EMERGENCY_STOP, nPLimit, nNLimit);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            /* ----------------------------------------------------------------------
            * 서보 알람 입력 레벨 설정
            * - 0: LOW(B접) / 1: HIGH(A접) / 2: UNUSED
            * - 알람 입력이 반전되어 있으면 상시 Alarm으로 오인될 수 있음
            * ------------------------------------------------------------------- */
            //+ Alarm Sensor의 Level을 설정 합니다
            // AxmSignalSetServoAlarm(long lAxisNo, DWORD uUse);
            // uUse : Alarm Sensor의 Level.
            // ( 0 / LOW) : B 접점.
            // ( 1 / HIGH) : A 접점.
            // ( 2 / UNUSED) : 사용하지 않음.
            uint nAlarm = 0;
            if (AlarmLogic) nAlarm = 1;
            else nAlarm = 0;
            nRet = (int)CAXM.AxmSignalSetServoAlarm(Index, nAlarm);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            /* ----------------------------------------------------------------------
            * 홈(원점) 방식 설정
            * - HomeDir: 최초 구동 방향 (0: CCW, 1: CW)
            * - HomeSignal: 어떤 센서를 홈으로 쓸지(+Limit/-Limit/HomeSensor)
            * - ZPhase: 최종 단계에서 Z상 사용 여부(0: 미사용, 1:+방향, 2:-방향)
            * - HomeOffset: 홈 검출 후 Ready 위치로의 오프셋
            * ------------------------------------------------------------------- */
            //+ Home Mode를 설정 합니다
            // AxmHomeSetMethod(long lAxisNo, long lHmDir, DWORD uHomeSignal, DWORD uZphas, double dHomeClrTime, double dHomeOffset);
            // lHmDir : 원점 구동의 최초 방향에 대한 설정
            // ( 0 / DIR_CCW) : DIR_CCW
            // ( 1 / DIR_CW) : DIR_CW
            // uHomeSignal : Home Sensor로 사용할 대상 센서를 설정 합니다
            // ( 0x0 / PosEndLimit) : + End Limit Sensor
            // ( 0x1 / NegEndLimit) : - End Limit Snesor
            // ( 0x4 / HomeSensor) : Home Sensor
            // uZphas : Last Step에서 Z상 검출 유무
            // ( 0x0 ) : 사용하지 않음.
            // ( 0x1 ) : + 방향으로 Z상 검출.
            // ( 0x2 ) : - 방향으로 Z상 검출.
            // dHomeClrTime : 원점 검색 이 후 서보 Motor 안정화 대기 시간 ( 단위 : ms )
            // dHomeOffset : 원점 검색 이 후 Ready Position으로의 이동 위치 값 ( 해당 위치 이동 완료 후 좌표계 '0' reset
            nRet = (int)CAXM.AxmHomeSetMethod(Index, HomeDir, (uint)HomeMode, (uint)UseHomeZPhase, 1000, HomeOffset);
            if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            /* ----------------------------------------------------------------------
             * 유닛/펄스 설정 (전자기어 적용 후 기준)
             * - Unit: 모터 1회전 이동거리(또는 각도)
             * - Pulse: 모터 1회전에 필요한 펄스 수
             * - 좌표계 환산의 기준이므로 잘못 설정 시 모든 이동량이 틀어짐
             * ------------------------------------------------------------------- */
            //+ 중요 Parameter ======================================================================
            //+ Motor의 거리 및 Pulse 정보를 입력 합니다
            // AxmMotSetMoveUnitPerPulse(long lAxisNo, double dUnit, long lPulse);
            // double dUnit : Motor 1 Turn 이송 거리 또는 각도
            // long lPulse : Motor 1 Turn에 필요한 Encoder Pulse 수 (전자기어비 적용 후)
            nRet = (int)CAXM.AxmMotSetMoveUnitPerPulse(Index, (double)m_nUnit, m_nPulse);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            //+ Motor의 Max Speed를 설정 합니다.
            nRet = (int)CAXM.AxmMotSetMinVel(Index, MinVel);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            nRet = (int)CAXM.AxmMotSetMaxVel(Index, MaxVel);
            //if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //{
            //    return nRet;
            //}

            nRet = (int)CAXM.AxmMotSetAccelUnit(Index, 0);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            /* ----------------------------------------------------------------------
             * 속도 프로파일 설정
             * - SYM_S_CURVE_MODE: 급가감속에 비해 부드러운 진동/충격 저감
             * - 장비 특성(진동/정밀도)에 맞춰 직선/SCurve 선택
             * ------------------------------------------------------------------- */
            nRet = (int)CAXM.AxmMotSetProfileMode(Index, (uint)AXT_MOTION_PROFILE_MODE.SYM_S_CURVE_MODE);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            /* ----------------------------------------------------------------------
             * 소프트 리미트 설정(좌표계 기준 선택 가능)
             * - Selection: COMMAND(지령 좌표) / ACTUAL(엔코더 좌표)
             * - 양/음 리미트 순서(MaxPos > MinPos) 위배 시 설정 실패
             * - 원점 검색 시 간섭 가능 → 홈 시퀀스 전에는 비활성 권장
             * ------------------------------------------------------------------- */
            //+ S/W Limit 를 설정 합니다
            // AxmSignalSetSoftLimit(long lAxisNo, DWORD uUse, DWORD uStopMode, DWORD uSelection, double dPositivePos, double dNegativePos);
            // DWORD uUse : 사용 유무 설정 
            // ( 0 / DISABLE ) : 사용하지 않음.
            // ( 1 / ENABLE ) : 사용 함
            // DWORD uStopMode : S/W Limit 검출 시 Motor의 정지 방법
            // ( 0x0 / EMERGENCY_STOP) : 급 정지 모드
            // ( 0x1 / SLOWDOWN_STOP) : 감속 정지 모드
            // DWORD uSelection : S/W Limit 검출 좌표계 기준
            // ( 0x0 / COMMAND ) : 지령 좌표계 기준
            // ( 0x1 / ACTUAL ) : 모터 엔코더 좌표계 기준
            // double dPositivePos : + S/W Limit 위치
            // double dNegativePos : -  S/W Limit 위치
            // 단, dNegativePos < dPositivePos 조건이 항상 만족해야만 API가 정상적으로 설정 되며, dNegativePos >= dPositivePos 조건일 경우 설정 되지 않습니다
            // S/W Limit 설정이 허가되면 원점 검색에도 영향을 발생할 수 있으므로, 원점 검출 시에는 반드시 유의하여 사용하시기 바랍니다
            if (UseSWInterlock) nValue = 1;
            else nValue = 0;
            nRet = (int)CAXM.AxmSignalSetSoftLimit(Index, nValue, (uint)AXT_MOTION_STOPMODE.EMERGENCY_STOP, /*ACTUAL*/(uint)AXT_MOTION_SELECTION.COMMAND, MaxPos, MinPos);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            // <summary>
            // 겐트리 마스터, 슬레이브 설정
            // </summary>
            // <param name="masterAxis">마스터 축</param>
            // <param name="slaveAxis">슬레이브 축</param>
            // <param name="slaveHomeUse">슬레이브 홈 사용 0: 마스터 축만 원점 검색 선택, 1: 마스터 축과 슬레이브 축 모두 원점 검색 선택, 2: 마스터 축과 슬레이브 축의 센서 오차 값 확인</param>
            // <param name="slaveHomeOffset">마스터 축의 원점 센서와 슬레이브 축 원점 센서 간의 기구적인 오차 값</param>
            // <param name="slaveHomeRange">원점 검색 시 마스터 축의 원점 센서와 슬레이브 축 원점 센서 간에 허용할 최대 오차 값 지정</param>
            // <returns></returns>
            //int nMasterAxisNo = 0;
            //uint[] nTemp = new uint[2];
            //double[] dTemp = new double[2];
            //if (Master == 1)
            //{
            //    nMasterAxisNo = Index;
            //    CAXM.AxmGantryGetEnable(nMasterAxisNo, ref nTemp[0], ref dTemp[0], ref dTemp[1], ref nTemp[1]);
            //    if (nTemp[1] == 0)
            //    {
            //        nRet = (int)CAXM.AxmGantrySetEnable(nMasterAxisNo, nMasterAxisNo + 1, 0, 0, 10);
            //        if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //        {
            //            return nRet;
            //        }
            //    }               
            //}

            //if (Index == 19 || Index == 20)
            //{
            //    uint EncoderInputMethod = 7;
            //    nRet = (int)CAXM.AxmMotSetEncInputMethod(Index, (uint)EncoderInputMethod);
            //    if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //    {
            //        return nRet;
            //    }
            //}

            return nRet;
        }

        public void ApplyToBoard()
        {
            // 기본 정보

            /* ----------------------------------------------------------------------
             * 유닛/펄스 설정 (전자기어 적용 후 기준)
             * - Unit: 모터 1회전 이동거리(또는 각도)
             * - Pulse: 모터 1회전에 필요한 펄스 수
             * - 좌표계 환산의 기준이므로 잘못 설정 시 모든 이동량이 틀어짐
             * ------------------------------------------------------------------- */
            //CAXM.AxmMotSetMoveUnitPerPulse(Index, MoveDistancePerRevolution, PulseCountPerRevolution);
            //CAXM.AxmMotSetMinVel(Index, StartVelocity);
            //CAXM.AxmMotSetMaxVel(Index, MaxVelocity);

            //CAXM.AxmMotSetAccelUnit(Index, 0); // 0: unit/sec2, 1: sec  // todo: 상수화 혹은 저장 데이터화
            //CAXM.AxmMotSetPulseOutMethod(Index, (uint)PulseOutMethod);
            //CAXM.AxmMotSetEncInputMethod(Index, (uint)EncoderInputMethod);

            //// 각종 신호 레벨, 사용 유무 등 설정 
            //CAXM.AxmHomeSetSignalLevel(Index, (uint)HomeSensorLevel);
            /* ----------------------------------------------------------------------
             * 하드웨어 리미트 레벨/정지 모드 설정
             * - StopMode: EMERGENCY_STOP(급정지) vs SLOWDOWN_STOP(감속정지)
             * - +Limit, -Limit 레벨: 0(LOW/B접), 1(HIGH/A접), 2(UNUSED)
             * - 현장 배선 로직과 반드시 일치해야 오동작(역상/미검출)을 방지
             * ------------------------------------------------------------------- */
            //CAXM.AxmSignalSetLimit(Index, (uint)LimitStopMode, (uint)PositiveEndLimitLevel, (uint)NegativeEndLimitLevel);
            //CAXM.AxmSignalSetInpos(Index, (uint)InpositionUseIndex);
            //CAXM.AxmSignalSetServoOnLevel(Index, (uint)ServoOnLevel);
            /* ----------------------------------------------------------------------
             * 서보 알람 입력 레벨 설정
             * - 0: LOW(B접) / 1: HIGH(A접) / 2: UNUSED
             * - 알람 입력이 반전되어 있으면 상시 Alarm으로 오인될 수 있음
             * ------------------------------------------------------------------- */
            //CAXM.AxmSignalSetServoAlarm(Index, (uint)AlarmUseIndex);
            //CAXM.AxmSignalSetStop(Index, (uint)LimitStopMode, (uint)EmergencyStopUseIndex);
            /* ----------------------------------------------------------------------
             * 속도 프로파일 설정
             * - SYM_S_CURVE_MODE: 급가감속에 비해 부드러운 진동/충격 저감
             * - 장비 특성(진동/정밀도)에 맞춰 직선/SCurve 선택
             * ------------------------------------------------------------------- */
            //CAXM.AxmMotSetProfileMode(Index, (uint)SpeedProfileMode);
            //CAXM.AxmSignalSetZphaseLevel(Index, (uint)ZPhaseLevel);

            //// 홈 방식 설정
            /* ----------------------------------------------------------------------
             * 홈(원점) 방식 설정
             * - HomeDir: 최초 구동 방향 (0: CCW, 1: CW)
             * - HomeSignal: 어떤 센서를 홈으로 쓸지(+Limit/-Limit/HomeSensor)
             * - ZPhase: 최종 단계에서 Z상 사용 여부(0: 미사용, 1:+방향, 2:-방향)
             * - HomeOffset: 홈 검출 후 Ready 위치로의 오프셋
             * ------------------------------------------------------------------- */
            //CAXM.AxmHomeSetMethod(
            //    Index,
            //    HomeDirection,
            //    (uint)HomeUseSignal,
            //    (uint)HomeZPhaseUseIndex,
            //    HomeClearTime,
            //    HomeEndOffset);

            //// 홈 속도, 가속도 설정
            //CAXM.AxmHomeSetVel(
            //    Index,
            //    HomeVelocityFirst,
            //    HomeVelocitySecond,
            //    HomeVelocityThird,
            //    HomeVeloicityLast,
            //    HomeAccelerationFirst,
            //    HomeAccelerationSecond);
        }

        //public string[] GetParameterFromFileAll()
        //{
        //    int parameterCount = ZCommon.GetEnumCount(typeof(XAjinMotionQIItem.ParameterIndex));
        //    string[] parameterResult = new string[parameterCount];

        //    string tempString = string.Empty;

        //    for (int n = 0; n < parameterCount; n++)
        //    {
        //        tempString = ((XAjinMotionQIItem.ParameterIndex)(n)).ToString();
        //        parameterResult[n] = m_zIniFile.GetString(m_strSection, $"{tempString}", "");
        //    }

        //    return parameterResult;
        //}

        //public int GetParameterFromFile(int parameterIndex)
        //{
        //    string tempString = string.Empty;
        //    tempString = ((XAjinMotionQIItem.ParameterIndex)(parameterIndex)).ToString();
        //    int returnValue = m_zIniFile.GetInt(m_strSection, $"{tempString}", 0);

        //    return returnValue;
        //}

        //public void SetParameterToFile(int parameterIndex, Type type, string value)
        //{
        //    string tempString = string.Empty;
        //    tempString = ((XAjinMotionQIItem.ParameterIndex)(parameterIndex)).ToString();
        //    m_zIniFile.SetString(m_strSection, $"{tempString}", value);
        //}

        /// <summary>
        /// 이동 전 체크 메서드
        /// </summary>
        /// <param name="movingPreCheckFunc"></param>
        public void SetMovingPreCheckFunc(Func<bool> movingPreCheckFunc)
        {
            m_MovingPreCheckFunc = movingPreCheckFunc;
        }

        /// <summary>
        /// 호밍 전 체크 메서드
        /// </summary>
        /// <param name="homingPreCheckMethod"></param>
        public void SetHomingPreCheckFunc(Func<bool> homingPreCheckFunc)
        {
            m_HomingPreCheckFunc = homingPreCheckFunc;
        }
        /// <summary>
        /// 축 전체 상태 값 읽기
        /// </summary>
        public void GetStatusAll()
        {
            if (XCommon.Simulation_Ajin)
            {
                return;
            }
            double dValue = 0.0;
            uint nValue = 0, nValue2 = 0;
            uint nRet = 0;

            // Servo
            nRet = CAXM.AxmSignalReadOutput(Index, ref nValue);
            if (nRet == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                int nCheck = ((int)nValue >> 0 & 0x1);
                IsServoOn = Convert.ToBoolean(nCheck); // 서보 온
            }

            CAXM.AxmHomeGetResult(Index, ref nValue);
            if (nValue == (uint)AXT_MOTION_HOME_RESULT.HOME_SEARCHING)
            {
                HomeDone = 2;
            }
            else if (nValue == (uint)AXT_MOTION_HOME_RESULT.HOME_SUCCESS)
            {
                HomeDone = 1;
            }
            else
            {
                HomeDone = 0;
            }

            // 동작중
            /* ----------------------------------------------------------------------
             * InMotion/Stop 상태 판정
             * - AxmStatusReadInMotion == 1 → 동작 중으로 간주
             * - Stop/Busy 판정은 설비 운영 로직(인터락/타이밍)과 일치시킬 것
             * ------------------------------------------------------------------- */
            nRet = CAXM.AxmStatusReadInMotion(Index, ref nValue);
            if (nRet == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                int nCheck = ((int)nValue >> 0 & 0x1);
                IsBusy = Convert.ToBoolean(nCheck); // 동작 중
            }

            // In Pos
            /* ----------------------------------------------------------------------
             * Inposition 신호 읽기
             * - 기계 정지 후 내부 정준 상태(오차 범위 내)를 의미
             * - InMotion과 독립적일 수 있음(정지→정준까지 지연 존재)
             * ------------------------------------------------------------------- */
            CAXM.AxmSignalReadInpos(Index, ref nValue);
            if (nValue == 1) InPos = true;
            else InPos = false;



            CmdPos = _GetCmdPosition();
            ActualPos = _GetActualPosition();

            // Limit Sensor
            CAXM.AxmSignalReadLimit(Index, ref nValue, ref nValue2);
            if (nValue == 1) PLimitSensor = true;
            else PLimitSensor = false;
            if (nValue2 == 1) NLimitSensor = true;
            else NLimitSensor = false;

            //+ Home Sensor Active/Inactive Read
            CAXM.AxmHomeReadSignal(Index, ref nValue);
            if (nValue == 1) HomeSensor = true;
            else HomeSensor = false;

            //+ Servo Alarm Sensor Active/Inactive Read
            CAXM.AxmSignalReadServoAlarm(Index, ref nValue);
            if (nValue == 1) ServoAlarm = true;
            else ServoAlarm = false;
            //if (m_nIndex == 18 || m_nIndex == 19 || m_nIndex == 20)
            //{
            //    if (nValue == 1) ServoAlarm = false;
            //    else ServoAlarm = true;
            //}
            //else
            //{
            //    if (nValue == 1) ServoAlarm = true;
            //    else ServoAlarm = false;
            //}

            /* ----------------------------------------------------------------------
             * 위치 오차(지령-실측) 읽기
             * - 기구 바인딩/백래시/가속구간 과부하 등을 진단할 때 활용
             * - 허용 오차 관리(알람 임계치)와 연계 가능
             * ------------------------------------------------------------------- */
            CAXM.AxmStatusReadPosError(Index, ref dValue);
            ErrorPos = dValue;


            //retCode = CAXM.AxmStatusReadMechanical(Index, ref mechanic);
            //if (retCode == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //{
            //    check = ((int)mechanic >> (int)JmpAjinextekAxtMotionItem.MechanicalStatusIndex.HwPositiveLimit & 0x1);
            //    IsHwPositiveLimit = Convert.ToBoolean(check);

            //    check = ((int)mechanic >> (int)JmpAjinextekAxtMotionItem.MechanicalStatusIndex.HwNegativeLimit & 0x1);
            //    IsHwNegativeLimit = Convert.ToBoolean(check);

            //    check = ((int)mechanic >> (int)JmpAjinextekAxtMotionItem.MechanicalStatusIndex.Alarm & 0x1);
            //    IsAlarm = Convert.ToBoolean(check); // 알람

            //    check = ((int)mechanic >> (int)JmpAjinextekAxtMotionItem.MechanicalStatusIndex.Inposition & 0x1);
            //    IsInposition = Convert.ToBoolean(check);

            //    check = ((int)mechanic >> (int)JmpAjinextekAxtMotionItem.MechanicalStatusIndex.EmergencyStop & 0x1);
            //    IsEmergencyStop = Convert.ToBoolean(check);

            //    check = ((int)mechanic >> (int)JmpAjinextekAxtMotionItem.MechanicalStatusIndex.HomeSensor & 0x1);
            //    IsHwHomeSensor = Convert.ToBoolean(check);

            //    check = ((int)mechanic >> (int)JmpAjinextekAxtMotionItem.MechanicalStatusIndex.ZPhase & 0x1);
            //    IsZPhase = Convert.ToBoolean(check);
            //}


            //// todo: mechanical signal bit7과 같은 것인지 확인 필요
            ////retCode = CAXM.AxmHomeReadSignal(Index, ref homeRead);
            ////if (retCode == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            ////{
            ////    check = ((int)homeRead >> 0 & 0x1);
            ////    IsHwHomeSensor = Convert.ToBoolean(check);
            ////}



            //retCode = CAXM.AxmStatusReadStop(Index, ref readStop);
            //if (retCode == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //{
            //    // 00: pend
            //    // 01: nend                
            //}

            //retCode = CAXM.AxmStatusGetCmdPos(Index, ref commandPosition);
            //if (retCode == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //{
            //    CommandPosition = commandPosition;
            //}

            //retCode = CAXM.AxmStatusGetActPos(Index, ref actualPosition);
            //if (retCode == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //{
            //    ActualPosition = actualPosition;
            //}

            //retCode = CAXM.AxmStatusReadMotion(Index, ref motionState);
            //if (retCode == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            //{
            //    check = ((int)motionState >> 2 & 0x1);
            //    ConstantMoving = Convert.ToBoolean(check);
            //}
        }


        /// <summary>
        /// 서보 온
        /// </summary>
        public int ServoOnOff(bool bOnOff)
        {
            int nRet = 0;

            /* ----------------------------------------------------------------------
            * 서보 온/오프
            * - Off 시 HomeDone=0으로 초기화하여 상태 일관성 유지
            * - 외부 브레이크/전원 순서가 있는 축은 상위 인터락 필요
            * ------------------------------------------------------------------- */
            if (bOnOff)
            {
                nRet = (int)CAXM.AxmSignalServoOn(Index, 1);
            }
            else
            {
                HomeDone = 0;

                nRet = (int)CAXM.AxmSignalServoOn(Index, 0);
            }

            return nRet;
        }


        /// <summary>
        /// 알람 리셋
        /// </summary>
        public int ResetAlarm()
        {
            int nRet = 0;

            /* ----------------------------------------------------------------------
             * 서보 알람 리셋(펄스)
             * - 1 출력 → 300ms 지연 → 0 출력
             * - 일부 드라이브는 더 긴 펄스를 요구할 수 있으니 매뉴얼 참고
             * ------------------------------------------------------------------- */
            nRet = (int)CAXM.AxmSignalServoAlarmReset(Index, 1);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            Thread.Sleep(300);

            nRet = (int)CAXM.AxmSignalServoAlarmReset(Index, 0);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            return nRet;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// 홈 사이클 동작
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        /// 

        void ResetMoveSeqNo()
        {
            m_nSeqNo = 0;
        }
        #endregion

        public int EmergencyMotorStop()
        {
            int nRet = (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS;

            //ResetMoveSeqNo();

            nRet = (int)CAXM.AxmMoveEStop(Index);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            return nRet;
        }

        public int MotorStop()
        {
            if (XCommon.Simulation_Ajin == true)
            {
                return 0;
            }

            int nRet = 0;

            //ResetMoveSeqNo();

            nRet = (int)CAXM.AxmMoveSStop(Index);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            return nRet;
        }

        public int HomeMoveStart(double dVel, double dAccel, double dDecel, double dReversVel)
        {
            int nRet = 0;

            //#if _SIMUL_
            //            m_zMotion_Manager.Motion_Statuses[nAxisNo].m_nHomeDone = 1;
            //            m_zMotion_Manager.Motion_Statuses[nAxisNo].m_bInPos = true;
            //            m_zMotion_Manager.Motion_Statuses[nAxisNo].m_bStop = true;
            //            m_zMotion_Manager.Motion_Statuses[nAxisNo].m_dActPos = 0;
            //            m_zMotion_Manager.Motion_Statuses[nAxisNo].m_dCmdPos = 0;

            //            return 0;
            //#endif
            double d1stVel = 0;
            double d2ndVel = 0;
            double d3rdVel = 0;
            double dLastVel = 0;
            double d1stAcc = 0;
            double d2ndAcc = 0;


            if (dVel < 0)
            {
                d1stVel = HomeVel;
                d2ndVel = HomeReverseVel;
                d3rdVel = HomeReverseVel;
                dLastVel = HomeReverseVel / 2;
                d1stAcc = HomeAcc;
                d2ndAcc = HomeReverseVel * 5;
            }
            else
            {
                d1stVel = dVel;
                d2ndVel = dReversVel;
                d3rdVel = dReversVel;
                dLastVel = dReversVel / 2;
                d1stAcc = dAccel;
                d2ndAcc = dReversVel * 5;
            }

            // 원점을 빠르고 정밀하게 검색하기 위해 여러 단계의 스탭으로 검출한다. 이때 각 스탭에 사용 될 속도를 설정한다. 
            // 이 속도들의 설정값에 따라 원점검색 시간과, 원점검색 정밀도가 결정된다. 
            // 각 스탭별 속도들을 적절히 바꿔가면서 각 축의 원점검색 속도를 설정하면 된다. 
            // (자세한 내용은 AxmMotSaveParaAll 설명 부분 참조)
            // 원점검색시 사용될 속도를 설정하는 함수
            // [dVelFirst]- 1차구동속도   [dVelSecond]-검출후속도   [dVelThird]- 마지막 속도  [dvelLast]- index검색및 정밀하게 검색하기위해. 
            // [dAccFirst]- 1차구동가속도 [dAccSecond]-검출후가속도 
            nRet = (int)CAXM.AxmHomeSetVel(Index, d1stVel, d2ndVel, d3rdVel, dLastVel, d1stAcc, d2ndAcc);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            nRet = (int)CAXM.AxmHomeSetStart(Index);
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            return nRet;
        }

        public int OverrideVelAtPos(double dTargetPos, double dVel, double dAccel, double dDecel, double dOverridePos, double dOverrideVel)
        {
            int nRet = 0;
            uint nValue = 0;
            nRet = (int)CAXM.AxmHomeGetResult(Index, ref nValue);
            if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            nRet = (int)CAXM.AxmMotSetAbsRelMode(Index, (uint)AXT_MOTION_ABSREL.POS_ABS_MODE);
            if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            nRet = (int)CAXM.AxmOverrideVelAtPos(Index, dTargetPos, dVel, dAccel, dDecel, dOverridePos, dOverrideVel, 0);

            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            return nRet;
        }

        public int AbsMoveStart(double dTargetPos, double dVel, double dAccel, double dDecel)
        {
            int nRet = 0;

#if _SIMUL_
            ZMotion_Status zMotion_Status = m_zMotion_Manager.Motion_Statuses[nAxisNo];
            zMotion_Status.m_nHomeDone = 1;
            zMotion_Status.m_bInPos = false;
            zMotion_Status.m_bStop = false;
            zMotion_Status.m_dActPos = dTargetPos;
            zMotion_Status.m_dCmdPos = dTargetPos;
            return 0;
#endif
            uint nValue = 0;
            nRet = (int)CAXM.AxmHomeGetResult(Index, ref nValue);
            if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            //if(dwStatus != HOME_SUCCESS)
            //{
            //	m_dwResultCode = dwStatus;
            //	return -1;
            //}

            // 절대 좌표로 구동, 해당 Reg는 1회 설정 후 POS_REL_MODE 변경하지 않으면, 재호출 할 필요가 없음
            nRet = (int)CAXM.AxmMotSetAbsRelMode(Index, (uint)AXT_MOTION_ABSREL.POS_ABS_MODE);
            if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            if (dVel > 0)
            {
                nRet = (int)CAXM.AxmMoveStartPos(Index, dTargetPos, dVel, dAccel, dDecel);
            }
            else
            {
                nRet = (int)CAXM.AxmMoveStartPos(Index, dTargetPos, MinVel, MinVel * 5, MinVel * 5);
            }

            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            return nRet;
        }

        public int RelMoveStart(double dTargetPos, double dVel, double dAccel, double dDecel)
        {
            int nRet = (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS;

            // 절대 좌표로 구동, 해당 Reg는 1회 설정 후 POS_REL_MODE 변경하지 않으면, 재호출 할 필요가 없음
            nRet = (int)CAXM.AxmMotSetAbsRelMode(Index, (uint)AXT_MOTION_ABSREL.POS_REL_MODE);
            if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            if (dVel > 0)
            {
                nRet = (int)CAXM.AxmMoveStartPos(Index, dTargetPos, dVel, dAccel, dDecel);
            }
            else
            {
                nRet = (int)CAXM.AxmMoveStartPos(Index, dTargetPos, MinVel, MinVel * 5, MinVel * 5);
            }
            if (nRet != (int)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return nRet;
            }

            return nRet;
        }

        public int JogMoveStart(int nDir, double dVel, double dAccel, double dDecel)
        {
            int nRet = 0;

            if (nDir > 0)
            {
                nRet = (int)CAXM.AxmMoveVel(Index, dVel, dAccel, dDecel);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    return nRet;
                }
            }
            else
            {
                nRet = (int)CAXM.AxmMoveVel(Index, -dVel, dAccel, dDecel);
                if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    return nRet;
                }
            }

            return nRet;
        }

        //public bool IsInRange(double dTarget, double dActual,double dTol = 0.5)
        //{
        //    bool bRet = false;

        //    double dVal1 = dTarget + dTol;
        //    double dVal2 = dTarget - dTol;

        //    if(dVal1 > dVal2)
        //    {
        //        if(dActual < dVal1 && dActual > dVal2)
        //        {
        //            bRet = true;
        //        }
        //    }
        //    else
        //    {
        //        if (dActual < dVal2 && dActual > dVal1)
        //        {
        //            bRet = true;
        //        }
        //    }

        //    return bRet;
        //}

        public bool IsInRange(double dTarget, double dTol = 0.5)
        {
            bool bRet = false;

            double dVal1 = dTarget + dTol;
            double dVal2 = dTarget - dTol;

            if (dVal1 > dVal2)
            {
                if (ActualPos < dVal1 && ActualPos > dVal2)
                {
                    bRet = true;
                }
            }
            else
            {
                if (ActualPos < dVal2 && ActualPos > dVal1)
                {
                    bRet = true;
                }
            }

            return bRet;
        }

        public bool IsMoveReady()
        {
            //if (IsServoOn == false) return false;
            //else if (IsStop == false) return false;
            //else if (HomeDone != 1) return false;
            //else if (IsBusy) return false;

            if (XCommon._NoCheck_HomeDone)
            {
                if (IsServoOn && IsStop && !IsBusy && InPos && (ErrorPos < 0.5))
                {
                    return true;
                }
            }
            else
            {
                if (IsServoOn && IsStop && (HomeDone == 1) && !IsBusy && InPos && (ErrorPos < 0.5))
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsMoveStop(double dTargetPos, bool bTargetCheck = true)
        {
            bool bRet = false;

            bool bInPos = _GetInposition();
            if (bTargetCheck)
            {
                //if (m_nIndex == 18 || m_nIndex == 19 || m_nIndex == 20)
                //{
                //    if (!IsBusy && bInPos && IsInRange(dTargetPos*-1, 0.5))
                //    {
                //        bRet = true;
                //    }

                //}
                //else
                {
                    if (!IsBusy && (ErrorPos < 0.5) && IsInRange(dTargetPos, 0.7)) //&& bInPos
                    {
                        bRet = true;
                    }
                }
            }
            else
            {
                //if (m_nIndex == 18 || m_nIndex == 19 || m_nIndex == 20)
                //{
                //    if (!IsBusy)   //&& bInPos
                //    {
                //        bRet = true;
                //    }
                //}
                //else
                {
                    if (!IsBusy && (ErrorPos < 0.5))    // && bInPos
                    {
                        bRet = true;
                    }
                }
            }

            return bRet;
        }

        public int ResetHomeResult()
        {
            uint nRet = 0;
#if _SIMUL_
	return AXT_RT_SUCCESS;
#endif

            nRet = CAXM.AxmHomeSetResult(Index, (uint)AXT_MOTION_HOME_RESULT.HOME_ERR_UNKNOWN);
            if (nRet != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
            {
                return (int)nRet;
            }

            return (int)nRet;
        }


        public int SeqHome(double dVel, double dAccel, double dDecel, double dReversSpeed)
        {
            int nRet = -1;
            int nSubRet = 0;
            int nSeqNo = m_nSeqNo;
            switch (nSeqNo)
            {
                case 0:
                    nSeqNo = 10;
                    m_Stopwatch.Restart();
                    break;
                case 10:
                    if (m_Stopwatch.ElapsedMilliseconds > 1000)
                    {
                        nSeqNo = 50;
                    }
                    break;
                case 50:
                    nSubRet = MotorStop();
                    if (nSubRet > 0)
                    {
                        nRet = 1;
                        nSeqNo = 0;
                        break;
                    }
                    nSubRet = ServoOnOff(true);
                    if (nSubRet > 0)
                    {
                        nRet = 9002;
                        nSeqNo = 0;
                        break;
                    }
                    if (_GetAlarm())
                    {
                        nSubRet = ResetAlarm();
                        if (nSubRet > 0)
                        {
                            nRet = 9002;
                            nSeqNo = 0;
                            break;
                        }
                    }

                    nSeqNo = 100;
                    m_Stopwatch.Restart();
                    break;
                case 100:
                    if (m_Stopwatch.ElapsedMilliseconds > 1000)
                    {
                        nSubRet = ServoOnOff(true);
                        if (nSubRet > 0)
                        {
                            nRet = 9100;
                            nSeqNo = 0;

                            break;
                        }
                        nSubRet = ResetHomeResult();
                        if (nSubRet > 0)
                        {
                            nRet = 9101;
                            nSeqNo = 0;
                            break;
                        }

                        nSeqNo = 200;
                        m_Stopwatch.Restart();
                    }
                    break;
                case 200:
                    nSubRet = HomeMoveStart(dVel, dAccel, dDecel, dReversSpeed);
                    if (nSubRet == 0)
                    {
                        nSeqNo = 300;
                        m_Stopwatch.Restart();
                    }
                    else
                    {
                        nSeqNo = 0;
                        nRet = 9200;
                    }
                    break;
                case 300:
                    if (m_Stopwatch.ElapsedMilliseconds > 1000)
                    {
                        nSeqNo = 400;
                        m_Stopwatch.Restart();
                    }
                    break;
                case 400:
                    //nSubRet = GetHomeResult(nAxisNo, ref bHomeDone);
                    if (ServoAlarm)
                    {
                        nSeqNo = 0;
                        nRet = 9400;
                    }
                    else if (HomeDone == 1)
                    {
                        nSeqNo = 0;
                        nRet = 0;
                    }
                    else if (m_Stopwatch.ElapsedMilliseconds > 60000)
                    {
                        MotorStop();
                        nSeqNo = 0;
                        nRet = 9400;
                    }
                    break;
                case 500:
                    if (m_Stopwatch.ElapsedMilliseconds > 1000)
                    {
                        nSeqNo = 600;
                    }
                    break;
                case 600:
                    //Encoder 랑 동기화 시킬지?
                    //nSubRet = SetCmdPosition(nAxisNo, m_zMotion_Manager.Motion_Statuses[nAxisNo].m_dActPos);
                    if (nSubRet == 0)
                    {
                        nSeqNo = 1000;
                    }
                    else
                    {
                        nSeqNo = 0;
                        nRet = 9500;
                    }
                    break;
                default:
                    nSeqNo = 0;
                    nRet = -1;
                    break;
            }

            if (nRet > 0)
            {
                MotorStop();
            }
            m_nSeqNo = nSeqNo;

            return nRet;
        }

        public int SeqAbsMoveStart(double dTargetPos, double dVel, double dAccel, double dDecel, double dRange = 0.5)
        {
            int nRet = -1;
            int nSubRet = 0;
            int nSeqNo = m_nSeqNo;
            switch (nSeqNo)
            {
                case 0:
                    if (ServoAlarm == true)
                    {
                        nRet = 9001;
                        break;
                    }
                    else if (IsBusy == true)
                    {
                        nRet = 9002;
                        break;
                    }
                    else if (IsServoOn == false)
                    {
                        nRet = 9003;
                        break;
                    }
                    nSeqNo = 100;
                    break;
                case 100:
                    nSubRet = AbsMoveStart(dTargetPos, dVel, dAccel, dDecel);
                    if (nSubRet == 0)
                    {
                        nSeqNo = 150;
                        m_Stopwatch.Restart();
                    }
                    else
                    {
                        nSeqNo = 0;
                        nRet = 9100;
                    }
                    break;
                case 150:
                    if (IsBusy)
                    {
                        nSeqNo = 0;
                        nRet = 0;
                    }
                    else if (IsMoveStop(dTargetPos))
                    {
                        nSeqNo = 0;
                        nRet = 0;
                    }
                    else if (m_Stopwatch.ElapsedMilliseconds > 3000)
                    {
                        nSeqNo = 0;
                        nRet = 9150;
                    }
                    break;
                default:
                    nSeqNo = 0;
                    nRet = 1;
                    break;
            }

            if (nRet > 0)
            {
                MotorStop();
            }

            m_nSeqNo = nSeqNo;
            return nRet;
        }


        public int SeqAbsMove(double dTargetPos, double dVel, double dAccel, double dDecel, double dRange = 0.5)
        {
            int nRet = -1;
            int nSubRet = 0;
            int nSeqNo = m_nSeqNo;
            switch (nSeqNo)
            {
                case 0:
                    if (ServoAlarm == true)
                    {
                        nRet = 9001;
                        break;
                    }
                    else if (IsBusy == true)
                    {
                        nRet = 9002;
                        break;
                    }
                    else if (IsServoOn == false)
                    {
                        nRet = 9003;
                        break;
                    }
                    nSeqNo = 100;
                    break;
                case 100:
                    nSubRet = AbsMoveStart(dTargetPos, dVel, dAccel, dDecel);
                    if (nSubRet == 0)
                    {
                        nSeqNo = 150;
                        m_Stopwatch.Restart();
                    }
                    else
                    {
                        nSeqNo = 0;
                        nRet = 9100;
                    }
                    break;
                case 150:
                    if (IsBusy || (InPos == false))
                    {
                        nSeqNo = 200;
                        m_Stopwatch.Restart();
                    }
                    else if (IsMoveStop(dTargetPos))
                    {
                        nSeqNo = 0;
                        nRet = 0;
                    }
                    else if (m_Stopwatch.ElapsedMilliseconds > 3000)
                    {
                        nSeqNo = 0;
                        nRet = 9150;
                    }
                    break;
                case 200:
                    if (ServoAlarm == true)
                    {
                        nSeqNo = 0;
                        nRet = 9200;
                    }
                    else if (IsMoveStop(dTargetPos))
                    {
                        nSeqNo = 0;
                        nRet = 0;
                    }
                    else if (m_Stopwatch.ElapsedMilliseconds > 30000)
                    {
                        nSeqNo = 0;
                        nRet = 9201;
                    }
                    break;
                default:
                    nSeqNo = 0;
                    nRet = 1;
                    break;
            }

            if (nRet > 0)
            {
                MotorStop();
            }

            m_nSeqNo = nSeqNo;
            return nRet;
        }

        public int SeqOverrideVelAtPos(double dTargetPos, double dVel, double dAccel, double dDecel, double dOverridePos, double dOverrideVel)
        {
            int nRet = -1;
            int nSubRet = 0;
            int nSeqNo = m_nSeqNo;
            switch (nSeqNo)
            {
                case 0:
                    if (ServoAlarm == true)
                    {
                        nRet = 9001;
                        break;
                    }
                    else if (IsBusy == true)
                    {
                        nRet = 9002;
                        break;
                    }
                    else if (IsServoOn == false)
                    {
                        nRet = 9003;
                        break;
                    }
                    nSeqNo = 100;
                    break;
                case 100:
                    //nSubRet = AbsMoveStart(dTargetPos, dVel, dAccel, dDecel);
                    nSubRet = OverrideVelAtPos(dTargetPos, dVel, dAccel, dDecel, dOverridePos, dOverrideVel);
                    if (nSubRet == 0)
                    {
                        nSeqNo = 150;
                        m_Stopwatch.Restart();
                    }
                    else
                    {
                        nSeqNo = 0;
                        nRet = 9100;
                    }
                    break;
                case 150:
                    if (IsBusy || (InPos == false))
                    {
                        nSeqNo = 200;
                        m_Stopwatch.Restart();
                    }
                    else if (IsMoveStop(dTargetPos))
                    {
                        nSeqNo = 0;
                        nRet = 0;
                    }
                    else if (m_Stopwatch.ElapsedMilliseconds > 3000)
                    {
                        nSeqNo = 0;
                        nRet = 9150;
                    }
                    break;
                case 200:
                    if (ServoAlarm == true)
                    {
                        nSeqNo = 0;
                        nRet = 9200;
                    }
                    else if (IsMoveStop(dTargetPos))
                    {
                        nSeqNo = 0;
                        nRet = 0;
                    }
                    else if (m_Stopwatch.ElapsedMilliseconds > 30000)
                    {
                        nSeqNo = 0;
                        nRet = 9201;
                    }
                    break;
                default:
                    nSeqNo = 0;
                    nRet = 1;
                    break;
            }

            if (nRet > 0)
            {
                MotorStop();
            }

            m_nSeqNo = nSeqNo;
            return nRet;
        }


        public int SeqRelMoveStart(double dTargetPos, double dVel, double dAccel, double dDecel)
        {
            int nRet = -1;
            int nSubRet = 0;
            int nSeqNo = m_nSeqNo;
            switch (nSeqNo)
            {
                case 0:
                    if (ServoAlarm)
                    {
                        nRet = 9001;
                        break;
                    }
                    else if (IsBusy)
                    {
                        nRet = 9002;
                        break;
                    }
                    else if (!IsServoOn)
                    {
                        nRet = 9003;
                        break;
                    }
                    nSeqNo = 100;
                    m_Stopwatch.Restart();
                    break;
                case 100:
                    nSubRet = RelMoveStart(dTargetPos, dVel, dAccel, dDecel);
                    if (nSubRet == 0)
                    {
                        nSeqNo = 200;
                        m_Stopwatch.Restart();
                    }
                    else
                    {
                        nSeqNo = 0;
                        nRet = 9100;
                    }
                    break;
                case 200:
                    if (IsBusy)
                    {
                        nRet = 0;
                        nSeqNo = 0;
                    }
                    else if (m_Stopwatch.ElapsedMilliseconds > 2000)
                    {
                        MotorStop();

                        nSeqNo = 0;
                        nRet = 9200;
                    }
                    break;
                default:
                    nSeqNo = 0;
                    nRet = 1;
                    break;
            }
            if (nRet > 0)
            {
                MotorStop();
            }

            m_nSeqNo = nSeqNo;
            return nRet;
        }


        public int SeqRelMove(double dTargetPos, double dVel, double dAccel, double dDecel, double dRange = 0.5)
        {
            int nRet = -1;
            int nSubRet = 0;
            int nSeqNo = m_nSeqNo;
            switch (nSeqNo)
            {
                case 0:
                    if (ServoAlarm)
                    {
                        nRet = 9001;
                        break;
                    }
                    else if (IsBusy)
                    {
                        nRet = 9002;
                        break;
                    }
                    else if (!IsServoOn)
                    {
                        nRet = 9003;
                        break;
                    }
                    nSeqNo = 100;
                    m_Stopwatch.Restart();
                    break;
                case 100:
                    nSubRet = RelMoveStart(dTargetPos, dVel, dAccel, dDecel);
                    if (nSubRet == 0)
                    {
                        nSeqNo = 200;
                        m_Stopwatch.Restart();
                    }
                    else
                    {
                        nSeqNo = 0;
                        nRet = 9100;
                    }
                    break;
                case 200:
                    if (IsBusy)
                    {
                        m_Stopwatch.Restart();
                        nSeqNo = 300;
                    }
                    else if (m_Stopwatch.ElapsedMilliseconds > 1000)
                    {
                        nSeqNo = 0;
                        nRet = 9200;
                    }
                    break;
                case 300:
                    if (ServoAlarm)
                    {
                        nSeqNo = 0;
                        nRet = 9300;
                    }
                    else if (IsMoveReady())
                    {
                        nSeqNo = 0;
                        nRet = 0;
                    }
                    else if (m_Stopwatch.ElapsedMilliseconds > 10000)
                    {
                        nSeqNo = 0;
                        nRet = 9301;
                    }
                    break;
                default:
                    nSeqNo = 0;
                    nRet = 1;
                    break;
            }
            if (nRet > 0)
            {
                MotorStop();
            }

            m_nSeqNo = nSeqNo;
            return nRet;
        }

        #region NEW: 홈(원점) 시퀀스 - EtherCAT/SSCNET 공통 구현
        public bool SeqHome_EtherCAT(bool isWaitable, int timeoutSec = 60)
        {
            if (XCommon.Simulation_Ajin) return true;

            // 서보온/알람 해제 보장
            MotorStop();
            ServoOnOff(true);
            if (_GetAlarm()) ResetAlarm();

            // 정지 후 시작
            _StopAndWait(5.0);

            uint ret = CAXM.AxmHomeSetVel(Index, HomeVel, HomeAcc, HomeDec, HomeReverseVel, 0.0, 0.0);
            if (ret != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return false;

            ret = CAXM.AxmHomeSetStart(Index);
            if (ret != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS) return false;

            HomeDone = 2; // Searching

            if (!isWaitable) return true;

            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (sw.Elapsed.TotalSeconds < timeoutSec)
            {
                uint uResult = 0;
                CAXM.AxmHomeGetResult(Index, ref uResult);
                if (uResult == (uint)AXT_MOTION_HOME_RESULT.HOME_SUCCESS)
                {
                    HomeDone = 1; // Done
                    return true;
                }
                if (!_IsInMotion()) break;
                Thread.Sleep(5);
            }

            HomeDone = 0;
            return false;
        }
        #endregion

        #region NEW: 안전 정지/대기 유틸
        private bool _IsInMotion()
        {
            uint s = 0;
            CAXM.AxmStatusReadInMotion(Index, ref s);
            return s == 1;
        }

        public bool _StopAndWait(double timeoutSec = 5.0)
        {
            CAXM.AxmMoveSStop(Index);
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (sw.Elapsed.TotalSeconds < timeoutSec)
            {
                if (!_IsInMotion()) return true;
                Thread.Sleep(2);
            }
            return false;
        }
        #endregion
    }
}
