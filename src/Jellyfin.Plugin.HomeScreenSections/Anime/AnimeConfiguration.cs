namespace Jellyfin.Plugin.HomeScreenSections.Anime
{
    /// <summary>
    /// Configuration for the anime sections.
    /// </summary>
    /// <remarks>
    /// Deliberately kept out of <see cref="Configuration.PluginConfiguration"/>: the admin config page rebuilds the
    /// configuration object field by field before posting it, so any property without a matching input is reset to its
    /// default on every save.
    /// </remarks>
    public class AnimeConfiguration
    {
        /// <summary>
        /// Libraries that contain nothing but anime series. Names or ids.
        /// </summary>
        public string[] AnimeShowLibraries { get; set; } = Array.Empty<string>();

        /// <summary>
        /// Libraries that contain nothing but anime movies. Names or ids.
        /// </summary>
        public string[] AnimeMovieLibraries { get; set; } = Array.Empty<string>();

        /// <summary>
        /// Movie libraries holding both anime and western animation. Contents are classified item by item.
        /// </summary>
        public string[] MixedMovieLibraries { get; set; } = Array.Empty<string>();

        /// <summary>
        /// Libraries kept out of the vanilla sections entirely, whatever their content.
        /// </summary>
        public string[] ExcludedLibraries { get; set; } = Array.Empty<string>();

        /// <summary>
        /// Whether anime is removed from the vanilla movie/show sections.
        /// </summary>
        public bool ExcludeAnimeFromVanillaSections { get; set; } = true;

        /// <summary>
        /// Matched against <see cref="MediaBrowser.Controller.Entities.BaseItem.ProductionLocations"/>, which TMDb fills
        /// from production_countries. Primary anime signal, since Jellyfin never persists TMDb's original_language.
        /// </summary>
        public string[] ProductionLocations { get; set; } = { "Japan", "JP" };

        /// <summary>
        /// Matched against <see cref="MediaBrowser.Controller.Entities.BaseItem.Studios"/> when the production location
        /// is missing or wrong, which is common on co-productions.
        /// </summary>
        public string[] Studios { get; set; } =
        {
            "Studio Ghibli", "Toei Animation", "Madhouse", "MAPPA", "Bones", "Kyoto Animation", "Sunrise",
            "Production I.G", "ufotable", "Wit Studio", "CoMix Wave Films", "Toho Animation", "Shaft", "A-1 Pictures",
            "Trigger", "Gainax", "Studio Chizu", "Science SARU", "Polygon Pictures", "David Production", "Pierrot",
            "J.C.Staff", "P.A.Works", "Kinema Citrus", "Cloverworks", "Studio 4°C", "TMS Entertainment"
        };

        /// <summary>
        /// Item names forced into the anime set, whatever the rules say.
        /// </summary>
        public string[] ForceAnime { get; set; } = Array.Empty<string>();

        /// <summary>
        /// Item names forced out of the anime set. Takes precedence over everything else.
        /// </summary>
        public string[] ForceNotAnime { get; set; } = Array.Empty<string>();
    }
}
