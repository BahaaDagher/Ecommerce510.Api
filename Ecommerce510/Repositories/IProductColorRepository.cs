

using Microsoft.EntityFrameworkCore;

namespace Ecommerce510.Api.Repositories
{
    public interface IProductColorRepository : IRepository<ProductColor>
    {
         void RemoveRange(IEnumerable<ProductColor> productColors);
    }
}
