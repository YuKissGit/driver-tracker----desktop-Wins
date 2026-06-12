using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public static class GeocodingService
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<RouteSegment> GetRouteSegmentAsync(string origin, string destination, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("Google Maps API Key is not configured. Please set it in system settings.");
            }

            if (string.IsNullOrWhiteSpace(origin))
            {
                throw new ArgumentException("Origin address cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(destination))
            {
                throw new ArgumentException("Destination address cannot be empty.");
            }

            string url = $"https://maps.googleapis.com/maps/api/distancematrix/json?origins={Uri.EscapeDataString(origin)}&destinations={Uri.EscapeDataString(destination)}&key={apiKey}&language=en";

            try
            {
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    var root = doc.RootElement;
                    
                    // Check top-level status
                    if (!root.TryGetProperty("status", out var statusProp))
                    {
                        throw new Exception("Invalid JSON structure returned by the API, status property is missing.");
                    }

                    string status = statusProp.GetString() ?? "";
                    if (status != "OK")
                    {
                        if (status == "REQUEST_DENIED")
                        {
                            throw new Exception("Google Maps API request denied. Please check if your API Key is valid and that the 'Distance Matrix API' and billing are enabled in the Google Cloud Console.");
                        }
                        if (status == "INVALID_REQUEST")
                        {
                            throw new Exception("Invalid request. Please confirm the origin and destination addresses.");
                        }
                        throw new Exception($"API error status: {status}");
                    }

                    var rows = root.GetProperty("rows");
                    if (rows.GetArrayLength() == 0)
                    {
                        throw new Exception("The API did not return any route rows.");
                    }

                    var elements = rows[0].GetProperty("elements");
                    if (elements.GetArrayLength() == 0)
                    {
                        throw new Exception("The API did not return any route elements.");
                    }

                    var element = elements[0];
                    string elementStatus = element.GetProperty("status").GetString() ?? "";
                    
                    if (elementStatus != "OK")
                    {
                        if (elementStatus == "NOT_FOUND")
                        {
                            throw new Exception($"Address not found: Please confirm if the address is correct.\nOrigin: {origin}\nDestination: {destination}");
                        }
                        if (elementStatus == "ZERO_RESULTS")
                        {
                            throw new Exception($"Cannot calculate driving distance: Please confirm if the points are connected by land.\nOrigin: {origin}\nDestination: {destination}");
                        }
                        throw new Exception($"Route segment resolution failed, status: {elementStatus}");
                    }

                    var distance = element.GetProperty("distance");
                    var duration = element.GetProperty("duration");

                    // Distance value is in meters, convert to kilometers
                    double distanceKm = distance.GetProperty("value").GetDouble() / 1000.0;
                    
                    // Duration value is in seconds, convert to minutes
                    double durationMinutes = duration.GetProperty("value").GetDouble() / 60.0;

                    return new RouteSegment
                    {
                        Origin = origin,
                        Destination = destination,
                        DistanceKm = Math.Round(distanceKm, 2),
                        DurationMinutes = Math.Round(durationMinutes, 1)
                    };
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Network error: Unable to connect to Google Maps services, please check your internet connection." + (ex.Message != null ? $"\nDetails: {ex.Message}" : ""));
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to calculate route: {ex.Message}");
            }
        }
    }
}
