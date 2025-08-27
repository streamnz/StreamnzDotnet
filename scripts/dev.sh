#!/bin/bash

# UserApi Development Scripts
# For macOS/Linux development

set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Function to print colored output
print_status() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

print_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Function to check if command exists
command_exists() {
    command -v "$1" >/dev/null 2>&1
}

# Function to check if .NET is installed
check_dotnet() {
    if ! command_exists dotnet; then
        print_error ".NET 8.0 SDK is not installed. Please install it first."
        exit 1
    fi
    
    local version=$(dotnet --version)
    if [[ ! "$version" =~ ^8\. ]]; then
        print_warning "Expected .NET 8.0, found version $version"
    else
        print_success "Found .NET $version"
    fi
}

# Function to check if Docker is installed
check_docker() {
    if ! command_exists docker; then
        print_warning "Docker is not installed. Docker commands will not work."
        return 1
    fi
    
    if ! command_exists docker-compose; then
        print_warning "Docker Compose is not installed. Docker Compose commands will not work."
        return 1
    fi
    
    print_success "Docker and Docker Compose are available"
    return 0
}

# Function to show help
show_help() {
    echo "UserApi Development Scripts"
    echo ""
    echo "Usage: $0 <command> [options]"
    echo ""
    echo "Commands:"
    echo "  build         - Build the project"
    echo "  run           - Run the project locally"
    echo "  test          - Run tests"
    echo "  clean         - Clean build artifacts"
    echo "  restore       - Restore NuGet packages"
    echo "  migrate       - Run Entity Framework migrations"
    echo "  migration     - Create initial migration"
    echo "  docker-up     - Start Docker containers"
    echo "  docker-down   - Stop Docker containers"
    echo "  docker-logs   - Show Docker logs"
    echo "  docker-build  - Build Docker image"
    echo "  format        - Format code"
    echo "  health        - Health check"
    echo "  help          - Show this help message"
    echo ""
    echo "Examples:"
    echo "  $0 build"
    echo "  $0 run"
    echo "  $0 docker-up"
}

# Function to build the project
build() {
    print_status "Building the project..."
    dotnet build
    print_success "Build completed successfully"
}

# Function to run the project
run() {
    print_status "Running the project..."
    dotnet run --project src/UserApi
}

# Function to run tests
test() {
    print_status "Running tests..."
    dotnet test
    print_success "Tests completed"
}

# Function to clean build artifacts
clean() {
    print_status "Cleaning build artifacts..."
    dotnet clean
    rm -rf src/UserApi/bin src/UserApi/obj 2>/dev/null || true
    rm -rf tests/UserApi.Tests/bin tests/UserApi.Tests/obj 2>/dev/null || true
    print_success "Clean completed"
}

# Function to restore packages
restore() {
    print_status "Restoring NuGet packages..."
    dotnet restore
    print_success "Restore completed"
}

# Function to run migrations
migrate() {
    print_status "Running Entity Framework migrations..."
    dotnet ef database update --project src/UserApi
    print_success "Migrations completed"
}

# Function to create migration
migration() {
    print_status "Creating Entity Framework migration..."
    dotnet ef migrations add InitialCreate --project src/UserApi
    print_success "Migration created"
}

# Function to start Docker containers
docker_up() {
    if ! check_docker; then
        print_error "Docker is not available"
        exit 1
    fi
    
    print_status "Starting Docker containers..."
    docker-compose up -d
    print_success "Docker containers started"
}

# Function to stop Docker containers
docker_down() {
    if ! check_docker; then
        print_error "Docker is not available"
        exit 1
    fi
    
    print_status "Stopping Docker containers..."
    docker-compose down
    print_success "Docker containers stopped"
}

# Function to show Docker logs
docker_logs() {
    if ! check_docker; then
        print_error "Docker is not available"
        exit 1
    fi
    
    print_status "Showing Docker logs..."
    docker-compose logs -f
}

# Function to build Docker image
docker_build() {
    if ! check_docker; then
        print_error "Docker is not available"
        exit 1
    fi
    
    print_status "Building Docker image..."
    docker build -t userapi:latest .
    print_success "Docker image built successfully"
}

# Function to format code
format() {
    print_status "Formatting code..."
    dotnet format
    print_success "Code formatting completed"
}

# Function to check health
health() {
    print_status "Checking API health..."
    if curl -f http://localhost:5000/health >/dev/null 2>&1; then
        print_success "API is healthy"
    else
        print_error "API is not responding"
    fi
}

# Main script logic
main() {
    # Check if .NET is installed
    check_dotnet
    
    # Check if Docker is available
    check_docker >/dev/null 2>&1 || true
    
    # Parse command
    case "${1:-help}" in
        build)
            build
            ;;
        run)
            run
            ;;
        test)
            test
            ;;
        clean)
            clean
            ;;
        restore)
            restore
            ;;
        migrate)
            migrate
            ;;
        migration)
            migration
            ;;
        docker-up)
            docker_up
            ;;
        docker-down)
            docker_down
            ;;
        docker-logs)
            docker_logs
            ;;
        docker-build)
            docker_build
            ;;
        format)
            format
            ;;
        health)
            health
            ;;
        help|--help|-h)
            show_help
            ;;
        *)
            print_error "Unknown command: $1"
            echo ""
            show_help
            exit 1
            ;;
    esac
}

# Run main function with all arguments
main "$@" 