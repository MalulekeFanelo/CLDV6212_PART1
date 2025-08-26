using ABCRetailers.Models;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IAzureStorageService _storageService;

        public CustomerController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _storageService.GetAllEntitiesAsync<Customer>();
            return View(customers);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                await _storageService.AddEntityAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        public async Task<IActionResult> Edit(string id)
        {
            var customer = await _storageService.GetEntityAsync<Customer>("Customer", id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Customer customer, string ETag)
        {
            if (!string.IsNullOrEmpty(ETag))
            {
                customer.ETag = new Azure.ETag(ETag);
            }
            else
            {
                customer.ETag = Azure.ETag.All;
            }

            if (ModelState.IsValid)
            {
                // Ensure PartitionKey & RowKey are intact
                await _storageService.UpdateEntityAsync(customer);
                return RedirectToAction(nameof(Index));
            }

            return View(customer);
        }



        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await _storageService.DeleteEntityAsync<Customer>("Customer", id);
            return RedirectToAction(nameof(Index));
        }
    }
}
