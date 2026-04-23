using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrimControl.Common
{
    class ZMaterialData
    {
        public enum MaterialUnit
        {
            Empty,
            Exist,
            Reserved,
            Process,
            Complete,
            Error,
            Abort
        }

        private int _materialType = 0;
        private string _materialID;
        //private int _portNo = 0;
        //private int _slotNo = 0;
        private string _lotid;
        private string _ppid;        

        public int MaterialType
        {
            get { return _materialType; }
            set { _materialType = value; }
        }

        public string MaterialID
        {
            get { return _materialID; }
            set { _materialID = value; }
        }

        //public int PortNo
        //{
        //    get { return _portNo; }
        //    set { _portNo = value; }
        //}

        //public int SlotNo
        //{
        //    get { return _slotNo; }
        //    set { _slotNo = value; }
        //}

        public string LotID
        {
            get { return _lotid; }
            set { _lotid = value; }
        }

        public string PPID
        {
            get { return _ppid; }
            set { _ppid = value; }
        }

        public void ResetData()
        {
            _materialID = "";
            _lotid = "";
            _ppid = "";
        }
    }
}
