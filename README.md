# Caso Práctico 1 — Monitor Sísmico por País (.NET 8)

Aplicación web y API construida en **.NET 8** que consulta registros sísmicos de magnitud **M 5.5+** desde **USGS**, los almacena/consulta en **SQL Server** mediante Entity Framework Core y enriquece la búsqueda con metadatos geográficos y bandera desde **REST Countries v5**, mostrándolos en una interfaz **ASP.NET Core MVC** con **Bootstrap 5** y **SweetAlert2**.

---

## Arquitectura de la solución

`Earthquakes.Api`**: Web API en .NET 8 con Swagger/OpenAPI y endpoint `/api/Earthquakes/by-country`, encargada de consultar sismos y combinarlos con la información del país.
`CasoPractico1_SC701`**: Aplicación web MVC en .NET 8 (`HomeController` y `Views/Home/Index.cshtml`) con buscador por país, validación en cliente/servidor, alertas con SweetAlert2, tarjeta de país y tabla de sismos.
`Earthquakes.Contracts`**: DTOs y contratos compartidos entre la API y el proyecto web (`CountryInfoDto`, `EarthquakeDto`, etc.).
`Earthquakes.Data`** *(o capa de datos/servicios)*: Contexto de base de datos (`EarthquakeDb`), consultas con EF Core y servicios de integración (`RestCountriesService` con `IMemoryCache` y mapeo JSON v5, además de la sincronización con USGS).

---

## Fuentes de datos y configuraciones

1. Base de datos SQL Server (`EarthquakeDb`):
   Configura la cadena de conexión en `appsettings.json` de `Earthquakes.Api`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=EarthquakeDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
