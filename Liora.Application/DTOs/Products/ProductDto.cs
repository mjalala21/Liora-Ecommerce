using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Application.DTOs.Products
{
    public class ProductDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public decimal OriginalPrice { get; set; }

        public decimal Rating { get; set; }

        public int Reviews { get; set; }

        public string Image { get; set; } = string.Empty;

        public string Material { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int Stock { get; set; }

        public bool Active { get; set; }

        public bool Featured { get; set; }

        public bool InStock { get; set; }
    }
}
