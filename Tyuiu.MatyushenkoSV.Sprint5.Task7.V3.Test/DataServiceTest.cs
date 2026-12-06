using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MatyushenkoSV.Sprint5.Task7.V3.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint5.Task7.V3.Test
{
    [TestClass]
    public class DataServiceTest
    { 
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(@"C:\", "DataSprint5", "InPutDataFileTask7V3.txt");

            DataService ds = new DataService();
            string pathSave = ds.LoadDataAndSave(path);

            FileInfo fileInfo = new FileInfo(pathSave);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
             
            Assert.AreEqual(wait, fileExists);
        }
    }
}