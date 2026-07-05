FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY HotelFinanceDashboard.Api/HotelFinanceDashboard.Api.csproj HotelFinanceDashboard.Api/
RUN dotnet restore HotelFinanceDashboard.Api/HotelFinanceDashboard.Api.csproj

COPY HotelFinanceDashboard.Api/ HotelFinanceDashboard.Api/
RUN dotnet publish HotelFinanceDashboard.Api/HotelFinanceDashboard.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "HotelFinanceDashboard.Api.dll"]
