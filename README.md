# StpFoodBlazor
Display downtown Saint Paul food and drink deals

![tests](https://github.com/eebbesen/StpFoodBlazor/actions/workflows/test.yml/badge.svg)

[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=eebbesen_StpFoodBlazor&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=eebbesen_StpFoodBlazor)

[See it in action!](https://stpfood.info/)

## Parameterized Endpoints
Happy hour and alcohol only parameters are respected and available on the About page:
* `alcoholOnly` will limit results to deals with alcohol when true; when false deals including those with alcohol will be returned
* `hh` will return all deals _including_ happy hour (default is not to include happy hour deals)

Both parameters can be used with each other.

## Development

See [DEVELOPER.md](DEVELOPER.md) for more information on developing and running.

## .NET Version

This project targets .NET 10 (LTS).
Use the .NET 10 SDK to build and test locally. The repo includes a `global.json` that pins the SDK feature band for consistent builds.

## Requirements

You can modify this code to use other data services and data attributes but this code assumes you are using [sheet_zoukas-lambda](https://github.com/eebbesen/sheet_zoukas-lambda/) deployed on AWS to expose a Google Sheet.

The backing Google Sheet requires the following tabs and corresponding column headers
* Deals
    * Day
    * Name
    * Deal
    * Happy Hour
    * Alcohol
    * Url
    * Start
    * End

* giftcards
    * Place
    * Deal
    * Deal Starts
    * Deal Ends

* deals_snelrand
    * Day
    * Name
    * Deal
    * Happy Hour
    * Alcohol
    * Url
    * Start
    * End

## Environment Variables

`SHEETID` is the Google Sheet ID from which data will be read.
`SHEETSURL` is the URL of the service that retrieves the data from the Google Sheet.
`HOLIDAYURL` is the URL of the service that retrieves holiday data (e.g., https://DOMAIN.azurewebsites.net/api).
`CACHEINVALIDATIONKEY` is the secret that allows the cache to be invalidated.
`KEYVAULTURL` is the the URL of the Key Vault in Azure (for Application Insights)
`RENDER_GIT_COMMIT`, `GITHUB_SHA`, or `SOURCE_VERSION` (optional) can be set by your deployment platform to show the deployed git SHA on the About page.

    APPCONFIG__SHEETID
    APPCONFIG__SHEETSURL
    APPCONFIG__HOLIDAYURL
    APPCONFIG__CACHEINVALIDATIONKEY
    APPCONFIG__KEYVAULTURL

## Run

### Local (dotnet)

    $ cd StpFoodBlazor/
    $ dotnet run

### Local (Docker)

    $ docker build -t stpfoodblazor .
    $ docker run -p 8080:8080 \
        -e APPCONFIG__HOLIDAYURL=https://DOMAIN.azurewebsites.net/api \
        stpfoodblazor

The image has no git history, so the build runs [scripts/resolve-version.sh](scripts/resolve-version.sh) to get the MinVer version from the repo's tags on GitHub. On Render it versions the deployed commit (`RENDER_GIT_COMMIT`); elsewhere it uses the tip of `main`. Pass `--build-arg MINVER_VERSION=x.y.z` to set the version yourself.

### Remote (Render)

Pushing a release tag deploys to Render through [.github/workflows/render-deploy.yml](.github/workflows/render-deploy.yml). Merge the PR first, then tag `main`:

    git checkout main && git pull
    git tag 0.12.0
    git push origin 0.12.0

The workflow runs the tests, then calls Render's deploy hook for the tagged commit, so the About page shows exactly `0.12.0`. It needs the `RENDER_DEPLOY_HOOK_URL` repository secret (from the Render service's Settings > Deploy Hook), and Render's Auto-Deploy should be off so merges to `main` don't deploy on their own.

### Remote (Fly.io)

See [DEVELOPER.md](DEVELOPER.md) for deployment instructions.

## Cache cleaning
Caches can be invalidated when the underlying data changes if you add scripting to the Google Sheet.

### Google Sheets script

See [scripts/sheets-cache-invalidation.gs](scripts/sheets-cache-invalidation.gs)
Set `TAB_KEYS` in the script so tab names map to the correct cache keys (for example, `deals`, `giftcards`, and `deals_snelrand`).
Use `deals_snelrand` as the tab name for Snelling deals and map it to the `deals_snelrand` cache key.

### Invalidate all sheet caches

    curl -X POST https://stpfoodblazor.fly.dev/api/cache/invalidate \
    -H "X-Cache-Invalidation-Key: SECRET"

### Invalidate a specific cache

    curl -X POST "https://stpfoodblazor.fly.dev/api/cache/invalidate?key=deals" \
    -H "X-Cache-Invalidation-Key: SECRET"

    curl -X POST "https://stpfoodblazor.fly.dev/api/cache/invalidate?key=giftcards" \
    -H "X-Cache-Invalidation-Key: SECRET"

    curl -X POST "https://stpfoodblazor.fly.dev/api/cache/invalidate?key=deals_snelrand" \
    -H "X-Cache-Invalidation-Key: SECRET"

    curl -X POST "https://stpfoodblazor.fly.dev/api/cache/invalidate?key=holidays" \
    -H "X-Cache-Invalidation-Key: SECRET"

### Check cache status

    curl -X GET https://stpfoodblazor.fly.dev/api/cache \
    -H "X-Cache-Invalidation-Key: SECRET"
