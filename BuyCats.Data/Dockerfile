# Use the .NET SDK for building and running migrations
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Set working directory
WORKDIR /src

# Copy solution file
COPY ../buycats.sln ./

# Copy project files
COPY BuyCats.Data/BuyCats.Data.csproj ./BuyCats.Data/
COPY BuyCats.Api/BuyCats.Api.csproj ./BuyCats.Api/

# Restore dependencies
RUN dotnet restore

# Copy all source code
COPY BuyCats.Data/ ./BuyCats.Data/
COPY BuyCats.Api/ ./BuyCats.Api/

# Build the projects
RUN dotnet build BuyCats.Data/BuyCats.Data.csproj -c Release
RUN dotnet build BuyCats.Api/BuyCats.Api.csproj -c Release

# Install EF tools globally
RUN dotnet tool install --global dotnet-ef

# Ensure tools are in PATH
ENV PATH="$PATH:/root/.dotnet/tools"

# Set working directory to the data project
WORKDIR /src/BuyCats.Data

# Create entrypoint script for migrations
RUN echo '#!/bin/bash\n\
echo "Starting database migration process..."\n\
echo "Waiting for SQL Server to be ready..."\n\
sleep 15\n\
echo "Running database update..."\n\
dotnet ef database update --startup-project ../BuyCats.Api --verbose\n\
echo "Migration completed successfully!"\n\
# Keep container running for debugging if needed\n\
tail -f /dev/null' > /usr/local/bin/migrate.sh && \
chmod +x /usr/local/bin/migrate.sh

# Default command
CMD ["/usr/local/bin/migrate.sh"]