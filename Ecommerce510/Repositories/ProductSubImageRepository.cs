using Ecommerce510.Api.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce510.Api.Repositories
{
    public class ProductSubImageRepository  :Repository<ProductSubImage> , IProductSubImageRepository
    {
        public ProductSubImageRepository(ApplicationDbContext context) : base(context)
        {
        }

        public void RemoveRange(IEnumerable<ProductSubImage> productSubImages)
        {
            _context.RemoveRange(productSubImages);
        }
    }
}
