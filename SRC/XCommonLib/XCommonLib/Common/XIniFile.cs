using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace XCommonLib.Common
{
    public class XIniFile
    {
        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        static extern int GetPrivateProfileString(string section, string key, string defaultValue, StringBuilder result, int size, string AxisTeachingFileName);
        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        static extern int WritePrivateProfileString(string section, string key, string value, string AxisTeachingFileName);

        private int m_nCapacity = 512;
        public string m_strIniFileFullPath = null;
        public XIniFile(string strFullPath)
        {
            m_strIniFileFullPath = strFullPath;
        }

        public string GetString(string section, string key, string defaultValue)
        {
            StringBuilder result = new StringBuilder(1024);

            int iRet = GetPrivateProfileString(section, key, defaultValue, result, 1024, m_strIniFileFullPath);

            return result.ToString();
        }
        public string GetString(string section, string key, string defaultValue, string filePath)
        {
            StringBuilder result = new StringBuilder(1024);

            int iRet = GetPrivateProfileString(section, key, defaultValue, result, 1024, filePath);

            return result.ToString();
        }


        public int SetString(string section, string key, string value)
        {
            return WritePrivateProfileString(section, key, value, m_strIniFileFullPath); ;
        }
        public int SetString(string section, string key, string value, string filePath)
        {
            return WritePrivateProfileString(section, key, value, filePath); ;
        }


        public int GetInt(string section, string key, int defaultValue = 0)
        {
            StringBuilder result = new StringBuilder(1024);
            string strValue = defaultValue.ToString();

            int iRet = GetPrivateProfileString(section, key, strValue, result, 1024, m_strIniFileFullPath);

            return Convert.ToInt32(result.ToString());
        }
        public int GetInt(string section, string key, int defaultValue, string filePath)
        {
            StringBuilder result = new StringBuilder(1024);
            string strValue = defaultValue.ToString();

            int iRet = GetPrivateProfileString(section, key, strValue, result, 1024, filePath);

            return Convert.ToInt32(result.ToString());
        }

        public bool GetBool(string section, string key, bool defaultValue = false)
        {
            StringBuilder result = new StringBuilder(1024);
            string strValue = defaultValue.ToString();

            int iRet = GetPrivateProfileString(section, key, strValue, result, 1024, m_strIniFileFullPath);

            return Convert.ToBoolean(result.ToString());
        }
        public bool GetBool(string section, string key, bool defaultValue, string filePath)
        {
            StringBuilder result = new StringBuilder(1024);
            string strValue = defaultValue.ToString();

            int iRet = GetPrivateProfileString(section, key, strValue, result, 1024, filePath);

            return Convert.ToBoolean(result.ToString());
        }

        public int SetBool(string section, string key, bool bValue)
        {
            string strValue = bValue.ToString();
            return WritePrivateProfileString(section, key, strValue, m_strIniFileFullPath);
        }
        public int SetBool(string section, string key, bool bValue, string filePath)
        {
            string strValue = bValue.ToString();
            return WritePrivateProfileString(section, key, strValue, filePath);
        }


        public int SetInt(string section, string key, int iValue)
        {
            string strValue = iValue.ToString();
            return WritePrivateProfileString(section, key, strValue, m_strIniFileFullPath);
        }
        public int SetInt(string section, string key, int iValue, string filePath)
        {
            string strValue = iValue.ToString();
            return WritePrivateProfileString(section, key, strValue, filePath);
        }


        public double GetDouble(string section, string key, double defaultValue = 0.0)
        {
            StringBuilder result = new StringBuilder(1024);
            string strValue = defaultValue.ToString();

            int iRet = GetPrivateProfileString(section, key, strValue, result, 1024, m_strIniFileFullPath);

            return Convert.ToDouble(result.ToString());
        }
        public double GetDouble(string section, string key, double defaultValue, string filePath)
        {
            StringBuilder result = new StringBuilder(1024);
            string strValue = defaultValue.ToString();

            int iRet = GetPrivateProfileString(section, key, strValue, result, 1024, filePath);

            return Convert.ToDouble(result.ToString());
        }

        public double SetDouble(string section, string key, double fValue)
        {
            string strValue = fValue.ToString();
            return WritePrivateProfileString(section, key, strValue, m_strIniFileFullPath);
        }
        public double SetDouble(string section, string key, double fValue, string filePath)
        {
            string strValue = fValue.ToString();
            return WritePrivateProfileString(section, key, strValue, filePath);
        }

        /// <summary>
        //ZIniLib.GetAppString("B9_CIM", "GLASS_EXIST", "false");
        //첫번째 인자는 경로 폴더, 두번째 인자는 이름, 세번째는 입력 값
        /// </summary>
        public string GetAppString(string strName, string key, string defaultValue)
        {
            string strPath = "Software" + "\\" + strName;

            string result = "";

            RegistryKey regKey = null;

            try
            {
                regKey = Registry.CurrentUser.OpenSubKey(strPath, true);

                if (regKey == null)
                {
                    regKey = Registry.CurrentUser.CreateSubKey(strPath);
                }

                result = (string)regKey.GetValue(key, defaultValue);
            }
            catch (Exception ex)
            {

            }

            return result;
        }
        public void SetAppString(string strName, string key, string value)
        {
            string strPath = "Software" + "\\" + strName;

            RegistryKey regKey = null;

            try
            {
                regKey = Registry.CurrentUser.OpenSubKey(strPath, true);

                if (regKey == null)
                {
                    regKey = Registry.CurrentUser.CreateSubKey(strPath);
                }

                regKey.SetValue(key, value);
            }
            catch (Exception ex)
            {

            }

            regKey.Close();
        }

        public string[] ReadSections()
        {
            // first line will not recognize if ini file is saved in UTF-8 with BOM 
            while (true)
            {
                StringBuilder temp = new StringBuilder(m_nCapacity);
                int size = GetPrivateProfileString(null, null, "", temp, m_nCapacity, m_strIniFileFullPath);

                if (size == 0)
                {
                    return null;
                }

                if (size < m_nCapacity - 2)
                {
                    string result = temp.ToString(0, size - 1);
                    string[] sections = result.Split(new char[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
                    return sections;
                }

                m_nCapacity = m_nCapacity * 2;
            }
        }


        public string[] ReadKeys(string section, string filePath)
        {
            // first line will not recognize if ini file is saved in UTF-8 with BOM 
            while (true)
            {
                StringBuilder temp = new StringBuilder(m_nCapacity);
                int size = GetPrivateProfileString(section, null, "", temp, m_nCapacity, filePath);

                if (size == 0)
                {
                    return null;
                }

                if (size < m_nCapacity - 2)
                {
                    string result = temp.ToString();
                    string[] keys = result.Split(new char[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
                    return keys;
                }

                m_nCapacity = m_nCapacity * 2;
            }
        }
    }
}
