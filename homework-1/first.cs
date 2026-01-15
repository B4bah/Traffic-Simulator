// // using System;

// // class TheMiddleGrade
// // {
// //     static double GetGradeFromUser(string prompt)
// //     {
// //         Console.Write(prompt);
// //         return Convert.ToDouble(Console.ReadLine());
// //     }

// //     static double FindMiddleGrade(double grade1, double grade2, double grade3)
// //     {
// //         if ((grade1 >= grade2 && grade2 >= grade3) || (grade1 <= grade2 && grade2 <= grade3))
// //             return grade2;
// //         else if ((grade2 >= grade1 && grade1 >= grade3) || (grade2 <= grade1 && grade1 <= grade3))
// //             return grade1;
// //         else
// //             return grade3;
// //     }

// //     static void DisplayResult(double middleGrade)
// //     {
// //         Console.WriteLine("The middle score is " + middleGrade);
// //     }

// //     static void Main(string[] args)
// //     {
// //         double grade1 = GetGradeFromUser("Enter 3 student's grades. The first one:\n>>> ");
// //         double grade2 = GetGradeFromUser("The second one:\n>>> ");
// //         double grade3 = GetGradeFromUser("The third one:\n>>> ");

// //         double middleGrade = FindMiddleGrade(grade1, grade2, grade3);

// //         DisplayResult(middleGrade);
// //     }
// // }



// using System;
// using System.IO;
// using System.Linq;

// class TheMiddleGrade
// {
//     // Main unit
//     static void Main()
//     {
//         Grade[] grades = GetGradesFromUser();
//         Grade middleGrade = FindTheMiddle(grades);
//         PrintMiddleGrade(middleGrade);
//     }

//     // Declaration of existing structures
//     struct Grade
//     {
//         public double value;

//         public Grade(double value)
//         {
//             this.value = value;
//         }
//     }

//     // Declaration of functions
//     static Grade[] GetGradesFromUser()
//     {
//         Grade[] grades = new Grade[3];
//         for (int i = 0; i < 3; i++)
//         {
//             Console.Write("Enter the grade № {i+1}:\n>>> ");
//             grades[i] = new Grade(Convert.ToDouble(Console.ReadLine()));
//         }

//         return grades;
//     }

//     static Grade FindTheMiddleGrade(Grade[] grades)
//     {
//         if (grades[0].value >= grades[1].value && grades[])
//     }
// }

static double SumOfGrades(Grade[] grades)
{
    double sum = 0;

    for (int i = 0; i < grades.Length; i++)
    {
        sum += grades[i].value;
    }
    return sum;
