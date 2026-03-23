using System;

namespace z3
{
    public delegate void ProcessingCompletedHandler(string message);
    public class DataProcessor
    {
        public event ProcessingCompletedHandler ProcessingCompleted;
        public void Process()
        {
            Console.WriteLine("обработка данных...");
            System.Threading.Thread.Sleep(1000);
            OnProcessingCompleted("обработка данных завершена!");
        }
        protected virtual void OnProcessingCompleted(string msg)
        {
            ProcessingCompleted?.Invoke(msg);
        }
    }
    public class ReportGenerator
    {
        public void CreateReport(string message)
        {
            Console.WriteLine($"генерация отчёта: {message}");
        }
    }
    public class Notifier
    {
        public void NotifyUser(string message)
        {
            Console.WriteLine($"уведомление пользователю: {message}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            DataProcessor processor = new DataProcessor();
            ReportGenerator report = new ReportGenerator();
            Notifier notifier = new Notifier();
            processor.ProcessingCompleted += report.CreateReport;
            processor.ProcessingCompleted += notifier.NotifyUser;
            Console.WriteLine("запуск обработки");
            processor.Process();

            Console.WriteLine("\nработа завершена.");
        }
    }
}
