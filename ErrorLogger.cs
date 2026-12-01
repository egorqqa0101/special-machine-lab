using System;
using System.IO;

namespace SpecialMachineApp
{
    class ErrorLogger
    {
        public static void Write(Exception ex, string path)
        {
            try
            {
                string logPath = Path.Combine(AppContext.BaseDirectory, "errors.log");
                string text =
                    DateTime.Now.ToString()
                    + Environment.NewLine
                    + "Файл: "
                    + path
                    + Environment.NewLine
                    + ex.ToString()
                    + Environment.NewLine
                    + Environment.NewLine;
                File.AppendAllText(logPath, text);
            }
            catch (Exception)
            {
                Console.WriteLine("Не удалось записать ошибку в журнал.");
            }
        }
    }
}
