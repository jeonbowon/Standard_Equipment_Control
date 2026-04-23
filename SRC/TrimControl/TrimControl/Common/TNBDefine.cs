using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
using XCommonLib.Common;

namespace TrimControl.Common
{
    public static class TnbDefine
    {
        #region
        private const bool _sim = true;
        private const bool _dry = true;
        public static bool SimulationMode { get; }      = _sim;
        public static bool DryRunMode { get; }          = _dry;

        public static string BasePath { get; } = @"D:\Applications#\SEM_Trimmer\";
        public static string Config_Path => $"{BasePath}Config\\Config.cfg";        
        public static string Teaching_Path => $"{BasePath}Config\\Teaching.cfg";
        public static string AlarmMap_Path => $"{BasePath}Config\\AlarmMap.csv";
        public static string DataBase_Path => $"{BasePath}Config\\Trimming.db";
        public static string Animation_Path => $"{BasePath}Config\\Animation.cfg";
        public static string Image_Path => $"{BasePath}Config\\Image\\";
        public static string Recipe_Path => $"{BasePath}Recipe\\";
        public static string Log_Path => $"{BasePath}Log\\";
        #endregion

        private static MainFrame _MainForm = null;
                
        public const int COMMUNICATION_SCAN_TIME = 30;
        public const int DLG_LOCATION_X = 100;
        public const int DLG_LOCATION_Y = 100;
        public const int ELAPSED_RECEIVE_TIME = 1000;
        public const int SENSORSET_ANALYSIS_CHART_X_RANGE = 30; // sec
        public const int DECIMAL_POINT = 4;
        public const int CST_SLOT_MAX = 25;
        public const int CST_SLOT_HALF = 13;
        
        private static XLog _GuiLog = new XLog();

        public static void InitGuiLog()
        {
            DirectoryInfo di = new DirectoryInfo(Log_Path);
            if (!di.Exists) di.Create();

            _GuiLog.OpenText(Log_Path, "GUI_LOG");
        }
        public static void SetGuiLog(string strMsg)
        {
            _GuiLog.TextOut(strMsg);
        }

        public static void ShowNotifyMsg(string strMsg)
        {
            XCommon.ShowNotifyMsg(_MainForm, strMsg);
        }

        public static void ShowNotifyModalessMsg(string strMsg)
        {
            //XCommon.ShowNotifyModalessMsg(m_MainForm, strMsg);
            //XCommon.ShowNotifyModalessMsg(strMsg);
            _MainForm.Invoke((MethodInvoker)delegate () { XCommon.ShowNotifyModalessMsg(strMsg); });
        }

        public static DialogResult ShowConfirmMsg(string strMsg)
        {   
            return XCommon.ShowConfirmMsg(_MainForm, strMsg);
        }

        public static void ShowConfirmModalessMsg(string strMsg)
        {
            XCommon.ShowConfirmModalessMsg(strMsg);
        }

        public static DialogResult ShowConfirmMsg2(string strHeadline, string strMsg, string strOk = "Ok", string strCancel = "Cancel")
        {
            return XCommon.ShowConfirmMsg2(strHeadline, strMsg, strOk, strCancel);
        }

        public static void SetMainForm(MainFrame mainForm)
        {
            _MainForm = mainForm;
        }

        public static void SetAlarm(int nID)
        {
            ZAlarm.Instance.AddAlarm(nID);
            ZMainData.Instance.zEquipment.RunStatus = RUN_STATUS.STOP;
            //ZMainController.Instance.xDio[(int)TnbDefine.DioIndex.O_Buzzer_On] = true;

            if (_MainForm == null) return;            
            _MainForm.Invoke((MethodInvoker)delegate () {
                ZAlarm.Instance.ShowAlarmForm();
            });
        }
        public enum ZSUB_UNIT_ID
        {
            MAIN = 0,
            MAX,
        };
        public enum DRIVER_INDEX
        {
            THROTTLEVALVE = 0,            
            DRIVER_MAX,
        }

        public enum LOG_TYPE
        {
            PRS = 0, // Process Log
            TRN, // Transfer Log
            FNC, // minium unit of equipmnet motion, 
            EVT, // Temperature Set, PID
            ALM,
        }
        
        public enum LANGUAGE_TYPE
        {
            ENGLISH = 0,
            KOREA,
            CHINA,
        }

        public enum LPM
        {
            Port1 = 0,
            Port2,
            Port3,
            Max,
        };

        public enum MotionId
        {
            LoaderPnpX = 0,      // 로더 Pick&Place X축
            UnloaderPnpX,        // 언로더 Pick&Place X축            

            LFrontPressZ,        // 좌/우 테이블 전방에서 제품을 눌러 고정하는 프레스 축.
            RFrontPressZ,
            LRearPressZ,         // 좌/우 테이블 후방에서 제품을 눌러 고정하는 프레스 축.
            RRearPressZ,

            LPressY,             // 좌/우 테이블 프레스 장치를 전진/후퇴시키는 직선축.
            RPressY,

            LTableY,             // 좌/우 테이블 자체를 전진/후퇴시키는 직선축.
            RTableY,
            LTableT,
            RTableT,

            LTableCamLeftX,
            RTableCamLeftX,
            LTableCamRightX,
            RTableCamRightX,

            PreLoaderPnpY,        // 프리로더 Pick&Place Y축
        }

        public enum DioIndex
        {
            // =========================
            // Inputs (X000 ~ X09F)
            // =========================
            I_Dc_Power_On                       ,
            I_Start_Sw                          ,
            I_Stop_Sw                           ,
            I_Reset_Sw                          ,
            I_Buzzer_Stop_Sw                    ,
            I_Speed_Select_Sw                   ,
            I_Air_On                            ,
            I_Front_Emergency                   ,
            I_Left_Emergency                    ,
            I_Right_Emergency                   ,
            I_Front_Left_Emergency              ,
            I_Front_Right_Emergency             ,
            I_Rear_Left_Emergency               ,
            I_Rear_Right_Emergency              ,
            I_Safety_Curtain_Left               ,   // ActiveLow (기존 '!IsOn()')
            I_Safety_Curtain_Front              ,   // ActiveLow

            I_Front_LT_Left_Door                ,   // ActiveLow
            I_Front_LT_Right_Door               ,   // ActiveLow
            I_Front_RT_Left_Door                ,   // ActiveLow
            I_Front_RT_Right_Door               ,   // ActiveLow
            I_Front_Unloader_Door               ,   // ActiveLow
            I_Left_Door_1                       ,   // ActiveLow
            I_Left_Door_2                       ,   // ActiveLow
            I_Right_Door_1                      ,   // ActiveLow
            I_Right_Door_2                      ,   // ActiveLow
            I_Right_Door_3                      ,   // ActiveLow
            I_Rear_LT_Left_Door                 ,   // ActiveLow
            I_Rear_LT_Right_Door                ,   // ActiveLow
            I_Rear_Unloader_Door                ,   // ActiveLow
            I_Rear_RT_Left_Door                 ,   // ActiveLow
            I_Rear_RT_Right_Door                ,   // ActiveLow
            I_SPARE_01F                         ,

            I_Front_Bottom_Left_Door            ,
            I_Front_Bottom_Right_Door           ,
            I_Rear_Bottom_Left_Door             ,
            I_Rear_Bottom_Right_Door            ,
            I_Pre_PnP_Vac_On                    ,
            I_Pre_Plate1_Vac_On                 ,
            I_Pre_Plate2_Vac_On                 ,
            I_Load_Hole_Vac_On                  ,
            I_Load_Pad_Vac_On                   ,
            I_LTable_Vac_On                     ,
            I_RTable_Vac_On                     ,
            I_UnLd_Vacuum_On                    ,
            I_Left_Table_Org_On                 ,
            I_Right_Table_Org_On                ,
            I_Pre_PnP_Up                        ,
            I_Pre_PnP_Dn                        ,

            I_Pre_Plate1_Fwd                    ,
            I_Pre_Plate1_Bwd                    ,
            I_Pre_Plate2_Fwd                    ,
            I_Pre_Plate2_Bwd                    ,
            I_Pre_Plate2_Up                     ,
            I_Pre_Plate2_Dn                     ,
            I_Load_Picker_Up                    ,
            I_Load_Picker_Dn                    ,
            I_Loader_Brush_Up                   ,
            I_Loader_Brush_Down                 ,
            I_Load_Mgz_Chk1                     ,
            I_Load_Mgz_Chk2                     ,
            I_Load_Bar_Chk                      ,
            I_Load_Level_Sensor                 ,
            I_Load_EleTop_Limit                 ,   // ActiveLow
            I_Load_EleBot_Limit                 ,   // ActiveLow

            I_UnLoad_Picker_Up                  ,
            I_UnLoad_Picker_Dn                  ,
            I_UnLoader_Brush_Up                 ,
            I_UnLoader_Brush_Down               ,
            I_UnLd_Mgz_Chk1                     ,
            I_UnLd_Mgz_Chk2                     ,
            I_UnLoad_Level_Sensor               ,
            I_UnLoad_EleTop_Limit               ,   // ActiveLow
            I_UnLoad_EleBot_Limit               ,   // ActiveLow
            I_SPARE_049                         ,
            I_SPARE_04A                         ,
            I_SPARE_04B                         ,
            I_FAN_1                             ,
            I_FAN_2                             ,
            I_FAN_3                             ,
            I_FAN_4                             ,

            I_Left_Table_Front_Brush_Up         ,
            I_Left_Table_Rear_Brush_Up          ,
            I_Left_Table_Scrab_Wall_Down        ,
            I_SPARE_053                         ,
            I_LT_Front_Press_Brush_1_Up         ,
            I_LT_Front_Press_Brush_1_Down       ,
            I_LT_Front_Press_Brush_2_Up         ,
            I_LT_Front_Press_Brush_2_Down       ,
            I_LT_Rear_Press_Brush_Up            ,
            I_LT_Rear_Press_Brush_Down          ,
            I_SPARE_05A                         ,
            I_SPARE_05B                         ,
            I_SPARE_05C                         ,
            I_SPARE_05D                         ,
            I_SPARE_05E                         ,
            I_SPARE_05F                         ,

            I_Right_Table_Front_Brush_Up        ,
            I_Right_Table_Rear_Brush_Up         ,
            I_Right_Table_Scrab_Wall_Down       ,
            I_SPARE_063                         ,
            I_RT_Front_Press_Brush_1_Up         ,
            I_RT_Front_Press_Brush_1_Down       ,
            I_RT_Front_Press_Brush_2_Up         ,
            I_RT_Front_Press_Brush_2_Down       ,
            I_RT_Rear_Press_Brush_Up            ,
            I_RT_Rear_Press_Brush_Down          ,
            I_SPARE_06A                         ,
            I_SPARE_06B                         ,
            I_SPARE_06C                         ,
            I_SPARE_06D                         ,
            I_SPARE_06E                         ,
            I_SPARE_06F                         ,

            I_PANEL_Rotate_Cw                   ,
            I_PANEL_Rotate_Ccw                  ,
            I_PANEL_Table_FWard                 ,
            I_PANEL_Table_BWard                 ,
            I_PANEL_LCam_Left                   ,
            I_PANEL_LCam_Right                  ,
            I_PANEL_RCam_Left                   ,
            I_PANEL_RCam_Right                  ,
            I_PANEL_Rotate_Cw2                  ,
            I_PANEL_Rotate_Ccw2                 ,
            I_PANEL_Table_FWard2                ,
            I_PANEL_Table_BWard2                ,
            I_PANEL_LCam_Left2                  ,
            I_PANEL_LCam_Right2                 ,
            I_PANEL_RCam_Left2                  ,
            I_PANEL_RCam_Right2                 ,

            I_ELD_STATUS_1                      ,
            I_ELD_STATUS_2                      ,
            I_CP_STATUS_1                       ,
            I_CP_STATUS_2                       ,
            I_CP_STATUS_3                       ,
            I_CP_STATUS_4                       ,
            I_CP_STATUS_5                       ,
            I_CP_STATUS_6                       ,
            I_CP_STATUS_7                       ,
            I_CP_STATUS_8                       ,
            I_CP_STATUS_9                       ,
            I_CP_STATUS_10                      ,
            I_CP_STATUS_11                      ,
            I_CP_STATUS_12                      ,
            I_CP_STATUS_13                      ,
            I_CP_STATUS_14                      ,

            I_CP_STATUS_15                      ,
            I_CP_STATUS_16                      ,
            I_CP_STATUS_17                      ,
            I_CP_STATUS_18                      ,
            I_CP_STATUS_19                      ,
            I_CP_STATUS_20                      ,
            I_SPARE_096                         ,
            I_SPARE_097                         ,
            I_SPARE_098                         ,
            I_SPARE_099                         ,
            I_SPARE_09A                         ,
            I_SPARE_09B                         ,
            I_SPARE_09C                         ,
            I_SPARE_09D                         ,
            I_SPARE_09E                         ,
            I_SPARE_09F                         ,

            // =========================
            // Outputs (Y000 ~ Y07F)
            // =========================
            O_Power_On                          ,
            O_Start_Lamp                        ,
            O_Stop_Lamp                         ,
            O_Reset_Lamp                        ,
            O_Buzzer_On                         ,
            O_Buzzer_Skip                       ,
            O_Tower_Lamp_Green                  ,
            O_Tower_Lamp_Red                    ,
            O_Tower_Lamp_Yellow                 ,
            O_Speed_Select_Lamp                 ,
            O_Main_Air_Open                     ,
            O_Rear_Left_Door_FAN_On             ,
            O_Rear_Right_Door_FAN_On            ,
            O_SPARE_00D                         ,
            O_SPARE_00E                         ,
            O_Door_Open_Close                   ,

            O_Pre_PnP_UpDn                      ,
            O_Pre_Plate2_Up                     ,
            O_Pre_Plate2_Dn                     ,
            O_Load_Pad_UpDn                     ,
            O_Load_PnP_UpDn                     ,
            O_Load_Brush_UpDn                   ,
            O_UnLoad_PnP_UpDn                   ,
            O_UnLoad_Brush_UpDn                 ,
            O_LT_Scrab_Wall_UpDn                ,
            O_RT_Scrab_Wall_UpDn                ,
            O_Double_Hit_Sol                    ,
            O_Pre_Heater1_On                    ,
            O_Pre_Heater2_On                    ,
            O_Load_Heater_On                    ,
            O_LTable_Heat_On                    ,
            O_RTable_Heat_On                    ,

            O_Load_Elev_Run                     ,
            O_Load_Elev_Dir                     ,
            O_UnLoad_Elev_Run                   ,
            O_UnLoad_Elev_Dir                   ,
            O_Load_Picker_Air_Blow              ,
            O_Buffer_Plate_Air_Blow             ,
            O_L_Table_Air_Blow                  ,
            O_R_Table_Air_Blow                  ,
            O_L_FBlade_Air_Blow                 ,
            O_L_RBlade_Air_Blow                 ,
            O_R_FBlade_Air_Blow                 ,
            O_R_RBlade_Air_Blow                 ,
            O_L_FBlade_Air_Blow_2               ,
            O_L_RBlade_Air_Blow_2               ,
            O_R_FBlade_Air_Blow_2               ,
            O_R_RBlade_Air_Blow_2               ,

            O_Pre_Plate1_Bwd                    ,
            O_Pre_Plate1_Fwd                    ,
            O_Pre_Plate2_Bwd                    ,
            O_Pre_Plate2_Fwd                    ,
            O_Pre_PnP_Main_Vac_On               ,
            O_Pre_PnP_160_Vac_On                ,
            O_SPARE_036                         , // O_Pre_PnP_220_Vac_On 임시 이동
            O_Pre_PnP_Eject_On                  ,
            O_Pre_PnP_Vac_Off                   ,
            O_Load_PnP_Main_Vac_On              ,
            O_Load_PnP_160_Vac_On               ,
            O_Load_PnP_220_Vac_On               ,
            O_Load_Hole_Vac_On_160              ,
            O_Load_Hole_Vac_On_220              ,
            O_Load_PnP_Eject_On                 ,
            O_Load_Vacuum_Off                   ,

            O_Pre_Plate1_Main_Vac_On            , // Plate1 메인 진공 밸브 On
            O_Pre_Plate1_160_Vac_On             ,
            O_Pre_Plate1_220_Vac_On             ,
            O_Pre_Plate1_Eject_On               , // Plate1 이젝트(공기 불어내기) 밸브 On
            O_Pre_Plate1_Vac_Off                , // Plate1 전체 진공 해제/배기용 밸브 On (퍼지)
            O_Pre_Plate2_Main_Vac_On            ,
            O_Pre_Plate2_160_Vac_On             ,
            O_Pre_Plate2_220_Vac_On             ,
            O_Pre_Plate2_Eject_On               , // Plate2 이젝트(공기 불어내기) 밸브 On
            O_Pre_Plate2_Vac_Off                , // Plate2 전체 진공 해제/배기용 밸브 On (퍼지)
            O_Pre_PnP_220_Vac_On                , // 원래 spare
            O_UnLoad_Vacuum_Off                 ,
            O_UnLoad_PnP_220_Vac_On             ,
            O_UnLoad_PnP_Eje_On                 ,
            O_UnLoad_PnP_Main_Vac_On            ,
            O_SPARE_04F                         ,

            O_LTable_Main_Vac_On                ,
            O_LTable_160_Vac_On                 ,
            O_LTable_220_Vac_On                 ,
            O_LTable_Eje_On                     ,
            O_LTable_Vacuum_Off                 ,
            O_SPARE_055                         ,
            O_SPARE_056                         ,
            O_RTable_Main_Vac_On                ,
            O_RTable_160_Vac_On                 ,
            O_RTable_220_Vac_On                 ,
            O_RTable_Eje_On                     ,
            O_RTable_Vacuum_Off                 ,
            O_SPARE_05C                         ,
            O_SPARE_05D                         ,
            O_Left_Org_Relay_On                 ,
            O_Right_Org_Relay_On                ,

            O_Left_Table_Brush_F_UpDn           ,
            O_Left_Table_Brush_R_UpDn           ,
            O_Right_Table_Brush_F_UpDn          ,
            O_Right_Table_Brush_R_UpDn          ,
            O_SPARE_064                         ,
            O_SPARE_065                         ,
            O_Left_Press_Front_Brush_1_UpDn     ,
            O_Left_Press_Front_Brush_2_UpDn     ,
            O_Left_Press_Rear_Brush_UpDn        ,
            O_Right_Press_Front_Brush_1_UpDn    ,
            O_Right_Press_Front_Brush_2_UpDn    ,
            O_Right_Press_Rear_Brush_UpDn       ,
            O_SPARE_06C                         ,
            O_SPARE_06D                         ,
            O_SPARE_06E                         ,
            O_SPARE_06F                         ,

            O_SPARE_070                         ,
            O_SPARE_071                         ,
            O_SPARE_072                         ,
            O_SPARE_073                         ,
            O_SPARE_074                         ,
            O_SPARE_075                         ,
            O_SPARE_076                         ,
            O_SPARE_077                         ,
            O_SPARE_078                         ,
            O_SPARE_079                         ,
            O_SPARE_07A                         ,
            O_SPARE_07B                         ,
            O_SPARE_07C                         ,
            O_SPARE_07D                         ,
            O_SPARE_07E                         ,
            O_SPARE_07F                         ,
        }
        public enum AlarmId
        {
            Equipment_CDA_1_Flow_Alarm = 1,

            LdPicker_Up_Fail = 300,
            LdPicker_Dn_Fail,
            LdPicker_Vacuum_Fail,
            LdPicker_Undefined_Pos_Alarm,
            LdPicker_AbsMoveX_Alarm,            
            Plate_Not_Detected,
            Plate_Vacuum_Fail,
            Plate_Purge_Fail,
        }
    }

    public static class IconHelper
    {
        public static Icon TransparentIcon { get; } = CreateTransparentIcon();

        private static Icon CreateTransparentIcon()
        {
            Bitmap bmp = new Bitmap(32, 32);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.Transparent);
            Icon icon = Icon.FromHandle(bmp.GetHicon());
            return icon;
        }
    }
}
