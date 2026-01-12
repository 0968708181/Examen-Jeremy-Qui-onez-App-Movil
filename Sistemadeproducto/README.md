# Sistema de Gestión de Productos

Una aplicación móvil desarrollada con .NET MAUI Blazor Hybrid para la gestión de inventario básico de productos.

## Características Principales

### ✅ Funcionalidades Implementadas
- **Registro de productos**: Crear nuevos productos con nombre, descripción, precio, stock y categoría
- **Edición de productos**: Modificar la información de productos existentes
- **Eliminación de productos**: Remover productos del inventario
- **Control de stock**: Seguimiento de cantidades disponibles con indicadores de stock bajo
- **Búsqueda y filtrado**: Buscar productos por nombre, descripción o categoría
- **Dashboard**: Vista general con estadísticas del inventario

### 🏗️ Arquitectura
- **Framework**: .NET MAUI Blazor Hybrid
- **Patrón**: MVVM (Model-View-ViewModel)
- **Almacenamiento**: En memoria (preparado para SQLite)
- **UI**: Bootstrap + Font Awesome + CSS personalizado

## Estructura del Proyecto

```
Sistemadeproducto/
├── Models/
│   └── Product.cs                 # Modelo de datos del producto
├── Services/
│   ├── IInventoryService.cs       # Interfaz del servicio de inventario
│   └── InventoryService.cs        # Implementación del servicio
├── ViewModels/
│   ├── ViewModelBase.cs           # Clase base para ViewModels
│   ├── Command.cs                 # Implementación del patrón Command
│   ├── ProductListViewModel.cs    # ViewModel para lista de productos
│   └── ProductDetailViewModel.cs  # ViewModel para detalle de productos
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor       # Layout principal
│   │   └── NavMenu.razor          # Menú de navegación
│   └── Pages/
│       ├── Home.razor             # Dashboard principal
│       ├── Products.razor         # Lista de productos
│       └── ProductDetail.razor    # Crear/editar productos
└── Platforms/                     # Configuraciones específicas de plataforma
```

## Requisitos del Sistema

- .NET 9.0 SDK
- Visual Studio 2022 o Visual Studio Code
- Android SDK (para desarrollo Android)
- Xcode (para desarrollo iOS, solo en macOS)

## Instalación y Ejecución

### 1. Clonar el repositorio
```bash
git clone <url-del-repositorio>
cd Sistemadeproducto
```

### 2. Restaurar dependencias
```bash
dotnet restore
```

### 3. Ejecutar la aplicación

#### Windows
```bash
dotnet run --framework net9.0-windows10.0.19041.0
```

#### Android
```bash
dotnet run --framework net9.0-android
```

#### iOS (solo en macOS)
```bash
dotnet run --framework net9.0-ios
```

## Uso de la Aplicación

### Dashboard Principal
- Vista general con estadísticas del inventario
- Accesos rápidos a funciones principales
- Indicadores de productos totales, stock bajo y valor del inventario

### Gestión de Productos
1. **Ver Productos**: Lista completa con filtros y búsqueda
2. **Agregar Producto**: Formulario para crear nuevos productos
3. **Editar Producto**: Modificar información existente
4. **Eliminar Producto**: Remover productos del inventario

### Campos del Producto
- **Nombre**: Identificador único del producto (requerido)
- **Descripción**: Información adicional del producto
- **Precio**: Costo unitario (requerido, mayor a 0)
- **Stock**: Cantidad disponible (requerido, mayor o igual a 0)
- **Categoría**: Clasificación del producto

## Características Técnicas

### Validación de Datos
- Validación en tiempo real de campos requeridos
- Validación de tipos de datos (números, texto)
- Mensajes de error informativos

### Interfaz de Usuario
- Diseño responsivo con Bootstrap
- Iconografía con Font Awesome
- Tema consistente y moderno
- Indicadores visuales de estado (stock bajo, disponible, agotado)

### Arquitectura MVVM
- Separación clara entre lógica de negocio y presentación
- ViewModels reutilizables
- Commands para acciones de usuario
- Data binding bidireccional

## Próximas Mejoras

### Persistencia de Datos
- Implementar SQLite para almacenamiento local
- Sincronización con servicios web
- Backup y restauración de datos

### Funcionalidades Adicionales
- Códigos de barras / QR
- Categorías jerárquicas
- Reportes y estadísticas avanzadas
- Notificaciones de stock bajo
- Importación/exportación de datos

### Mejoras de UX
- Diálogos de confirmación nativos
- Animaciones y transiciones
- Modo oscuro
- Soporte multi-idioma

## Contribución

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/nueva-funcionalidad`)
3. Commit tus cambios (`git commit -am 'Agrega nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/nueva-funcionalidad`)
5. Abre un Pull Request

## Licencia

Este proyecto está bajo la Licencia MIT. Ver el archivo `LICENSE` para más detalles.

## Soporte

Para soporte técnico o preguntas sobre el proyecto, por favor contacta al equipo de desarrollo.
