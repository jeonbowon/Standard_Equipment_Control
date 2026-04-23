using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XCommonLib.Common;

namespace TrimControl.Common
{
    public class ZTeaching
    {
        private readonly XIniFile _ini = new XIniFile(TnbDefine.Teaching_Path);

        // Load Picker
        public double LdPicker_StandbyPosX { get; set; }
        public double LdPicker_InletPosX { get; set; }
        public double LdPicker_StagePosX { get; set; }


        // Unload Picker
        public double UldPicker_StaggePosX { get; set; }
        public double UldPicker_OutletPosX { get; set; }


        // Stage
        public double Stage_LoadX { get; set; }
        public double Stage_LoadY { get; set; }


        public void ReadFileData()
        {
            LdPicker_StandbyPosX = _ini.GetDouble("LD_PICKER", "STANDBY_POS", 0);
            LdPicker_InletPosX = _ini.GetDouble("LD_PICKER", "INLET_POS", 0);
            LdPicker_StagePosX = _ini.GetDouble("LD_PICKER", "STAGE_POS", 0);
        }

        public void WriteFileData_LoadPicker()
        {
            _ini.SetDouble("LD_PICKER", "STANDBY_POS", LdPicker_StandbyPosX);
            _ini.SetDouble("LD_PICKER", "INLET_POS", LdPicker_InletPosX);
            _ini.SetDouble("LD_PICKER", "STAGE_POS", LdPicker_StagePosX);
        }
    }
}
