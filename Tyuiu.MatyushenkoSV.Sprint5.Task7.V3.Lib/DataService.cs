using System;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MatyushenkoSV.Sprint5.Task7.V3.Lib
{
    public class DataService : ISprint5Task7V3
    {
        public string LoadDataAndSave(string path)
        {
            string pathSaveFile = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V3.txt");

            FileInfo fileInfo = new FileInfo(pathSaveFile);
            if (fileInfo.Exists) 
            {
                File.Delete(pathSaveFile);
            }

            string text = File.ReadAllText(path); 
            StringBuilder sb = new StringBuilder();

            foreach (char c in text)
            {
                if (!((c >= '\u0430' && c <= '\u044F') || (c >= '\u0410' && c <= '\u042F') || c == '\u0451' || c == '\u0401'))
                {
                    sb.Append(c);
                }
            }

            File.WriteAllText(pathSaveFile, sb.ToString());
            return pathSaveFile;
        }
    }
}