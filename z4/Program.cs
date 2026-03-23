using System;

namespace delegaty
{
    public class FileDownloader
    {
        public event EventHandler<int> downloadProgressChanged;
        public void startDownload()
        {
            Console.WriteLine("начало загрузки файла");
            for (int progress = 0; progress <= 100; progress += 25)
            {
                System.Threading.Thread.Sleep(500);
                onDownloadProgressChanged(progress);
            }
        }
        protected virtual void onDownloadProgressChanged(int progress)
        {
            downloadProgressChanged?.Invoke(this, progress);
        }
    }
    public class ProgressBar
    {
        public void updateProgress(object sender, int progress)
        {
            Console.WriteLine($"прогресс {progress}%");
        }
    }
    public class Logger
    {
        public void logProgress(object sender, int progress)
        {
            Console.WriteLine($"лог загрузка {progress}%");
        }
    }
    public class DownloadMonitor
    {
        public void subscribe(FileDownloader downloader, ProgressBar bar, Logger logger)
        {
            downloader.downloadProgressChanged += bar.updateProgress;
            downloader.downloadProgressChanged += logger.logProgress;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            FileDownloader downloader = new FileDownloader();
            ProgressBar bar = new ProgressBar();
            Logger logger = new Logger();
            DownloadMonitor monitor = new DownloadMonitor();
            monitor.subscribe(downloader, bar, logger);
            Console.WriteLine("запуск загрузки");
            downloader.startDownload();
            Console.WriteLine("загрузка завершена");
        }
    }
}
