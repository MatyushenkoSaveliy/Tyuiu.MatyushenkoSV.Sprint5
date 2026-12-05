using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MatyushenkoSV.Sprint5.Task1.V28.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint5.Task1.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(-5, 5);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}