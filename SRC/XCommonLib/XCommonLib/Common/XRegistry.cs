using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace XCommonLib.Common
{
    public class XRegistry
    {
        RegistryKey hkSoftware = null;
        RegistryKey hkEquipment = null;
        RegistryKey hkUnit = null;

        public bool Open(string strEquipment, string strUnit)
        {
            bool bRet = true;

            try
            {
                hkSoftware = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\ND_Filter", true);
                if (hkSoftware != null)
                {
                    hkEquipment = hkSoftware.OpenSubKey(strEquipment, true);
                    if (hkEquipment != null)
                    {
                        hkUnit = hkEquipment.OpenSubKey(strUnit, true);
                        if (hkUnit == null)
                        {
                            hkUnit = hkEquipment.CreateSubKey(strUnit);
                            if (hkUnit == null)
                            {
                                bRet = false;
                            }
                        }
                    }
                    else
                    {
                        hkEquipment = hkSoftware.CreateSubKey(strEquipment);
                        if (hkEquipment != null)
                        {
                            hkUnit = hkEquipment.CreateSubKey(strUnit);
                            if (hkUnit == null)
                            {
                                bRet = false;
                            }
                        }
                    }
                }
                else
                {
                    bRet = false;
                }
            }
            catch (System.Exception e)
            {
                bRet = false;
            }

            return bRet;
        }

        public void Close()
        {
            hkUnit.Close();
            hkEquipment.Close();
            hkSoftware.Close();
        }

        public bool SaveCellData(XCellData zCellData)
        {
            bool bRet = false;

            try
            {
                hkUnit.SetValue("SlotNo", zCellData.SlotNo);
                hkUnit.SetValue("LotID", zCellData.LotID);
                hkUnit.SetValue("RecipeID", zCellData.RecipeID);
                hkUnit.SetValue("CellID", zCellData.CellID);
                hkUnit.SetValue("ProcStatus", zCellData.ProcStatus);
            }
            catch (System.Exception e)
            {
                bRet = false;
            }

            return bRet;
        }

        public bool LoadCellData(XCellData zCellData)
        {
            bool bRet = false;
            object obj = null;

            try
            {
                obj = hkUnit.GetValue("SlotNo");
                if (obj == null)
                {
                    zCellData.SlotNo = -1;
                }
                else
                {
                    zCellData.SlotNo = Convert.ToInt32(obj);
                }

                obj = hkUnit.GetValue("LotID");
                if (obj == null)
                {
                    zCellData.LotID = String.Empty;
                }
                else
                {
                    zCellData.LotID = Convert.ToString(obj);
                }

                obj = hkUnit.GetValue("RecipeID");
                if (obj == null)
                {
                    zCellData.RecipeID = String.Empty;
                }
                else
                {
                    zCellData.RecipeID = Convert.ToString(obj);
                }

                obj = hkUnit.GetValue("CellID");
                if (obj == null)
                {
                    zCellData.CellID = String.Empty;
                }
                else
                {
                    zCellData.CellID = Convert.ToString(obj);
                }

                obj = hkUnit.GetValue("ProcStatus");
                if (obj == null)
                {
                    zCellData.ProcStatus = PROC_STATUS.NONE;
                }
                else
                {
                    zCellData.ProcStatus = (PROC_STATUS)Convert.ToInt32(obj);
                }
            }
            catch (System.Exception e)
            {
                bRet = false;
            }

            return bRet;
        }
    }
}
