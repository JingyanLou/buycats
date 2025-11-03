#!/bin/bash

# BuyCats Database Management Script

case "$1" in
    "start")
        echo "Starting SQL Server container..."
        docker-compose up -d sqlserver
        echo "Waiting for SQL Server to be ready..."
        sleep 10
        echo "SQL Server is running on localhost:1433"
        echo "Username: sa"
        echo "Password: YourStrong!Passw0rd"
        ;;
    "stop")
        echo "Stopping SQL Server container..."
        docker-compose down
        ;;
    "restart")
        echo "Restarting SQL Server container..."
        docker-compose restart sqlserver
        ;;
    "logs")
        docker-compose logs -f sqlserver
        ;;
    "status")
        docker-compose ps sqlserver
        ;;
    "connect")
        echo "Connecting to SQL Server..."
        docker exec -it buycats-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong!Passw0rd
        ;;
    *)
        echo "Usage: $0 {start|stop|restart|logs|status|connect}"
        echo "  start   - Start the SQL Server container"
        echo "  stop    - Stop the SQL Server container"
        echo "  restart - Restart the SQL Server container"
        echo "  logs    - View container logs"
        echo "  status  - Check container status"
        echo "  connect - Connect to SQL Server CLI"
        exit 1
        ;;
esac