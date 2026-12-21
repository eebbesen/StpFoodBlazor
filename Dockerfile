FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY StpFoodBlazor/StpFoodBlazor.csproj StpFoodBlazor/
RUN dotnet restore StpFoodBlazor/StpFoodBlazor.csproj

COPY StpFoodBlazor/ StpFoodBlazor/
COPY scripts/resolve-version.sh scripts/

# .git isn't in the build context (and Render's clone is shallow), so MinVer can't read tags here.
# resolve-version.sh works out the version from the public repo's history instead.
# Pass --build-arg MINVER_VERSION=x.y.z to skip that. Render passes RENDER_GIT_COMMIT automatically.
# If the version can't be found, the build still succeeds and reports 0.0.0-alpha.0.
ARG MINVER_VERSION=""
ARG RENDER_GIT_COMMIT=""
# Docker caches the version step when the commit and files are unchanged, so a tag pushed
# after the commit was first built would be missed. This list of the repo's refs changes
# whenever a tag (or branch) is pushed, which forces the version step to rerun.
ADD https://github.com/eebbesen/StpFoodBlazor.git/info/refs?service=git-upload-pack /tmp/git-refs
RUN VERSION="$(sh scripts/resolve-version.sh || true)" && \
    echo "Building version: ${VERSION:-unknown}" && \
    dotnet publish StpFoodBlazor/StpFoodBlazor.csproj \
        -c Release \
        -o /app/publish \
        -p:MinVerVersionOverride="${VERSION}"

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
