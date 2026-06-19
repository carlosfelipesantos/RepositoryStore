using Microsoft.EntityFrameworkCore;
using RepositoryStore.Data;
using RepositoryStore.Entities;

namespace RepositoryStore.Repositories
{
    public class ProductRepository(AppDbContext context)
    {
        public async Task<Product> CreateAsync(Product product) 
        {
            await context.Products.AddAsync(product);
            await context.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await context.Products.FirstOrDefaultAsync(x => x.Id ==id);
        }

        public async Task<List<Product>?> GetAllAsync()
        {
            return await context.Products.ToListAsync();
        }


        public async Task<Product> UpdateAsync(Product product)
        { 
             context.Products.Update(product);
            await context.SaveChangesAsync();
            return product ;
        }

        public async Task<Product> DeleteAsync(Product product)
        {
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return product;
        }



    }
}
