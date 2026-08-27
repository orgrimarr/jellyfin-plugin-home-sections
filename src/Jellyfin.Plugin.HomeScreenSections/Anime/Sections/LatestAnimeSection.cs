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
    /// Latest Shows, scoped to the anime libraries.
    /// </summary>
    public class LatestAnimeSection : LatestShowsSection
    {
        public override string? Section => "LatestAnime";

        public override string? DisplayText { get; set; } = "Latest Anime";

        private readonly AnimeCatalog m_catalog;
        private readonly ITVSeriesManager m_tvSeriesManager;

        public LatestAnimeSection(IUserViewManager userViewManager,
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

        protected override string? LibraryId => m_catalog.GetPrimaryAnimeLibraryId(CollectionTypeOptions.tvshows);

        protected override VirtualFolderInfo[] GetFolders(User? user)
        {
            return m_catalog.SelectAnimeFolders(base.GetFolders(user));
        }

        protected override LatestSectionBase CreateInstance()
        {
            return new LatestAnimeSection(m_userViewManager, m_userManager, m_libraryManager, m_tvSeriesManager, m_dtoService, m_serviceProvider, m_catalog);
        }
    }
}
