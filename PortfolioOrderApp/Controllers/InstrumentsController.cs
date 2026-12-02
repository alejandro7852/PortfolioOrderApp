using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Services;

namespace PortfolioOrderApp.Core.Controllers
{
    public class InstrumentsController : Controller
    {
        private readonly InstrumentCatalogService _catalogService;

        public InstrumentsController(InstrumentCatalogService catalogService)
        {
            _catalogService = catalogService;
        }

        public IActionResult Index()
        {
            var instruments = _catalogService.GetInstruments();
            return View(instruments);
        }
    }
}
