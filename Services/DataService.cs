using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;
using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public static class DataService
    {
        private static readonly string DataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly string SettingsFile = Path.Combine(DataDir, "Settings.json");
        private static readonly string DriversFile = Path.Combine(DataDir, "Drivers.json");
        private static readonly string CustomersFile = Path.Combine(DataDir, "Customers.json");
        private static readonly string TripsFile = Path.Combine(DataDir, "Trips.json");

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // Preserves Unicode characters without escaping
        };

        static DataService()
        {
            try
            {
                if (!Directory.Exists(DataDir))
                {
                    Directory.CreateDirectory(DataDir);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to create data directory: " + ex.Message);
            }
        }

        // Settings
        public static AppSettings LoadSettings()
        {
            if (File.Exists(SettingsFile))
            {
                try
                {
                    string json = File.ReadAllText(SettingsFile);
                    return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
                }
                catch
                {
                    return new AppSettings();
                }
            }
            return new AppSettings();
        }

        public static void SaveSettings(AppSettings settings)
        {
            try
            {
                string json = JsonSerializer.Serialize(settings, JsonOptions);
                File.WriteAllText(SettingsFile, json);
            }
            catch (Exception ex)
            {
                throw new IOException("Failed to save system settings: " + ex.Message);
            }
        }

        // Drivers
        public static List<Driver> LoadDrivers()
        {
            if (File.Exists(DriversFile))
            {
                try
                {
                    string json = File.ReadAllText(DriversFile);
                    return JsonSerializer.Deserialize<List<Driver>>(json, JsonOptions) ?? new List<Driver>();
                }
                catch
                {
                    return new List<Driver>();
                }
            }
            return new List<Driver>();
        }

        public static void SaveDrivers(List<Driver> drivers)
        {
            try
            {
                string json = JsonSerializer.Serialize(drivers, JsonOptions);
                File.WriteAllText(DriversFile, json);
            }
            catch (Exception ex)
            {
                throw new IOException("Failed to save driver data: " + ex.Message);
            }
        }

        // Customers
        public static List<Customer> LoadCustomers()
        {
            if (File.Exists(CustomersFile))
            {
                try
                {
                    string json = File.ReadAllText(CustomersFile);
                    return JsonSerializer.Deserialize<List<Customer>>(json, JsonOptions) ?? new List<Customer>();
                }
                catch
                {
                    return new List<Customer>();
                }
            }
            return new List<Customer>();
        }

        public static void SaveCustomers(List<Customer> customers)
        {
            try
            {
                string json = JsonSerializer.Serialize(customers, JsonOptions);
                File.WriteAllText(CustomersFile, json);
            }
            catch (Exception ex)
            {
                throw new IOException("Failed to save customer data: " + ex.Message);
            }
        }

        // Trips
        public static List<Trip> LoadTrips()
        {
            if (File.Exists(TripsFile))
            {
                try
                {
                    string json = File.ReadAllText(TripsFile);
                    return JsonSerializer.Deserialize<List<Trip>>(json, JsonOptions) ?? new List<Trip>();
                }
                catch
                {
                    return new List<Trip>();
                }
            }
            return new List<Trip>();
        }

        public static void SaveTrips(List<Trip> trips)
        {
            try
            {
                string json = JsonSerializer.Serialize(trips, JsonOptions);
                File.WriteAllText(TripsFile, json);
            }
            catch (Exception ex)
            {
                throw new IOException("Failed to save delivery trips: " + ex.Message);
            }
        }
    }
}
