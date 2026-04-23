using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XCommonLib.Common;

namespace XCommonLib.Drivers
{
    public class XAjinDIOItem
    {
        public int Index { get; set; }
        public int ModuleIndex { get; set; }        // Ajin의 "모듈 번호" (AXD에서 쓰는 lModuleNo)
        public int ModuleSubIndex { get; set; }     // 채널/비트 offset (0-based)
        public string LabelName { get; set; }
        public string Name { get; set; }
        public InOutType InOutType { get; set; }
        public ContactType ContactType { get; set; }
        public bool On { get; private set; }
        public Func<int, bool> CheckOnInterlockPass { get; set; }
        public Func<int, bool> CheckOffInterlockPass { get; set; }

        public XAjinDIOItem(int index) { Index = index; }
        public bool ReadBit()
        {
            if (XCommon.Simulation_Ajin) return false;

            uint v = 0;
            uint rc;

            if (InOutType == InOutType.Input)
                rc = CAXD.AxdiReadInportBit((int)ModuleIndex, (int)ModuleSubIndex, ref v);  // 입력 비트 읽기
            else
                rc = CAXD.AxdoReadOutportBit((int)ModuleIndex, (int)ModuleSubIndex, ref v); // 출력 비트 읽기

            if (rc != 0) // AXT_RT_SUCCESS == 0
                throw new InvalidOperationException($"AXD Read failed (mod:{ModuleIndex}, off:{ModuleSubIndex}, rc:0x{rc:X})");

            bool high = (v == 1);
            return (ContactType == ContactType.NormalOpen) ? high : !high;
        }

        public void WriteBit(bool on)
        {
            if (XCommon.Simulation_Ajin) return;

            if (InOutType == InOutType.Input)
                return; // 입력 채널은 쓰기 불가

            if (on)
            {
                if (CheckOnInterlockPass != null && !CheckOnInterlockPass(Index))
                    return;
            }
            else
            {
                if (CheckOffInterlockPass != null && !CheckOffInterlockPass(Index))
                    return;
            }

            // 접점 타입(NC)은 논리와 물리의 위상이 반대이므로 실제 출력값 뒤집기
            bool physicalHigh = (ContactType == ContactType.NormalOpen) ? on : !on;
            uint uValue = physicalHigh ? 1u : 0u;

            uint rc = CAXD.AxdoWriteOutportBit(ModuleIndex, ModuleSubIndex, uValue); // 출력 비트 쓰기
            if (rc != 0)
                throw new InvalidOperationException($"AXD Write failed (mod:{ModuleIndex}, off:{ModuleSubIndex}, rc:0x{rc:X})");

            On = on;    // 캐시 갱신
        }
    }
}
