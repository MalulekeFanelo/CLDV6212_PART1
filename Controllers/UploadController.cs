using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    public class UploadController : Controller
    {
        private readonly IAzureStorageService _storageService;

        public UploadController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        public IActionResult Index() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FileUploadModel model)
        {
            if (model.ProofFile != null && model.ProofFile.Length > 0)
            {
                var fileName = await _storageService.UploadToFileShareAsync(model.ProofFile, "contracts", "payments");
                model.ProofOfPayment = fileName;

                await _storageService.SendMessageAsync("order-notifications", $"Payment proof uploaded for Order {model.OrderId}");
                ViewBag.Message = "File uploaded successfully!";
                return View(new FileUploadModel()); // reset form
            }

            // Optional: allow submission even if no file is uploaded
            if (string.IsNullOrEmpty(model.OrderId) && string.IsNullOrEmpty(model.CustomerName))
            {
                ViewBag.Message = "No file uploaded, but form submitted successfully!";
                return View(new FileUploadModel());
            }

            ViewBag.Message = "File upload failed!";
            return View(model);
        }
    }
}
