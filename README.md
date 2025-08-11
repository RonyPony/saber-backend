# SaberMas API

API de preguntas y respuestas desarrollada en .NET 8 con arquitectura en capas.

## Características

- **Autenticación JWT**: Sistema de login y registro de usuarios
- **Gestión de Categorías**: CRUD de categorías con imágenes en base64
- **Sistema de Preguntas**: Preguntas con múltiples respuestas y una correcta
- **Arquitectura en Capas**: Separación clara de responsabilidades

## Estructura del Proyecto

```
saberMas/
├── Controllers/          # Controladores de la API
├── Services/            # Lógica de negocio
├── Data/               # Contexto de Entity Framework
├── Models/             # Entidades del dominio
├── DTOs/               # Objetos de transferencia de datos
└── Helpers/            # Utilidades (JWT, etc.)
```

## Endpoints Disponibles

### Autenticación
- `POST /api/auth/login` - Login de usuario
- `POST /api/auth/registro` - Registro de usuario

### Categorías
- `GET /api/categorias` - Lista todas las categorías
- `GET /api/categorias/{id}` - Obtiene una categoría por ID
- `POST /api/categorias` - Crea una nueva categoría

### Preguntas
- `GET /api/preguntas/aleatoria/{categoriaId}` - Obtiene una pregunta aleatoria de una categoría específica
- `GET /api/preguntas/categoria/{categoriaId}` - Preguntas por categoría
- `POST /api/preguntas` - Crea una nueva pregunta con sus respuestas

## Configuración

### 1. Base de Datos
La aplicación está configurada para usar SQL Server local. Asegúrate de:

1. Tener SQL Server instalado y ejecutándose
2. Modificar la cadena de conexión en `appsettings.json` si es necesario
3. Ejecutar las migraciones: `dotnet ef database update`

### 2. JWT
La configuración de JWT está en `appsettings.json`. Puedes modificar:
- `Key`: Clave secreta para firmar tokens
- `Issuer`: Emisor del token
- `Audience`: Audiencia del token

## Instalación y Ejecución

1. **Restaurar dependencias**:
   ```bash
   dotnet restore
   ```

2. **Crear base de datos**:
   ```bash
   dotnet ef database update
   ```

3. **Ejecutar la aplicación**:
   ```bash
   dotnet run
   ```

4. **Acceder a Swagger**:
   ```
   https://localhost:7000/swagger
   ```

## Modelos de Datos

### Usuario
- Correo electrónico (único)
- Número telefónico
- Clave (encriptada con BCrypt)

### Categoría
- Nombre
- Imagen en base64

### Pregunta
- Texto de la pregunta
- Relación con categoría
- Múltiples respuestas

### Respuesta
- Texto de la respuesta
- Indicador de respuesta correcta (booleano)

## Tecnologías Utilizadas

- **.NET 8**
- **Entity Framework Core**
- **SQL Server**
- **JWT Bearer Authentication**
- **BCrypt para encriptación**
- **AutoMapper**
- **Swagger/OpenAPI**

## Notas de Seguridad

- Las claves se encriptan usando BCrypt
- Los tokens JWT tienen expiración de 7 días
- Se valida la unicidad del correo electrónico
- Solo se permite una respuesta correcta por pregunta
