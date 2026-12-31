using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint6.Task6.V3.Lib;

namespace Tyuiu.DiagneB.Sprint6.Task6.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            string p = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
            try
            {
                File.WriteAllText(p, "apple orange banana\nrabbit rocket", new UTF8Encoding(false));
                Assert.AreEqual("orange rabbit rocket", ds.CollectTextFromFile(p));
                Assert.ThrowsException<ArgumentException>(() => ds.CollectTextFromFile(""));
                Assert.ThrowsException<FileNotFoundException>(() => ds.CollectTextFromFile(p + ".missing"));
            }
            finally
            {
                if (File.Exists(p)) File.Delete(p);
            }
        }
    }
}
