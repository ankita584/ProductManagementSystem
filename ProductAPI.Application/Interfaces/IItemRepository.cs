using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductAPI.Domain.Entites;

namespace ProductAPI.Application.Interfaces
{
    public interface IItemRepository
    {
        Task<IEnumerable<Item>> GetByProductIdAsync(int productId);
    }
}
