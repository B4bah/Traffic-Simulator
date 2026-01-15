// using System;
// using System.IO;
// using System.Linq;

// class GradeClosestToAverage
// {
//     static double[] ReadGradesFromFile(string filename)
//     {
//         string[] lines = File.ReadAllLines(filename);
//         return Array.ConvertAll(lines, Convert.ToDouble);
//     }

//     static double CalculateAverage(double[] grades)
//     {
//         return grades.Sum() / grades.Length;
//     }

//     static double FindClosestToAverage(double[] grades, double average)
//     {
//         Array.Sort(grades);
//         double closestGrade = grades[0];
//         double minDifference = Math.Abs(grades[0] - average);

//         foreach (double grade in grades)
//         {
//             double currentDifference = Math.Abs(grade - average);
//             if (currentDifference <= minDifference)
//             {
//                 closestGrade = grade;
//                 minDifference = currentDifference;
//             }
//             else
//             {
//                 break;
//             }
//         }

//         return closestGrade;
//     }

//     static void DisplayResult(double closestGrade)
//     {
//         Console.WriteLine("The closest grade to the average is " + closestGrade);
//     }

//     static void Main()
//     {
//         double[] grades = ReadGradesFromFile("grades.txt");
//         double average = CalculateAverage(grades);
//         double closestGrade = FindClosestToAverage(grades, average);
//         DisplayResult(closestGrade);
//     }
// }

using System;
using System.IO;
using System.Linq;

class GradeClosestToAverage
{
    static void Main()
    {
        Grade[] grades = ReadGradesFromFile("grades.txt");
        double average = CalculateAverage(grades);
        Grade closestGrade = FindClosestToAverage(grades, average);
        DisplayResult(closestGrade, average);
    }

    struct Grade
    {
        private double value;

        public double Value { get { return value; } }

        public Grade(double value)
        {
            this.value = value;
        }
    }

    static Grade[] ReadGradesFromFile(string filename)
    {
        string[] lines = File.ReadAllLines(filename);
        Grade[] grades = new Grade[lines.Length];
        
        for (int i = 0; i < lines.Length; i++)
        {
            grades[i] = new Grade(Convert.ToDouble(lines[i]));
        }
        
        return grades;
    }

    static double SumOfGrades(Grade[] grades)
    {
        double sum = 0;
        
        for (int i = 0; i < grades.Length; i++)
        {
            sum += grades[i].Value;
        }
        
        return sum;
    }

    static double CalculateAverage(Grade[] grades)
    {
        if (grades.Length == 0)
            return 0;
            
        return SumOfGrades(grades) / grades.Length;
    }

    static Grade FindClosestToAverage(Grade[] grades, double average)
    {
        if (grades.Length == 0)
            return new Grade(0);

        Grade closestGrade = grades[0];
        double minDifference = Math.Abs(grades[0].Value - average);

        for (int i = 1; i < grades.Length; i++)
        {
            double currentDifference = Math.Abs(grades[i].Value - average);
            
            if (currentDifference < minDifference)
            {
                closestGrade = grades[i];
                minDifference = currentDifference;
            }
        }
        
        return closestGrade;
    }

    static void DisplayResult(Grade closestGrade, double average)
    {
        Console.WriteLine($"The closest grade to the average ({average:F2}) is {closestGrade.Value:F2}");
    }
}