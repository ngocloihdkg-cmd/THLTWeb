using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebBanHang_Lab03.Models;
using WebBanHang_Lab03.Repositories;

namespace WebBanHang_Lab03.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminProductsController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IWebHostEnvironment _environment;

        public AdminProductsController(IProductRepository productRepository, IWebHostEnvironment environment)
        {
            _productRepository = productRepository;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products.OrderBy(p => p.CategoryId).ThenBy(p => p.Name));
        }

        public IActionResult Create()
        {
            PopulateCategories();
            return View(new AdminProductFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminProductFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateCategories(model.CategoryId);
                return View(model);
            }

            var product = new Product
            {
                Name = model.Name,
                Price = model.Price,
                Description = model.Description,
                ImageUrl = await SaveImageAsync(model.ImageFile, model.ImageUrl),
                CategoryId = model.CategoryId
            };

            await _productRepository.AddAsync(product);
            TempData["AdminMessage"] = "Đã thêm sản phẩm mới.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            PopulateCategories(product.CategoryId);
            return View(new AdminProductFormViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                ExistingImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdminProductFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                PopulateCategories(model.CategoryId);
                return View(model);
            }

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var newImageUrl = await SaveImageAsync(model.ImageFile, model.ImageUrl, model.ExistingImageUrl);
            if (!string.Equals(product.ImageUrl, newImageUrl, StringComparison.OrdinalIgnoreCase))
            {
                DeleteLocalImage(product.ImageUrl);
            }

            product.Name = model.Name;
            product.Price = model.Price;
            product.Description = model.Description;
            product.ImageUrl = newImageUrl;
            product.CategoryId = model.CategoryId;

            await _productRepository.UpdateAsync(product);
            TempData["AdminMessage"] = "Đã cập nhật sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            DeleteLocalImage(product?.ImageUrl);

            await _productRepository.DeleteAsync(id);
            TempData["AdminMessage"] = "Đã xóa sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        private void PopulateCategories(int selectedCategory = 0)
        {
            var categories = new List<SelectListItem>
            {
                new("Sách thiếu nhi", "1"),
                new("Văn học", "2"),
                new("Kỹ năng - học tập", "3"),
                new("Dụng cụ học tập", "4")
            };

            ViewBag.Categories = new SelectList(categories, "Value", "Text", selectedCategory.ToString());
        }

        private async Task<string?> SaveImageAsync(IFormFile? imageFile, string? imageUrl, string? existingImageUrl = null)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                return string.IsNullOrWhiteSpace(imageUrl) ? existingImageUrl : imageUrl.Trim();
            }

            var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(uploadsRoot);

            var extension = Path.GetExtension(imageFile.FileName);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadsRoot, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return $"/uploads/products/{fileName}";
        }

        private void DeleteLocalImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var absolutePath = Path.Combine(_environment.WebRootPath, relativePath);

            if (System.IO.File.Exists(absolutePath))
            {
                System.IO.File.Delete(absolutePath);
            }
        }
    }
}
