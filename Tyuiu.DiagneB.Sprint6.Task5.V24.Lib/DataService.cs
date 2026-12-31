using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.DiagneB.Sprint6.Task5.V24.Lib
{
    public class DataService : ISprint6Task5V24
    {
        public double[] LoadFromDataFile(string path)
        {
            List<double> result = new List<double>();
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                double value = double.Parse(line.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
                if (value == 0.0) result.Add(0.0);
            }
            return result.ToArray();
        }
    }
}
