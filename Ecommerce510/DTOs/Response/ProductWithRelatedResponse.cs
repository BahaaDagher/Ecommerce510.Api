namespace Ecommerce510.Api.DTOs.Response
{
    public class ProductWithRelatedResponse
    {
        public IEnumerable<Product> Products { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}
