using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XCommonLib.Common
{
    public class XTraceItem
    {
        private string m_strLocalTime;
        private string m_strSendCmd;
        private string m_strReceiveCmd;

        public string LocalTime
        {
            get { return m_strLocalTime; }
            set { m_strLocalTime = value; }
        }

        public string SendCmd
        {
            get { return m_strSendCmd; }
            set { m_strSendCmd = value; }
        }

        public string ReceiveCmd
        {
            get { return m_strReceiveCmd; }
            set { m_strReceiveCmd = value; }
        }

        public void Reset()
        {
            m_strLocalTime = "";
            m_strSendCmd = "";
            m_strReceiveCmd = "";
        }
    }

    public class ZPortInfo
    {
        private string m_strPortName;
        private string m_strModel;
        private string m_strStatus;

        public string PortName
        {
            get { return m_strPortName; }
            set { m_strPortName = value; }
        }

        public string Model
        {
            get { return m_strModel; }
            set { m_strModel = value; }
        }

        public string Status
        {
            get { return m_strStatus; }
            set { m_strStatus = value; }
        }

        public void Reset()
        {
            m_strPortName = "";
            m_strModel = "";
            m_strStatus = "";
        }

        public bool IsSame(ZPortInfo info)
        {
            if (this.PortName != info.PortName) return false;
            else if (this.Model != info.Model) return false;
            else if (this.Status != info.Status) return false;

            return true;
        }
    }

    public class PortInfoDataCompare : IEqualityComparer<ZPortInfo>
    {
        public bool Equals(ZPortInfo a, ZPortInfo b)
        {
            if (a.PortName == b.PortName
                && a.Model == b.Model
                && a.Status == b.Status)
                return true;
            else
                return false;
        }

        public int GetHashCode(ZPortInfo info)
        {
            return info.Model.GetHashCode();
        }
    }
}
