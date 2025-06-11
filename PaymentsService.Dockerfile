FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["PaymentsService/PaymentsService.Domain/PaymentsService.Domain.csproj", "PaymentsService/PaymentsService.Domain/"]
COPY ["PaymentsService/PaymentsService.Infrastructure/PaymentsService.Infrastructure.csproj", "PaymentsService/PaymentsService.Infrastructure/"]
COPY ["PaymentsService/PaymentsService.UseCases/PaymentsService.UseCases.csproj", "PaymentsService/PaymentsService.UseCases/"]
COPY ["PaymentsService/PaymentsService.Web/PaymentsService.Web.csproj", "PaymentsService/PaymentsService.Web/"]
COPY ["Common/Common.csproj", "Common/"]



RUN dotnet restore "PaymentsService/PaymentsService.Web/PaymentsService.Web.csproj"
COPY . .

WORKDIR "/src/PaymentsService/PaymentsService.Web"

RUN dotnet publish -c Release -o /out
RUN ls /out

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "PaymentsService.Web.dll"]
