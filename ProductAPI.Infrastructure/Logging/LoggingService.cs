using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace ProductAPI.Infrastructure.Logging
{
    public class LoggingService
    {
        private readonly ILogger<LoggingService> _logger;


        public LoggingService(
            ILogger<LoggingService> logger)
        {
            _logger = logger;
        }


        public void LogInformation(string message)
        {
            _logger.LogInformation(message);
        }


        public void LogError(Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }
    }
}
