namespace Ecommerce510.Api.Repositories
{
    public interface IProductSubImageRepository : IRepository<ProductSubImage>
    {
        void RemoveRange(IEnumerable<ProductSubImage> productSubImages);
    }
}
