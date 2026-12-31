using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint6.Task0.V12.Lib;

namespace Tyuiu.DiagneB.Sprint6.Task0.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            double wait0 = 1.741;
            Assert.AreEqual(wait0, ds.Calculate(3), 0.000001);
            double wait1 = 2.64;
            Assert.AreEqual(wait1, ds.Calculate(5), 0.000001);
        }
    }
}
