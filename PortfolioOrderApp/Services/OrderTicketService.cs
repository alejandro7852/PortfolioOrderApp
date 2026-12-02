
using System.Text.Json;
using PortfolioOrderApp.Models;
using PortfolioOrderApp.Infrastructure;

namespace PortfolioOrderApp.Services
{
    public class OrderTicketService
    {
        private const string SessionKey = "CurrentOrderTicket";

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ComplianceAuditLogger _auditLogger;
        private readonly string _ticketsPath;

        public OrderTicketService(
            IHttpContextAccessor httpContextAccessor,
            ComplianceAuditLogger auditLogger,
            IWebHostEnvironment environment)
        {
            _httpContextAccessor = httpContextAccessor;
            _auditLogger = auditLogger;

            _ticketsPath = Path.Combine(
                environment.ContentRootPath,
                "App_Data",
                "order_tickets");
        }

        private ISession Session =>
            _httpContextAccessor.HttpContext!.Session;

        private string GetTicketFilePath()
        {
            return Path.Combine(_ticketsPath, Session.Id + ".json");
        }

        public List<OrderLine> GetDraft()
        {
            var json = Session.GetString(SessionKey);

            if (string.IsNullOrEmpty(json))
            {
                var filePath = GetTicketFilePath();

                if (File.Exists(filePath))
                {
                    json = File.ReadAllText(filePath);
                    Session.SetString(SessionKey, json);
                }
            }

            if (string.IsNullOrEmpty(json))
                return new List<OrderLine>();

            return JsonSerializer.Deserialize<List<OrderLine>>(json)
                   ?? new List<OrderLine>();
        }

        public void AddLine(OrderLine line)
        {
            var draft = GetDraft();
            draft.Add(line);

            var json = JsonSerializer.Serialize(draft);

            Session.SetString(SessionKey, json);

            if (!Directory.Exists(_ticketsPath))
                Directory.CreateDirectory(_ticketsPath);

            File.WriteAllText(GetTicketFilePath(), json);
        }

        public decimal GetEstimatedTotal(IEnumerable<Instrument> instruments)
        {
            var draft = GetDraft();

            return draft.Sum(line =>
            {
                var instrument = instruments.FirstOrDefault(
                    i => i.Id == line.InstrumentId);

                return instrument == null ? 0 : line.Quantity * instrument.Price;
            });
        }

        public List<OrderLine> ConfirmTicket()
        {
            var draft = GetDraft();

            foreach (var line in draft)
            {
                _auditLogger.LogOrderConfirmation(
                    line.Ticker, line.Side, line.Quantity);
            }

            Session.Remove(SessionKey);

            var filePath = GetTicketFilePath();

            if (File.Exists(filePath))
                File.Delete(filePath);

            return draft;
        }
    }
}
