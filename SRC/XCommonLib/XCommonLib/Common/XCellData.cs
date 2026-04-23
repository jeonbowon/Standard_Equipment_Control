using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace XCommonLib.Common
{
    [Serializable]
    public class XCellData : ICloneable
    {
        private int m_nSlotNo = 0;
        private string m_strLotID = String.Empty;
        private string m_strRecipeID = String.Empty;
        private string m_strCellID = String.Empty;
        private bool m_bSkipProc = false;

        private PROC_STATUS m_nProcStatus = PROC_STATUS.NONE;

        public PROC_STATUS ProcStatus
        {
            get { return m_nProcStatus; }
            set { m_nProcStatus = value; }
        }

        public bool SkipProc
        {
            get { return m_bSkipProc; }
            set { m_bSkipProc = value; }
        }

        public int SlotNo
        {
            get { return m_nSlotNo; }
            set { m_nSlotNo = value; }
        }

        public string LotID
        {
            get { return m_strLotID; }
            set { m_strLotID = value; }
        }

        public string RecipeID
        {
            get { return m_strRecipeID; }
            set { m_strRecipeID = value; }
        }

        public string CellID
        {
            get { return m_strCellID; }
            set { m_strCellID = value; }
        }

        public void Reset()
        {
            ProcStatus = PROC_STATUS.NONE;
            SlotNo = 0;
            LotID = string.Empty;
            RecipeID = string.Empty;
            CellID = string.Empty;
            m_bSkipProc = false;
        }

        public object Clone()
        {
            MemoryStream ms = new MemoryStream();
            BinaryFormatter bf = new BinaryFormatter();

            bf.Serialize(ms, this);

            ms.Position = 0;

            object obj = bf.Deserialize(ms);

            ms.Close();

            return obj;
        }
    }
}
