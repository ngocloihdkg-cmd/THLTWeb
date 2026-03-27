using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebBanHang_Lab03.Data;

namespace WebBanHang_Lab03.Models
{
    public static class SeedData
    {
        private const string AdminRole = "Admin";
        private const string AdminEmail = "admin@dongho.vn";
        private const string AdminPassword = "Admin@123";

        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            SeedProducts(context);
            SeedAdminAccount(serviceProvider).GetAwaiter().GetResult();
        }

        private static void SeedProducts(ApplicationDbContext context)
        {
            if (context.Products.Any())
            {
                return;
            }

            context.Products.AddRange(
                new Product
                {
                    Name = "Thần Đồng Đất Việt - Tập 1",
                    Price = 45000,
                    Description = "Tuyển tập mở đầu của bộ truyện thiếu nhi gần gũi, nổi bật với tiết tấu vui nhộn và những màn đối đáp thông minh.",
                    ImageUrl = "https://images.unsplash.com/photo-1544947950-fa07a98d237f?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 1
                },
                new Product
                {
                    Name = "Thám Tử Lừng Danh Conan - Tập 1",
                    Price = 55000,
                    Description = "Cuốn truyện dẫn người đọc vào vụ án đầu tiên của Conan, phù hợp cho người yêu thích không khí suy luận và phá án.",
                    ImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 1
                },
                new Product
                {
                    Name = "Doraemon - Tập Chọn Lọc",
                    Price = 48000,
                    Description = "Tuyển tập những câu chuyện kinh điển của Doraemon, dễ đọc, nhẹ nhàng và phù hợp với nhiều lứa tuổi.",
                    ImageUrl = "https://images.unsplash.com/photo-1521587760476-6c12a4b040da?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 1
                },
                new Product
                {
                    Name = "Nhà Giả Kim",
                    Price = 89000,
                    Description = "Tiểu thuyết truyền cảm hứng về hành trình theo đuổi ước mơ, rất hợp cho góc sách phát triển bản thân.",
                    ImageUrl = "https://images.unsplash.com/photo-1495446815901-a7297e633e8d?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 2
                },
                new Product
                {
                    Name = "Tôi Thấy Hoa Vàng Trên Cỏ Xanh",
                    Price = 96000,
                    Description = "Tác phẩm mang không khí trong trẻo và đầy ký niệm, phù hợp cho người yêu văn học Việt Nam.",
                    ImageUrl = "https://images.unsplash.com/photo-1511108690759-009324a90311?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 2
                },
                new Product
                {
                    Name = "Atomic Habits",
                    Price = 145000,
                    Description = "Cuốn sách nổi tiếng về xây dựng thói quen nhỏ nhưng bền vững, phù hợp cho người muốn cải thiện hiệu suất mỗi ngày.",
                    ImageUrl = "https://images.unsplash.com/photo-1516979187457-637abb4f9353?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 3
                },
                new Product
                {
                    Name = "Lập Trình C# Căn Bản",
                    Price = 120000,
                    Description = "Sách nhập môn giúp người học tiếp cận C# theo cách có hệ thống, kèm ví dụ thực hành để áp dụng nhanh.",
                    ImageUrl = "https://images.unsplash.com/photo-1515879218367-8466d910aaa4?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 3
                },
                new Product
                {
                    Name = "Vở Kẻ Ngang Campus 200 Trang",
                    Price = 28000,
                    Description = "Vở giấy dày, viết êm và phù hợp cho học sinh, sinh viên sử dụng hằng ngày.",
                    ImageUrl = "https://images.unsplash.com/photo-1517842645767-c639042777db?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 4
                },
                new Product
                {
                    Name = "Bút Bi Thiên Long TL-027",
                    Price = 7000,
                    Description = "Bút bi nét đều, cầm chắc tay và phù hợp cho nhu cầu ghi chép học tập hoặc văn phòng.",
                    ImageUrl = "https://images.unsplash.com/photo-1583485088034-697b5bc54ccd?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 4
                },
                new Product
                {
                    Name = "Bộ Thước Kẻ Học Sinh",
                    Price = 18000,
                    Description = "Bộ gồm thước thẳng, ê-ke và thước đo góc, cần thiết cho các môn học hình học.",
                    ImageUrl = "https://images.unsplash.com/photo-1506784983877-45594efa4cbe?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 4
                },
                new Product
                {
                    Name = "Bút Chì Gỗ 2B",
                    Price = 12000,
                    Description = "Bút chì viết đậm vừa phải, thích hợp để ghi chú, vẽ phác thảo và làm bài tập.",
                    ImageUrl = "https://images.unsplash.com/photo-1455390582262-044cdead277a?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 4
                },
                new Product
                {
                    Name = "Hộp Màu Sáp 24 Màu",
                    Price = 65000,
                    Description = "Bộ màu tươi sáng dành cho học sinh tiểu học, hỗ trợ tô vẽ và phát triển sự sáng tạo.",
                    ImageUrl = "https://images.unsplash.com/photo-1513364776144-60967b0f800f?auto=format&fit=crop&w=900&q=80",
                    CategoryId = 4
                });

            context.SaveChanges();
        }

        private static async Task SeedAdminAccount(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            if (!await roleManager.RoleExistsAsync(AdminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(AdminRole));
            }

            var adminUser = await userManager.FindByEmailAsync(AdminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    EmailConfirmed = true,
                    FullName = "Quản trị viên"
                };

                var createResult = await userManager.CreateAsync(adminUser, AdminPassword);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException("Không thể tạo tài khoản admin mặc định.");
                }
            }

            if (!await userManager.IsInRoleAsync(adminUser, AdminRole))
            {
                await userManager.AddToRoleAsync(adminUser, AdminRole);
            }
        }
    }
}
