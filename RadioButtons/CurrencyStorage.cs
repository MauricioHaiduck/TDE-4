using System;
using System.Collections.Generic;
using System.Text;

namespace RadioButtons
{
    public class CurrencyStorage
    {
        public static void Save(string baseCurrency, string jsonString)
        {
            string path = Path.Combine(FileSystem.AppDataDirectory,
                $"rates_{baseCurrency}.json");

            File.WriteAllText(path, jsonString);
        }

        public static string Load(string baseCurrency)
        {
            string path = Path.Combine(FileSystem.AppDataDirectory,
                $"rates_{baseCurrency}.json");

            if (!File.Exists(path))
                return null;

            return File.ReadAllText(path);
        }
    }
}
