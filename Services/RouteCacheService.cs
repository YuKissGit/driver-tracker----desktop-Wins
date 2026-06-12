using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;
using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public static class RouteCacheService
    {
        private static readonly string DataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly string CacheFile = Path.Combine(DataDir, "RouteCache.json");
        private static readonly Dictionary<string, RouteSegment> Cache = new();

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        static RouteCacheService()
        {
            LoadCache();
        }

        private static void LoadCache()
        {
            try
            {
                if (File.Exists(CacheFile))
                {
                    string json = File.ReadAllText(CacheFile);
                    var list = JsonSerializer.Deserialize<List<RouteSegment>>(json, JsonOptions);
                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            string key = GetKey(item.Origin, item.Destination);
                            if (!Cache.ContainsKey(key))
                            {
                                Cache[key] = item;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fail silently if cache file is corrupt or missing
            }
        }

        private static void SaveCache()
        {
            try
            {
                if (!Directory.Exists(DataDir))
                {
                    Directory.CreateDirectory(DataDir);
                }
                var list = new List<RouteSegment>(Cache.Values);
                string json = JsonSerializer.Serialize(list, JsonOptions);
                File.WriteAllText(CacheFile, json);
            }
            catch
            {
                // Fail silently on save error
            }
        }

        private static string GetKey(string origin, string destination)
        {
            return $"{origin.Trim().ToLowerInvariant()}->{destination.Trim().ToLowerInvariant()}";
        }

        public static bool TryGet(string origin, string destination, out RouteSegment? segment)
        {
            string key = GetKey(origin, destination);
            bool found = Cache.TryGetValue(key, out var cachedValue);
            segment = cachedValue;
            return found;
        }

        public static void Add(RouteSegment segment)
        {
            if (segment == null) return;
            string key = GetKey(segment.Origin, segment.Destination);
            Cache[key] = segment;
            SaveCache();
        }
    }
}
