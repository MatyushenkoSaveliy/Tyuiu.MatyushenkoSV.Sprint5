using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MatyushenkoSV.Sprint5.Task5.V3.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint5.Task5.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(@"C:\", "DataSprint5", "InPutDataFileTask5V3.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}