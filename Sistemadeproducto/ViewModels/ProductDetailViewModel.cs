using Sistemadeproducto.Models;
using Sistemadeproducto.Services;

namespace Sistemadeproducto.ViewModels
{
    public class ProductDetailViewModel : ViewModelBase
    {
        private readonly IInventoryService _inventoryService;
        private Product _product;
        private bool _isNewProduct;
        private bool _isLoading;
        private bool _isEditing;
        private string _errorMessage = string.Empty;

        public ProductDetailViewModel(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
            _product = new Product();

            SaveCommand = new Command(async () => await SaveProductAsync(), () => CanSave());
            DeleteCommand = new Command(async () => await DeleteProductAsync(), () => CanDelete());
            CancelCommand = new Command(() => Cancel());
            ToggleEditCommand = new Command(() => ToggleEdit());
        }

        public Product Product
        {
            get => _product;
            private set => SetProperty(ref _product, value);
        }

        public bool IsNewProduct
        {
            get => _isNewProduct;
            private set
            {
                if (SetProperty(ref _isNewProduct, value))
                {
                    OnPropertyChanged(nameof(CanEdit));
                    OnPropertyChanged(nameof(PageTitle));
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            private set => SetProperty(ref _isLoading, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            private set
            {
                if (SetProperty(ref _isEditing, value))
                {
                    SaveCommand.RaiseCanExecuteChanged();
                    DeleteCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            private set => SetProperty(ref _errorMessage, value);
        }

        public bool CanEdit => !_isNewProduct || IsEditing;
        public string PageTitle => IsNewProduct ? "Nuevo Producto" : $"Producto: {Product.Name}";

        public Command SaveCommand { get; }
        public Command DeleteCommand { get; }
        public Command CancelCommand { get; }
        public Command ToggleEditCommand { get; }

        public async Task LoadProductAsync(int productId)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                if (productId == 0)
                {
                    // Nuevo producto
                    Product = new Product();
                    IsNewProduct = true;
                    IsEditing = true;
                }
                else
                {
                    // Cargar producto existente
                    var product = await _inventoryService.GetProductByIdAsync(productId);
                    if (product == null)
                    {
                        ErrorMessage = "Producto no encontrado";
                        return;
                    }

                    Product = product;
                    IsNewProduct = false;
                    IsEditing = false;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar el producto: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private bool CanSave()
        {
            return IsEditing &&
                   !string.IsNullOrWhiteSpace(Product.Name) &&
                   Product.Price > 0 &&
                   Product.StockQuantity >= 0;
        }

        private async Task SaveProductAsync()
        {
            if (!CanSave())
                return;

            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                Product result;
                if (IsNewProduct)
                {
                    result = await _inventoryService.AddProductAsync(Product);
                }
                else
                {
                    result = await _inventoryService.UpdateProductAsync(Product);
                }

                Product = result;
                IsNewProduct = false;
                IsEditing = false;

                // Aquí podríamos navegar de vuelta a la lista o mostrar un mensaje de éxito
                // Por ahora, solo cambiamos el estado
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar el producto: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private bool CanDelete()
        {
            return !IsNewProduct && !IsEditing;
        }

        private async Task DeleteProductAsync()
        {
            if (!CanDelete())
                return;

            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                // Simplificar eliminación sin diálogo de confirmación por ahora
                var success = await _inventoryService.DeleteProductAsync(Product.Id);
                if (!success)
                {
                    ErrorMessage = "No se pudo eliminar el producto.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar el producto: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void Cancel()
        {
            if (IsNewProduct)
            {
                // Para nuevo producto, podríamos navegar de vuelta
                // Por ahora, solo limpiamos el formulario
                Product = new Product();
            }
            else
            {
                // Para producto existente, cancelamos la edición
                IsEditing = false;
            }
        }

        private void ToggleEdit()
        {
            if (!IsNewProduct)
            {
                IsEditing = !IsEditing;
            }
        }
    }
}
