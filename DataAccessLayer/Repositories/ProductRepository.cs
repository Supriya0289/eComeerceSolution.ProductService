

using eCommerce.DataAccessLayer.Entities;
using eCommerce.DataAccessLayer.Context;
using eCommerce.DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace eCommerce.DataAccessLayer.Repositories;

public class ProductRepository : IProductsRepository
{
    private readonly ApplicationDbContext applicationDbContext;
    public ProductRepository(ApplicationDbContext _context)
    {
        applicationDbContext = _context;

    }
    public async Task<Product?> AddProduct(Product product)
    {
       applicationDbContext.Products.Add(product);
        await applicationDbContext.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteProduct(Guid productID)
    {
       Product? existingProduct= await applicationDbContext.Products.FirstOrDefaultAsync(temp => temp.ProductId  == productID);
        if (existingProduct == null)
        {
            return false;
        }
        applicationDbContext.Products.Remove(existingProduct);
        int affectrows=await applicationDbContext.SaveChangesAsync();
        return affectrows >0;
    }

    public async Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
       return await applicationDbContext.Products.FirstOrDefaultAsync(conditionExpression);
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await applicationDbContext.Products.ToListAsync();
    }

    public async Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {

        return await applicationDbContext.Products.Where(conditionExpression).ToListAsync();
    }

    public async Task<Product?> UpdateProduct(Product product)
    {
        Product? existingproduct = await applicationDbContext.Products.FirstOrDefaultAsync(temp => temp.ProductId == product.ProductId);
        if (existingproduct == null)
        {
            return null;
        }
        existingproduct.ProductName = product.ProductName;
        existingproduct.UnitPrice = product.UnitPrice;
        existingproduct.QuantityInStock = product.QuantityInStock;
        existingproduct.Category = product.Category;
        await applicationDbContext.SaveChangesAsync();
        return existingproduct;
    }
    }
