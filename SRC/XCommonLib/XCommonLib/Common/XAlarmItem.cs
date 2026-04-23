using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace XCommonLib.Common
{
    public class XAlarmItem : ICloneable
    {
        public bool Use { get; set; } = false;
        public string Name { get; set; } = "Alarm";
        public int Code { get; set; } = 0;  // ZAlarmItem의 ID
        public string Level { get; set; } = "L";
        public string Unit { get; set; } = string.Empty;
        public string Define { get; set; } = string.Empty;
        public string Message { get; set; } = "Alarm Message";
        public string Solution { get; set; } = "Alarm Solution";
        
        public void Reset()
        {
            Code = 0;   // ID            
            Level = string.Empty;
            Unit = string.Empty;
            Define = string.Empty;
            Message = string.Empty;
            Solution = string.Empty;
                        
            Use = false;
            Name = "Alarm";
        }
        public object Clone()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(ms, this);
                ms.Position = 0;
                return (XAlarmItem)formatter.Deserialize(ms);
            }
        }
    }   
    
}
