# ---------- STAGE 1: Build and Test ----------
# Use the .NET SDK image for building and testing
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy all source code into the container
COPY . .

# Restore NuGet dependencies
RUN dotnet restore

# Run automated tests (this step will fail the build if any test fails)
RUN dotnet test PurchaseApi_Tests/PurchaseApi_Tests.csproj --logger "trx;LogFileName=test_results.trx"

# Publish the API to a self-contained folder for deployment
RUN dotnet publish src/PurchaseApi -c Release -o /app/publish


# ---------- STAGE 2: Runtime ----------
# Use the smaller ASP.NET runtime image for production
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Environment variable to disable HTTPS and use HTTP
ENV ASPNETCORE_URLS=http://+:5000

# Copy published app from the build stage
COPY --from=build /app/publish .

# Ensure SQLite data directory exists and is persisted as a volume
RUN mkdir -p /app/data
VOLUME ["/app/data"]

# Expose port 5000 to the host
EXPOSE 5000

# Start the API
ENTRYPOINT ["dotnet", "PurchaseApi.dll"]
