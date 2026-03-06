using System;

namespace MacManTest
{
    class Program
    {
        public static ClassOspApi DataApi = new ClassOspApi();
        private static string RemoteIP = "172.16.0.100";
        private static bool ApiConnected;

        static void Main(string[] args)
        {
            Console.Title = "MacMan Test";
            Console.WriteLine("Application Test for MacMan Data with OSP-API");
            Console.WriteLine("Connecting to API...");
            try
            {
                DataApi.ConnectData(RemoteIP, ClassOspApi.NCTYPE.TYPE_MC, true);
                ApiConnected = true;
                WriteColoredLine("Api Connected", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                ApiConnected = false;
                WriteColoredLine("No Connection possible", ConsoleColor.DarkRed);
            }

            if (ApiConnected)
            {
                WriteColoredLine("\n=== Data Examples ===", ConsoleColor.Cyan);

                DataApi.StartUpdate(0, 0);
                DataApi.WaitUpdateEnd();
                
                Console.WriteLine();

                // MajorIndex 3058: NC Running Time - Type: double (seconds)
                WriteColoredLine("1. NC Running Time (3058)", ConsoleColor.Yellow);
                double ncRunningTime = double.Parse(DataApi.GetByString(1, 3058, 0, 0, 13), System.Globalization.CultureInfo.InvariantCulture);
                WriteColoredLine($"   Value: {ncRunningTime} sec -> {SecondToDateTime((long)ncRunningTime)}", ConsoleColor.Green);
                Console.WriteLine();

                // MajorIndex 5035: Execution Program Name - Type: string
                WriteColoredLine("2. Execution Program Name (5035)", ConsoleColor.Yellow);
                string programName = DataApi.GetByString(1, 5035, 0, 0, 9);
                WriteColoredLine($"   Value: {programName}", ConsoleColor.Green);
                Console.WriteLine();

                // MajorIndex 2007: Actual Spindle Revolution - Type: double (RPM)
                WriteColoredLine("3. Actual Spindle Revolution (2007)", ConsoleColor.Yellow);
                double spindleRpm = double.Parse(DataApi.GetByString(1, 2007, 0, 0, 8), System.Globalization.CultureInfo.InvariantCulture);
                WriteColoredLine($"   Value: {spindleRpm} RPM", ConsoleColor.Green);
                Console.WriteLine();

                // MajorIndex 2014: Spindle Load - Type: double (percentage)
                WriteColoredLine("4. Spindle Load (2014)", ConsoleColor.Yellow);
                double spindleLoad = double.Parse(DataApi.GetByString(1, 2014, 0, 0, 8), System.Globalization.CultureInfo.InvariantCulture);
                WriteColoredLine($"   Value: {spindleLoad}%", ConsoleColor.Green);
                Console.WriteLine();

                // MajorIndex 3004: Current Position X-axis - Type: double (mm/inch)
                WriteColoredLine("5. Current Position X-axis (3004)", ConsoleColor.Yellow);
                double xPosition = double.Parse(DataApi.GetByString(1, 3004, 0, 0, 2), System.Globalization.CultureInfo.InvariantCulture);
                WriteColoredLine($"   Value: {xPosition} mm", ConsoleColor.Green);
                Console.WriteLine();

                // MajorIndex 2018: Feed Rate Override - Type: double (percentage)
                WriteColoredLine("6. Feed Rate Override (2018)", ConsoleColor.Yellow);
                double feedOverride = double.Parse(DataApi.GetByString(1, 2018, 0, 0, 8), System.Globalization.CultureInfo.InvariantCulture);
                WriteColoredLine($"   Value: {feedOverride}%", ConsoleColor.Green);
            }
            else
            {
                WriteColoredLine("No Api connection, no operation, please restart", ConsoleColor.DarkRed);
            }

            Console.ReadLine();
        }

        static string SecondToDateTime(long overallSeconds)
        {
            long hours = overallSeconds / 3600;
            long secondLeft = overallSeconds % 3600;
            long minutes = secondLeft / 60;
            long seconds = secondLeft % 60;

            return string.Format("{0}:{1:D2}:{2:D2}", hours, minutes, seconds);
        }

        static void WriteColoredLine(string msg, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ResetColor();
        }
    }
}
