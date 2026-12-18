using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.IO;

namespace EarthRangerDatabase.Database
{
    public static class Logger
    {
        private static string _appVersion = $"Version: {Assembly.GetExecutingAssembly().GetName().Version.ToString()}";
        private static string _filepath;

        static Logger()
        {
            _filepath = $"{AppDomain.CurrentDomain.BaseDirectory}/log.txt";
        }

        public static void Log(string message, Exception ex)
        {
            using (StreamWriter writer = new StreamWriter(_filepath, true))
            {

                {
                    writer.WriteLine($"Message: {message} Date :{DateTime.Now.ToString()} Version:{_appVersion}");
                    writer.WriteLine($"Error: {ex.Message}\r\n{ex.StackTrace}\r\n Date :{DateTime.Now.ToString()} Version:{_appVersion}");
                    writer.WriteLine(Environment.NewLine);
                }
            }
        }
        public static void Log(string message)
        {
            using (StreamWriter writer = new StreamWriter(_filepath, true))
            {

                {
                    writer.WriteLine($"Message: {message} Date :{DateTime.Now.ToString()} Version:{_appVersion}");
                    writer.WriteLine(Environment.NewLine);
                }
            }
        }

        public static void Log(Exception ex)
        {
            using (StreamWriter writer = new StreamWriter(_filepath, true))
            {
                writer.WriteLine($"Error: {ex.Message}\r\n{ex.StackTrace}\r\n Date :{DateTime.Now.ToString()} Version:{_appVersion}");
                writer.WriteLine(Environment.NewLine);
            }
        }
    }
}
