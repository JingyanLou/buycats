# BuyCats API

A .NET 8.0 Web API for managing a cat marketplace where users can buy and sell cats.

## Features

- Browse available cats
- Get cat details by ID
- Filter cats by breed
- Add new cats for sale
- Update cat information
- Remove cats from marketplace
- RESTful API design with proper HTTP status codes
- Entity Framework Core for data persistence
- Comprehensive unit tests with xUnit
- Docker support
- CI/CD with GitHub Actions

## Tech Stack

- **Framework**: .NET 8.0
- **Database**: Entity Framework Core
- **Testing**: xUnit, Moq, FluentAssertions
- **Containerization**: Docker
- **CI/CD**: GitHub Actions

## Project Structure

```
BuyCats/
├── BuyCats.Api/           # Web API project
│   ├── Controllers/       # API controllers
│   ├── DTOs/             # Data Transfer Objects
│   ├── Services/         # Business logic services
│   └── Program.cs        # Application entry point
├── BuyCats.Data/         # Data access layer
│   ├── Data/            # DbContext
│   ├── Entities/        # Entity models
│   └── Configurations/  # Entity configurations
└── BuyCats.Tests/        # Test projects
    └── BuyCats.Api.Tests/ # API unit tests
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/cats` | Get all cats |
| GET | `/api/cats/{id}` | Get cat by ID |
| GET | `/api/cats/available` | Get available cats |
| GET | `/api/cats/breed/{breed}` | Get cats by breed |
| POST | `/api/cats` | Create new cat |
| PUT | `/api/cats/{id}` | Update cat |
| DELETE | `/api/cats/{id}` | Delete cat |

## Database Setup (Docker)

This project uses SQL Server running in a Docker container for local development.

### Prerequisites
- Docker Desktop must be running
- .NET 8 SDK

### Quick Start

1. **Start the database:**
   ```bash
   ./database.sh start
   ```

2. **Run database migrations (first time only):**
   ```bash
   dotnet ef database update --project BuyCats.Data --startup-project BuyCats.Api
   ```

3. **Run the API:**
   ```bash
   dotnet run --project BuyCats.Api
   ```

### Database Management Commands

Use the `database.sh` script to manage your local database:

- `./database.sh start` - Start the SQL Server container
- `./database.sh stop` - Stop the SQL Server container  
- `./database.sh restart` - Restart the SQL Server container
- `./database.sh status` - Check container status
- `./database.sh logs` - View container logs
- `./database.sh connect` - Connect to SQL Server CLI

### Database Connection Details

- **Server:** localhost:1433
- **Database:** BuyCatsDb
- **Username:** sa
- **Password:** YourStrong!Passw0rd

### Development vs Production

- **Development:** Uses Docker SQL Server (configured in `appsettings.Development.json`)
- **Production:** Configure connection string in `appsettings.json` or environment variables

## Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/get-started) (optional)

### Running Locally

1. Clone the repository:
```bash
git clone https://github.com/your-username/buycats.git
cd buycats
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Run the API:
```bash
dotnet run --project BuyCats.Api
```

4. Open your browser and navigate to `https://localhost:7000/swagger` to view the API documentation.

### Running with Docker

1. Build the Docker image:
```bash
docker build -t buycats-api .
```

2. Run the container:
```bash
docker run -p 8080:80 buycats-api
```

### Running Tests

Run all tests:
```bash
dotnet test
```

Run tests with coverage:
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Development

### Adding New Features

1. Create a new branch for your feature
2. Add your changes with appropriate tests
3. Ensure all tests pass
4. Submit a pull request

### Code Style

This project follows standard .NET coding conventions. Please ensure your code:
- Has appropriate unit tests
- Follows SOLID principles
- Uses proper async/await patterns
- Includes XML documentation for public APIs

## Deployment

The project includes GitHub Actions workflows for:

- **Build and Test**: Runs on every push and pull request
- **Docker**: Builds and pushes Docker images to GitHub Container Registry
- **Release**: Creates releases with compiled binaries for multiple platforms

### Creating a Release

To create a new release:

1. Create and push a new tag:
```bash
git tag v1.0.0
git push origin v1.0.0
```

2. The release workflow will automatically:
   - Build the application for multiple platforms
   - Run all tests
   - Create a GitHub release with downloadable assets

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Ensure all tests pass
6. Submit a pull request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Contact

For questions or support, please open an issue on GitHub.