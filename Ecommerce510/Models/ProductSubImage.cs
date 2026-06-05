using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace Ecommerce510.Api.Models
{
    [PrimaryKey(nameof(Img), nameof(ProductId))]
    public class ProductSubImage
    {
        public string Img { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public Product Product { get; set; }  
    }
}
