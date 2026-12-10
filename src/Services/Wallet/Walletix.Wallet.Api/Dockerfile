FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Services/Wallet/Walletix.Wallet.Api/Walletix.Wallet.Api.csproj","src/Services/Wallet/Walletix.Wallet.Api/"]
COPY ["src/BuildingBlocks/Walletix.BuildingBlocks.Api/Walletix.BuildingBlocks.Api.csproj","src/BuildingBlocks/Walletix.BuildingBlocks.Api/"]
COPY ["src/BuildingBlocks/Walletix.BuildingBlocks.Application/Walletix.BuildingBlocks.Application.csproj","src/BuildingBlocks/Walletix.BuildingBlocks.Application/"]
COPY ["src/BuildingBlocks/Walletix.BuildingBlocks.Infrastructure/Walletix.BuildingBlocks.Infrastructure.csproj","src/BuildingBlocks/Walletix.BuildingBlocks.Infrastructure/"]
COPY ["src/Services/Wallet/Walletix.Wallet.Application/Walletix.Wallet.Application.csproj","src/Services/Wallet/Walletix.Wallet.Application/"]
COPY ["src/Services/Identity/Walletix.Identity.Contracts/Walletix.Identity.Contracts.csproj","src/Services/Identity/Walletix.Identity.Contracts/"]
COPY ["src/Services/Wallet/Walletix.Wallet.Contracts/Walletix.Wallet.Contracts.csproj","src/Services/Wallet/Walletix.Wallet.Contracts/"]
COPY ["src/Services/Wallet/Walletix.Wallet.Domain/Walletix.Wallet.Domain.csproj","src/Services/Wallet/Walletix.Wallet.Domain/"]
COPY ["src/Services/Wallet/Walletix.Wallet.Infrastructure/Walletix.Wallet.Infrastructure.csproj","src/Services/Wallet/Walletix.Wallet.Infrastructure/"]
RUN dotnet restore "./src/Services/Wallet/Walletix.Wallet.Api/Walletix.Wallet.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/Wallet/Walletix.Wallet.Api"
RUN dotnet build "./Walletix.Wallet.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Walletix.Wallet.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Walletix.Wallet.Api.dll"]