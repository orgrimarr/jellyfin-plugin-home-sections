# Anime sections — fork divergence

Downstream fork. Not intended for upstream. Rebased on `upstream/main`, never merged.

## Config

`<jellyfin>/plugins/configurations/Jellyfin.Plugin.HomeScreenSections/anime.json`, written with defaults on
first start, reloaded whenever the file changes. Libraries are matched by name or by id.

```json
{
  "AnimeShowLibraries": ["Anime"],
  "MixedMovieLibraries": ["Films animation"],
  "ExcludedLibraries": ["_Documentaires"],
  "ExcludeAnimeFromVanillaSections": true
}
```

Not in `PluginConfiguration`: the admin config page rebuilds the configuration object field by field before
posting it, so any property without a matching input is reset to its default on every save.

## Classification

Jellyfin never persists TMDb's `original_language`, so a mixed library is classified per item, in order:

1. `ForceNotAnime` / `ForceAnime` (item names)
2. `ProductionLocations` — TMDb `production_countries`
3. `Studios` — TMDb `production_companies`

Snapshot cached in memory, rebuilt on `ItemAdded`/`ItemUpdated`. Nothing is written back to the library.

## Upstream diff

Kept minimal so rebases stay cheap. Everything else lives under `Anime/`.

| File | Change |
|---|---|
| `HomeScreen/Sections/LatestSectionBase.cs` | `GetFolders` / `ApplyQueryFilters` extension points |
| `HomeScreen/Sections/Latest/LatestShowsSection.cs` | uses them |
| `HomeScreen/HomeScreenManager.cs` | registers the anime sections |
| `PluginServiceRegistrator.cs` | registers the anime services |
| `_Localization/{en,fr}.json` | `LatestAnime` |

Sections whose id matches a vanilla one replace it: `RegisterResultsDelegate` assigns by key, and the anime
registrations run last.

## Build

```bash
docker run --rm -v "$PWD":/src -w /src mcr.microsoft.com/dotnet/sdk:9.0 \
  dotnet build src/Jellyfin.Plugin.HomeScreenSections.sln -c Release -p:JellyfinVersion=10.11.5
```
