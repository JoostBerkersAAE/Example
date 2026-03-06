// Aangepast door: JBER
// Datum: 06/03/2026
// Wijziging: Omgezet naar C# met dummy data voor testing zonder echte Okuma machine verbinding
// Alle methoden retourneren nu dummy waardes en ConnectData is altijd succesvol

using System;
using System.Diagnostics;

namespace MacManTest
{
    public class ClassOspApi
    {
        public enum NCTYPE
        {
            TYPE_LATHE = 0,
            TYPE_MC = 1,
            TYPE_GRINDER = 2
        }

        private bool m_connected;
        private bool m_commandConnected;
        private NCTYPE m_NcType;
        private Random m_random;

        public string Result { get; set; }
        public string ErrMsg { get; set; }
        public int ErrData { get; set; }
        public string ErrStr { get; set; }

        public string MethodLog { get; set; }

        public ClassOspApi()
        {
            Debug.WriteLine("ClassOspApi.New() - DUMMY MODE");
            m_random = new Random();
        }

        ~ClassOspApi()
        {
            DisconnectData();
        }

        public void ConnectData(string Remote, NCTYPE NcType, bool UseRemoteAPI)
        {
            string ProgId;

            m_NcType = NcType;

            DisconnectData();
            if (UseRemoteAPI)
            {
                if (m_NcType == NCTYPE.TYPE_MC)
                    ProgId = "RXOSPAPI.DATAM";
                else if (m_NcType == NCTYPE.TYPE_LATHE)
                    ProgId = "RXOSPAPI.DATAL";
                else
                    ProgId = "Rxobj";
            }
            else
            {
                Remote = "";
                if (m_NcType == NCTYPE.TYPE_MC)
                    ProgId = "NCDatM.OSPDatM";
                else if (m_NcType == NCTYPE.TYPE_LATHE)
                    ProgId = "NCDATL.OSPDatL";
                else
                    ProgId = "NCDatG.OSPDatG";
            }

            MethodLog = "CreateObject(" + ProgId + "," + Remote + ") - DUMMY CONNECTION";
            m_connected = true;
            Debug.WriteLine("DUMMY: Connected successfully");
        }

        public void DisconnectData()
        {
            if (m_connected)
            {
                m_connected = false;
                Debug.WriteLine("DUMMY: Disconnected");
            }
        }

        public void DisconnectCommand()
        {
            if (m_commandConnected)
            {
                m_commandConnected = false;
                Debug.WriteLine("DUMMY: Command disconnected");
            }
        }

        private void ClearError()
        {
            Result = "0";
            ErrMsg = "";
            ErrData = 0;
            ErrStr = "";
        }

        private string GenerateDummyStringValue(short subsystem, int majorIndex)
        {
            switch (majorIndex)
            {
                case 5035:
                case 5010:
                    return "O1234";
                    
                case 5003:
                    return "No active alarms";
                    
                case 5014:
                    return "N0100";
                    
                case 5916:
                    return "OKUMA-MC P300 12345";
                    
                case 5001:
                    return "DRILL-10";
                    
                default:
                    double numericValue = GenerateDummyValue(subsystem, majorIndex);
                    return numericValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        private double GenerateDummyValue(short subsystem, int majorIndex)
        {
            switch (majorIndex)
            {
                case 2092:
                    return 100.0;
                    
                case 3027:
                    return 3600.0 + m_random.Next(0, 86400);
                    
                case 3058:
                    return 36000.0 + m_random.Next(0, 50000);
                    
                case 2007:
                    return 1500.0 + m_random.Next(-200, 200);
                    
                case 2014:
                    return 45.0 + m_random.Next(-10, 30);
                    
                case 3004:
                    return 125.5 + (m_random.NextDouble() * 50.0 - 25.0);
                    
                case 2018:
                    return 100.0;
                    
                case 3001:
                    return m_random.Next(0, 100);
                    
                case 3002:
                    return m_random.Next(50, 150);
                    
                case 3003:
                    return m_random.Next(100, 500);
                    
                default:
                    return m_random.NextDouble() * 1000.0;
            }
        }

        private void SetMethodLog(string Method, short ss, int maj, int scr, int min, short sty, string value = "")
        {
            MethodLog = Method + "(" + ss.ToString() + "," + maj.ToString() + "," + scr.ToString() + "," +
                        min.ToString() + "," + sty.ToString();
            if (value.Length > 0)
            {
                MethodLog += ("," + value + ")");
            }
            else
            {
                MethodLog += ")";
            }
        }

        public string GetByString(short SubSystem, short MajorIndex, short SubScript, short MinorIndex, short Style)
        {
            ClearError();

            SetMethodLog("GetByString", SubSystem, MajorIndex, SubScript, MinorIndex, Style);

            string returnValue = GenerateDummyStringValue(SubSystem, MajorIndex);
            Result = "0";
            
            Debug.WriteLine($"DUMMY: GetByString({SubSystem},{MajorIndex},{SubScript},{MinorIndex},{Style}) = {returnValue}");
            
            return returnValue;
        }

        public int SetByString(short SubSystem, short MajorIndex, short SubScript, short MinorIndex, short Style, string Value)
        {
            ClearError();

            SetMethodLog("SetByString", SubSystem, MajorIndex, SubScript, MinorIndex, Style, Value);

            Debug.WriteLine($"DUMMY: SetByString({SubSystem},{MajorIndex},{SubScript},{MinorIndex},{Style},{Value}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int AddByString(short SubSystem, short MajorIndex, short SubScript, short MinorIndex, short Style, string Value)
        {
            ClearError();

            SetMethodLog("AddByString", SubSystem, MajorIndex, SubScript, MinorIndex, Style, Value);

            Debug.WriteLine($"DUMMY: AddByString({SubSystem},{MajorIndex},{SubScript},{MinorIndex},{Style},{Value}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int CalByString(short SubSystem, short MajorIndex, short SubScript, short MinorIndex, short Style, string Value)
        {
            ClearError();

            SetMethodLog("CalByString", SubSystem, MajorIndex, SubScript, MinorIndex, Style, Value);

            Debug.WriteLine($"DUMMY: CalByString({SubSystem},{MajorIndex},{SubScript},{MinorIndex},{Style},{Value}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public string GetByString2(short SubSystem, int MajorIndex, int SubScript, int MinorIndex, short Style)
        {
            ClearError();

            SetMethodLog("GetByString2", SubSystem, MajorIndex, SubScript, MinorIndex, Style);

            string returnValue = GenerateDummyStringValue(SubSystem, MajorIndex);
            Result = "0";
            
            Debug.WriteLine($"DUMMY: GetByString2({SubSystem},{MajorIndex},{SubScript},{MinorIndex},{Style}) = {returnValue}");
            
            return returnValue;
        }

        public int SetByString2(short SubSystem, int MajorIndex, int SubScript, int MinorIndex, short Style, string Value)
        {
            ClearError();

            SetMethodLog("SetByString2", SubSystem, MajorIndex, SubScript, MinorIndex, Style, Value);

            Debug.WriteLine($"DUMMY: SetByString2({SubSystem},{MajorIndex},{SubScript},{MinorIndex},{Style},{Value}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int AddByString2(short SubSystem, int MajorIndex, int SubScript, int MinorIndex, short Style, string Value)
        {
            ClearError();

            SetMethodLog("AddByString2", SubSystem, MajorIndex, SubScript, MinorIndex, Style, Value);

            Debug.WriteLine($"DUMMY: AddByString2({SubSystem},{MajorIndex},{SubScript},{MinorIndex},{Style},{Value}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int CalByString2(short SubSystem, int MajorIndex, int SubScript, int MinorIndex, short Style, string Value)
        {
            ClearError();

            SetMethodLog("CalByString2", SubSystem, MajorIndex, SubScript, MinorIndex, Style, Value);

            Debug.WriteLine($"DUMMY: CalByString2({SubSystem},{MajorIndex},{SubScript},{MinorIndex},{Style},{Value}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public void ConnectCommand(string Remote, NCTYPE NcType, bool UseRemoteAPI)
        {
            string ProgId;

            m_NcType = NcType;

            DisconnectCommand();
            if (UseRemoteAPI)
            {
                if (m_NcType == NCTYPE.TYPE_MC)
                    ProgId = "RXOSPAPI.CMDM";
                else
                    ProgId = "RXOSPAPI.CMDL";
            }
            else
            {
                Remote = "";
                if (m_NcType == NCTYPE.TYPE_MC)
                    ProgId = "NCCmdM.OSPCMDM";
                else
                    ProgId = "NCCMDL.OSPCMDL";
            }

            MethodLog = "CreateObject(" + ProgId + "," + Remote + ") - DUMMY CONNECTION";
            m_commandConnected = true;
            Debug.WriteLine("DUMMY: Command connected successfully");
        }

        public int SelectMainProgramL(string mainfile, string subfile, string ssbfile, string prgname, short sp)
        {
            ClearError();

            MethodLog = "SelectMainProgramL(" + mainfile + "," + subfile + "," + ssbfile + "," + prgname + "," + sp.ToString() + ")";

            Debug.WriteLine($"DUMMY: SelectMainProgramL({mainfile},{subfile},{ssbfile},{prgname},{sp}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public string GetVersion()
        {
            ClearError();

            MethodLog = "getVersion()";

            string value = "1.3.0.0";
            Result = "0";
            
            Debug.WriteLine($"DUMMY: GetVersion() = {value}");
            
            return value;
        }

        public int AttachTool()
        {
            ClearError();

            MethodLog = "AttachTool()";

            Debug.WriteLine("DUMMY: AttachTool(22,3,3,2) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int SelectMainProgramM(string mainfile, string subfile, string prgname, short md)
        {
            ClearError();

            MethodLog = "SelectMainProgramM(" + mainfile + "," + subfile + "," + prgname + "," + md.ToString() + ")";

            Debug.WriteLine($"DUMMY: SelectMainProgramM({mainfile},{subfile},{prgname},{md}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int RegisterToolM(int toolno, short Kind, short Diameter, short Weight, short Heigth, string Speed, ushort ATC, short Coolant)
        {
            ClearError();

            Debug.WriteLine($"DUMMY: RegisterToolM({toolno},{Kind},{Diameter},{Weight},{Heigth},{Speed},{ATC},{Coolant}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int AttacheToolM(byte ToolOperationType, short TargetNo, int ToolNo)
        {
            ClearError();

            Debug.WriteLine($"DUMMY: AttacheToolM({ToolOperationType},{TargetNo},{ToolNo}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int DetacheToolM(byte ToolOperationType, short TargetNo)
        {
            ClearError();

            Debug.WriteLine($"DUMMY: DetacheToolM({ToolOperationType},{TargetNo}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        #region TEST

        public int AttacheToolL(int SsIndex, byte ToolOperationType, int TargetNo, int ToolNo)
        {
            ClearError();

            Debug.WriteLine($"DUMMY: AttacheToolL({SsIndex},{ToolOperationType},{TargetNo},{ToolNo}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int DetacheToolL(int SsIndex, byte ToolOperationType, int TargetNo)
        {
            ClearError();

            Debug.WriteLine($"DUMMY: DetacheToolL({SsIndex},{ToolOperationType},{TargetNo}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int StartUpdate(long type = 0, long autowait = 0)
        {
            ClearError();

            Debug.WriteLine($"DUMMY: StartUpdate({type},{autowait}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        public int WaitUpdateEnd(long waittime = -1)
        {
            ClearError();

            Debug.WriteLine($"DUMMY: WaitUpdateEnd({waittime}) = 0 (success)");
            
            Result = "0";
            return 0;
        }

        #endregion
    }
}
