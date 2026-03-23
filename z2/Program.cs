using System;

namespace z2
{
    public delegate void DataAnalyzer(int[] data);
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5, 12, 7, 3, 18, 9 };
            Console.WriteLine("анализ данных");
            AnalyzeData(numbers, CalculateAverage);
            AnalyzeData(numbers, FindMaximum);
        }
        static void AnalyzeData(int[] data, DataAnalyzer analyzer)
        {
            Console.WriteLine("\nзапуск анализа");
            analyzer(data); 
        }
        static void CalculateAverage(int[] data)
        {
            double avg = 0;

            foreach (int n in data)
                avg += n;

            avg /= data.Length;

            Console.WriteLine($"среднее значение: {avg:F2}");
        }
        static void FindMaximum(int[] data)
        {
            int max = data[0];
            foreach (int n in data)
                if (n > max)
                    max = n;
            Console.WriteLine($"максимальное значение: {max}");
        }
    }
}
