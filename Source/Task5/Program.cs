using System;
using Task2;

namespace Task5
{
    public class Program
    {
        static void Main(string[] args)
        {
            int[][] groups = {
                Task2.Program.GenerateRandomArray(10, 0, 100),
                Task2.Program.GenerateRandomArray(20, 0, 100),
                Task2.Program.GenerateRandomArray(15, 0, 100)
            };

            PrintGroupStatistics(groups);
        }

        static void PrintGroupStatistics(int[][] groups)
        {
            int groupNum = 0;

            foreach (var group in groups)
            {

                Console.WriteLine("---------------------" +
                    $"\nНомер групи: {groupNum} Масив: {Task2.Program.ShowArray(group)} " +
                    $"\nСередній = {GetAverage(group)}, " +
                    $"\nМінімальний = {GetMin(group)}, " +
                    $"\nМаксимальний = {GetMax(group)}");

                groupNum++;
            }

        }

        static public double GetAverage(int[] marks)
        {
            return Task2.Program.GetSum(marks) / marks.Length;
        }

        static public int GetMin(int[] marks)
        {
            int min = marks[0];

            for (int i = 0; i < marks.Length; i++)
            {
                if (marks[i] < min)
                {
                    min = marks[i];
                }
            }

            return min;
        }

        static public int GetMax(int[] marks)
        {
            int max = marks[0];

            for (int i = 0; i < marks.Length; i++)
            {
                if (marks[i] > max)
                {
                    max = marks[i];
                }
            }

            return max;
        }
    }
}
