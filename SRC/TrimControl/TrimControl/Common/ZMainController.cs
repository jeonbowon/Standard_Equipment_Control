using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XCommonLib.Common;
using XCommonLib.Drivers;
using System.IO.Ports;
using System.Windows.Forms;
using System.Threading;

namespace TrimControl.Common
{
    class ZMainController : ZSingletonProvider<ZMainController>
    {
        private XAjinMotionQI _motion = null;
        private XAjinDIO _dio = null;

        public XAjinMotionQI xMotion => _motion;
        public XAjinDIO xDio => _dio;

        public bool Initialize(IntPtr handle)
        {
            try
            {
                bool ret = true;

                _dio = new XAjinDIO();

                //SetAmpOn(); // Ajin 모션 스캔 전에 AMP On
                _motion = new XAjinMotionQI(handle, 0);

                return ret;
            } 
            catch(Exception ex) 
            {                
                MessageBox.Show($"Initialize() failed: {ex.Message}");
                return false;
            }
        }
    }
}
