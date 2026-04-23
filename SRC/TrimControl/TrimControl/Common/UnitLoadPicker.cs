using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XCommonLib.Common;

namespace TrimControl.Common
{
    public class UnitLoadPicker : XUnit
    {
        public enum TO_UNIT
        {
            To_Shuttlt = 0,
            //To_PreAlign,
            //To_CuttingStage,
        }

        public enum MANUAL_CMD_ID
        {
            None,
            //Side_Align,
            //TrayZ_Align,
            //GetCellFromInPort_1,
            //GetCellFromInPort_2,
            //PutCellToPreAlign,
            //GetCellFromPreAlign,
            //PutCellToCuttingStage,
            //GetCellToCuttingStage,
        }
         
        public UnitLoadPicker()
        {
        }

        private MANUAL_CMD_ID _manualCmdID = MANUAL_CMD_ID.None;
        private int _getCellIndex = 0;

        public int GetCellIndex
        {
            get { return _getCellIndex; }
            set { _getCellIndex = value; }
        }

        public MANUAL_CMD_ID Manual_CmdID
        {
            get { return _manualCmdID; }
            set { _manualCmdID = value; }
        }
    }
}
