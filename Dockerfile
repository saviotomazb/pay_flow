FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY src/PayFlow.Api/PayFlow.Api.csproj src/PayFlow.Api/

RUN dotnet restore src/PayFlow.Api/PayFlow.Api.csproj

COPY . .

RUN dotnet publish src/PayFlow.Api/PayFlow.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "PayFlow.Api.dll"]
