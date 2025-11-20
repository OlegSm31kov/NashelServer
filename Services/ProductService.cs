using Microsoft.EntityFrameworkCore;
using NashelServer.DataBase.Contexts;
using NashelServer.DataBase.Entities;
using NashelServer.Models;
using NashelServer.Models.DTOs;

namespace NashelServer.Services
{
    public interface IProductService
    {
        Task<Product?> GetProductAsync(Guid id, CancellationToken cancellationToken);
        Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken);
        Task<Product> CreateProductAsync(ProductDto dto, CancellationToken cancellationToken);
        Task<Product?> UpdateProductAsync(Guid id, ProductDto dto, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
    public class ProductService: IProductService
    {
        private readonly MyDbContext _context;

        public ProductService (MyDbContext context)
        {
            _context = context;
        }

        public async Task<Product> GetProductAsync(Guid productId, CancellationToken cancellationToken)
        {
            return await _context.Products
                .Include(p => p.Tracks)
                .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);
        }

        public async Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken)
        {
            return await _context.Products
                .OrderByDescending(p => p.Stock > 0)
                .ThenBy(p => p.ArtistName)
                .ToListAsync(cancellationToken);
        }

        public async Task<Product> CreateProductAsync(ProductDto productDto, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                ArtistName = productDto.ArtistName,
                ReleaseTitle = productDto.ReleaseTitle,
                Genre = productDto.Genre,
                Format = productDto.Format,
                Price = productDto.Price,
                Stock = productDto.Stock,
                CoverUrl = productDto.CoverUrl,
                Description = productDto.Description
            };

            if (productDto.Tracks != null)
            {
                foreach (var t in productDto.Tracks)
                {
                    product.Tracks.Add(new Track
                    {
                        Id = Guid.NewGuid(),
                        Side = t.Side,
                        Index = t.Index,
                        Title = t.Title,
                        DurationSeconds = t.DurationSeconds
                    });
                }
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync(cancellationToken);

            return product;
        }

        public async Task<Product?> UpdateProductAsync(Guid id, ProductDto productDto, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (product is null)
                return null;

            product.ArtistName = productDto.ArtistName;
            product.ReleaseTitle = productDto.ReleaseTitle;
            product.Genre = productDto.Genre;
            product.Format = productDto.Format;
            product.Price = productDto.Price;
            product.Stock = productDto.Stock;
            product.CoverUrl = productDto.CoverUrl;
            product.Description = productDto.Description;

            if (productDto.Tracks != null)
            {
                product.Tracks.Clear();
                foreach (var t in productDto.Tracks)
                {
                    product.Tracks.Add(new Track
                    {
                        Id = Guid.NewGuid(),
                        Side = t.Side,
                        Index = t.Index,
                        Title = t.Title,
                        DurationSeconds = t.DurationSeconds
                    });
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return product;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (product is null)
                return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

    }
}
