using System;
using System.Diagnostics;
using System.ServiceProcess;
using System.Timers;
using System.Configuration;

namespace ProcessWatcherService
{
    public class ProcessWatcher : ServiceBase
    {
        private Timer _timer;
        private string _exePath;
        private long _maxMemoryBytes;

        public ProcessWatcher()
        {
            ServiceName = "ProcessWatcherService";

            // читаем параметры из App.config
            _exePath = ConfigurationManager.AppSettings["ProcessPath"];

            int maxMemoryMB = int.Parse(ConfigurationManager.AppSettings["MaxMemoryMB"]);
            _maxMemoryBytes = maxMemoryMB * 1024L * 1024L;
        }

        protected override void OnStart(string[] args)
        {
            _timer = new Timer(10000); // проверка каждые 10 секунд
            _timer.Elapsed += CheckProcess;
            _timer.Start();
        }

        protected override void OnStop()
        {
            _timer.Stop();
            _timer.Dispose();
        }

        private void CheckProcess(object sender, ElapsedEventArgs e)
        {
            try
            {
                string processName = System.IO.Path.GetFileNameWithoutExtension(_exePath); 
                var processes = Process.GetProcessesByName(processName);
                foreach (var proc in processes)
                {
                    if (proc.WorkingSet64 > _maxMemoryBytes)
                    {
                        EventLog.WriteEntry("Kill()");
                        proc.Kill();
                        proc.WaitForExit();
                        Process.Start(_exePath);
                        EventLog.WriteEntry("Start()");
                    }
                }

                if (processes.Length == 0)
                {
                    Process.Start(_exePath);
                }
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry("ProcessWatcherService error: " + ex.Message+", "+ _exePath);
            }
        }
    }
}
