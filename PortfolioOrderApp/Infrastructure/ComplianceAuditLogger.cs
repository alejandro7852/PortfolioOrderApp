
using System;
using System.IO;
using PortfolioOrderApp.Models;

namespace PortfolioOrderApp.Infrastructure
{
    public class ComplianceAuditLogger
    {
        private readonly string _logPath;

        public ComplianceAuditLogger(IWebHostEnvironment environment)
        {
            _logPath = Path.Combine(
                environment.ContentRootPath,
                "App_Data",
                "compliance_audit.log");
        }

        public void LogOrderConfirmation(string ticker, OrderSide side, int quantity)
        {
            var directory = Path.GetDirectoryName(_logPath);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            var line = string.Format(
                "{0:o} - Orden confirmada: {1} {2} x{3}{4}",
                DateTime.UtcNow,
                side,
                ticker,
                quantity,
                Environment.NewLine);

            File.AppendAllText(_logPath, line);
        }
    }
}
