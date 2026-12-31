using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint6.Task7.V14.Lib;

namespace Tyuiu.DiagneB.Sprint6.Task7.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            string p = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".csv");
            try
            {
                File.WriteAllText(p, "-14;8;-9\n7;-20;-18\n7;-5;4\n", new UTF8Encoding(false));
                int[,] expected = new int[,] { { -14, 8, -9 }, { 7, 44, 44 }, { 7, -5, 4 } };
                int[,] res = ds.GetMatrix(p);
                Assert.AreEqual(3, res.GetLength(0));
                Assert.AreEqual(3, res.GetLength(1));
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Assert.AreEqual(expected[i, j], res[i, j]);
                    }
                }
            }
            finally
            {
                if (File.Exists(p)) File.Delete(p);
            }
        }
    }
}
