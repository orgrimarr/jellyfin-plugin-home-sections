using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.HomeScreenSections.Anime
{
    /// <summary>
    /// Resolves the configured libraries and works out which items of the mixed libraries are anime.
    /// </summary>
    /// <remarks>
    /// Classification is a cached snapshot rebuilt on library changes, never written back to the library: tagging items
    /// would mutate the user's metadata and, with NFO saving enabled, their files.
    /// </remarks>
    public class AnimeCatalog
    {
        private readonly ILibraryManager m_libraryManager;
        private readonly AnimeConfigurationProvider m_configurationProvider;
        private readonly ILogger<AnimeCatalog> m_logger;
        private readonly object m_lock = new object();

        private Guid[] m_animeItemIds = Array.Empty<Guid>();
        private DateTime m_snapshotConfigurationVersion = DateTime.MinValue;
        private bool m_dirty = true;

        public AnimeCatalog(ILibraryManager libraryManager, AnimeConfigurationProvider configurationProvider, ILogger<AnimeCatalog> logger)
        {
            m_libraryManager = libraryManager;
            m_configurationProvider = configurationProvider;
            m_logger = logger;

            m_libraryManager.ItemAdded += OnLibraryChanged;
            m_libraryManager.ItemUpdated += OnLibraryChanged;
        }

        /// <summary>
        /// Anime items living inside the mixed libraries. Items of the dedicated anime libraries are not listed here:
        /// those are scoped by library instead.
        /// </summary>
        public Guid[] AnimeItemIds
        {
            get
            {
                lock (m_lock)
                {
                    if (m_dirty || m_snapshotConfigurationVersion != m_configurationProvider.Version)
                    {
                        Rebuild();
                    }

                    return m_animeItemIds;
                }
            }
        }

        /// <summary>
        /// Keeps only the folders holding anime: the dedicated libraries plus the mixed ones.
        /// </summary>
        public VirtualFolderInfo[] SelectAnimeFolders(VirtualFolderInfo[] folders)
        {
            AnimeConfiguration configuration = m_configurationProvider.Configuration;

            return folders.Where(x => Matches(x, configuration.AnimeShowLibraries)
                                      || Matches(x, configuration.AnimeMovieLibraries)
                                      || Matches(x, configuration.MixedMovieLibraries)).ToArray();
        }

        /// <summary>
        /// Drops the folders the vanilla sections should never look at: explicitly excluded libraries, and the dedicated
        /// anime ones. Mixed libraries stay, their anime content is filtered out by id instead.
        /// </summary>
        public VirtualFolderInfo[] SelectVanillaFolders(VirtualFolderInfo[] folders)
        {
            AnimeConfiguration configuration = m_configurationProvider.Configuration;

            return folders.Where(x =>
            {
                if (Matches(x, configuration.ExcludedLibraries))
                {
                    return false;
                }

                if (!configuration.ExcludeAnimeFromVanillaSections)
                {
                    return true;
                }

                return !Matches(x, configuration.AnimeShowLibraries) && !Matches(x, configuration.AnimeMovieLibraries);
            }).ToArray();
        }

        /// <summary>
        /// Whether a mixed library is configured at all. When none is, the id filters are pointless work.
        /// </summary>
        public bool HasMixedLibraries()
        {
            return m_configurationProvider.Configuration.MixedMovieLibraries.Length > 0;
        }

        /// <summary>
        /// Library a scoped section links its header to. First configured anime library of the requested type.
        /// </summary>
        public string? GetPrimaryAnimeLibraryId(CollectionTypeOptions collectionType)
        {
            AnimeConfiguration configuration = m_configurationProvider.Configuration;

            string[] candidates = collectionType == CollectionTypeOptions.tvshows
                ? configuration.AnimeShowLibraries
                : configuration.AnimeMovieLibraries.Concat(configuration.MixedMovieLibraries).ToArray();

            return m_libraryManager.GetVirtualFolders()
                .FirstOrDefault(x => x.CollectionType == collectionType && Matches(x, candidates))?.ItemId;
        }

        private static bool Matches(VirtualFolderInfo folder, string[] namesOrIds)
        {
            return namesOrIds.Any(x => string.Equals(x, folder.Name, StringComparison.OrdinalIgnoreCase)
                                       || string.Equals(x, folder.ItemId, StringComparison.OrdinalIgnoreCase));
        }

        private void OnLibraryChanged(object? sender, ItemChangeEventArgs e)
        {
            lock (m_lock)
            {
                m_dirty = true;
            }
        }

        private void Rebuild()
        {
            AnimeConfiguration configuration = m_configurationProvider.Configuration;

            m_snapshotConfigurationVersion = m_configurationProvider.Version;
            m_dirty = false;

            if (configuration.MixedMovieLibraries.Length == 0)
            {
                m_animeItemIds = Array.Empty<Guid>();

                return;
            }

            List<VirtualFolderInfo> mixedFolders = m_libraryManager.GetVirtualFolders()
                .Where(x => Matches(x, configuration.MixedMovieLibraries)).ToList();

            List<Guid> animeItemIds = new List<Guid>();

            foreach (VirtualFolderInfo folder in mixedFolders)
            {
                if (!Guid.TryParse(folder.ItemId, out Guid folderId))
                {
                    continue;
                }

                IReadOnlyList<BaseItem> items = m_libraryManager.GetItemList(new InternalItemsQuery
                {
                    IncludeItemTypes = new[] { BaseItemKind.Movie },
                    ParentId = folderId,
                    Recursive = true
                });

                animeItemIds.AddRange(items.Where(x => IsAnime(x, configuration)).Select(x => x.Id));
            }

            m_animeItemIds = animeItemIds.Distinct().ToArray();

            m_logger.LogInformation("Classified {AnimeCount} anime items across {LibraryCount} mixed libraries",
                m_animeItemIds.Length, mixedFolders.Count);
        }

        private static bool IsAnime(BaseItem item, AnimeConfiguration configuration)
        {
            if (configuration.ForceNotAnime.Contains(item.Name, StringComparer.OrdinalIgnoreCase))
            {
                return false;
            }

            if (configuration.ForceAnime.Contains(item.Name, StringComparer.OrdinalIgnoreCase))
            {
                return true;
            }

            if (item.ProductionLocations.Any(x => configuration.ProductionLocations.Contains(x, StringComparer.OrdinalIgnoreCase)))
            {
                return true;
            }

            return item.Studios.Any(x => configuration.Studios.Contains(x, StringComparer.OrdinalIgnoreCase));
        }
    }
}
