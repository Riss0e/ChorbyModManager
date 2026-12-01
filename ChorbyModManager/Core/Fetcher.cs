using ChorbyModManager.Core.Mods;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace ChorbyModManager.Core
{
    public class Fetcher // cool idea would be to use the content warning loading spinning thing while an item is loading still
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

        private static readonly FetchType[] stringTypes = new FetchType[] { FetchType.Data, FetchType.About };

        internal static readonly string[] fetchStrings = new string[]
        { "icon.png", "data.json", "about.txt", "mod.dll" };

        public static Fetcher instance;
        private int fetchedIndex;
        public Queue<Request> fetchQueueMod = new Queue<Request>();
        public Queue<string> fetchQueueAuthor = new Queue<string>();

        public static void Initialize()
        {
            if (instance == null)
                instance = new Fetcher();
        }

        public static void FetchInitial()
        {
            if (instance == null || fetchedAll) return;

            for (int i = instance.fetchedIndex; i < instance.fetchedIndex + 5; i++)
                instance.fetchQueueMod.Enqueue(new Request(fetchedModData.Count(), FetchType.Data, FetchType.Icon));
            instance.fetchedIndex += 5;
            instance.FetchModQueue();
        }

        public static void FetchBatchPins(params int[] ids)
        {
            if (instance == null) return;

            foreach (int i in ids)
                instance.fetchQueueMod.Enqueue(new Request(i, FetchType.Data, FetchType.About, FetchType.Icon));
            instance.FetchModQueue();
        }

        public static void FetchBatchFull(params int[] ids)
        {
            if (instance == null) return;

            foreach (int i in ids)
                instance.fetchQueueMod.Enqueue(new Request(i, FetchType.Data, FetchType.About, FetchType.Icon, FetchType.Mod));
            instance.FetchModQueue();
        }

        public static void FetchAuthor(string tag)
        {
            if (instance == null) return;

            instance.fetchQueueAuthor.Enqueue($"{tag}.json");
            instance.FetchAuthorQueue();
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

        private async void FetchAuthorQueue()
        {
            while (fetchQueueAuthor.Count > 0)
            {
                string current = fetchQueueAuthor.Dequeue();
                await FetcherAuthor(current);
            }
            Logger.LogTime("Done fetching authors queue");
        }

        public class Request
        {
            public Request(int id, params FetchType[] types)
            {
                this.id = id;
                this.types = types;
            }

            public int id;
            public FetchType[] types;
        }

        public async Task FetcherMod(Request request)
        {
            string i = request.id.ToString();
            bool isInstalled = Directory.Exists(Path.Combine(Helpers.cacheModsPath, i)) || request.types.Contains(FetchType.Mod);
            bool isPinned = Helpers.pinnedMods.Contains(i);

            string mods = Path.Combine(Helpers.cacheModsPath, i);
            string pins = Path.Combine(Helpers.cachePinnedPath, i);
            string temp = Path.Combine(Helpers.tempPath, i);

            string checkData = string.Empty;
            string checkIcon = string.Empty;

            foreach (FetchType item in request.types)
            {
                try
                {
                    string path = string.Empty;
                    string name = fetchStrings[(int)item];

                    if (stringTypes.Contains(item))
                    {
                        if (isInstalled && item == FetchType.Data)
                            path = mods;
                        else if (isPinned)
                            path = pins;
                        else
                            path = temp;

                        string fullPath = Path.Combine(path, name);
                        if (item == FetchType.Data) checkData = fullPath;

                        if (File.Exists(fullPath))
                        {
                            Logger.Log($"{item} already fetched");
                            if (!fetchedModData.ContainsKey(request.id))
                                fetchedModData.Add(request.id, new ModItem());
                            continue;
                        }

                        string content = await webRequest.GetStringAsync(Path.Combine(Helpers.storageModsLink, i, name));

                        if (content == string.Empty)
                        {
                            Logger.LogError($"{item} not found in Source! File missing?");
                            continue;
                        }

                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }

                        File.WriteAllText(fullPath, content);

                        if (!fetchedModData.ContainsKey(request.id))
                        {
                            fetchedModData.Add(request.id, new ModItem());
                        }
                    }
                    else
                    {
                        if ((isInstalled && item == FetchType.Icon) || item == FetchType.Mod)
                            path = mods;
                        else if (isPinned)
                            path = pins;
                        else
                            path = temp;

                        string fullPath = Path.Combine(path, name);
                        if (item == FetchType.Icon) checkIcon = fullPath;

                        if (File.Exists(fullPath))
                        {
                            Logger.Log($"{item} already fetched");
                            if (!fetchedModData.ContainsKey(request.id))
                                fetchedModData.Add(request.id, new ModItem());
                            continue;
                        }

                        byte[] content = await webRequest.GetByteArrayAsync(Path.Combine(Helpers.storageModsLink, i, name));

                        if (content == null)
                        {
                            Logger.LogError($"{item} not found in Source! File missing?");
                            continue;
                        }

                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }

                        File.WriteAllBytes(fullPath, content);

                        if (!fetchedModData.ContainsKey(request.id))
                        {
                            fetchedModData.Add(request.id, new ModItem());
                        }
                    }

                    Logger.Log($"{item} fetched");
                }
                catch (Exception e) { Logger.LogError($"Fetcher error! {e}"); }
            }

            if (checkData != string.Empty && checkIcon != string.Empty)
            {
                ModDisplayHandler.TryDisplayMod(request.id, checkData, checkIcon);
                Logger.Log($"Displaying fetched mod: {i}");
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

        private static readonly HttpClient webRequest = new HttpClient();
    }
}