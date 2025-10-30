using Microsoft.EntityFrameworkCore;
using QuanLySanPham.Data;
using QuanLySanPham.Models;
using QuanLySanPham.Repositories.Interfaces;


namespace QuanLySanPham.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) => _db = db;


        public Task<List<Product>> GetAllAsync()
        => _db.Products.OrderBy(p => p.Id).ToListAsync();


        public Task<Product?> GetByIdAsync(int id)
        => _db.Products.FirstOrDefaultAsync(p => p.Id == id);


        public async Task AddAsync(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
        }


        public async Task UpdateAsync(Product product)
        {
            _db.Products.Update(product);
            await _db.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p != null)
            {
                _db.Products.Remove(p);
                await _db.SaveChangesAsync();
            }
        }
    }
}