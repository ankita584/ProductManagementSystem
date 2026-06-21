using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductAPI.Application.DTOs
{
    public class ProductResponseDto
    {
        public int Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }
    }
    
}
