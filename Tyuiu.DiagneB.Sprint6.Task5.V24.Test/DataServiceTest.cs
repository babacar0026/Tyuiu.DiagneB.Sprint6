using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint6.Task5.V24.Lib;

namespace Tyuiu.DiagneB.Sprint6.Task5.V24.Test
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
                File.WriteAllText(p, "0\n-3\n0\n5\n0\n", new UTF8Encoding(false));
                CollectionAssert.AreEqual(new double[] { 0.0, 0.0, 0.0 }, ds.LoadFromDataFile(p));
            }
            finally
            {
                if (File.Exists(p)) File.Delete(p);
            }
        }
    }
}
