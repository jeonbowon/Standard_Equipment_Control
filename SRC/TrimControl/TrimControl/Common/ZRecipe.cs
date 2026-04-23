using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using XCommonLib.Common;
using System.Runtime.Serialization.Formatters.Binary;

namespace TrimControl.Common
{
    [Serializable]
    public class ZRecipeData : ICloneable
    { 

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

    public class ZRecipe : ZSingletonProvider<ZRecipe>
    {
        private ZRecipeData m_zRecipeData = new ZRecipeData();
        //private ZRecipeData m_zRecipeData = null;

        public ZRecipeData zRecipeData
        {
            get { return m_zRecipeData; }
            set 
            { 
                m_zRecipeData = value; 
            }
        }
    }
}
