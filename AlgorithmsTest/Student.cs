using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsTest
{
    // Enum for final grade
    public enum FinalGrade
    {
        Pass = 1,
        Good = 2,
        VeryGood = 3,
        Excellent = 4
    }

    public class Student
    {
        public int Number { get; }
        public string FullName { get; }
        public string Governorate { get; }
        public double Exam1 { get; }
        public double Exam2 { get; }

        public double Average
        {
            get { return (Exam1 + Exam2) / 2.0; }
        }

        public FinalGrade Grade
        {
            get { return CalculateGrade(Average); }
        }

        public Student(int number, string fullName, string governorate, double exam1, double exam2)
        {
            Number = number;
            FullName = (fullName ?? string.Empty).Trim();
            Governorate = (governorate ?? string.Empty).Trim();
            Exam1 = exam1;
            Exam2 = exam2;
        }

        private static FinalGrade CalculateGrade(double avg)
        {
            // <50 Pass, 50-69 Good, 70-84 VeryGood, >=85 Excellent
            if (avg >= 85) return FinalGrade.Excellent;
            if (avg >= 70) return FinalGrade.VeryGood;
            if (avg >= 50) return FinalGrade.Good;
            return FinalGrade.Pass;
        }

        public override string ToString()
        {
            return $"#{Number} | {FullName} | {Governorate} | Exam1={Exam1} | Exam2={Exam2} | Avg={Average:0.##} | Grade={Grade}";
        }
    }
}
