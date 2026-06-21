using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductAPI.Domain.Events
{
    public class ProductUpdatedEvent
    {
        public int ProductId { get; set; }

        public DateTime UpdatedOn { get; set; }
    }
}
