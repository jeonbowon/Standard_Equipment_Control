using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace XCommonLib.Common
{
    public class XXml_Serialize
    {
        private Stream m_xmlOpenStream = null;

        public int SaveXML(string strPath, object obj)
        {
            int nRet = 1;
            FileStream xmlFileStream = null;

            try
            {
                xmlFileStream = new FileStream(strPath, FileMode.Create, FileAccess.Write, FileShare.Read);
                XmlSerializer sr = new XmlSerializer(obj.GetType());
                sr.Serialize(xmlFileStream, obj);
                xmlFileStream.Close();
            }
            catch (Exception e)
            {
                if (xmlFileStream != null)
                {
                    xmlFileStream.Close();
                }
                MessageBox.Show(e.ToString());
                nRet = -1;
            }
            return nRet;
        }

        /// <summary>
        /// After calling OpenXML, you must call CloseXML()
        /// </summary>
        /// <param name="strPath"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        public int LoadXML(string strPath, Type t, ref object obj)
        {
            int nRet = 1;

            try
            {
                m_xmlOpenStream = new FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                XmlSerializer sr = new XmlSerializer(t);

                obj = sr.Deserialize(m_xmlOpenStream);
                m_xmlOpenStream.Close();
            }
            catch (Exception e)
            {
                if (m_xmlOpenStream != null)
                {
                    m_xmlOpenStream.Close();
                }
                MessageBox.Show(e.ToString());
                nRet = -1;
            }
            return nRet;
        }
    }
}
