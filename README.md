# ZenTekLabs Products

Production-oriented coding test project containing a .NET 6 Products API, tests, and a React client.

## Run the API

```powershell
dotnet run --project .\src\ZenTekLabs.Products.Api\ZenTekLabs.Products.Api.csproj
```

The secured product endpoints use:

```text
X-Api-Key: dev-products-api-key
```

## Run the Frontend

```powershell
cd .\web
npm install
npm run dev
```

Optional environment variables:

```text
VITE_API_BASE_URL=http://localhost:5215
VITE_PRODUCTS_API_KEY=dev-products-api-key
```

## API Endpoints

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| GET | `/health` | Anonymous | Health check |
| POST | `/api/products` | API key | Create a product |
| GET | `/api/products` | API key | List products |
| GET | `/api/products?colour=Blue` | API key | List products by colour |

## Architecture

```mermaid
flowchart LR
    Web[React Products UI] -->|HTTPS + API key| ProductsApi[Products API]
    ProductsApi --> ProductStore[(Products Store)]
    ProductsApi -->|ProductCreated event| Broker[(Message Broker)]
    Orders[Orders Service] -->|reads catalogue| ProductsApi
    Orders -->|OrderPlaced event| Broker
    Broker --> Payments[Payments Service]
    Broker --> Reporting[Reporting / Analytics]
    Payments -->|PaymentCaptured event| Broker
```

In a fuller distributed system the Products API would persist to a database, publish product lifecycle events to a broker, and expose read APIs for services such as Orders. Orders and Payments would communicate asynchronously through events to reduce coupling.

## Test

```powershell
dotnet restore .\ZenTekLabs.Products.slnx --ignore-failed-sources
dotnet test .\ZenTekLabs.Products.slnx --no-restore
```
