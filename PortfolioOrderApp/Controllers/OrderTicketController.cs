using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Models;
using PortfolioOrderApp.Services;

namespace PortfolioOrderApp.Controllers
{
    public class OrderTicketController : Controller
    {
        private readonly OrderTicketService _ticketService;
        private readonly InstrumentCatalogService _catalogService;

        public OrderTicketController(
            OrderTicketService ticketService,
            InstrumentCatalogService catalogService)
        {
            _ticketService = ticketService;
            _catalogService = catalogService;
        }

        public IActionResult Index()
        {
            ViewBag.Instruments = _catalogService.GetInstruments();
            ViewBag.EstimatedTotal = _ticketService.GetEstimatedTotal(
                _catalogService.GetInstruments());

            return View(_ticketService.GetDraft());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int instrumentId, OrderSide side, int quantity)
        {
            var instrument = _catalogService.GetById(instrumentId);

            if (instrument == null || quantity <= 0)
            {
                TempData["Message"] = "Selecciona un instrumento y una cantidad válida.";
                return RedirectToAction(nameof(Index));
            }

            _ticketService.AddLine(new OrderLine
            {
                InstrumentId = instrument.Id,
                Ticker = instrument.Ticker,
                Side = side,
                Quantity = quantity
            });

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Confirm()
        {
            var confirmedLines = _ticketService.ConfirmTicket();

            if (confirmedLines.Count == 0)
                TempData["Message"] = "El ticket está vacío.";
            else
                TempData["Message"] = $"Se confirmó una orden con {confirmedLines.Count} línea(s).";

            return RedirectToAction(nameof(Index));
        }
    }
}