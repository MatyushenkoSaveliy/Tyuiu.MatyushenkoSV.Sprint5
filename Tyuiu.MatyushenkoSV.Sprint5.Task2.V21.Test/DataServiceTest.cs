using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MatyushenkoSV.Sprint5.Task2.V21.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint5.Task2.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            int[,] mtrx = new int[3, 3]
            {
                { 4, 8, 5 },
                { 6, 3, 2 },
                { 9, 4, 5 }
            };

            string path = ds.SaveToFileTextData(mtrx);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}