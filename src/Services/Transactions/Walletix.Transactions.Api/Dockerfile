FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Services/Transactions/Walletix.Transactions.Api/Walletix.Transactions.Api.csproj","src/Services/Transactions/Walletix.Transactions.Api/"]
COPY ["src/BuildingBlocks/Walletix.BuildingBlocks.Api/Walletix.BuildingBlocks.Api.csproj","src/BuildingBlocks/Walletix.BuildingBlocks.Api/"]
COPY ["src/BuildingBlocks/Walletix.BuildingBlocks.Application/Walletix.BuildingBlocks.Application.csproj","src/BuildingBlocks/Walletix.BuildingBlocks.Application/"]
COPY ["src/BuildingBlocks/Walletix.BuildingBlocks.Infrastructure/Walletix.BuildingBlocks.Infrastructure.csproj","src/BuildingBlocks/Walletix.BuildingBlocks.Infrastructure/"]
COPY ["src/Services/Transactions/Walletix.Transactions.Application/Walletix.Transactions.Application.csproj","src/Services/Transactions/Walletix.Transactions.Application/"]
COPY ["src/Services/Wallet/Walletix.Wallet.Contracts/Walletix.Wallet.Contracts.csproj","src/Services/Wallet/Walletix.Wallet.Contracts/"]
COPY ["src/Services/Transactions/Walletix.Transactions.Domain/Walletix.Transactions.Domain.csproj","src/Services/Transactions/Walletix.Transactions.Domain/"]
COPY ["src/Services/Transactions/Walletix.Transactions.Infrastructure/Walletix.Transactions.Infrastructure.csproj","src/Services/Transactions/Walletix.Transactions.Infrastructure/"]
RUN dotnet restore "./src/Services/Transactions/Walletix.Transactions.Api/Walletix.Transactions.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/Transactions/Walletix.Transactions.Api"
RUN dotnet build "./Walletix.Transactions.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Walletix.Transactions.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Walletix.Transactions.Api.dll"]