using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Application.DTOs.Wishlist
{
    public class WishlistResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Image { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
