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
            Directory.Delete(Helpers.tempPath, true);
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
            Logger.Cleanup();
            
            Directory.Delete(Helpers.tempPath, true);
            Directory.CreateDirectory(Helpers.tempPath);
        }
    }
}
