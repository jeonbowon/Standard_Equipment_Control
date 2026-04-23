using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XCommonLib.Common;
using TrimControl.Common;

namespace TrimControl.Sequence
{
    internal class LoadPickerSequence
    {
        enum SEQ_NO
        {
            Init = 0,
            Auto,
            Manual,
            PickerVacuum,
            PrePlatePurge,
            Max,
        };
        public enum PickerX_Pos
        {
            StandbyPos = 0,
            InletPos,
            StagePos,
        }
        public enum PlateId
        {
            None = -1,
            Plate1 = 0,
            Plate2
        }
        public enum PlateState
        {
            Forward,
            Backward
        }

        private int[] _seq = new int[(int)SEQ_NO.Max];
        private int[] _subRets = new int[] { -1, -1, -1, -1, -1 };
        private Stopwatch[] _sw = new Stopwatch[(int)SEQ_NO.Max];
        private Form _parentForm;
        private XLog _log = new XLog();
        private XLog _mainLog;
        private XLog _secLog;

        private PlateId _selectPlate = PlateId.None;

        public void ResetSeqNo()
        {
            for (int i = 0; i < _seq.Length; i++)
            {
                _seq[i] = 0;
            }
        }

        public void SetMainLog(XLog xMainLog, XLog xSecLog)
        {
            _mainLog = xMainLog;
            _secLog = xSecLog;
        }
        public void SetSecLog(TnbDefine.LOG_TYPE LogType, string strModule = "MotorMove", string strStart = "Start", string strKey = "", string strValue = "", string strKey2 = "", string strValue2 = "", string strKey3 = "", string strValue3 = "")
        {
            string strDevice = "LdCellPicker";

            string strLogMsg = String.Format("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", LogType.ToString(), strDevice, strModule, strStart, strKey, strValue, strKey2, strValue2, strKey3, strValue3);
            _secLog.CsvOut(strLogMsg);
        }

        public void SetLog(string strMsg, int nCurSeqNo, int nSeqNo = 0, int nRet = 0)
        {            
            string strLogMsg = String.Format("{0}, {1}, {2}, {3}", strMsg, nCurSeqNo, nSeqNo, nRet);

            _log.TextOut(strLogMsg);
            _mainLog.TextOut(strLogMsg);
        }
        public LoadPickerSequence()
        {
            string strPath = TnbDefine.Log_Path;
            _log.OpenText(strPath, "LoadPicker");
            _log.TextOut("****************** Initialized *********************");

            for (int i = 0; i < (int)SEQ_NO.Max; i++)
            {
                _sw[i] = new Stopwatch();
            }
        }
        public XCellData GetMyCellData()
        {
            return ZMainData.Instance.LoadPicker.zCellData;
        }

        public UnitLoadPicker GetMyUnit()
        {
            return ZMainData.Instance.LoadPicker;
        }
        public void SetParentForm(Form parentForm)
        {
            _parentForm = parentForm;
        }
        //public void CopyShuttleCellData(ref int nCellIndexInShuttle)
        //{
        //    int nCellIndex = -1;

        //    for (int i = 0; i < ZBuildDefine.MAX_TRAY_CELL_COUNT; i++)
        //    {
        //        ZCellData zCellData = ZMainData.Instance.zTrayShuttleUnit.zTrayData.GetCellData(i);
        //        if (zCellData.CellID != String.Empty)
        //        {
        //            nCellIndex = i;
        //            break;
        //        }
        //    }

        //    if (nCellIndex == -1)
        //    {
        //        nCellIndexInShuttle = -1;
        //    }
        //    else
        //    {
        //        nCellIndexInShuttle = nCellIndex;
        //        ZMainData.Instance.zLdCellPickerUnit.zCellData = ZMainData.Instance.zTrayShuttleUnit.zTrayData.GetCellData(nCellIndex);
        //    }
        //}

        //private INTERFACE_STATUS GetShuttleInterface()
        //{
        //    INTERFACE_STATUS interfaceStatus = ZMainData.Instance.zTrayShuttleUnit.GetInterface((int)ZTrayShutleUnit.TO_UNIT.TO_LdCellPicker);

        //    return interfaceStatus;
        //}

        //private INTERFACE_STATUS GetPreAlignInterface()
        //{
        //    INTERFACE_STATUS interfaceStatus = ZMainData.Instance.zPreAlignUnit.GetInterface((int)ZPreAlignUnit.TO_UNIT.TO_LdCellPicker);

        //    return interfaceStatus;
        //}

        //private INTERFACE_STATUS GetCuttingStageInterface()
        //{
        //    INTERFACE_STATUS interfaceStatus = ZMainData.Instance.zCuttingStageUnit.GetInterface((int)ZCuttingStageUnit.TO_UNIT.TO_LdCellPicker);

        //    return interfaceStatus;
        //}

        //private void SetMyInterfaceToShuttle(INTERFACE_STATUS interfaceStatus)
        //{
        //    ZMainData.Instance.zLdCellPickerUnit.SetInterface((int)ZLdCellPickerUnit.TO_UNIT.TO_Shuttlt, interfaceStatus);
        //}

        //private void SetMyInterfaceToPreAlign(INTERFACE_STATUS interfaceStatus)
        //{
        //    ZMainData.Instance.zLdCellPickerUnit.SetInterface((int)ZLdCellPickerUnit.TO_UNIT.TO_PreAlign, interfaceStatus);
        //}

        //private void SetMyInterfaceToCuttingStage(INTERFACE_STATUS interfaceStatus)
        //{
        //    ZMainData.Instance.zLdCellPickerUnit.SetInterface((int)ZLdCellPickerUnit.TO_UNIT.TO_CuttingStage, interfaceStatus);
        //}

        
        private bool IsLdPickerUpDn(bool updn)
        {
            if (TnbDefine.SimulationMode) return true;

            var dio = ZMainController.Instance.xDio;
            bool up = dio[(int)TnbDefine.DioIndex.I_Load_Picker_Up];
            bool dn = dio[(int)TnbDefine.DioIndex.I_Load_Picker_Dn];

            if (updn) // Up 확인
                return up && !dn;
            else      // Down 확인
                return dn && !up;
        }        
        public bool IsLdPickerUp()
        {
            return IsLdPickerUpDn(true);
        }
        public bool IsLdPickerDown()
        {
            return IsLdPickerUpDn(false);
        }        
        public bool IsPickerVacuumOnOff(bool bOn)
        {
            if (TnbDefine.SimulationMode) return true;
            var dio = ZMainController.Instance.xDio;
            var sys = ZConfig.Instance.System;
            bool ok = true;

            ok &= (dio[(int)TnbDefine.DioIndex.I_Pre_PnP_Vac_On] == bOn);
            if (sys.UsePadVac)
                ok &= (dio[(int)TnbDefine.DioIndex.I_Load_Pad_Vac_On] == bOn);
            if (sys.UseHoleVac)
                ok &= (dio[(int)TnbDefine.DioIndex.I_Load_Hole_Vac_On] == bOn);

            return ok;
        }
        public bool IsPlate(PlateId plate, PlateState state)
        {
            if (TnbDefine.SimulationMode) return true;
            var dio = ZMainController.Instance.xDio;
            switch (plate)
            {
                case PlateId.Plate1:
                    bool p1F = dio[(int)TnbDefine.DioIndex.I_Pre_Plate1_Fwd];
                    bool p1B = dio[(int)TnbDefine.DioIndex.I_Pre_Plate1_Bwd];
                    if (state == PlateState.Forward) return p1F && !p1B;
                    if (state == PlateState.Backward) return p1B && !p1F;
                    break;

                case PlateId.Plate2:
                    bool p2F = dio[(int)TnbDefine.DioIndex.I_Pre_Plate2_Fwd];
                    bool p2B = dio[(int)TnbDefine.DioIndex.I_Pre_Plate2_Bwd];
                    if (state == PlateState.Forward) return p2F && !p2B;
                    if (state == PlateState.Backward) return p2B && !p2F;
                    break;
            }
            return false;
        }
        public bool IsPlate2Up()
        {
            var dio = ZMainController.Instance.xDio;
            bool up = dio[(int)TnbDefine.DioIndex.I_Pre_Plate2_Up];
            bool dn = dio[(int)TnbDefine.DioIndex.I_Pre_Plate2_Dn];
            return up && !dn;
        }
        public bool IsPlate2Down()
        {
            var dio = ZMainController.Instance.xDio;
            bool up = dio[(int)TnbDefine.DioIndex.I_Pre_Plate2_Up];
            bool dn = dio[(int)TnbDefine.DioIndex.I_Pre_Plate2_Dn];
            return dn && !up;
        }
        public bool IsPlateVacOn(PlateId plate)
        {
            var dio = ZMainController.Instance.xDio;
            switch (plate)
            {
                case PlateId.Plate1:
                    return dio[(int)TnbDefine.DioIndex.I_Pre_Plate1_Vac_On];
                case PlateId.Plate2:
                    return dio[(int)TnbDefine.DioIndex.I_Pre_Plate2_Vac_On];
                default:
                    return false;
            }
        }

        public void SetLdPadUpDn(bool up)
        {
            ZMainController.Instance.xDio[(int)TnbDefine.DioIndex.O_Load_Pad_UpDn] = !up;
        }
        public void SetLdPickerUpDn(bool up)
        {
            ZMainController.Instance.xDio[(int)TnbDefine.DioIndex.O_Load_PnP_UpDn] = up;
        }
        public void SetPickerVacOnOff(bool on)
        {
            if (TnbDefine.SimulationMode) return;
            var dio = ZMainController.Instance.xDio;
            var sys = ZConfig.Instance.System;

            if (on)
            {
                // ON 시: 이젝트/진공OFF 라인 끄고 선택 라인 켠다
                dio[(int)TnbDefine.DioIndex.O_Load_PnP_Eject_On] = false;
                dio[(int)TnbDefine.DioIndex.O_Load_Vacuum_Off] = false;

                if (sys.UsePadVac)
                    dio[(int)TnbDefine.DioIndex.O_Load_PnP_160_Vac_On] = true;

                if (sys.UseHoleVac)
                    dio[(int)TnbDefine.DioIndex.O_Load_Hole_Vac_On_160] = true;

                if (sys.UseLargeVac && sys.UsePadVac)
                    dio[(int)TnbDefine.DioIndex.O_Load_PnP_220_Vac_On] = true;

                if (sys.UseLargeVac && sys.UseHoleVac)
                    dio[(int)TnbDefine.DioIndex.O_Load_Hole_Vac_On_220] = true;
            }
            else
            {
                // OFF 시: 이젝트 + 각 라인에 Pulse로 배기
                dio[(int)TnbDefine.DioIndex.O_Load_PnP_Eject_On] = false;
                dio[(int)TnbDefine.DioIndex.O_Load_PnP_160_Vac_On] = false;
                dio[(int)TnbDefine.DioIndex.O_Load_PnP_220_Vac_On] = false;
                dio[(int)TnbDefine.DioIndex.O_Load_Hole_Vac_On_160] = false;
                dio[(int)TnbDefine.DioIndex.O_Load_Hole_Vac_On_220] = false;
            }
        }
        public void SetPlateVacOnOff(PlateId plate, bool OnMain, bool On160, bool On220)
        {            
            var dio = ZMainController.Instance.xDio;
            switch (plate)
            {
                case PlateId.Plate1:
                    dio[(int)TnbDefine.DioIndex.O_Pre_Plate1_Main_Vac_On] = OnMain;
                    dio[(int)TnbDefine.DioIndex.O_Pre_Plate1_160_Vac_On] = On160;
                    dio[(int)TnbDefine.DioIndex.O_Pre_Plate1_220_Vac_On] = On220;
                    break;
                case PlateId.Plate2:
                    dio[(int)TnbDefine.DioIndex.O_Pre_Plate2_Main_Vac_On] = OnMain;
                    dio[(int)TnbDefine.DioIndex.O_Pre_Plate2_160_Vac_On] = On160;
                    dio[(int)TnbDefine.DioIndex.O_Pre_Plate2_220_Vac_On] = On220;
                    break;
            }
        }
        
        public int SeqPickerVacuumOnOff(bool on)
        {
            if (TnbDefine.SimulationMode) return 0;

            int ret = -1;            
            string strLog = System.Reflection.MethodBase.GetCurrentMethod().Name + "(), ";
            int seqIndex = (int)SEQ_NO.PickerVacuum;
            int curSeqNo = _seq[seqIndex];
            int seqNo = curSeqNo;
            var dio = ZMainController.Instance.xDio;
            switch (seqNo)
            {
                case 0:                    
                    if (on)
                    {
                        SetPickerVacOnOff(on);
                        seqNo = 20;
                    }
                    else
                    {
                        // Off 시에는 바로 Off 하지 않고 Pulse로 배기 후 Off (Purge 동작)
                        // 이젝트 + 각 라인 배기(=ON)
                        //dio[(int)TnbDefine.DioIndex.O_Load_PnP_Eject_On] = true;
                        //dio[(int)TnbDefine.DioIndex.O_Load_PnP_160_Vac_On] = true;
                        //dio[(int)TnbDefine.DioIndex.O_Load_PnP_220_Vac_On] = true;
                        //dio[(int)TnbDefine.DioIndex.O_Load_Hole_Vac_On_160] = true;
                        //dio[(int)TnbDefine.DioIndex.O_Load_Hole_Vac_On_220] = true;
                        seqNo = 10;
                    }
                    _sw[seqIndex].Restart();
                    strLog += String.Format("VacuumOnOff({0})", on ? "On" : "Off");
                    SetLog(strLog, curSeqNo, seqNo, ret);
                    break;                
                case 10: // Pulse ON 스텝 (즉시 ON 후 경과 대기)
                    {
                        int delay = ZConfig.Instance.System.DelayTimes[2];                        
                        if (_sw[seqIndex].ElapsedMilliseconds >= delay)
                        {
                            // 다음 스텝에서 OFF로 턴다운
                            _sw[seqIndex].Restart();
                            seqNo = 11;
                            strLog += $"Pulse {delay}ms elapsed";
                            SetLog(strLog, curSeqNo, seqNo, ret);
                        }
                    }
                    break;
                case 11: // Pulse OFF 스텝 (모두 OFF로 떨어뜨림)
                    SetPickerVacOnOff(false);

                    _sw[seqIndex].Restart();
                    seqNo = 20;
                    strLog += $"Pulse off";
                    SetLog(strLog, curSeqNo, seqNo, ret);
                    break;
                case 20:
                    if (_sw[seqIndex].ElapsedMilliseconds > 100)
                    {
                        _sw[seqIndex].Restart();
                        seqNo = 30;
                        strLog += "Wait 100ms";
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    break;
                case 30:
                    if (IsPickerVacuumOnOff(on))
                    {
                        seqNo = 50;
                        strLog += String.Format("CheckPickerVacuumOnOff({0}), Ok", on ? "On" : "Off");
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    else if (_sw[seqIndex].ElapsedMilliseconds > 1000)
                    {
                        ret = (int)TnbDefine.AlarmId.LdPicker_Vacuum_Fail;
                        seqNo = 0;
                        strLog += String.Format("CheckPickerVacuumOnOff({0}), Timeout Error", on ? "On" : "Off");
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    break;
                case 50:
                    ret = 0;
                    seqNo = 0;
                    SetLog(strLog + " Done", curSeqNo, seqNo, ret);
                    break;
                default:
                    ret = 1;
                    seqNo = 0;
                    strLog += String.Format("Unknown SeqNo Error");
                    SetLog(strLog, curSeqNo, seqNo, ret);
                    break;
            }
            _seq[seqIndex] = seqNo;
            if (ret > 0)
            {
                TnbDefine.SetAlarm(ret);
            }
            return ret;
        }
        public int SeqPrePlatePurge(PlateId plate, int ejectMs, int vacOffMs, int settleMs = 100, int timeoutMs = 1000)
        {
            if (TnbDefine.SimulationMode) return 0;

            int ret = -1;
            string strLog = System.Reflection.MethodBase.GetCurrentMethod().Name + "(), ";
            int seqIndex = (int)SEQ_NO.PrePlatePurge;
            int curSeqNo = _seq[seqIndex];
            int seqNo = curSeqNo;

            var dio = ZMainController.Instance.xDio;

            // IO 인덱스 선택
            int idxEject, idxVacOff;
            switch (plate)
            {
                case PlateId.Plate1:
                    idxEject = (int)TnbDefine.DioIndex.O_Pre_Plate1_Eject_On;
                    idxVacOff = (int)TnbDefine.DioIndex.O_Pre_Plate1_Vac_Off;
                    break;
                case PlateId.Plate2:
                    idxEject = (int)TnbDefine.DioIndex.O_Pre_Plate2_Eject_On;
                    idxVacOff = (int)TnbDefine.DioIndex.O_Pre_Plate2_Vac_Off;
                    break;
                default:
                    ret = 1; // invalid plate
                    SetLog($"{strLog}Invalid plate", curSeqNo, 0, ret);
                    _seq[seqIndex] = 0;
                    return ret;
            }

            switch (seqNo)
            {
                case 0: // 진공 전부 Off
                    SetPlateVacOnOff(plate, false, false, false);
                    _sw[seqIndex].Restart();                    
                    seqNo = 5;
                    SetLog($"{strLog}Vac All Off", curSeqNo, seqNo, ret);
                    break;

                case 5: // 즉시 이젝트/퍼지 ON 유지 시작
                    dio[idxEject] = true;
                    dio[idxVacOff] = true;
                    _sw[seqIndex].Restart();
                    seqNo = 10;
                    SetLog($"{strLog}Eject/VacOff ON", curSeqNo, seqNo, ret);
                    break;

                case 10: // 이젝트 ON 유지 시간 경과 대기
                    if (_sw[seqIndex].ElapsedMilliseconds >= Math.Max(10, ejectMs))
                    {
                        dio[idxEject] = false; // 이젝트 먼저 Off
                        seqNo = 11;
                        SetLog($"{strLog}Eject elapsed {ejectMs}ms → Off", curSeqNo, seqNo, ret);
                    }
                    break;

                case 11: // 퍼지(배기) ON 유지 시간 경과 대기
                    if (_sw[seqIndex].ElapsedMilliseconds >= Math.Max(10, vacOffMs))
                    {
                        dio[idxVacOff] = false; // 퍼지 Off
                        _sw[seqIndex].Restart();
                        seqNo = 20;
                        SetLog($"{strLog}VacOff elapsed {vacOffMs}ms → Off", curSeqNo, seqNo, ret);
                    }
                    break;

                case 20: // 안정 대기
                    if (_sw[seqIndex].ElapsedMilliseconds >= settleMs)
                    {
                        _sw[seqIndex].Restart();
                        seqNo = 30;
                        SetLog($"{strLog}Settle {settleMs}ms", curSeqNo, seqNo, ret);
                    }
                    break;

                case 30: // 최종 확인: 진공이 Off 상태인지
                    if (!IsPlateVacOn(plate))
                    {
                        ret = 0; seqNo = 0;
                        SetLog($"{strLog}Verify OK (Vac Off)", curSeqNo, seqNo, ret);
                    }
                    else if (_sw[seqIndex].ElapsedMilliseconds > timeoutMs)
                    {
                        ret = (int)TnbDefine.AlarmId.Plate_Purge_Fail;
                        seqNo = 0;
                        SetLog($"{strLog}Verify Timeout (Vac still On)", curSeqNo, seqNo, ret);
                    }
                    break;

                default:
                    ret = 1; seqNo = 0;
                    SetLog($"{strLog}Unknown Seq", curSeqNo, seqNo, ret);
                    break;
            }

            _seq[seqIndex] = seqNo;
            if (ret > 0) TnbDefine.SetAlarm(ret);
            return ret;
        }

        public int SeqPickerXMove(PickerX_Pos nIndex)
        {
            if (TnbDefine.SimulationMode) return 0;

            int nMotionIndex = (int)TnbDefine.MotionId.LoaderPnpX;
            double dPos = 0.0;

            if (nIndex == PickerX_Pos.StandbyPos)
            {
                dPos = ZConfig.Instance.Teaching.LdPicker_StandbyPosX;
            }
            else if (nIndex == PickerX_Pos.InletPos)
            {
                dPos = ZConfig.Instance.Teaching.LdPicker_InletPosX;
            }
            else if (nIndex == PickerX_Pos.StagePos)
            {
                dPos = ZConfig.Instance.Teaching.LdPicker_StagePosX;
            }            
            else
            {
                return (int)TnbDefine.AlarmId.LdPicker_Undefined_Pos_Alarm;
            }

            double dVel = ZMainController.Instance.xMotion[nMotionIndex].RunVel;
            double dAcc = ZMainController.Instance.xMotion[nMotionIndex].RunAcc;
            double dDec = ZMainController.Instance.xMotion[nMotionIndex].RunDec;
            double dReverseVel = ZMainController.Instance.xMotion[nMotionIndex].HomeReverseVel;

            int nRet = ZMainController.Instance.xMotion[nMotionIndex].SeqAbsMove(dPos, dVel, dAcc, dDec);
            if (nRet > 0)
            {
                nRet = (int)TnbDefine.AlarmId.LdPicker_AbsMoveX_Alarm;
            }
            return nRet;
        }

        public int Initialize()
        {
            int ret = -1;
            int subRet = -1;
            string strLog = System.Reflection.MethodBase.GetCurrentMethod().Name + "(), ";

            int seqIndex = (int)SEQ_NO.Init;
            int curSeqNo = _seq[seqIndex];
            int seqNo = curSeqNo;
            switch (seqNo)
            {
                case 0:
                    //subRet = SeqPickerZHome();
                    if (subRet == 0)
                    {
                        seqNo = 50;

                        strLog += String.Format("[Load Cell Picker] Start==> SeqPickerZHome(), Ok");
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    else if (subRet > 0)
                    {
                        ret = subRet;

                        strLog += String.Format("[Load Cell Picker] Start==> SeqPickerZHome(), Error");
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    break;
                default:
                    ret = 1;
                    seqNo = 0;
                    strLog += String.Format("Unknown SeqNo Error");
                    SetLog(strLog, curSeqNo, seqNo, ret);
                    break;
            }
            _seq[seqIndex] = seqNo;

            if (ret > 0)
            {
                TnbDefine.SetAlarm(ret);
            }

            return ret;
        }
        private int FindManualSeqNo(UnitLoadPicker.MANUAL_CMD_ID cmdID)
        {
            int ret = 0;
            switch (cmdID)
            {
                //case UnitLoadPicker.MANUAL_CMD_ID.GetCellFromInPort_1:
                //    ret = 100;
                //    break;
                //case UnitLoadPicker.MANUAL_CMD_ID.GetCellFromInPort_2:
                //    ret = 200;
                //    break;
                //case UnitLoadPicker.MANUAL_CMD_ID.PutCellToPreAlign:
                //    ret = 300;
                //    break;
                //case UnitLoadPicker.MANUAL_CMD_ID.GetCellFromPreAlign:
                //    ret = 400;
                //    break;
                //case UnitLoadPicker.MANUAL_CMD_ID.PutCellToCuttingStage:
                //    ret = 500;
                //    break;
                //case UnitLoadPicker.MANUAL_CMD_ID.GetCellToCuttingStage:
                //    ret = 600;
                //    break;
                default:
                    ret = 0;
                    break;
            }
            return ret;
        }
        public int Sequence_Manual()
        {
            int ret = -1;
            int subRet = -1;
            bool[] subRets = new bool[] { false, false, false, false, false };
            int seqIndex = (int)SEQ_NO.Manual;
            int seqNo = _seq[seqIndex];

            switch (seqNo)
            {
                case 0:
                    {
                        UnitLoadPicker.MANUAL_CMD_ID cmdID = GetMyUnit().Manual_CmdID;
                        if (cmdID != UnitLoadPicker.MANUAL_CMD_ID.None)
                        {
                            // Check 
                            //subRets[0] = IsPreAlignCamYStandbyPos();
                            //subRets[1] = IsLdCellPickerUp();

                            //if (bSubRets[0] && bSubRets[1])
                            //{
                            //    seqNo = FindManualSeqNo(nCmdID);
                            //}
                            //else
                            //{
                            //    ZBuildDefine.ShowNotifyMsg("Cannot Set Manual Command");

                            //    ZMainData.Instance.zLdCellPickerUnit.Manual_CmdID = ZLdCellPickerUnit.MANUAL_CMD_ID.NONE;
                            //}
                        }
                    }
                    break;
                default:
                    ret = 1;
                    seqNo = 0;
                    break;
            }
            _seq[seqIndex] = seqNo;

            if (ret == 0)
            {
                ZMainData.Instance.LoadPicker.Manual_CmdID = UnitLoadPicker.MANUAL_CMD_ID.None;                
                TnbDefine.ShowNotifyModalessMsg("Command Completed!");
            }
            else if (ret > 0)
            {
                ZMainData.Instance.LoadPicker.Manual_CmdID = UnitLoadPicker.MANUAL_CMD_ID.None;
                TnbDefine.SetAlarm(ret);
            }

            return ret;
        }
        public int Sequence()
        {
            int ret = -1;
            int subRet = -1;
            string strLog = System.Reflection.MethodBase.GetCurrentMethod().Name + "() ";
            int seqIndex = (int)SEQ_NO.Auto;
            int curSeqNo = _seq[seqIndex];
            int seqNo = curSeqNo;
            switch (seqNo)            
            {
                case 0: // 초기화 ( 픽커 up, 패드Up, 내부 변수 초기화 )
                    SetLdPadUpDn(true);
                    SetLdPickerUpDn(true);                    

                    _sw[seqIndex].Restart();
                    seqNo = 100;
                    strLog += String.Format("LoadPickerSeq Start::SetLdPickerUpDn(true)");
                    SetLog(strLog, curSeqNo, seqNo, ret);
                    break;
                case 100: // Picker Up 확인
                    if (IsLdPickerUp())
                    {
                        if (IsPickerVacuumOnOff(true))
                        {
                            seqNo = 600;
                            strLog += String.Format("Picker Vacuum On");
                            SetLog(strLog, curSeqNo, seqNo, ret);
                            break;
                        }
                        
                        seqNo = 200;
                        strLog += String.Format("IsLdPickerUp() Ok");
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    else if(_sw[seqIndex].ElapsedMilliseconds > 3000)
                    {
                        ret = (int)TnbDefine.AlarmId.LdPicker_Up_Fail;
                        seqNo = 0;
                        strLog += String.Format("CheckLdPickerUpDn(true) Timeout Error");
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }                    
                    break;                
                case 200: // Picker Vacuum Off
                    subRet = SeqPickerVacuumOnOff(false);
                    if (subRet == 0)
                    {
                        _sw[seqIndex].Restart();
                        seqNo = 300;
                        strLog += String.Format("SeqPickerVacuumOnOff(false) Ok");
                        SetLog(strLog, curSeqNo, seqNo, ret);                        
                    }
                    else if (subRet > 0)
                    {
                        ret = subRet;

                        strLog += "SeqPickerVacuumOnOff(false) Error";
                        SetLog(strLog, curSeqNo, seqNo, ret);

                        if (TnbDefine.DryRunMode)
                        {
                            ret = -1;
                            seqNo = 300;

                            strLog += "SeqPickerVacuumOnOff(false) Dry Run Mode";
                            SetLog(strLog, curSeqNo, seqNo, ret);
                            break;
                        }
                    }
                    break;
                case 300: // 실제 입력 기반 분기
                    _selectPlate = PlateId.None;
                                        
                    if (IsPlate(PlateId.Plate1, PlateState.Forward)
                        && IsPlate2Up()
                        && IsPlateVacOn(PlateId.Plate1))
                    {
                        _selectPlate = PlateId.Plate1;
                        seqNo = 400;
                        strLog += "Select Plate1";
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }                    
                    else if (IsPlate(PlateId.Plate2, PlateState.Forward)
                             && IsPlateVacOn(PlateId.Plate2))
                    {
                        _selectPlate = PlateId.Plate2;
                        seqNo = 400;
                        strLog += "Select Plate2";
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    else if (_sw[seqIndex].ElapsedMilliseconds > 3000)
                    {
                        ret = (int)TnbDefine.AlarmId.Plate_Not_Detected;
                        strLog += "Plate condition timeout (no selection)";
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    break;
                case 400: // PickerX Standby 위치로 이동
                    subRet = SeqPickerXMove(PickerX_Pos.StandbyPos);
                    if (subRet == 0)
                    {
                        _sw[seqIndex].Restart();
                        seqNo = 500;

                        strLog += String.Format("SeqPickerXMove(PickerX_Pos.StandbyPos) OK");
                        SetLog(strLog, curSeqNo, seqNo, ret);                        
                    }
                    else if (subRet > 0)
                    {
                        ret = subRet;

                        strLog += "SeqPickerXMove(PickerX_Pos.StandbyPos) Error";
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    break;
                case 500: // Picker Down
                    SetLdPickerUpDn(false); 
                    seqNo = 600;
                    _sw[seqIndex].Restart();
                    strLog += String.Format("SetLdPickerUpDn(false)");
                    break;
                case 600: // Picker Down 확인, Picker Vacuum On
                    if (IsLdPickerDown())
                    {
                        subRet = SeqPickerVacuumOnOff(true);
                        if (subRet == 0)
                        {
                            _sw[seqIndex].Restart();
                            seqNo = 700;
                            strLog += String.Format("SeqPickerVacuumOnOff(true) Ok");
                            SetLog(strLog, curSeqNo, seqNo, ret);
                        }
                        else if (subRet > 0)
                        {
                            ret = subRet;
                            strLog += "SeqPickerVacuumOnOff(true) Error";
                            SetLog(strLog, curSeqNo, seqNo, ret);
                            if (TnbDefine.DryRunMode)
                            {
                                ret = -1;
                                seqNo = 700;
                                strLog += "SeqPickerVacuumOnOff(true) Dry Run Mode";
                                SetLog(strLog, curSeqNo, seqNo, ret);
                                break;
                            }
                        }
                    }
                    else if (_sw[seqIndex].ElapsedMilliseconds > 3000)
                    {
                        ret = (int)TnbDefine.AlarmId.LdPicker_Dn_Fail;                        
                        strLog += String.Format("CheckLdPickerUpDn(false) Timeout Error");
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    break;
                case 700: // 선택된 Plate Purge (Vac Off)
                    subRet = SeqPrePlatePurge(_selectPlate, 100, 200, 100, 1000);
                    if (subRet == 0)
                    {
                        _sw[seqIndex].Restart();
                        seqNo = 800;
                        strLog += String.Format("SeqPrePlatePurge({_selectPlate}) Ok");
                        SetLog(strLog, curSeqNo, seqNo, ret);
                    }
                    else if (subRet > 0)
                    {
                        ret = subRet;
                        strLog += "SeqPrePlatePurge() Error";
                        SetLog(strLog, curSeqNo, seqNo, ret);
                        if (TnbDefine.DryRunMode)
                        {
                            ret = -1;
                            seqNo = 800;
                            strLog += "SeqPrePlatePurge() Dry Run Mode";
                            SetLog(strLog, curSeqNo, seqNo, ret);
                            break;
                        }
                    }
                    break;
                case 800:
                    {                        
                        if (_sw[seqIndex].ElapsedMilliseconds > 100)
                        {
                            _sw[seqIndex].Stop();
                            seqNo = 900;
                            strLog += String.Format("Wait 500ms");
                            SetLog(strLog, curSeqNo, seqNo, ret);
                        }                        
                    }
                    break;
                default:
                    ret = 1;
                    seqNo = 0;

                    strLog += String.Format("Unknown SeqNo Error");
                    SetLog(strLog, curSeqNo, seqNo, ret);
                    break;
            }
            _seq[seqIndex] = seqNo;

            if (ret > 0)
            {
                TnbDefine.SetAlarm(ret);
            }
            return ret;
        }
    }
}
