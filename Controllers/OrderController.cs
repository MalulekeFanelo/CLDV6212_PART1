using ABCRetailers.Models;
using ABCRetailers.Models.ViewModels;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    public class OrderController : Controller
    {
        private readonly IAzureStorageService _storageService;

        public OrderController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _storageService.GetAllEntitiesAsync<Order>();
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var customers = await _storageService.GetAllEntitiesAsync<Customer>();
            var products = await _storageService.GetAllEntitiesAsync<Product>();

            var vm = new OrderCreateViewModel
            {
                Customers = customers ?? new List<Customer>(),
                Products = products ?? new List<Product>()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                // repopulate dropdowns if validation fails
                vm.Customers = await _storageService.GetAllEntitiesAsync<Customer>() ?? new List<Customer>();
                vm.Products = await _storageService.GetAllEntitiesAsync<Product>() ?? new List<Product>();
                return View(vm);
            }

            // Find product by RowKey (dropdown posts RowKey)
            var products = await _storageService.GetAllEntitiesAsync<Product>();
            var product = products.FirstOrDefault(p => p.RowKey == vm.ProductId);

            if (product == null)
            {
                ModelState.AddModelError("", "Product not found.");
                vm.Customers = await _storageService.GetAllEntitiesAsync<Customer>() ?? new List<Customer>();
                vm.Products = await _storageService.GetAllEntitiesAsync<Product>() ?? new List<Product>();
                return View(vm);
            }

            // Find customer by RowKey (dropdown posts RowKey)
            var customers = await _storageService.GetAllEntitiesAsync<Customer>();
            var customer = customers.FirstOrDefault(c => c.RowKey == vm.CustomerId);

            // Calculate price here
            double unitPrice = (double)product.Price;
            double totalPrice = unitPrice * vm.Quantity;

            var order = new Order
            {
                CustomerId = vm.CustomerId,
                CustomerName = customer?.Name,   // 👈 added this line
                ProductId = product.RowKey,
                ProductName = product.ProductName,
                Quantity = vm.Quantity,
                UnitPrice = unitPrice,
                TotalPrice = totalPrice,
                Status = vm.Status,
                OrderDate = DateTime.UtcNow
            };

            await _storageService.AddEntityAsync(order);
            await _storageService.SendMessageAsync("order-notifications", $"Order {order.OrderId} created");

            return RedirectToAction(nameof(Index));
        }



        

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            // Fetch the order from Azure Table
            var order = await _storageService.GetEntityAsync<Order>("Order", id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Order order)
        {
            if (!ModelState.IsValid)
                return View(order);

            // Fetch the existing order using RowKey/PartitionKey
            var existingOrder = await _storageService.GetEntityAsync<Order>(
                order.PartitionKey,
                order.RowKey
            );

            if (existingOrder == null)
            {
                ModelState.AddModelError("", "Order not found.");
                return View(order);
            }

            // Update only the status
            existingOrder.Status = order.Status;

            // Save changes
            await _storageService.UpdateEntityAsync(existingOrder);

            return RedirectToAction(nameof(Index));
        }




        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            await _storageService.DeleteEntityAsync<Order>("Order", id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetProductPrice(string productId)
        {
            var product = await _storageService.GetEntityAsync<Product>("Product", productId);
            return Json(product?.Price ?? 0);
        }
    }
}

