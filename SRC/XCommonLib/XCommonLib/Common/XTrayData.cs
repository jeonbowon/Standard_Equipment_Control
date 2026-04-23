using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace XCommonLib.Common
{
    [Serializable]
    public class XTrayData : ICloneable
    {
        #region Variables
        private string m_strLotID = String.Empty;
        private string m_strRecipeID = String.Empty;
        private PROC_STATUS m_nPorcStatus = PROC_STATUS.NONE;
        private int m_nSlotNo = 0;
        private XCellData[] m_zCellData = null;

        public const int MAX_CELL_COUNT = 2;
        #endregion

        public XTrayData()
        {
            m_zCellData = new XCellData[MAX_CELL_COUNT];
            for (int i = 0; i < MAX_CELL_COUNT; i++)
            {
                m_zCellData[i] = new XCellData();
            }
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

        public PROC_STATUS ProcStatus
        {
            get { return m_nPorcStatus; }
            set { m_nPorcStatus = value; }
        }

        public void SetCellData(int nIndex, XCellData zCellData)
        {
            m_zCellData[nIndex] = zCellData.DeepCopy();
            //m_zCellData[nIndex].CellID = zCellData.CellID;
            //m_zCellData[nIndex].LotID = zCellData.LotID;
            //m_zCellData[nIndex].RecipeID = zCellData.RecipeID;
            //m_zCellData[nIndex].SlotNo = zCellData.SlotNo;
        }

        public XCellData GetCellData(int nIndex)
        {
            if (nIndex < 0 || nIndex > 1)
                return null;

            return m_zCellData[nIndex];
        }

        public void Reset()
        {
            for (int i = 0; i < MAX_CELL_COUNT; i++)
            {
                GetCellData(i).Reset();
            }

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
