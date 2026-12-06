FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Services/Identity/Walletix.Identity.Api/Walletix.Identity.Api.csproj","src/Services/Identity/Walletix.Identity.Api/"]
COPY ["src/BuildingBlocks/Walletix.BuildingBlocks.Api/Walletix.BuildingBlocks.Api.csproj","src/BuildingBlocks/Walletix.BuildingBlocks.Api/"]
COPY ["src/BuildingBlocks/Walletix.BuildingBlocks.Application/Walletix.BuildingBlocks.Application.csproj","src/BuildingBlocks/Walletix.BuildingBlocks.Application/"]
COPY ["src/Services/Identity/Walletix.Identity.Infrastructure/Walletix.Identity.Infrastructure.csproj","src/Services/Identity/Walletix.Identity.Infrastructure/"]
COPY ["src/BuildingBlocks/Walletix.BuildingBlocks.Infrastructure/Walletix.BuildingBlocks.Infrastructure.csproj","src/BuildingBlocks/Walletix.BuildingBlocks.Infrastructure/"]
COPY ["src/Services/Identity/Walletix.Identity.Application/Walletix.Identity.Application.csproj","src/Services/Identity/Walletix.Identity.Application/"]
COPY ["src/Services/Identity/Walletix.Identity.Contracts/Walletix.Identity.Contracts.csproj","src/Services/Identity/Walletix.Identity.Contracts/"]
COPY ["src/Services/Identity/Walletix.Identity.Domain/Walletix.Identity.Domain.csproj","src/Services/Identity/Walletix.Identity.Domain/"]
RUN dotnet restore "./src/Services/Identity/Walletix.Identity.Api/Walletix.Identity.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/Identity/Walletix.Identity.Api"
RUN dotnet build "./Walletix.Identity.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Walletix.Identity.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Walletix.Identity.Api.dll"]