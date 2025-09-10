# Use the official .NET 8.0 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Set the working directory
WORKDIR /app

# Copy the project file and restore dependencies
COPY *.csproj ./
RUN dotnet restore

# Copy the source code
COPY . ./

# Build the application
RUN dotnet build -c Release -o /app/build

# Publish the application
RUN dotnet publish -c Release -o /app/publish

# Use the official .NET 8.0 runtime image for the final stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime

# Set the working directory
WORKDIR /app

# Copy the published application from the build stage
COPY --from=build /app/publish .

# Set the entry point
ENTRYPOINT ["dotnet", "letter-to-number-dotnet.dll"]

# Optional: Add labels for better container management
LABEL maintainer="Your Name <your.email@example.com>"
LABEL description="Letter to Number CLI - A sophisticated text-to-number conversion tool"
LABEL version="1.0.0"

# Optional: Create a non-root user for security
RUN groupadd -r appuser && useradd -r -g appuser appuser
USER appuser