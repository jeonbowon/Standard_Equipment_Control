using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent; // ConcurrentQueue
using XCommonLib.Common;
using XCommonLib.Drivers;

namespace TrimControl.Common
{
    public class ZMainData : ZSingletonProvider<ZMainData>
    {
        #region Private Variables
        private ZEquipmentUnit _equipment = new ZEquipmentUnit();
        private UnitLoadPicker _unitLoadPicker = new UnitLoadPicker();
        private UnitPreLoadPicker _unitPreLoadPicker = new UnitPreLoadPicker();
        private List<XUnit> _unitList = new List<XUnit>();
        #endregion

        #region Function
        public ZEquipmentUnit zEquipment
        {
            get { return _equipment; }
        }
        public UnitLoadPicker LoadPicker
        {
            get { return _unitLoadPicker; }
        }
        public UnitPreLoadPicker PreLoadPicker
        {
            get { return _unitPreLoadPicker; }
        }
        public ZMainData()
        {
            _Initialize();
        }

        public void _Initialize()
        {
            _equipment.Name = "Equipment";
            _unitList.Add(_equipment);

            _unitLoadPicker.Name = "LdCellPicker";
            _unitList.Add(_unitLoadPicker);
        }

        public XUnit GetSubUnit(TnbDefine.ZSUB_UNIT_ID nID)
        {
            return _unitList[(int)nID];
        }
        #endregion
    }

}
