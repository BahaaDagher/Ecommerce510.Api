namespace Ecommerce510.Api.DTOs.Response
{
    public class ProductWithRelatedProductsResponse
    {
        public Product Product { get; set; }
        public IEnumerable<Product> RelatedProducts { get; set; }
    }
}
