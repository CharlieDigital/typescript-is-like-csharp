FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /app
COPY webapi-carter.csproj ./
RUN dotnet restore
COPY . ./
RUN dotnet publish -c Release -o /app/published-app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/published-app ./
EXPOSE 3004
ENTRYPOINT ["dotnet", "webapi-carter.dll"]
