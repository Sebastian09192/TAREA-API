# Mi API con Swagger - Proyecto ASP.NET Core

## 📋 Descripción
API REST desarrollada en C# con ASP.NET Core que incluye:
- ✅ Documentación con Swagger/OpenAPI
- ✅ Endpoint predeterminado WeatherForecast
- ✅ CRUD completo con Entity Framework Core
- ✅ Base de datos SQL Server
- ✅ Gestión de Productos y Categorías

## 🚀 Tecnologías
- .NET 6.0 / 7.0 / 8.0
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server / LocalDB
- Swagger/OpenAPI

## 📦 Instalación

1. Clonar el repositorio:
\`\`\`bash
git clone https://github.com/TU_USUARIO/MiApiSwagger.git
cd MiApiSwagger
\`\`\`

2. Restaurar paquetes:
\`\`\`bash
dotnet restore
\`\`\`

3. Configurar la cadena de conexión en `appsettings.json`

4. Crear la base de datos:
\`\`\`bash
dotnet ef database update
\`\`\`

5. Ejecutar el proyecto:
\`\`\`bash
dotnet run
\`\`\`

6. Abrir Swagger en: `https://localhost:XXXX`

## 📝 Endpoints Disponibles

### WeatherForecast
- GET `/api/WeatherForecast`

### Productos
- GET `/api/Productos`
- GET `/api/Productos/{id}`
- POST `/api/Productos`
- PUT `/api/Productos/{id}`
- DELETE `/api/Productos/{id}`

### Categorías
- GET `/api/Categorias`
- GET `/api/Categorias/{id}`
- POST `/api/Categorias`
- PUT `/api/Categorias/{id}`
- DELETE `/api/Categorias/{id}`

## 👨‍💻 Autor
Tu Nombre

## 📄 Licencia
MIT
\`\`\`

### 3. Comandos Git para Subir a GitHub
```bash
# Inicializar repositorio
git init

# Agregar archivos
git add .

# Commit inicial
git commit -m "Initial commit: API con Swagger y CRUD completo"

# Conectar con GitHub (crear repo primero en GitHub)
git remote add origin https://github.com/TU_USUARIO/MiApiSwagger.git

# Subir al repositorio
git push -u origin main
```

---

## ✅ Checklist de Entrega

- [x] Tabla comparativa APIs vs Servicios Web
- [x] Proyecto API con Swagger en C#
- [x] WeatherForecast endpoint predeterminado
- [x] **BONUS:** Base de datos con Entity Framework
- [x] **BONUS:** CRUD completo (Productos y Categorías)
- [x] **BONUS:** Relaciones entre entidades
- [x] **BONUS:** DTOs para validación
- [x] **BONUS:** Datos de prueba precargados
- [x] Preparado para comprimir en .zip
- [x] README.md para GitHub
- [x] .gitignore configurado

---

## 🎯 Puntos Adicionales Implementados

1. ✅ **CRUD Completo:** Dos entidades (Productos y Categorías)
2. ✅ **Base de Datos:** Entity Framework Core con SQL Server
3. ✅ **Relaciones:** One-to-Many entre Categorías y Productos
4. ✅ **Validaciones:** Data Annotations y DTOs
5. ✅ **Filtros:** Query parameters para búsquedas
6. ✅ **Seed Data:** Datos de prueba precargados
7. ✅ **Documentación:** XML comments en Swagger
8. ✅ **GitHub Ready:** Con .gitignore y README

---

## 📸 Cómo Probar en Swagger

1. Ejecuta el proyecto
2. En Swagger UI, verás todos los endpoints
3. Prueba primero `GET /api/WeatherForecast` (predeterminado)
4. Luego prueba `GET /api/Categorias` (verás 4 categorías precargadas)
5. Prueba `GET /api/Productos` (verás 6 productos precargados)
6. Experimenta con POST, PUT y DELETE

---

## 💡 Notas Importantes

- La base de datos se crea automáticamente al ejecutar el proyecto
- Los datos de prueba se insertan en el primer arranque
- Swagger está configurado como página de inicio
- Todos los endpoints tienen documentación XML
- Se incluyen validaciones de modelo y errores personalizados