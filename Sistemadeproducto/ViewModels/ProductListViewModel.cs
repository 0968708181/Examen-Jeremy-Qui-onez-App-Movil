using Sistemadeproducto.Models;
using Sistemadeproducto.Services;

namespace Sistemadeproducto.ViewModels
{
    public class ProductListViewModel : ViewModelBase
    {
        private readonly IInventoryService _inventoryService;
        private IEnumerable<Product> _products = new List<Product>();
        private IEnumerable<Product> _filteredProducts = new List<Product>();
        private string _searchTerm = string.Empty;
        private string _selectedCategory = string.Empty;
        private bool _isLoading;
        private bool _showLowStockOnly;

        public ProductListViewModel(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
            LoadProductsCommand = new Command(async () => await LoadProductsAsync());
            SearchCommand = new Command(async () => await SearchProductsAsync());
            FilterByCategoryCommand = new Command<string>(async (category) => await FilterByCategoryAsync(category));
            ToggleLowStockFilterCommand = new Command(async () => await ToggleLowStockFilterAsync());
        }

        public IEnumerable<Product> Products
        {
            get => _filteredProducts;
            private set => SetProperty(ref _filteredProducts, value);
        }

        public string SearchTerm
        {
            get => _searchTerm;
            set
            {
                if (SetProperty(ref _searchTerm, value))
                {
                    SearchCommand.Execute(null);
                }
            }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                {
                    FilterByCategoryCommand.Execute(value);
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            private set => SetProperty(ref _isLoading, value);
        }

        public bool ShowLowStockOnly
        {
            get => _showLowStockOnly;
            set
            {
                if (SetProperty(ref _showLowStockOnly, value))
                {
                    ToggleLowStockFilterCommand.Execute(null);
                }
            }
        }

        public IEnumerable<string> Categories => _products
            .Select(p => p.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        public int TotalProducts => _products.Count();
        public int LowStockProducts => _products.Count(p => p.IsLowStock);
        public decimal TotalInventoryValue => _products.Sum(p => p.Price * p.StockQuantity);

        public Command LoadProductsCommand { get; }
        public Command SearchCommand { get; }
        public Command<string> FilterByCategoryCommand { get; }
        public Command ToggleLowStockFilterCommand { get; }

        public async Task LoadProductsAsync()
        {
            try
            {
                IsLoading = true;
                _products = await _inventoryService.GetAllProductsAsync();
                await ApplyFiltersAsync();
                OnPropertyChanged(nameof(Categories));
                OnPropertyChanged(nameof(TotalProducts));
                OnPropertyChanged(nameof(LowStockProducts));
                OnPropertyChanged(nameof(TotalInventoryValue));
            }
            catch (Exception ex)
            {
                // En una aplicación real, mostraríamos un mensaje de error al usuario
                Console.WriteLine($"Error loading products: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task SearchProductsAsync()
        {
            if (string.IsNullOrWhiteSpace(_searchTerm))
            {
                await ApplyFiltersAsync();
            }
            else
            {
                try
                {
                    IsLoading = true;
                    var searchResults = await _inventoryService.SearchProductsAsync(_searchTerm);
                    Products = _showLowStockOnly ? searchResults.Where(p => p.IsLowStock) : searchResults;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error searching products: {ex.Message}");
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        private async Task FilterByCategoryAsync(string category)
        {
            try
            {
                IsLoading = true;
                if (string.IsNullOrWhiteSpace(category))
                {
                    await ApplyFiltersAsync();
                }
                else
                {
                    var categoryProducts = await _inventoryService.GetProductsByCategoryAsync(category);
                    Products = _showLowStockOnly ? categoryProducts.Where(p => p.IsLowStock) : categoryProducts;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error filtering by category: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task ToggleLowStockFilterAsync()
        {
            await ApplyFiltersAsync();
        }

        private async Task ApplyFiltersAsync()
        {
            try
            {
                IsLoading = true;

                IEnumerable<Product> filteredProducts = _products;

                // Aplicar filtro de stock bajo
                if (_showLowStockOnly)
                {
                    filteredProducts = await _inventoryService.GetLowStockProductsAsync();
                }

                // Aplicar filtro de categoría si está seleccionado
                if (!string.IsNullOrWhiteSpace(_selectedCategory))
                {
                    filteredProducts = filteredProducts.Where(p =>
                        p.Category.Equals(_selectedCategory, StringComparison.OrdinalIgnoreCase));
                }

                // Aplicar búsqueda si hay término de búsqueda
                if (!string.IsNullOrWhiteSpace(_searchTerm))
                {
                    var term = _searchTerm.ToLowerInvariant();
                    filteredProducts = filteredProducts.Where(p =>
                        p.Name.ToLowerInvariant().Contains(term) ||
                        p.Description.ToLowerInvariant().Contains(term) ||
                        p.Category.ToLowerInvariant().Contains(term));
                }

                Products = filteredProducts.OrderBy(p => p.Name).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error applying filters: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
