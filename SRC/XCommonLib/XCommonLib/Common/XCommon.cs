using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using XCommonLib.Forms;
using System.Windows.Forms;

namespace XCommonLib.Common
{
    public enum RUN_MODE
    {
        ONE = 0,
        INITIALIZE_START,
        INITIALIZE_STOP,
        INITIALIZE_END,
        RECOVERY,
        AUTO,
        MANUAL,
    }

    public enum RUN_STATUS
    {
        IDLE = 0,
        RUN,
        WARNING,
        DOWN,
        STOP,
    }

    public enum PROC_STATUS
    {
        NONE,
        IDLE,
        SCRAP,
        PROCESSING,
        END,
    }

    public enum LOT_STATUS
    {
        NONE = 0,
        IDLE,
        PROCESSING,
        END,
        ABORT,
        CANCEL,
    }
    public static class XCommon
    {
        #region Variables        
        public static bool Simulation_Ajin { get; } = true;
        public static bool _NoCheck_HomeDone = true;
        
        public static string BasePath    { get; } = FindPlatformRoot();
        public static string ConfigPath  { get; } = Path.Combine(BasePath, "Config") + @"\";
        private static string _logPath   = Path.Combine(BasePath, "Log") + @"\";
        public static string Log_Path    => _logPath;
        public static string LibPath     { get; } = Path.Combine(BasePath, "Lib")    + @"\";
        public static string IO_Path     => Path.Combine(ConfigPath, "IO")     + @"\";
        public static string Motion_Path => Path.Combine(ConfigPath, "Motion") + @"\";

        private static int m_nUser_Level = 0;
        private static Show_Msg_Form m_NotifyMsgForm = new Show_Msg_Form();
        private static Show_Msg_ModalessForm m_NotifyMsgModalessForm = new Show_Msg_ModalessForm();
        private static Confirm_Msg_Form m_ConfirmMsgForm = new Confirm_Msg_Form();
        private static Confirm_Msg_ModalessForm m_ConfirmMsgModalessForm = new Confirm_Msg_ModalessForm();
        private static Confirm_Msg2_Form m_ConfirmMsg2Form = new Confirm_Msg2_Form();
        private static DialogResult m_ConfirmDlgResultMsg = DialogResult.None;

        public const byte SOH = 0x01;
        public const byte STX = 0x02;
        public const byte ETX = 0x03;
        public const byte ENQ = 0x05;
        public const byte ACK = 0x06;
        public const byte CR = 0x0d;
        public const byte LF = 0x0a;
        public const int ELAPSED_TIME_RESPONSE = 500;

        #endregion

        public static DialogResult ConfirmDlgResultMsg
        {
            get { return m_ConfirmDlgResultMsg; }
            set { m_ConfirmDlgResultMsg = value; }
        }

        public static int USER_LEVEL
        {
            get { return m_nUser_Level; }
            set { m_nUser_Level = value; }
        }

        public static double GetExtendPointX(double dX1, double dY1, double dX2, double dY2, double dY)
        {
            double dX = 0.0;

            dX = (dY - dY1) / ((dY2 - dY1) / (dX2 - dX1)) + dX1;

            return dX;
        }

        // y - y1 = (y2-y1)/(x2-x1)*(x - x1)
        public static double GetExtendPointY(double dX1, double dY1, double dX2, double dY2, double dX)
        {
            double dY = 0.0;

            dY = (dY2 - dY1) / (dX2 - dX1) * (dX - dX1) + dY1;

            return dY;
        }


        public static string Root_Dir
        {
            get
            {
                return AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        public static bool CheckFileExist(string fileName)
        {
            return File.Exists(fileName);
        }

        public static int GetEnumCount(Type e)
        {
            return Enum.GetNames(e).Length;
        }

        public static List<string> Get_Folder_Files(string strFolder, string strFileExtension = "rcp")
        {
            string strFind = String.Format("*.{0}", strFileExtension);
            List<string> lstFile_List = new List<string>();

            if (Directory.Exists(strFolder))
            {
                string[] strRecipeFiles = Directory.GetFiles(strFolder, strFind);
                foreach (string strFile in strRecipeFiles)
                {
                    string strFileName = strFile.Substring(strFolder.Length);
                    lstFile_List.Add(strFileName);
                }
            }

            return lstFile_List;
        }

        public static bool Delete_File(string strFile)
        {
            bool bRet = true;

            try
            {
                if (File.Exists(strFile))
                {
                    File.Delete(strFile);
                }
            }
            catch (System.Exception e)
            {
                bRet = false;
            }

            return bRet;
        }

        public static void ShowNotifyMsg(Form parentForm, string strMsg)
        {
            if (parentForm == null) return;

            m_NotifyMsgForm.ShowNotifyMessage(strMsg);
        }

        public static void ShowNotifyMsg(string strMsg)
        {
            m_NotifyMsgForm.ShowNotifyMessage(strMsg);
        }

        public static void ShowNotifyModalessMsg(string strMsg)
        {
            m_NotifyMsgModalessForm = new Show_Msg_ModalessForm();
            m_NotifyMsgModalessForm.ShowNotifyMessage(strMsg);
        }

        public static DialogResult ShowConfirmMsg(Form parentForm, string strMsg)
        {
            DialogResult nResult = DialogResult.No;

            nResult = m_ConfirmMsgForm.ShowConfirmMessage(strMsg);

            return nResult;
        }

        public static void ShowConfirmModalessMsg(string strMsg)
        {
            m_ConfirmDlgResultMsg = DialogResult.None;
            m_ConfirmMsgModalessForm = new Confirm_Msg_ModalessForm();
            m_ConfirmMsgModalessForm.ShowConfirmMessage(strMsg);
        }

        public static DialogResult ShowConfirmMsg2(string strHeadline, string strMsg, string strOk, string strCancel)
        {
            DialogResult nResult = DialogResult.No;

            m_ConfirmMsg2Form.StartPosition = FormStartPosition.CenterParent;
            nResult = m_ConfirmMsg2Form.ShowConfirmMessage(strHeadline, strMsg, strOk, strCancel);

            return nResult;
        }


        /// 그림파일오픈창을 로드후 해당 파일의 FullPath를 가져온다.        
        /// <returns>파일의 FullPath 파일이 없거나 선택을 안할경우 ""를 리턴</returns>
        public static string ShowFileOpenDialog(string title, string filename)
        {
            //파일오픈창 생성 및 설정
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = title;
            ofd.FileName = filename;
            ofd.Filter = "Learn-Parameter Source (*.txt, *.htm, *.html) | *.txt; *.htm; *.html; | 그림 파일 (*.jpg, *.gif, *.bmp) | *.jpg; *.gif; *.bmp; | 모든 파일 (*.*) | *.*";

            //파일 오픈창 로드
            DialogResult dr = ofd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                string fileName = ofd.SafeFileName; //File명과 확장자를 가지고 온다.                
                string fileFullName = ofd.FileName; //File경로와 File명을 모두 가지고 온다.                
                string filePath = fileFullName.Replace(fileName, "");   //File경로만 가지고 온다.                                
                return fileFullName;    //File경로 + 파일명 리턴
            }
            else if (dr == DialogResult.Cancel) //취소버튼 클릭시 또는 ESC키로 파일창을 종료 했을경우
            {
                return "";
            }

            return "";
        }

        public static string ShowFileSaveDialog(string title, string filename)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = title;
            sfd.FileName = filename;
            sfd.Filter = "DATA-File (*.txt, *.xls) | *.txt; *.xls; | 모든 파일 (*.*) | *.*";

            DialogResult dr = sfd.ShowDialog();
            if (dr == DialogResult.OK)
            {
                return sfd.FileName;
            }
            else if (dr == DialogResult.Cancel)
            {
                return "";
            }
            return "";
        }

        public static bool SetLogPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return true;
            if (!Directory.Exists(path)) return false;
            _logPath = path.TrimEnd('\\') + @"\";
            return true;
        }

        private static string FindPlatformRoot()
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                bool hasBin = Directory.Exists(Path.Combine(dir.FullName, "Bin"));
                bool hasLib = Directory.Exists(Path.Combine(dir.FullName, "Lib"));
                if (hasBin && hasLib)
                    return dir.FullName + @"\";
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException(
                $"Platform root not found above '{AppDomain.CurrentDomain.BaseDirectory}'. " +
                "Expected sibling folders 'Bin' and 'Lib'.");
        }
    }

    /*
     * Deep Copy하기
     * */
    public static class ObjectExtensions
    {
        public static T DeepCopy<T>(this T obj) where T : class
        {
            if (typeof(T).IsSerializable == false || typeof(ISerializable).IsAssignableFrom(typeof(T)))
            {
                return null;
            }

            using (var ms = new MemoryStream())
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(ms, obj);
                ms.Position = 0;

                return (T)formatter.Deserialize(ms);
            }
        }
    }

    public class ZSingletonProvider<T> where T : new()
    {
        //ZSingletonProvider() { }

        public static T Instance
        {
            get { return ZSingletonCreator.instance; }
        }

        class ZSingletonCreator
        {
            static ZSingletonCreator() { }

            internal static readonly T instance = new T();
        }
    }
}
