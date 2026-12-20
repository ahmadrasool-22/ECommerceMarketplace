# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0.404 AS build

WORKDIR /src

COPY ["ECommerceMarketplace.csproj", "./"]

RUN dotnet restore "ECommerceMarketplace.csproj"

COPY . .

RUN dotnet publish "ECommerceMarketplace.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "ECommerceMarketplace.dll"]