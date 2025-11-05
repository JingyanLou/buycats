#!/bin/bash

# BuyCats Database Project Management Script
# Load environment variables from .env file if it exists
if [ -f ../.env ]; then
    export $(cat ../.env | xargs)
elif [ -f .env ]; then
    export $(cat .env | xargs)
fi

# Set default values if environment variables are not set
DB_PASSWORD=${DB_PASSWORD:-"YourStrong!Passw0rd"}
DB_USER=${DB_USER:-"sa"}
DB_NAME=${DB_NAME:-"BuyCatsDb"}

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(dirname "$SCRIPT_DIR")"

case "$1" in
    "start")
        echo "Starting BuyCats database services..."
        cd "$SCRIPT_DIR"
        docker-compose up -d sqlserver
        echo "Database started successfully!"
        echo ""
        echo "Database Connection Details:"
        echo "Server: localhost:1433"
        echo "Database: ${DB_NAME}"
        echo "Username: ${DB_USER}"
        echo "Password: [PROTECTED - Check .env file]"
        ;;
    "migrate")
        echo "Running database migrations..."
        cd "$SCRIPT_DIR"
        # Stop any existing migration container
        docker-compose rm -f migrations
        # Build and run migrations
        docker-compose up --build migrations
        echo "Migrations completed!"
        ;;
    "rebuild")
        echo "Rebuilding database with fresh migrations..."
        cd "$SCRIPT_DIR"
        # Stop all services
        docker-compose down
        # Remove migration container and image
        docker-compose rm -f migrations
        docker rmi buycats-data-migrations 2>/dev/null || true
        # Start database
        docker-compose up -d sqlserver
        echo "Waiting for database to be ready..."
        sleep 20
        # Run migrations
        docker-compose up --build migrations
        echo "Database rebuilt successfully!"
        ;;
    "stop")
        echo "Stopping BuyCats database services..."
        cd "$SCRIPT_DIR"
        docker-compose down
        echo "Database services stopped."
        ;;
    "destroy")
        echo "WARNING: This will destroy all database data!"
        read -p "Are you sure? (y/N): " -n 1 -r
        echo
        if [[ $REPLY =~ ^[Yy]$ ]]; then
            cd "$SCRIPT_DIR"
            docker-compose down -v
            docker rmi buycats-data-migrations 2>/dev/null || true
            echo "Database and all data destroyed."
        else
            echo "Operation cancelled."
        fi
        ;;
    "logs")
        cd "$SCRIPT_DIR"
        if [ "$2" = "db" ]; then
            docker-compose logs -f sqlserver
        elif [ "$2" = "migration" ]; then
            docker-compose logs -f migrations
        else
            docker-compose logs -f
        fi
        ;;
    "status")
        cd "$SCRIPT_DIR"
        echo "Database Services Status:"
        docker-compose ps
        ;;
    "connect")
        echo "Connecting to SQL Server..."
        docker exec -it buycats-database /opt/mssql-tools/bin/sqlcmd -S localhost -U ${DB_USER} -P ${DB_PASSWORD}
        ;;
    "new-migration")
        if [ -z "$2" ]; then
            echo "Usage: $0 new-migration <MigrationName>"
            echo "Example: $0 new-migration AddNewTable"
            exit 1
        fi
        echo "Creating new migration: $2"
        cd "$PROJECT_ROOT"
        dotnet ef migrations add "$2" --project BuyCats.Data --startup-project BuyCats.Api
        echo "Migration '$2' created successfully!"
        echo "Run '$0 migrate' to apply the migration."
        ;;
    *)
        echo "BuyCats Database Management"
        echo "Usage: $0 {command}"
        echo ""
        echo "Commands:"
        echo "  start           - Start the database server"
        echo "  migrate         - Run database migrations"
        echo "  rebuild         - Rebuild database with fresh migrations"
        echo "  stop            - Stop all database services"
        echo "  destroy         - Stop and remove all data (WARNING: destructive)"
        echo "  logs [db|migration] - View logs (optional: specify service)"
        echo "  status          - Check service status"
        echo "  connect         - Connect to SQL Server CLI"
        echo "  new-migration <name> - Create a new EF migration"
        echo ""
        echo "Examples:"
        echo "  $0 start                    # Start database"
        echo "  $0 migrate                  # Apply migrations"
        echo "  $0 new-migration AddUsers   # Create new migration"
        echo "  $0 logs db                  # View database logs"
        echo ""
        echo "Note: Set environment variables or create a .env file in the root directory"
        exit 1
        ;;
esac