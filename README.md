# Sistema de Emisión de Seguros de Auto

API REST desarrollada como parte de la prueba técnica para Seguros LAFISE S.A.

El sistema permite gestionar clientes, vehículos, coberturas y pólizas de seguros de auto, incluyendo la emisión de pólizas mediante el cálculo automático de la prima total según las coberturas seleccionadas.

## Tecnologías

- C#
  .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Code First
- Entity Framework Core Migrations

## Requisitos previos

Para ejecutar el proyecto se necesita tener instalado:

- .NET 10
- SQL Server
- Git
- Entity Framework Core CLI

## Instrucciones

### 1. Clonar el repositorio

```bash
git clone git@github.com:GuerreroG01/sistema_de_polizas_auto.git
cd sistema_de_polizas_auto
```

### 2. Configurar las variables de entorno

Crear el archivo `.env` a partir de `.env.template`:

```powershell
Copy-Item .env.template .env
```

### 3. Restaurar las dependencias

```bash
dotnet restore
```

### 4. Aplicar las migraciones a la base de datos

```bash
dotnet ef migrations add InitialMigration
```
```bash
dotnet ef database update
```

### 5. Ejecutar la API

```bash
dotnet run
```

## Colección de Postman

La colección se encuentra en el directorio raíz del proyecto:

```text
postman_collection
```

## Arquitectura

- **Controllers:** Exposición de los endpoints HTTP.
- **Services:** Contienen la lógica de negocio y validaciones.
- **Repositories:** Acceso a datos mediante Entity Framework Core.
- **Models:** Entidades del dominio.
- **DTOs:** Objetos utilizados para las solicitudes y respuestas de la API.
- **Data:** Configuración de Entity Framework Core, configuraciones de entidades y datos iniciales.
- **Migrations:** Migraciones de Entity Framework Core para la creación y actualización de la base de datos.