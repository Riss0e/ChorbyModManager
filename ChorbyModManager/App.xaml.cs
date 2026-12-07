using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using Microsoft.Win32;
using System.IO;
using System.Windows;

namespace ChorbyModManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            if (Directory.Exists(Helpers.tempPath))
                Directory.Delete(Helpers.tempPath, true);
            Directory.CreateDirectory(Helpers.tempPath);

            if (!Directory.Exists(Helpers.cachePath))
                Directory.CreateDirectory(Helpers.cachePath);

            ConfigHandler.Initializer();

            if (ConfigHandler.config.ShouldLog)
                Logger.Initializer();

            SystemEvents.SessionEnding += (s, args) =>
            {
                OnClose();
            };
        }

        protected override void OnExit(ExitEventArgs e)
        {
            OnClose();
            base.OnExit(e);
        }

        private void OnClose()
        {
            ModInfoHandler.Save();
            ConfigHandler.Save();
            Logger.Cleanup();
            
            Directory.Delete(Helpers.tempPath, true);
            Directory.CreateDirectory(Helpers.tempPath);

            //if (Helpers.pluginPath != null) maybe add a check for Content Warning.exe around here so it does not delete random folders if it gets the wrong one
            //{
            //    Directory.Delete(Helpers.tempPath, true);
            //    Directory.CreateDirectory(Helpers.tempPath);
            //}
        }
    }
}
