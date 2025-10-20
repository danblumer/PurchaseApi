# 🧾 Purchase API

A RESTful API built in **.NET 9** to manage and convert purchase transactions using real-time exchange rates from the **U.S. Treasury Reporting Rates of Exchange API**.

The project is designed to be **production-ready**, **containerized**, and fully **testable** without external dependencies.

---

## 📘 Features

✅ Store purchase transactions (USD) with validation  
✅ Retrieve stored purchases converted to any supported currency  
✅ Cached exchange rates to minimize API calls  
✅ Error handling when no exchange rate is available within 6 months  
✅ Automated unit tests with mocked external API  
✅ Docker support for production or local development  
✅ Swagger UI for API exploration  

---

## 🏗️ Tech Stack

| Layer | Technology |
|-------|-------------|
| **Language** | C# (.NET 9) |
| **Framework** | ASP.NET Core Web API |
| **Database** | SQLite (local persistent file) |
| **ORM** | Entity Framework Core |
| **Validation** | FluentValidation |
| **HTTP Client** | Typed HttpClient (Treasury API) |
| **Tests** | xUnit + Moq + FluentAssertions |
| **Containerization** | Docker + Docker Compose |
| **Docs** | Swagger UI |

---

## ⚙️ Project Setup

### 🔹 Run Locally

```bash
# 1. Restore dependencies
dotnet restore

# 2. Build the solution
dotnet build

# 3. Run the API
dotnet run --project src/PurchaseApi
```

The API will be available at:
```
http://localhost:5000/swagger
```

---

### 🔹 Run via Docker

```bash
# Build and start containers
docker compose up --build
```

This will:
- Build the API image from the Dockerfile  
- Mount the `data` folder for persistent SQLite storage  
- Expose the API on port `5000`

Visit:
```
http://localhost:5000/swagger
```

To stop the containers:
```bash
docker compose down
```

---

## 🧪 Running Tests

All functional tests are located under `tests/PurchaseApi.Tests`.

```bash
dotnet test
```

The tests cover:
- Purchase creation and persistence  
- Currency conversion using cached and mocked rates  
- Error handling when rates are missing  

---

## 🔗 API Endpoints

### 1️⃣ Create Purchase

**POST** `/api/purchases`

#### Request body
```json
{
  "description": "Laptop purchase",
  "transactionDate": "2025-10-10",
  "amountUsd": 1200.50
}
```

#### Response
```json
{
  "id": "c3f8a1b5-ff84-4cc2-9c83-72361d85cb79",
  "description": "Laptop purchase",
  "transactionDate": "2025-10-10",
  "amountUsd": 1200.5
}
```

#### Example (curl)
```bash
curl -X POST http://localhost:5000/api/purchases   -H "Content-Type: application/json"   -d '{"description":"Laptop purchase","transactionDate":"2025-10-10","amountUsd":1200.50}'
```

---

### 2️⃣ Get Purchase by ID

**GET** `/api/purchases/{id}`

#### Example
```bash
curl http://localhost:5000/api/purchases/c3f8a1b5-ff84-4cc2-9c83-72361d85cb79
```

#### Response
```json
{
  "id": "c3f8a1b5-ff84-4cc2-9c83-72361d85cb79",
  "description": "Laptop purchase",
  "transactionDate": "2025-10-10",
  "amountUsd": 1200.5
}
```

---

### 3️⃣ Convert Purchase to Target Currency

**GET** `/api/purchases/{id}/convert?currency=EUR`

#### Example
```bash
curl "http://localhost:5000/api/purchases/c3f8a1b5-ff84-4cc2-9c83-72361d85cb79/convert?currency=EUR"
```

#### Response
```json
{
  "id": "c3f8a1b5-ff84-4cc2-9c83-72361d85cb79",
  "description": "Laptop purchase",
  "transactionDate": "2025-10-10",
  "amountUsd": 1200.5,
  "currency": "EUR",
  "exchangeRateUsed": 0.91,
  "amountTargetCurrency": 1092.45
}
```

If the conversion rate is not available within 6 months of the purchase date, you’ll receive:

```json
{
  "error": "No exchange rate available within 6 months for EUR."
}
```

---

## 🧩 Architecture Overview

```
PurchaseApi/
 ├── Controllers/
 │    └── PurchaseController.cs
 ├── Data/
 │    └── AppDbContext.cs
 ├── Models/
 │    ├── Purchase.cs
 │    └── ExchangeRate.cs
 ├── Services/
 │    ├── IPurchaseService.cs
 │    ├── PurchaseService.cs
 │    ├── ITreasuryClient.cs
 │    └── TreasuryClient.cs
 ├── Dtos/
 │    └── CreatePurchaseDto.cs
 ├── Validators/
 │    └── PurchaseValidator.cs
 ├── Program.cs
 ├── Dockerfile
 ├── docker-compose.yml
 └── PurchaseApi.Tests/
      ├── PurchaseServiceTests.cs
      └── PurchaseApi.Tests.csproj
```

---

## 🐳 Docker Details

### Dockerfile (summary)
- Multi-stage build:
  - **Build stage**: compiles and publishes app
  - **Runtime stage**: runs API using the .NET ASP.NET image  
- Persists data in `/app/data`
- Exposes port `5000`

### docker-compose.yml
```yaml
version: '3.8'
services:
  purchaseapi:
    build: .
    ports:
      - "5000:5000"
    volumes:
      - ./data:/app/data
    environment:
      - ASPNETCORE_URLS=http://+:5000
```

---

## 🧠 Design Notes

- All currency conversions use the official Treasury Reporting Rates API:
  [https://fiscaldata.treasury.gov/datasets/treasury-reporting-rates-exchange](https://fiscaldata.treasury.gov/datasets/treasury-reporting-rates-exchange)
- The API gracefully handles:
  - Missing or outdated rates (6-month validation)
  - Network errors with retries
- SQLite is used for portability — no external DB installation required.
- Docker ensures the same environment runs locally and in production.

---

## ✅ Submission Checklist

- [x] Requirements #1 and #2 implemented  
- [x] Validations and error handling  
- [x] Local + Docker run support  
- [x] Swagger UI available  
- [x] Unit tests covering business logic  
- [x] Exchange rate caching and fallback logic  

---

### 👨‍💻 Author
**Daniel Blumer**  
October 2025  
