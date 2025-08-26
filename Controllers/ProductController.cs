using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    public class ProductController : Controller

    {

        private readonly IAzureStorageService _storageService;

        public ProductController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _storageService.GetAllEntitiesAsync<Product>();
            return View(products);
        }


        public IActionResult Create() => View();
        
        [HttpPost]
        public async Task<IActionResult> Create(Product product, IFormFile ImageFile)
        {
            Console.WriteLine("POST action hit");

            try
            {
                // Ensure ProductId and RowKey
                if (string.IsNullOrEmpty(product.ProductId))
                {
                    product.ProductId = Guid.NewGuid().ToString();
                }
                product.RowKey = product.ProductId;
                product.PartitionKey = "Product";

                // Handle image upload
                if (ImageFile != null)
                {
                    Console.WriteLine("Uploading image...");
                    product.ImageUrl = await _storageService.UploadImageAsync(ImageFile, "product-images");
                    Console.WriteLine($"Image uploaded. URL: {product.ImageUrl}");
                }
                else
                {
                    Console.WriteLine("No image uploaded.");
                }

                // Debug product values
                Console.WriteLine($"Saving product: Name={product.ProductName}, Price={product.Price}, RowKey={product.RowKey}, PartitionKey={product.PartitionKey}");

                Console.WriteLine($"Price stored in Azure Table: {product.Price}");
                // Save to Azure
                await _storageService.AddEntityAsync(product);

                Console.WriteLine("Entity saved to Azure Table!");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR saving product: " + ex.Message);
                ModelState.AddModelError("", "Failed to save product: " + ex.Message);
            }

            return View(product);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();

            var product = await _storageService.GetEntityAsync<Product>("Product", id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: /Products/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product updated, string id, IFormFile ImageFile)
        {
            var product = await _storageService.GetEntityAsync<Product>("Product", id);
            if (product == null) return NotFound();

            product.ProductName = updated.ProductName;
            product.Description = updated.Description;
            product.Price = updated.Price;
            product.StockAvailable = updated.StockAvailable;

            if (ImageFile != null && ImageFile.Length > 0)
                product.ImageUrl = await _storageService.UploadImageAsync(ImageFile, "product-images");

            await _storageService.UpdateEntityAsync(product);
            return RedirectToAction(nameof(Index));
        }
    




[HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await _storageService.DeleteEntityAsync<Product>("Product", id);
            return RedirectToAction(nameof(Index));
        }
    }
}

