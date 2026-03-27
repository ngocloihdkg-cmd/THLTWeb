using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace WebBanHang_Lab03.Models
{
    public class AdminProductFormViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        [Display(Name = "Link ảnh")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Tải ảnh từ máy")]
        public IFormFile? ImageFile { get; set; }

        public string? ExistingImageUrl { get; set; }

        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }
    }
}
