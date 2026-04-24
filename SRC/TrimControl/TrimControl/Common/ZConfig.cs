using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using XCommonLib.Common;

namespace TrimControl.Common
{
    public class ZConfig : ZSingletonProvider<ZConfig>
    {
        private ZSystem _system = new ZSystem();
        private ZDrivers _drivers = new ZDrivers();
        private ZTeaching _teaching = new ZTeaching();

        public ZConfig()
        {            
            // Heater
            ZDriverItem zHeater = new ZDriverItem("HEATER", "RS232"); 
            _drivers.AddDriver(zHeater);

            // Vision SW
            ZDriverItem zVisionSW = new ZDriverItem("VISION_SW", "TCP/IP");
            _drivers.AddDriver(zVisionSW);   
        }

        public ZSystem System
        {
            get { return _system; }
        }
        public ZDrivers Drivers
        {
            get { return _drivers; }
        }

        public ZTeaching Teaching
        {
            get { return _teaching; }
        }

        public void Save()
        {
            _system.Save();
            _drivers.Save();
        }
        public void Read()
        {
            _system.Read();
            _drivers.Read();
        }
    }

    public class ZSystem
    {
        public string LogPath { get; set; }
        public int LogDeletePeriods { get; set; }
        public int PmPassword { get; set; }
        public int LanguageType { get; set; }
        public int[] DelayTimes { get; set; } = new int[5];

        public bool UsePadVac { get; set; } = false;
        public bool UseHoleVac { get; set; } = false;
        public bool UseLargeVac { get; set; } = false;

        public void Save()
        {            
            XIniFile ini = new XIniFile(TnbDefine.Config_Path);
                        
            ini.SetString("SYSTEM", "LOG_PATH",            LogPath ?? string.Empty);
            ini.SetInt("SYSTEM",    "LOG_DELETE_PERIODS", LogDeletePeriods);
            ini.SetInt("SYSTEM", "LANGUAGE", LanguageType);
            for (int i = 0; i < DelayTimes.Length; i++)
            {
                ini.SetInt("SYSTEM", $"DELAY_TIME_{i + 1}", DelayTimes[i]);
            }
        }

        public void Read()
        {
            var ini = new XIniFile(TnbDefine.Config_Path);
                        
            LogPath          = ini.GetString("SYSTEM", "LOG_PATH",            LogPath ?? string.Empty);
            LogDeletePeriods = ini.GetInt("SYSTEM",    "LOG_DELETE_PERIODS", LogDeletePeriods);
            PmPassword          = ini.GetInt("SYSTEM", "PM_PASSWORD", PmPassword);
            LanguageType        = ini.GetInt("SYSTEM", "LANGUAGE", LanguageType);
            for (int i = 0; i < DelayTimes.Length; i++)
            {
                DelayTimes[i] = ini.GetInt("SYSTEM", $"DELAY_TIME_{i + 1}", DelayTimes[i]);
            }
        }
    }

    public class ZDrivers
    {
        // Laser
        private List<ZDriverItem> _items = new List<ZDriverItem>();
        
        public double ScannerOffsetX { get; set; }
        public double ScannerOffsetY { get; set; }

        public ZDrivers()
        {
            //// Laser 
            //ZDriverItem zLaserItem = new ZDriverItem("LASER", "TCP/IP");
            //m_Items.Add(zLaserItem);

            //// Triger
            //ZDriverItem zTriggerItem = new ZDriverItem("TRIGGER", "TCP/IP");
            //m_Items.Add(zTriggerItem);

            //// Powermeter
            //ZDriverItem zPowermeterItem = new ZDriverItem("POWERMETER", "RS232");
            //m_Items.Add(zPowermeterItem);
        }

        public List<ZDriverItem> Items => _items;

        public ZDriverItem this[int index]
        {
            get
            {
                return _items.Count > 0 ? _items[index] : null;
            }
        }

        public void AddDriver(ZDriverItem zDriverItem)
        {
            _items.Add(zDriverItem);
        }

        public void Save()
        {
            string path = TnbDefine.Config_Path;
            XIniFile zIniFile = new XIniFile(path);

            zIniFile.SetDouble("SCANNER", "OFFSET_X", this.ScannerOffsetX);
            zIniFile.SetDouble("SCANNER", "OFFSET_Y", this.ScannerOffsetY);


            foreach (ZDriverItem item in _items)
            {
                zIniFile.SetString(item.Name, "INTERFACE_TYPE", item.InterfaceType);

                if (item.InterfaceType == "TCP/IP")
                {
                    zIniFile.SetString(item.Name, "IP", item.IP);
                    zIniFile.SetInt(item.Name, "PortNo", item.PortNo);
                }
                else if (item.InterfaceType == "RS232")
                {
                    zIniFile.SetString(item.Name, "COMPORT", item.ComPort);
                    zIniFile.SetInt(item.Name, "BaudRate", item.Baudrate);
                    zIniFile.SetInt(item.Name, "StopBits", (int)item.StopBits);
                    zIniFile.SetInt(item.Name, "PaityBit", (int)item.ParityBit);
                    zIniFile.SetInt(item.Name, "DataBits", (int)item.DataBits);
                }
            }
        }

        public void Read()
        {
            var zIniFile = new XIniFile(TnbDefine.Config_Path);

            this.ScannerOffsetX = zIniFile.GetDouble("SCANNER", "OFFSET_X", this.ScannerOffsetX);
            this.ScannerOffsetY = zIniFile.GetDouble("SCANNER", "OFFSET_Y", this.ScannerOffsetY);


            int nDriverCount = (int)TnbDefine.DRIVER_INDEX.DRIVER_MAX;
            for (int i = 0; i < nDriverCount; i++)
            {
                string strType = zIniFile.GetString(ZConfig.Instance.Drivers[i].Name, "INTERFACE_TYPE", "TCP/IP");

                if (strType == "TCP/IP")
                {
                    ZConfig.Instance.Drivers[i].IP = zIniFile.GetString(ZConfig.Instance.Drivers[i].Name, "IP", "127.0.0.1");
                    ZConfig.Instance.Drivers[i].PortNo = zIniFile.GetInt(ZConfig.Instance.Drivers[i].Name, "PortNo", 1000);
                }
                else if (strType == "RS232")
                {
                    ZConfig.Instance.Drivers[i].ComPort = zIniFile.GetString(ZConfig.Instance.Drivers[i].Name, "COMPORT", "COM1");
                    ZConfig.Instance.Drivers[i].Baudrate = zIniFile.GetInt(ZConfig.Instance.Drivers[i].Name, "BaudRate", 9600);
                    ZConfig.Instance.Drivers[i].StopBits = (StopBits)zIniFile.GetInt(ZConfig.Instance.Drivers[i].Name, "StopBits", 0);
                    ZConfig.Instance.Drivers[i].ParityBit = (Parity)zIniFile.GetInt(ZConfig.Instance.Drivers[i].Name, "PaityBit", 0);
                    ZConfig.Instance.Drivers[i].DataBits = zIniFile.SetInt(ZConfig.Instance.Drivers[i].Name, "DataBits", 8);
                }
            }
        }
    }

    public class ZDriverItem
    {
        public string Name { get; set; }
        public string InterfaceType { get; set; } // "TCP/IP" | "RS232"

        // TCP/IP
        public string IP { get; set; }
        public int PortNo { get; set; }

        // RS232
        public string ComPort { get; set; }
        public int Baudrate { get; set; }
        public StopBits StopBits { get; set; }
        public Parity ParityBit { get; set; }
        public int DataBits { get; set; }

        public bool IsTcpIp => string.Equals(InterfaceType, "TCP/IP", StringComparison.OrdinalIgnoreCase);  // 사용 : if (item.IsTcpIp)
        public bool IsRs232 => string.Equals(InterfaceType, "RS232", StringComparison.OrdinalIgnoreCase);   // 사용 : if (item.IsRs232)


        public ZDriverItem(string name, string interfaceType)
        {
            Name = name;
            InterfaceType = interfaceType;
                        
            IP = "127.0.0.1";
            PortNo = 1000;

            ComPort = "COM1";
            Baudrate = 9600;
            StopBits = StopBits.One;
            ParityBit = Parity.None;
            DataBits = 8;
        }               
    }

}
