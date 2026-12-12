using ChorbyModManager.Core.Mods;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using static ChorbyModManager.Core.Fetcher;

namespace ChorbyModManager.Core
{
    public class Fetcher
    {
        public static Dictionary<int, ModItem> fetchedModData = new Dictionary<int, ModItem>();
        public static bool fetchedAll;

        public enum FetchType
        {
            Icon,
            Data,
            About,
            Mod
        }

        internal static readonly string[] fetchStrings = new string[]
        { "icon.png", "data.json", "about.txt", "mod.dll" };

        public static Fetcher instance;
        private int fetchedIndex;
        public Queue<Request> fetchQueueMod = new Queue<Request>();

        public static void Initialize()
        {
            if (instance == null)
                instance = new Fetcher();
        }

        public static void FetchInitial()
        {
            if (instance == null || fetchedAll || Helpers.modNames == null) return;

            for (int i = instance.fetchedIndex; i < instance.fetchedIndex + 5; i++)
            {
                if (fetchedModData.ContainsKey(i))
                    instance.fetchQueueMod.Enqueue(new Request(fetchedModData[i], false, FetchType.Data, FetchType.Icon));
                else
                    instance.fetchQueueMod.Enqueue(new Request(new ModItem() { id = i, infoMod = new ModInfo() { IdInfo = i } }, false, FetchType.Data, FetchType.Icon));
            }
                
            instance.fetchedIndex += 5;
            instance.FetchModQueue();
        }

        private async void FetchModQueue()
        {
            while (fetchQueueMod.Count > 0)
            {
                Request current = fetchQueueMod.Dequeue();
                await FetcherMod(current);
            }
            Logger.LogTime("Done fetching mods queue");
        }

        public class Request
        {
            public Request(ModItem mod, bool loadAnim, params FetchType[] types)
            {
                this.mod = mod;
                load = loadAnim;
                this.types = types;
            }

            public ModItem mod;
            public bool load;
            public FetchType[] types;
        }

        public async Task FetcherMod(Request request)
        {
            if (request.mod.id < 0 || (Helpers.modNames != null && request.mod.id >= Helpers.modNames.Length))
            {
                Logger.LogWarning("Mod id out of range!");
                fetchedAll = true;
                return;
            }

            if (request.types[0] == FetchType.About && request.types.Length == 1)
            {
                string about = request.mod.id.ToString();

                string tempDesc = Path.Combine(Helpers.tempPath, about);
                if (!Directory.Exists(tempDesc))
                {
                    Directory.CreateDirectory(tempDesc);
                }
                tempDesc = Path.Combine(tempDesc, "about.txt");

                if (!File.Exists(tempDesc))
                {
                    string content = await webRequest.GetStringAsync(Path.Combine(Helpers.storageModsLink, about, "about.txt"));

                    File.WriteAllText(tempDesc, content);
                    Logger.Log($"Description fetched");
                }

                LoadData(request.mod, FetchType.About);
                return;
            }

            if (ModInfoHandler.downloadedMods.ContainsKey(request.mod.id))
            {
                LoadData(request.mod, request.types);
                ModDisplayHandler.TryDisplayModBrowse(request.mod);
                return;
            }

            string id = request.mod.id.ToString();
            bool isInstalled = request.mod.infoMod.IsAdded;
            bool isLiked = request.mod.infoMod.IsLiked;

            string path = Path.Combine(Helpers.tempPath, id);

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            foreach (FetchType item in request.types)
            {
                try
                {
                    string name = fetchStrings[(int)item];
                    string fullPath = Path.Combine(path, name);

                    if (item == FetchType.Data || item == FetchType.About)
                    {
                        if (File.Exists(fullPath))
                        {
                            Logger.Log($"{item} already fetched");
                            continue;
                        }

                        string content = await webRequest.GetStringAsync(Path.Combine(Helpers.storageModsLink, id, name));

                        File.WriteAllText(fullPath, content);
                        Logger.Log($"{item} fetched");
                    }
                    else
                    {
                        if (File.Exists(fullPath))
                        {
                            Logger.Log($"{item} already fetched");
                            continue;
                        }

                        byte[] content;
                        if (request.load)
                        {
                            using (HttpResponseMessage response = await webRequest.GetAsync(Path.Combine(Helpers.storageModsLink, id, name), HttpCompletionOption.ResponseHeadersRead))
                            {
                                response.EnsureSuccessStatusCode();
                                long? bytes = response.Content.Headers.ContentLength;

                                using (Stream stream = await response.Content.ReadAsStreamAsync())
                                using (MemoryStream memory = new MemoryStream())
                                {
                                    byte[] buffer = new byte[8192];
                                    long total = 0;
                                    int amount;

                                    while ((amount = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                                    {
                                        await memory.WriteAsync(buffer, 0, amount);
                                        total += amount;

                                        request.mod.Progress = (int)(total * 100 / bytes.Value);
                                    }

                                    content = memory.ToArray();
                                }
                            }
                        }
                        else
                        {
                            content = await webRequest.GetByteArrayAsync(Path.Combine(Helpers.storageModsLink, id, name));
                        }

                        File.WriteAllBytes(fullPath, content);
                        Logger.Log($"{item} fetched");
                    }

                    LoadData(request.mod, request.types);
                }
                catch (Exception e)
                {
                    Logger.LogError($"Fetcher error! {e}");
                }
            }

            ModDisplayHandler.TryDisplayModBrowse(request.mod);
        }

        public static void LoadData(ModItem mod, params FetchType[] types)
        {
            foreach (FetchType type in types)
            {
                string path = Path.Combine(Helpers.tempPath, mod.id.ToString(), fetchStrings[(int)type]);

                if (File.Exists(path))
                {
                    switch (type)
                    {
                        case FetchType.Data: mod.dataMod = JsonSerializer.Deserialize<ModData>(File.ReadAllText(path)); break;
                        case FetchType.About: mod.Description = File.ReadAllText(path); break;
                        case FetchType.Icon: mod.dataIcon = LoadIcon(path); break;
                    }
                }
            }
        }

        private async Task FetcherAuthor(string author)
        {
            string json = $"{author}.json";
            string full = Path.Combine(Helpers.tempPath, json);

            if (File.Exists(full)) return;

            string content = await webRequest.GetStringAsync(Path.Combine(Helpers.storageAuthorsLink, json));

            if (content == string.Empty) return;

            File.WriteAllText(full, content);
            // TBA: Author profile picture fetching
        }

        internal static ImageSource LoadIcon(string path)
        {
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(path);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }

        private static readonly HttpClient webRequest = new HttpClient();
    }
}