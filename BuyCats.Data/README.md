# BuyCats Database Project

This is the data access layer for the BuyCats application, featuring automated Docker workflows for database management and migrations.

## Features

- 🐳 **Dockerized Database**: SQL Server running in containers
- 🔄 **Automated Migrations**: Database schema updates via Docker containers
- 🚀 **CI/CD Integration**: Automatic rebuilds on database changes
- 📦 **Container Registry**: Images pushed to GitHub Container Registry
- 🛠️ **Easy Management**: Simple scripts for local development
- 🔒 **Secure Configuration**: Environment variable based configuration

## Quick Start

### Environment Setup

1. **Create environment file:**
   ```bash
   cp ../.env.example ../.env
   # Edit .env with your secure values
   ```

2. **Set required variables:**
   ```bash
   # Required environment variables:
   DB_SERVER=localhost
   DB_NAME=BuyCatsDb
   DB_USER=sa
   DB_PASSWORD=YourSecurePassword123!
   ```

### Local Development

1. **Start the database:**
   ```bash
   ./db-manage.sh start
   ```

2. **Run migrations:**
   ```bash
   ./db-manage.sh migrate
   ```

3. **Check status:**
   ```bash
   ./db-manage.sh status
   ```

### Creating Database Changes

1. **Add a new migration:**
   ```bash
   ./db-manage.sh new-migration AddUserTable
   ```

2. **Apply the migration:**
   ```bash
   ./db-manage.sh migrate
   ```

3. **Push changes to trigger CI/CD:**
   ```bash
   git add .
   git commit -m "feat: add user table migration"
   git push origin main
   ```

## Database Management Commands

| Command | Description |
|---------|-------------|
| `./db-manage.sh start` | Start database server |
| `./db-manage.sh migrate` | Run database migrations |
| `./db-manage.sh rebuild` | Rebuild database with fresh migrations |
| `./db-manage.sh stop` | Stop all database services |
| `./db-manage.sh destroy` | ⚠️ Destroy database and all data |
| `./db-manage.sh logs [db\|migration]` | View service logs |
| `./db-manage.sh status` | Check service status |
| `./db-manage.sh connect` | Connect to SQL Server CLI |
| `./db-manage.sh new-migration <name>` | Create new EF migration |

## Connection Details

Database connection details are configured via environment variables:

- **Server:** `${DB_SERVER}` (default: localhost:1433)
- **Database:** `${DB_NAME}` (default: BuyCatsDb)  
- **Username:** `${DB_USER}` (default: sa)
- **Password:** `${DB_PASSWORD}` (set in .env file)

⚠️ **Security Note:** Never commit passwords to version control. Always use environment variables or secure configuration management.

## Docker Architecture

### Services

1. **sqlserver**: SQL Server 2022 database
2. **migrations**: Migration runner container

### Volumes

- `sqlserver_data`: Persistent database storage

### Networks

- `buycats-network`: Internal container communication

## CI/CD Workflow

### Automatic Triggers

The GitHub Actions workflow automatically triggers on:

- ✅ Changes to `BuyCats.Data/**` files
- ✅ Changes to migrations
- ✅ Push to `main` or `develop` branches
- ✅ Pull requests to `main`

### Workflow Steps

1. **Build Validation**: Ensures project builds successfully
2. **Migration Detection**: Checks for new/changed migrations
3. **Docker Build**: Creates migration container image
4. **Database Testing**: Validates database connectivity
5. **Migration Testing**: Tests migration execution
6. **Registry Push**: Pushes images to GitHub Container Registry (main branch only)

### Container Images

When changes are pushed to `main`, the workflow creates:

- `ghcr.io/yourusername/buycats/buycats-database:latest`
- `ghcr.io/yourusername/buycats/buycats-database:sha-hash`

## Development Workflow

### Adding New Entities

1. **Create/Modify Entity:**
   ```csharp
   // In Entities/NewEntity.cs
   public class NewEntity
   {
       public int Id { get; set; }
       public string Name { get; set; }
   }
   ```

2. **Update DbContext:**
   ```csharp
   // In Data/BuyCatsDbContext.cs
   public DbSet<NewEntity> NewEntities { get; set; }
   ```

3. **Create Migration:**
   ```bash
   ./db-manage.sh new-migration AddNewEntity
   ```

4. **Apply Migration:**
   ```bash
   ./db-manage.sh migrate
   ```

### Testing Changes

1. **Rebuild with fresh data:**
   ```bash
   ./db-manage.sh rebuild
   ```

2. **Check logs for issues:**
   ```bash
   ./db-manage.sh logs migration
   ```

3. **Connect to database:**
   ```bash
   ./db-manage.sh connect
   ```

## Troubleshooting

### Common Issues

**Container won't start:**
```bash
# Check Docker is running
docker --version

# Check container status
./db-manage.sh status

# View logs
./db-manage.sh logs db
```

**Migration fails:**
```bash
# Check migration logs
./db-manage.sh logs migration

# Rebuild from scratch
./db-manage.sh destroy
./db-manage.sh rebuild
```

**Connection refused:**
```bash
# Ensure database is running
./db-manage.sh status

# Wait for health check
sleep 30
./db-manage.sh connect
```

### Reset Everything

If you need to completely reset your development environment:

```bash
# WARNING: This destroys all data
./db-manage.sh destroy

# Start fresh
./db-manage.sh start
./db-manage.sh migrate
```

## Production Deployment

### Using Pre-built Images

```bash
# Pull latest image
docker pull ghcr.io/yourusername/buycats/buycats-database:latest

# Run with your production database
docker run --rm \
  -e ConnectionStrings__DefaultConnection="your-prod-connection" \
  ghcr.io/yourusername/buycats/buycats-database:latest
```

### Environment Variables

- `ConnectionStrings__DefaultConnection`: Database connection string
- `DB_SERVER`: Database server (for Docker)
- `DB_USER`: Database username (for Docker) 
- `DB_PASSWORD`: Database password (for Docker)
- Other EF Core configuration variables

## Security Considerations

### Environment Variables

The following environment variables should be configured:

- `DB_SERVER`: Database server hostname/IP
- `DB_NAME`: Database name
- `DB_USER`: Database username
- `DB_PASSWORD`: Database password (keep secure!)

### Production Deployment

For production environments:

1. **Use Azure Key Vault** or similar secret management
2. **Set strong passwords** (minimum 12 characters, mixed case, numbers, symbols)
3. **Enable SSL/TLS** for database connections
4. **Use managed identities** when possible
5. **Regular password rotation**

## File Structure

```
BuyCats.Data/
├── Dockerfile                 # Migration container
├── docker-compose.yml         # Database services
├── db-manage.sh              # Management script
├── README.md                 # This file
├── BuyCats.Data.csproj       # Project file
├── Data/
│   └── BuyCatsDbContext.cs   # EF DbContext
├── Entities/
│   └── Cat.cs                # Entity models
├── Configurations/
│   └── CatConfiguration.cs   # EF configurations
└── Migrations/               # EF migrations
    ├── InitialCreate.cs
    └── ...
```

## Contributing

1. Make your database changes
2. Create appropriate migrations
3. Test locally with `./db-manage.sh rebuild`
4. Push changes to trigger CI/CD
5. Verify the workflow passes

The CI/CD pipeline will automatically validate your changes and build new container images when you push to the main branch.