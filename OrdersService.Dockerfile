FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["OrdersService/OrdersService.Domain/OrdersService.Domain.csproj", "OrdersService/OrdersService.Domain/"]
COPY ["OrdersService/OrdersService.Infrastructure/OrdersService.Infrastructure.csproj", "OrdersService/OrdersService.Infrastructure/"]
COPY ["OrdersService/OrdersService.UseCases/OrdersService.UseCases.csproj", "OrdersService/OrdersService.UseCases/"]
COPY ["OrdersService/OrdersService.Web/OrdersService.Web.csproj", "OrdersService/OrdersService.Web/"]
COPY ["Common/Common.csproj", "Common/"]



RUN dotnet restore "OrdersService/OrdersService.Web/OrdersService.Web.csproj"
COPY . .

WORKDIR "/src/OrdersService/OrdersService.Web"

RUN dotnet publish -c Release -o /out
RUN ls /out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "OrdersService.Web.dll"]
