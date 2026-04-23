using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XCommonLib.Common;

namespace TrimControl.Common
{
    public class ZEquipmentUnit : XUnit
    {
        public enum MANUAL_CMD_ID
        {
            NONE = 0,
            SCANNER_CALIBRATION_MOVE,
            SCANNER_WARM_UP,
            VISION_CHANGE_RECIPE,
        }

        private MANUAL_CMD_ID m_nManual_CmdID = MANUAL_CMD_ID.NONE;

        public MANUAL_CMD_ID Manual_CmdID
        {
            get { return m_nManual_CmdID; }
            set { m_nManual_CmdID = value; }
        }

        public void ResetManualCmdID()
        {
            m_nManual_CmdID = MANUAL_CMD_ID.NONE;
        }

        public bool CanSetManualCmdID()
        {
            bool bRet = false;

            if (m_nManual_CmdID == MANUAL_CMD_ID.NONE)
            {
                bRet = true;
            }
            return bRet;
        }

        public bool SetManualCmdID(MANUAL_CMD_ID nID)
        {
            bool bRet = false;

            if (m_nManual_CmdID == MANUAL_CMD_ID.NONE)
            {
                m_nManual_CmdID = nID;
                bRet = true;
            }

            return bRet;
        }
    }
}
