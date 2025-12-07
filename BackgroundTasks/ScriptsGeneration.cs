using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackgroundTasks
{
    internal class ScriptsGeneration : IHostedService, IDisposable
    {
        private Timer _timer;
        public void Dispose()
        {
            _timer?.Dispose();
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(ProcessTasks, null, TimeSpan.Zero, TimeSpan.FromMinutes(1));
            return Task.CompletedTask;
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        private void ProcessTasks(object state)
        {
            // Implementation of task processing logic
           
            // Call your method to fetch and process tasks
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
