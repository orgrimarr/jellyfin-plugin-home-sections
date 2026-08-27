using MediaBrowser.Common.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Jellyfin.Plugin.HomeScreenSections.Anime
{
    /// <summary>
    /// Loads <see cref="AnimeConfiguration"/> from anime.json, writing a commented default on first run.
    /// </summary>
    public class AnimeConfigurationProvider
    {
        private const string c_fileName = "anime.json";

        private readonly string m_configPath;
        private readonly ILogger<AnimeConfigurationProvider> m_logger;
        private readonly object m_lock = new object();

        private AnimeConfiguration m_configuration = new AnimeConfiguration();
        private DateTime m_lastWriteTimeUtc = DateTime.MinValue;

        public AnimeConfigurationProvider(IApplicationPaths applicationPaths, ILogger<AnimeConfigurationProvider> logger)
        {
            m_logger = logger;
            m_configPath = Path.Combine(applicationPaths.PluginConfigurationsPath,
                typeof(HomeScreenSectionsPlugin).Namespace!, c_fileName);
        }

        /// <summary>
        /// Current configuration, reloaded whenever the file changes on disk.
        /// </summary>
        public AnimeConfiguration Configuration
        {
            get
            {
                lock (m_lock)
                {
                    FileInfo fileInfo = new FileInfo(m_configPath);

                    if (!fileInfo.Exists)
                    {
                        WriteDefault(fileInfo);
                        fileInfo.Refresh();
                    }

                    if (fileInfo.LastWriteTimeUtc != m_lastWriteTimeUtc)
                    {
                        Load(fileInfo);
                    }

                    return m_configuration;
                }
            }
        }

        /// <summary>
        /// Bumped every time the file is reloaded, so caches downstream know to rebuild.
        /// </summary>
        public DateTime Version => m_lastWriteTimeUtc;

        private void Load(FileInfo fileInfo)
        {
            try
            {
                m_configuration = JsonConvert.DeserializeObject<AnimeConfiguration>(File.ReadAllText(fileInfo.FullName))
                                  ?? new AnimeConfiguration();
                m_lastWriteTimeUtc = fileInfo.LastWriteTimeUtc;

                m_logger.LogInformation("Loaded anime configuration from {Path}", fileInfo.FullName);
            }
            catch (Exception e)
            {
                // Keep whatever was loaded before rather than dropping every anime section on a typo.
                m_lastWriteTimeUtc = fileInfo.LastWriteTimeUtc;

                m_logger.LogError(e, "Failed to read {Path}, keeping the previous anime configuration", fileInfo.FullName);
            }
        }

        private void WriteDefault(FileInfo fileInfo)
        {
            try
            {
                fileInfo.Directory?.Create();

                File.WriteAllText(fileInfo.FullName,
                    JsonConvert.SerializeObject(new AnimeConfiguration(), Formatting.Indented));

                m_logger.LogInformation("Wrote default anime configuration to {Path}", fileInfo.FullName);
            }
            catch (Exception e)
            {
                m_logger.LogError(e, "Failed to write default anime configuration to {Path}", fileInfo.FullName);
            }
        }
    }
}
