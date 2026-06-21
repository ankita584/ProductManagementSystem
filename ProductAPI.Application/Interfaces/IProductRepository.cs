using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductAPI.Domain.Entites;

namespace ProductAPI.Application.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
    }
}
