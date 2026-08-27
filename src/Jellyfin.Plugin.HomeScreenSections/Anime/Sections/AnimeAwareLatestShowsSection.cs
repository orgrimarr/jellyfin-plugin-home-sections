using Jellyfin.Plugin.HomeScreenSections.HomeScreen.Sections;
using Jellyfin.Plugin.HomeScreenSections.HomeScreen.Sections.Latest;
using MediaBrowser.Controller.Dto;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.TV;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.HomeScreenSections.Anime.Sections
{
    /// <summary>
    /// Vanilla Latest Shows minus the anime and excluded libraries. Registered under the vanilla section id so it takes
    /// its place: <see cref="HomeScreen.HomeScreenManager.RegisterResultsDelegate{T}(T)"/> assigns by key.
    /// </summary>
    public class AnimeAwareLatestShowsSection : LatestShowsSection
    {
        private readonly AnimeCatalog m_catalog;
        private readonly ITVSeriesManager m_tvSeriesManager;

        public AnimeAwareLatestShowsSection(IUserViewManager userViewManager,
            IUserManager userManager,
            ILibraryManager libraryManager,
            ITVSeriesManager tvSeriesManager,
            IDtoService dtoService,
            IServiceProvider serviceProvider,
            AnimeCatalog catalog) : base(userViewManager, userManager, libraryManager, tvSeriesManager, dtoService, serviceProvider)
        {
            m_catalog = catalog;
            m_tvSeriesManager = tvSeriesManager;
        }

        protected override VirtualFolderInfo[] GetFolders(User? user)
        {
            return m_catalog.SelectVanillaFolders(base.GetFolders(user));
        }

        protected override LatestSectionBase CreateInstance()
        {
            return new AnimeAwareLatestShowsSection(m_userViewManager, m_userManager, m_libraryManager, m_tvSeriesManager, m_dtoService, m_serviceProvider, m_catalog);
        }
    }
}
