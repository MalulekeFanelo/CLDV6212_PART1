using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ABCRetailers.Models
{
    public class FileUploadModel
    {
        [Display(Name = "Select File")]
        public IFormFile ProofFile { get; set; }  // actual uploaded file

        public string ProofOfPayment { get; set; } // path stored in Azure

        public string OrderId { get; set; }        // optional
        public string CustomerName { get; set; }   // optional
    }
}

