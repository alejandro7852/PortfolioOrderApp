
using Microsoft.AspNetCore.Mvc;
using PortfolioOrderApp.Services;

namespace PortfolioOrderApp.Controllers
{
    public class DepositsController : Controller
    {
        private readonly DepositRequestService _depositService;

        public DepositsController(DepositRequestService depositService)
        {
            _depositService = depositService;
        }

        public IActionResult Index()
        {
            var deposits = _depositService.GetAll();
            return View(deposits);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(decimal amount, IFormFile receiptFile)
        {
            var result = await _depositService.TryCreateDepositAsync(amount, receiptFile);

            if (!result.Success)
            {
                ModelState.AddModelError("receiptFile", result.Error);
                return View("Index", _depositService.GetAll());
            }

            return RedirectToAction("Index");
        }
    }
}
