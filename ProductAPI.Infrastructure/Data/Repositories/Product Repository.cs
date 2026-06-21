using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductAPI.Application.Interfaces;
using ProductAPI.Domain.Entites;

namespace ProductAPI.Infrastructure.Data.Repositories
{
    public class ProductRepository
    : Repository<Product>,
      IProductRepository
    {
        public ProductRepository(
            ApplicationDbContext context)
            : base(context)
        {
        }
    }
}
