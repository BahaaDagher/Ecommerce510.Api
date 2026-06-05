using Ecommerce510.Api.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce510.Api.Repositories
{
    public class ProductColorRepository :  Repository<ProductColor>  , IProductColorRepository
    {
        public ProductColorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public void RemoveRange(IEnumerable<ProductColor> productColors)
        {
            _context.RemoveRange(productColors); 
        }
    }
}
