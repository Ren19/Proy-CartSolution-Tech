# Cart Solution API

## Requisitos del Sistema
- Visual Studio 2022
- .NET 8 SDK
- Postman (para pruebas de API)

## Instrucciones para Ejecutar las Pruebas Localmente

### 1. Abrir el Proyecto
1. Abrir **Visual Studio 2022**
2. Abrir la solución `CartSolution.sln`
3. Compilar la solución (`Ctrl + Shift + B`)

### 2. Ejecutar la API
1. Establecer `Cart.Api` como proyecto de inicio
2. Ejecutar el proyecto (`F5` o `Ctrl + F5`)
3. La API se ejecutará en: `https://localhost:7246` o `http://localhost:5000`
4. Swagger UI estará disponible en: `https://localhost:7246/swagger`

### 3. Ejecutar Pruebas con Postman
1. Abrir **Postman**
2. Importar la colección: `CartSolution_Postman.json` (ubicada en la raíz de la solución)
3. La colección incluye:
   - **Flujo básico**: 8 endpoints principales
   - **Casos de error**: 6 escenarios de validación
4. Ejecutar las pruebas en orden para verificar el funcionamiento completo

### 4. Endpoints Disponibles
- `GET /api/cart` - Obtener carrito
- `POST /api/cart/item` - Agregar item al carrito  
- `PUT /api/cart/item` - Actualizar item del carrito
- `PATCH /api/cart/item/quantity` - Cambiar cantidad de item
- `DELETE /api/cart/item/{productId}` - Eliminar item del carrito

### 5. Configuración
- La API usa persistencia **en memoria** por defecto
- El archivo `product.json` contiene las reglas de validación
