FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /app

COPY . .

RUN dotnet publish -c Release -o out

EXPOSE 10000

ENV ASPNETCORE_URLS=http://+:10000

ENTRYPOINT ["dotnet", "out/BasicCRUD.dll"]