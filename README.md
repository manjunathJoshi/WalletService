# Wallet Service

A RESTful API service for managing user wallets and transactions, built with .NET 8.0. This service provides functionality for user management, wallet deposits, and currency conversion.

## Features

- **User Management**: Create and retrieve users with email validation
- **Wallet Transactions**: Deposit funds with support for multiple currencies
- **Currency Conversion**: Automatic currency conversion using external exchange rate API
- **Database**: SQL Server with Entity Framework Core for data persistence
- **API Documentation**: Swagger/OpenAPI integration for interactive API testing
- **Docker Support**: Containerized deployment ready

## Tech Stack

- **.NET 8.0**: Latest LTS version of .NET
- **Entity Framework Core 8.0**: ORM for database operations
- **SQL Server**: Database for data persistence
- **Swagger/OpenAPI**: API documentation and testing
- **Docker**: Containerization support

## Project Structure

```
WalletService/
├── Controller/          # API Controllers
│   └── WalletsController.cs
├── Services/            # Business logic services
│   ├── IUserService.cs
│   ├── UserService.cs
│   ├── IWalletTransaction.cs
│   ├── ImplWalletTransaction.cs
│   └── CurrencyService.cs
├── Models/              # Domain models
│   ├── User.cs
│   └── WalletTransaction.cs
├── DTO/                 # Data Transfer Objects
│   ├── DepositRequest.cs
│   └── StandardResponse.cs
├── Data/                # Database context
│   └── WalletContext.cs
├── Common/              # Shared utilities
│   └── RestRPC/         # HTTP service abstraction
├── Extensions/          # Service registration extensions
│   ├── ApplicationServiceExtensions.cs
│   └── DataServiceExtensions.cs
├── Migrations/          # Entity Framework migrations
└── Program.cs           # Application entry point
```

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) or [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads)
- [Docker](https://www.docker.com/get-started) (optional, for containerized deployment)

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd WalletService
```

### 2. Configure Database Connection

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=WalletDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;"
  }
}
```

### 3. Run Database Migrations

```bash
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

## API Endpoints

### User Management

#### Get All Users
```http
GET /v1/wallets/users
```

**Response:**
```json
[
  {
    "userId": 1,
    "name": "John Doe",
    "email": "john@example.com",
    "createdOn": "2024-01-01T00:00:00Z",
    "isActive": true,
    "balance": 1000.00
  }
]
```

#### Get User by ID
```http
GET /v1/wallets/user/{id}
```

**Response:**
```json
{
  "userId": 1,
  "name": "John Doe",
  "email": "john@example.com",
  "createdOn": "2024-01-01T00:00:00Z",
  "isActive": true,
  "balance": 1000.00
}
```

#### Create User
```http
POST /v1/wallets/user
Content-Type: application/json

{
  "userName": "John Doe",
  "email": "john@example.com"
}
```

**Response:**
```json
{
  "statusCode": 201,
  "data": {
    "userId": 1
  },
  "message": "User created successfully"
}
```

### Wallet Transactions

#### Deposit Funds
```http
POST /v1/wallets/{id}/deposit
Content-Type: application/json

{
  "amount": 100.00,
  "currency": "EUR"
}
```

**Response:**
```json
{
  "statusCode": 200,
  "data": {
    "id": 1,
    "type": "Credit",
    "closingBalance": 1100.00,
    "createdOn": "2024-01-01T00:00:00Z",
    "referenceId": "REF-123456",
    "userId": 1
  },
  "message": "Deposit successful"
}
```

## Docker Deployment

### Build Docker Image

```bash
docker build -t wallet-service .
```

### Run Docker Container

```bash
docker run -p 8080:8080 -p 8081:8081 \
  -e ConnectionStrings__DefaultConnection="Server=host.docker.internal,1433;Database=WalletDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;" \
  wallet-service
```

### Docker Compose (Recommended)

Create a `docker-compose.yml` file:

```yaml
version: '3.8'

services:
  wallet-service:
    build: .
    ports:
      - "8080:8080"
      - "8081:8081"
    environment:
      - ConnectionStrings__DefaultConnection=Server=sql-server,1433;Database=WalletDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;
    depends_on:
      - sql-server

  sql-server:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong!Passw0rd
    ports:
      - "1433:1433"
```

Run with:
```bash
docker-compose up
```

## Development

### Running in Development Mode

```bash
dotnet run --environment Development
```

This will:
- Enable Swagger UI
- Use development appsettings
- Show detailed error messages

### Creating Migrations

```bash
dotnet ef migrations add MigrationName
```

### Updating Database

```bash
dotnet ef database update
```

## Architecture

The project follows a clean architecture pattern:

- **Controllers**: Handle HTTP requests and responses
- **Services**: Contain business logic and orchestration
- **Models**: Domain entities
- **DTOs**: Data transfer objects for API contracts
- **Data**: Database context and configuration
- **Extensions**: Service registration and configuration

## Currency Conversion

The service integrates with [ExchangeRate-API](https://www.exchangerate-api.com/) for currency conversion. When a deposit is made in a non-USD currency, the service automatically converts it to USD using the current exchange rate.

## Error Handling

The API uses a standardized response format:

```json
{
  "statusCode": 400,
  "data": null,
  "message": "Error description"
}
```

## Security Considerations

- Update the default SQL Server password in production
- Use environment variables or Azure Key Vault for sensitive configuration
- Implement authentication and authorization for production use
- Enable HTTPS in production environments

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For issues and questions, please open an issue in the repository.

