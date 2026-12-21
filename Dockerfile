FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY StpFoodBlazor/StpFoodBlazor.csproj StpFoodBlazor/
RUN dotnet restore StpFoodBlazor/StpFoodBlazor.csproj

COPY StpFoodBlazor/ StpFoodBlazor/
# .git isn't in the build context, so MinVer can't read tags here.
# Pass the version in, e.g. --build-arg MINVER_VERSION=$(minver); otherwise it's 0.0.0-alpha.0
ARG MINVER_VERSION=""
RUN dotnet publish StpFoodBlazor/StpFoodBlazor.csproj \
    -c Release \
    -o /app/publish \
    -p:MinVerVersionOverride="${MINVER_VERSION}"

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV APPCONFIG__SHEETSURL=""
ENV APPCONFIG__SHEETID=""
ENV APPCONFIG__HOLIDAYURL=""
ENV APPCONFIG__CACHEINVALIDATIONKEY=""
ENV APPCONFIG__KEYVAULTURL=""
EXPOSE 8080

ENTRYPOINT ["dotnet", "StpFoodBlazor.dll"]
