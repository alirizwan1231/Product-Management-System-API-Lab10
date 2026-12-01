# Product Management System API — SMT Lab 10

A **REST API** for products, built with ASP.NET Core Web API and Entity
Framework Core. It performs full CRUD on the same `dbo.products` table used
in Lab 08 and Lab 09, and accepts a product photo with create and update
requests. This project is Lab 10 of the Software Modeling Technologies
(Lab) course.

**Prepared by:** Ali Rizwan (25-ST-020)
**Class:** BS Software Engineering Technology, Semester 3 (B), PTUT Lahore
**Submitted to:** Sir Umar Hayat

## API endpoints

| Method | URL | Work |
|---|---|---|
| GET | `/api/products` | Get all products (newest first) |
| GET | `/api/products?search=mouse` | Search products by title |
| GET | `/api/products/{id}` | Get one product |
| POST | `/api/products` | Create a product (form data, photo required) |
| PUT | `/api/products/{id}` | Update a product (form data, photo optional) |
| DELETE | `/api/products/{id}` | Delete a product and its photo |

Create and update requests are sent as `multipart/form-data` with the fields
`Title`, `Description`, `Price`, `Quantity`, `Status` and the photo file in
the `Image` field. Photos are validated (only .jpg/.jpeg/.png/.webp, max
2 MB) and saved in `wwwroot/uploads` with a unique name.

## Technology

- ASP.NET Core Web API (.NET 10), controllers
- Entity Framework Core with SQL Server provider
- Request DTO classes keep the entity separate from the API input
- OpenAPI (Swagger) page in development mode

## Database setup

Run `database.sql` to create the `ProductManagementDB` database and the
`dbo.products` table (not needed if Lab 08 already created it), **or** let
Entity Framework create the table with a migration:

```
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## How to run and test

1. Open `ProductManagementSystemAPI/ProductManagementSystemAPI.csproj` in Visual Studio 2022 or later.
2. Press **F5** (or run `dotnet run` inside the project folder).
3. Test the endpoints from the OpenAPI page (`/openapi/v1.json` in the
   browser, or Swagger UI if added), Postman, or the
   `ProductManagementSystemAPI.http` file included in the project.
