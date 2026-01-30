using System.ServiceProcess;

namespace ProcessWatcherService
{
    static class Program
    {
        static void Main()
        {
            ServiceBase.Run(new ProcessWatcher());
        }
    }
}
