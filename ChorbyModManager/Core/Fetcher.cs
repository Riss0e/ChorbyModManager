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
        public Queue<Request> fetchQueueMod = new Queue<Request>();
        public Queue<string> fetchQueueAuthor = new Queue<string>();

        public static void Initialize()
        {
            if (instance == null)
                instance = new Fetcher();
        }

        public static void FetchInitial(int count = 6)
        {
            instance.fetchQueueMod.Enqueue(new Request(fetchedModData.Count(), count, FetchType.Data, FetchType.Icon));
            instance.FetchModQueue();
        }

        public static void FetchBatchPins(params int[] ids)
        {
            foreach (int i in ids)
                instance.fetchQueueMod.Enqueue(new Request(i, 1, FetchType.Data, FetchType.About, FetchType.Icon));
            instance.FetchModQueue();
        }

        public static void FetchBatchFull(params int[] ids)
        {
            foreach (int i in ids)
                instance.fetchQueueMod.Enqueue(new Request(i, 1, FetchType.Data, FetchType.About, FetchType.Icon, FetchType.Mod));
            instance.FetchModQueue();
        }

        public static void FetchInfo(int id)
        {
            instance.fetchQueueMod.Enqueue(new Request(id, 1, FetchType.Data, FetchType.Icon));
            instance.FetchModQueue();
        }

        public static void FetchDescription(int id)
        {
            instance.fetchQueueMod.Enqueue(new Request(id, 1, FetchType.About));
            instance.FetchModQueue();
        }

        public static void FetchMod(int id)
        {
            instance.fetchQueueMod.Enqueue(new Request(id, 1, FetchType.Mod));
            instance.FetchModQueue();
        }

        public static void FetchPin(int id)
        {
            instance.fetchQueueMod.Enqueue(new Request(id, 1, FetchType.Data, FetchType.About, FetchType.Icon));
            instance.FetchModQueue();
        }

        public static void FetchAuthor(string tag)
        {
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
            public Request(int start, int count = 1, params FetchType[] types)
            {
                this.start = start;
                this.count = count;
                this.types = types;
            }

            public int start;
            public int count;
            public FetchType[] types;
        }

        private async Task FetcherMod(Request request)
        {
            for (int i = request.start; i < request.start + request.count; i++)
            {
                string id = i.ToString();
                bool isInstalled = Directory.Exists(Path.Combine(Helpers.cacheModsPath, id)) || request.types.Contains(FetchType.Mod);
                bool isPinned = Helpers.pinnedMods.Contains(id);

                string mods = Path.Combine(Helpers.cacheModsPath, id);
                string pins = Path.Combine(Helpers.cachePinnedPath, id);
                string temp = Path.Combine(Helpers.tempPath, id);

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
                                if (!fetchedModData.ContainsKey(i))
                                    fetchedModData.Add(i, new ModItem());
                                continue;
                            }

                            string content = await webRequest.GetStringAsync(Path.Combine(Helpers.storageModsLink, id, name));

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

                            if (!fetchedModData.ContainsKey(i))
                            {
                                fetchedModData.Add(i, new ModItem());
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
                                if (!fetchedModData.ContainsKey(i))
                                    fetchedModData.Add(i, new ModItem());
                                continue;
                            }

                            byte[] content = await webRequest.GetByteArrayAsync(Path.Combine(Helpers.storageModsLink, id, name));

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

                            if (!fetchedModData.ContainsKey(i))
                            {
                                fetchedModData.Add(i, new ModItem());
                            }
                        }

                        Logger.Log($"{item} fetched");
                    }
                    catch (Exception e) { Logger.LogError($"Fetcher error! {e}"); }
                }

                if (checkData != string.Empty && checkIcon != string.Empty)
                {
                    ModDisplayHandler.TryDisplayMod(i, checkData, checkIcon);
                    Logger.Log($"Displaying fetched mod: {i}");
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

        private static readonly HttpClient webRequest = new HttpClient();
    }
}