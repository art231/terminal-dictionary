# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY TerminalDictionary.sln ./
COPY src/TerminalDictionary.Domain/TerminalDictionary.Domain/TerminalDictionary.Domain.csproj ./src/TerminalDictionary.Domain/TerminalDictionary.Domain/
COPY src/TerminalDictionary.Application/TerminalDictionary.Application/TerminalDictionary.Application.csproj ./src/TerminalDictionary.Application/TerminalDictionary.Application/
COPY src/TerminalDictionary.Infrastructure/TerminalDictionary.Infrastructure/TerminalDictionary.Infrastructure.csproj ./src/TerminalDictionary.Infrastructure/TerminalDictionary.Infrastructure/
COPY src/TerminalDictionary.Presentation/TerminalDictionary.Presentation/TerminalDictionary.Presentation.csproj ./src/TerminalDictionary.Presentation/TerminalDictionary.Presentation/

# Restore dependencies
RUN dotnet restore TerminalDictionary.sln

# Copy everything else (excluding files in .dockerignore)
COPY . .

# Clean any potential Windows-specific cache files
RUN find . -name "*.csproj.nuget.*" -type f -delete && \
    find . -name "project.assets.json" -type f -delete && \
    find . -name "project.nuget.cache" -type f -delete

# Build the application
WORKDIR /src/src/TerminalDictionary.Presentation/TerminalDictionary.Presentation
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Install timezone data for Moscow time
RUN apt-get update && apt-get install -y tzdata && \
    ln -fs /usr/share/zoneinfo/Europe/Moscow /etc/localtime && \
    dpkg-reconfigure -f noninteractive tzdata

# Create directory for JSON files
RUN mkdir -p /app/files

# Copy published application
COPY --from=build /app/publish .

# Create a non-root user
RUN groupadd -r appuser && useradd -r -g appuser appuser
RUN chown -R appuser:appuser /app
USER appuser

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=30s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Expose health check port
EXPOSE 8080

ENTRYPOINT ["dotnet", "TerminalDictionary.Presentation.dll"]