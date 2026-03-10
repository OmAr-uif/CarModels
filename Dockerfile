FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5140

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY CarModels.Domain/CarModels.Domain.csproj CarModels.Domain/
COPY CarModels.Application/CarModels.Application.csproj CarModels.Application/
COPY CarModels.Infrastructure/CarModels.Infrastructure.csproj CarModels.Infrastructure/
COPY CarModels.API/CarModels.API.csproj CarModels.API/
RUN dotnet restore CarModels.API/CarModels.API.csproj

COPY . .
RUN dotnet publish CarModels.API/CarModels.API.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5140
ENTRYPOINT ["dotnet", "CarModels.API.dll"]
