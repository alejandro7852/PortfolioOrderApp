
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PortfolioOrderApp.Models;

namespace PortfolioOrderApp.Services
{
    public class DepositRequestService
    {
        private readonly string _uploadsPhysicalPath;
        private readonly string _dataFilePath;

        private readonly List<DepositRequest> _deposits = new List<DepositRequest>();
        private int _nextId = 1;

        public DepositRequestService(IWebHostEnvironment environment)
        {
            _uploadsPhysicalPath = Path.Combine(
                environment.ContentRootPath,
                "Content",
                "uploads",
                "deposits");

            _dataFilePath = Path.Combine(_uploadsPhysicalPath, "deposits.json");

            if (File.Exists(_dataFilePath))
            {
                var json = File.ReadAllText(_dataFilePath);
                var savedDeposits = JsonSerializer.Deserialize<List<DepositRequest>>(json);

                if (savedDeposits != null)
                {
                    _deposits.AddRange(savedDeposits);
                    _nextId = _deposits.Any()
                        ? _deposits.Max(d => d.Id) + 1
                        : 1;
                }
            }
        }

        public List<DepositRequest> GetAll()
        {
            return _deposits.OrderByDescending(d => d.RequestedAtUtc).ToList();
        }

        public async Task<(bool Success, string Error)> TryCreateDepositAsync(
            decimal amount,
            IFormFile receiptFile)
        {
            string error = null;

            if (amount <= 0)
            {
                error = "El monto debe ser mayor a cero.";
                return (false, error);
            }

            if (receiptFile == null || receiptFile.Length == 0)
            {
                error = "Debes adjuntar el comprobante de la transferencia.";
                return (false, error);
            }

            if (receiptFile.Length > 5 * 1024 * 1024)
            {
                error = "El archivo no puede superar los 5 MB.";
                return (false, error);
            }

            var extension = Path.GetExtension(receiptFile.FileName).ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png" &&
                extension != ".pdf")
            {
                error = "Solo se permiten archivos JPG, PNG o PDF.";
                return (false, error);
            }

            if (!Directory.Exists(_uploadsPhysicalPath))
            {
                Directory.CreateDirectory(_uploadsPhysicalPath);
            }

            var fileName = string.Format("deposit-{0}{1}", _nextId, extension);
            var physicalFilePath = Path.Combine(_uploadsPhysicalPath, fileName);

            using (var stream = new FileStream(physicalFilePath, FileMode.Create))
            {
                await receiptFile.CopyToAsync(stream);
            }

            _deposits.Add(new DepositRequest
            {
                Id = _nextId,
                Amount = amount,
                ReceiptFileName = fileName,
                RequestedAtUtc = DateTime.UtcNow,
                Status = "Pendiente de validación"
            });

            _nextId++;

            var json = JsonSerializer.Serialize(
                _deposits,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(_dataFilePath, json);

            return (true, null);
        }
    }
}
