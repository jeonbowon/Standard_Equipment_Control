using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace TrimControl.Common
{
    [Serializable]
    public class ZRecipeProcessLine : ICloneable
    {
        // Axis Z
        private double m_dLineProcZ = 0.0;
        // Laser Attenuator
        private float m_fLineProcAtt = 0;

        public double dLineProcZ
        {
            get { return m_dLineProcZ; }
            set { m_dLineProcZ = value; }
        }

        public float fLineProcAtt
        {
            get { return m_fLineProcAtt; }
            set { m_fLineProcAtt = value; }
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
