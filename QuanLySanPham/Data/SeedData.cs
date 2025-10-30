using Microsoft.EntityFrameworkCore;
using QuanLySanPham.Models;

namespace QuanLySanPham.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new AppDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>());

            // Nếu đã có dữ liệu thì bỏ qua
            if (context.Products.Any()) return;

            context.Products.AddRange(
                new Product { Name = "Honda Wave Alpha", Price = 18000000, Stock = 20, Description = "Xe số tiết kiệm xăng, phù hợp sinh viên và công nhân." },
                new Product { Name = "Yamaha Sirius", Price = 21000000, Stock = 15, Description = "Thiết kế thể thao, bền bỉ và dễ bảo dưỡng." },
                new Product { Name = "Honda Vision 2024", Price = 35000000, Stock = 10, Description = "Xe tay ga nhỏ gọn, dễ lái, phù hợp nữ giới." },
                new Product { Name = "Yamaha Grande Hybrid", Price = 42000000, Stock = 8, Description = "Công nghệ hybrid tiết kiệm nhiên liệu, phong cách sang trọng." },
                new Product { Name = "Honda Future Neo", Price = 29000000, Stock = 12, Description = "Xe số cao cấp, khởi động êm, máy bốc." },
                new Product { Name = "Yamaha Exciter 155", Price = 48000000, Stock = 6, Description = "Xe côn tay thể thao, mạnh mẽ dành cho giới trẻ." },
                new Product { Name = "Honda Air Blade 160", Price = 53000000, Stock = 5, Description = "Xe tay ga nam tính, thiết kế hiện đại, động cơ 160cc." },
                new Product { Name = "VinFast Feliz S", Price = 29000000, Stock = 9, Description = "Xe máy điện Việt Nam, pin LFP bền, sạc nhanh." }
            );

            context.SaveChanges();
        }
    }
}
