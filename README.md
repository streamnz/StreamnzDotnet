# UserApi - ASP.NET Core 8 Web API

A production-ready ASP.NET Core 8 Web API for user management with MySQL database, Entity Framework Core, and comprehensive testing.

## 🚀 Features

- **ASP.NET Core 8** with MVC-style controllers
- **MySQL Database** with Pomelo.EntityFrameworkCore.MySql
- **Entity Framework Core** with Code First approach
- **AutoMapper** for entity-DTO mapping
- **FluentValidation** for request validation
- **Swagger/OpenAPI** documentation
- **API Versioning** support
- **Serilog** structured logging
- **Global Exception Handling** middleware
- **xUnit** testing framework
- **Docker** support with multi-stage builds
- **Docker Compose** for local development

## 📋 Requirements

- .NET 8.0 SDK
- MySQL 8.0+ (or Docker)
- Docker & Docker Compose (optional)
- Make (optional, for convenience commands)

## 🏗️ Project Structure

```
StreamnzDotnet/
├── src/
│   └── UserApi/
│       ├── Controllers/     # API Controllers
│       ├── Data/            # Entity Framework DbContext
│       ├── DTOs/            # Data Transfer Objects
│       ├── Mapping/         # AutoMapper profiles
│       ├── Middleware/      # Custom middleware
│       ├── Models/          # Entity models
│       ├── Validators/      # FluentValidation validators
│       ├── appsettings.json # Configuration
│       ├── Program.cs       # Application entry point
│       └── UserApi.csproj   # Project file
├── tests/
│   └── UserApi.Tests/       # Unit and integration tests
├── .env.example             # Environment variables template
├── .gitignore              # Git ignore rules
├── docker-compose.yml      # Docker services
├── Dockerfile              # Multi-stage Docker build
├── Makefile                # Development commands
├── README.md               # This file
└── StreamnzDotnet.sln     # Solution file
```

## 🚀 Quick Start

### 1. Clone and Setup

```bash
git clone https://github.com/streamnz/StreamnzDotnet.git
cd StreamnzDotnet
```

### 2. Environment Configuration

Copy the environment template and configure your database:

```bash
cp env.example .env
# Edit .env with your MySQL credentials
```

### 3. Install Dependencies

```bash
# Restore NuGet packages
dotnet restore

# Install Entity Framework tools globally (if not already installed)
dotnet tool install --global dotnet-ef
```

### 4. Database Setup

```bash
# Create and apply migrations
dotnet ef migrations add InitialCreate --project src/UserApi
dotnet ef database update --project src/UserApi
```

### 5. Run the Application

```bash
# Run locally
dotnet run --project src/UserApi

# Or use Makefile
make run
```

The API will be available at:
- **API**: http://localhost:5000/api/users
- **Swagger UI**: http://localhost:5000

## 🐳 Docker Development

### Using Docker Compose (Recommended for local development)

```bash
# Start all services
make docker-up

# View logs
make docker-logs

# Stop services
make docker-down
```

### Manual Docker Commands

```bash
# Build the image
docker build -t userapi:latest .

# Run with MySQL
docker-compose up -d mysql
docker run -p 5000:80 --env-file .env userapi:latest
```

## 🧪 Testing

```bash
# Run all tests
make test

# Or manually
dotnet test
```

## 📚 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/users` | List users (with pagination) |
| GET | `/api/users/{id}` | Get user by ID |
| POST | `/api/users` | Create new user |
| PUT | `/api/users/{id}` | Update existing user |
| DELETE | `/api/users/{id}` | Delete user |

### Query Parameters for GET /api/users

- `pageNumber` (default: 1) - Page number for pagination
- `pageSize` (default: 10) - Number of items per page
- `searchTerm` - Search in username and email fields

## 🔧 Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `MYSQL_HOST` | MySQL server host | localhost |
| `MYSQL_PORT` | MySQL server port | 3306 |
| `MYSQL_DATABASE` | Database name | userapi_dev |
| `MYSQL_USER` | Database username | root |
| `MYSQL_PASSWORD` | Database password | password |

### Configuration Files

- `appsettings.json` - Base configuration
- `appsettings.Development.json` - Development overrides
- `.env` - Local environment variables (not committed to Git)

## 🛠️ Development Commands

```bash
# Build
make build

# Run locally
make run

# Run tests
make test

# Clean build artifacts
make clean

# Format code
make format

# Check code formatting
make format-check

# Database operations
make migrate
make migration

# Docker operations
make docker-up
make docker-down
make docker-logs
```

## 📊 Database Schema

### Users Table

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| `id` | INT | PRIMARY KEY, AUTO_INCREMENT | Unique user identifier |
| `username` | VARCHAR(100) | UNIQUE, NOT NULL | Username (3-100 chars) |
| `email` | VARCHAR(255) | UNIQUE, NOT NULL | Email address |
| `password` | VARCHAR(255) | NOT NULL | Hashed password |
| `score` | INT | DEFAULT 0 | User score |
| `wallet_address` | VARCHAR(255) | NULL | Cryptocurrency wallet address |
| `wallet_type` | VARCHAR(50) | NULL | Type of wallet |
| `bind_time` | DATETIME | NULL | Wallet binding timestamp |
| `created_at` | DATETIME | DEFAULT CURRENT_TIMESTAMP | Account creation time |
| `updated_at` | DATETIME | DEFAULT CURRENT_TIMESTAMP ON UPDATE | Last update time |

## 🔒 Security Features

- **Password Hashing** using BCrypt
- **Input Validation** with FluentValidation
- **Global Exception Handling** with structured error responses
- **CORS** configuration
- **API Versioning** support

## 📝 Logging

The application uses **Serilog** for structured logging:

- Console output with custom formatting
- Request/response logging
- Error tracking with context
- Performance monitoring

## 🚀 Deployment

### Production Build

```bash
# Publish for production
make publish

# Build Docker image
make docker-build
```

### Environment Variables for Production

```bash
ASPNETCORE_ENVIRONMENT=Production
MYSQL_HOST=your-production-mysql-host
MYSQL_PORT=3306
MYSQL_DATABASE=userapi_prod
MYSQL_USER=your_production_user
MYSQL_PASSWORD=your_secure_password
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Ensure all tests pass
6. Submit a pull request

## 📄 License

This project is licensed under the MIT License.

## 🆘 Support

For issues and questions:
- Create an issue in the GitHub repository
- Check the Swagger documentation at `/swagger` when running locally

## 🔄 Updates and Maintenance

- Keep NuGet packages updated
- Monitor security advisories
- Regular database backups
- Performance monitoring
- Log analysis and rotation 