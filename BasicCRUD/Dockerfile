FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BasicCRUD/BasicCRUD.csproj BasicCRUD/
RUN dotnet restore BasicCRUD/BasicCRUD.csproj

COPY . .
WORKDIR /src/BasicCRUD

RUN dotnet publish BasicCRUD.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BasicCRUD.dll"]