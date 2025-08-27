# UserApi Makefile
# For macOS/Linux development

.PHONY: help build run test clean restore migrate docker-build docker-up docker-down docker-logs

# Default target
help:
	@echo "Available commands:"
	@echo "  build        - Build the project"
	@echo "  run          - Run the project locally"
	@echo "  test         - Run tests"
	@echo "  clean        - Clean build artifacts"
	@echo "  restore      - Restore NuGet packages"
	@echo "  migrate      - Run Entity Framework migrations"
	@echo "  docker-build - Build Docker image"
	@echo "  docker-up    - Start Docker containers"
	@echo "  docker-down  - Stop Docker containers"
	@echo "  docker-logs  - Show Docker logs"

# Build the project
build:
	dotnet build

# Run the project locally
run:
	dotnet run --project src/UserApi

# Run tests
test:
	dotnet test

# Clean build artifacts
clean:
	dotnet clean
	rm -rf src/UserApi/bin src/UserApi/obj
	rm -rf tests/UserApi.Tests/bin tests/UserApi.Tests/obj

# Restore NuGet packages
restore:
	dotnet restore

# Run Entity Framework migrations
migrate:
	dotnet ef database update --project src/UserApi

# Create initial migration
migration:
	dotnet ef migrations add InitialCreate --project src/UserApi

# Build Docker image
docker-build:
	docker build -t userapi:latest .

# Start Docker containers
docker-up:
	docker-compose up -d

# Stop Docker containers
docker-down:
	docker-compose down

# Show Docker logs
docker-logs:
	docker-compose logs -f

# Show Docker logs for specific service
docker-logs-api:
	docker-compose logs -f userapi

docker-logs-mysql:
	docker-compose logs -f mysql

# Remove Docker containers and volumes
docker-clean:
	docker-compose down -v
	docker system prune -f

# Install Entity Framework tools globally
install-ef:
	dotnet tool install --global dotnet-ef

# Update Entity Framework tools
update-ef:
	dotnet tool update --global dotnet-ef

# Format code
format:
	dotnet format

# Check code formatting
format-check:
	dotnet format --verify-no-changes

# Run with specific environment
run-dev:
	ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/UserApi

run-prod:
	ASPNETCORE_ENVIRONMENT=Production dotnet run --project src/UserApi

# Publish for production
publish:
	dotnet publish src/UserApi -c Release -o ./publish

# Health check
health:
	curl -f http://localhost:5000/health || echo "Service is not healthy" 