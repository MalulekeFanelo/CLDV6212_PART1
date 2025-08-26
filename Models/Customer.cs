using Azure;
using Azure.Data.Tables;

namespace ABCRetailers.Models
{
    public class Customer : ITableEntity
    {
        public string CustomerId { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string ShippingAddress { get; set; }

        // Azure Table requirements
        public string PartitionKey { get; set; } = "Customer";
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public Customer()
        {
            RowKey = CustomerId;
        }
    }
}

