using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.DiagneB.Sprint6.Task7.V14.Lib
{
    public class DataService : ISprint6Task7V14
    {
        public int[,] GetMatrix(string path)
        {
            List<string[]> rowsList = new List<string[]>();
            foreach (string line in File.ReadAllLines(path))
            {
                if (!string.IsNullOrWhiteSpace(line)) rowsList.Add(line.Split(';'));
            }
            int rows = rowsList.Count;
            int cols = rowsList[0].Length;
            int[,] matrix = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = int.Parse(rowsList[i][j].Trim(), CultureInfo.InvariantCulture);
                }
            }
            for (int j = 0; j < cols; j++)
            {
                if (matrix[1, j] % 2 == 0) matrix[1, j] = 44;
            }
            return matrix;
        }
    }
}
