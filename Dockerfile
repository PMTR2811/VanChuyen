
# Stage 1: Build application
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Copy project files first to optimize Docker caching
COPY ["ParcelDelivery.Web/ParcelDelivery.Web.csproj", "ParcelDelivery.Web/"]
COPY ["ParcelDelivery.BLL/ParcelDelivery.BLL.csproj", "ParcelDelivery.BLL/"]
COPY ["ParcelDelivery.DAL/ParcelDelivery.DAL.csproj", "ParcelDelivery.DAL/"]
COPY ["ParcelDelivery.Common/ParcelDelivery.Common.csproj", "ParcelDelivery.Common/"]

# Restore dependencies
RUN dotnet restore "ParcelDelivery.Web/ParcelDelivery.Web.csproj"

# Copy source code
COPY . .

# Publish application
WORKDIR /src/ParcelDelivery.Web
RUN dotnet publish "ParcelDelivery.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

# Listen on Render's default web service port
ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "ParcelDelivery.Web.dll"]
