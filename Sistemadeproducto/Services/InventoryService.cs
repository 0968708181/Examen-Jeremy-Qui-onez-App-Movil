using Sistemadeproducto.Models;

namespace Sistemadeproducto.Services
{
    public class InventoryService : IInventoryService
    {
        // NOTA: Esta implementación usa almacenamiento en memoria para simplicidad.
        // Para producción, implementar SQLite con Entity Framework Core:
        // 1. Agregar paquete: Microsoft.EntityFrameworkCore.Sqlite
        // 2. Crear DbContext con DbSet<Product>
        // 3. Implementar métodos async con Entity Framework
        // 4. Manejar migraciones de base de datos

        private readonly List<Product> _products;
        private int _nextId;

        public InventoryService()
        {
            _products = new List<Product>();
            _nextId = 1;
            // Agregar algunos productos de ejemplo
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            _products.AddRange(new[]
            {
                new Product
                {
                    Id = _nextId++,
                    Name = "Laptop Dell XPS 13",
                    Description = "Laptop ultradelgada de alto rendimiento",
                    Price = 1299.99m,
                    StockQuantity = 15,
                    Category = "Electrónicos",
                    CreatedDate = DateTime.Now.AddDays(-30),
                    LastModifiedDate = DateTime.Now.AddDays(-5)
                },
                new Product
                {
                    Id = _nextId++,
                    Name = "Mouse Logitech MX Master 3",
                    Description = "Mouse inalámbrico ergonómico",
                    Price = 99.99m,
                    StockQuantity = 8,
                    Category = "Accesorios",
                    CreatedDate = DateTime.Now.AddDays(-20),
                    LastModifiedDate = DateTime.Now.AddDays(-2)
                },
                new Product
                {
                    Id = _nextId++,
                    Name = "Monitor Samsung 27\"",
                    Description = "Monitor 4K UHD de 27 pulgadas",
                    Price = 399.99m,
                    StockQuantity = 25,
                    Category = "Electrónicos",
                    CreatedDate = DateTime.Now.AddDays(-15),
                    LastModifiedDate = DateTime.Now.AddDays(-1)
                },
                new Product
                {
                    Id = _nextId++,
                    Name = "Teclado Mecánico RGB",
                    Description = "Teclado gaming con switches mecánicos",
                    Price = 149.99m,
                    StockQuantity = 3,
                    Category = "Accesorios",
                    CreatedDate = DateTime.Now.AddDays(-10),
                    LastModifiedDate = DateTime.Now
                }
            });
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            await Task.Delay(100); // Simular latencia de red/base de datos
            return _products.OrderBy(p => p.Name).ToList();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            await Task.Delay(50);
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public async Task<Product> AddProductAsync(Product product)
        {
            await Task.Delay(100);

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("El nombre del producto es requerido");

            if (product.Price <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0");

            if (product.StockQuantity < 0)
                throw new ArgumentException("La cantidad en stock no puede ser negativa");

            product.Id = _nextId++;
            product.CreatedDate = DateTime.Now;
            product.LastModifiedDate = DateTime.Now;

            _products.Add(product);
            return product;
        }

        public async Task<Product> UpdateProductAsync(Product product)
        {
            await Task.Delay(100);

            var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct == null)
                throw new KeyNotFoundException($"Producto con ID {product.Id} no encontrado");

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("El nombre del producto es requerido");

            if (product.Price <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0");

            if (product.StockQuantity < 0)
                throw new ArgumentException("La cantidad en stock no puede ser negativa");

            // Actualizar propiedades
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.StockQuantity = product.StockQuantity;
            existingProduct.Category = product.Category;
            existingProduct.LastModifiedDate = DateTime.Now;

            return existingProduct;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            await Task.Delay(50);

            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return false;

            _products.Remove(product);
            return true;
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            await Task.Delay(100);

            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllProductsAsync();

            var term = searchTerm.ToLowerInvariant();
            return _products
                .Where(p => p.Name.ToLowerInvariant().Contains(term) ||
                           p.Description.ToLowerInvariant().Contains(term) ||
                           p.Category.ToLowerInvariant().Contains(term))
                .OrderBy(p => p.Name)
                .ToList();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category)
        {
            await Task.Delay(100);

            if (string.IsNullOrWhiteSpace(category))
                return await GetAllProductsAsync();

            return _products
                .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Name)
                .ToList();
        }

        public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
        {
            await Task.Delay(50);
            return _products.Where(p => p.IsLowStock).OrderBy(p => p.StockQuantity).ToList();
        }
    }
}
