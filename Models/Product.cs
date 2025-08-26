using Azure;
using Azure.Data.Tables;

namespace ABCRetailers.Models
{
    public class Product : ITableEntity
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int StockAvailable { get; set; }
        public string ImageUrl { get; set; }

        public string PartitionKey { get; set; } = "Product";
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public Product()
        {
            var guid = Guid.NewGuid().ToString();
            ProductId = guid;
            RowKey = guid;
        }
    }
}
