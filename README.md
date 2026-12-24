# InventoryHub: Full-Stack Integration

Blazor WebAssembly front-end + ASP.NET Core Minimal API back-end, targeting .NET 10.

## Features
- Product inventory CRUD (GET, POST, PUT, DELETE)
- JSON API responses, server and client validation
- Search, server-side pagination (8 per page), asynchronous calls
- Cancellation of stale GET requests, loading and error messages
- CORS restricted to the local front-end origin
- Thread-safe in-memory storage seeded with three example products

## Run locally
Install .NET 10 SDK. Open **two terminals** at the repository root:

Terminal 1:
```bash
dotnet run --project InventoryHub.API --launch-profile http
```
Terminal 2:
```bash
dotnet run --project InventoryHub.Client --launch-profile http
```
Open http://localhost:5100 . API: http://localhost:5200/api/products .

## JSON example
POST `http://localhost:5200/api/products` with `Content-Type: application/json`:
```json
{"name":"Keyboard","category":"Accessories","quantity":25,"price":49.99}
```
List response format:
```json
{"items":[{"id":1,"name":"Laptop","category":"Electronics","quantity":12,"price":850}],"total":1,"page":1,"pageSize":8}
```
The list response above is an illustrative shape, not an actual response from the seeded API (which initially contains three items).

## Endpoint list
- `GET /api/products?search=&page=1&pageSize=8`
- `GET /api/products/{id}`
- `POST /api/products`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}`

## Verify before submission
1. Run `dotnet build InventoryHub.API` and `dotnet build InventoryHub.Client`.
2. Launch both projects and load the dashboard.
3. Add, edit, search, paginate and delete products.
4. Try invalid name/negative quantity to check 400 responses.
5. Stop the API and confirm a friendly error appears in the client.
6. Check browser network requests and ensure API responses are JSON.

## Limitations
- In-memory storage resets on API restart.
- No authentication or database. Local educational demo only; not production-ready.
- This project was created without a .NET SDK available in the generation environment, so compilation and runtime behavior are **not verified**.
- Upload the extracted source files to a **public GitHub repository** and submit its URL to Coursera.

See `COPILOT_REFLECTION.md` for the assistance summary and remaining verification steps.
