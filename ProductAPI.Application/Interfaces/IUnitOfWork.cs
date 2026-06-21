using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductAPI.Application.Interfaces
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }

        Task<int> SaveChangesAsync();
    }
}
