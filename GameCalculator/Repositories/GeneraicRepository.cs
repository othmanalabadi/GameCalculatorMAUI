using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Xml;

namespace GameCalculator.Repositories
{
    public class GeneraicRepository
    {
        public static string? ReadTextFile(string fileName)
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), fileName);
                string txt = "";
                using (var reader = new StreamReader(path))
                {
                    txt = reader.ReadToEnd();
                }
                return txt;
            }
            catch
            {
                return null;
            }
        }

        public static bool WriteTextFile(string fileName, string text)
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), fileName);
                using (var streamWriter = new StreamWriter(path, false))
                {
                    streamWriter.WriteLine(text);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool DeleteTextFile(string fileName)
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), fileName);
                if (File.Exists(path))
                {
                    File.Delete(path);
                    return true;
                }
                else
                    return false;   
            }
            catch
            {
                return false;
            }
        }

        public static  string ConvertObjectToJson<T>(T data)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true // تنسيق جميل للملف
            };

            return JsonSerializer.Serialize(data, options);
        }

        public static T? ConvertJsonToObject<T>(string jsonString)
        {
            return JsonSerializer.Deserialize<T>(jsonString);
        }

        public static List<T> ConvertJsonToList<T>(string jsonString)
        {
            return JsonSerializer.Deserialize<List<T>>(jsonString)
                   ?? new List<T>();
        }

        public static string WinPlayerNumberToName(int number)
        {
            string[] unitsMap = { "-", "الاول", "الثاني", "الثالث" };

            if (number <= 5 && number >= 0)
                return unitsMap[number];
            else
                return "-";
        }
    }
}
