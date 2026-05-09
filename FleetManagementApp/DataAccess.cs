using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace FleetManagementApp
{
    public class DataAccess
    {
        // Connection string should ideally be in App.config, but keeping it here for simplicity as per original structure
        private static string connectionString = @"Server=localhost\SQLEXPRESS;Database=FleetManagementDB;Trusted_Connection=True;TrustServerCertificate=True";

        #region Driver Methods
        public static DataTable GetDrivers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DriverID, FirstName + ' ' + LastName AS DriverName FROM Drivers ORDER BY FirstName";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }
            return dt;
        }

        public static void AddDriver(int driverId, string firstName, string lastName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Drivers (DriverID, FirstName, LastName) VALUES (@id, @firstName, @lastName)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", driverId);
                cmd.Parameters.AddWithValue("@firstName", firstName);
                cmd.Parameters.AddWithValue("@lastName", lastName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateDriver(int driverId, string firstName, string lastName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Drivers SET FirstName = @firstName, LastName = @lastName WHERE DriverID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", driverId);
                cmd.Parameters.AddWithValue("@firstName", firstName);
                cmd.Parameters.AddWithValue("@lastName", lastName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteDriver(int driverId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Drivers WHERE DriverID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", driverId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region Vehicle Methods
        public static DataTable GetVehicles()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT VehicleID, Model, DriverID FROM Vehicles ORDER BY VehicleID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }
            return dt;
        }

        public static void AddVehicle(int vehicleId, string model, int driverId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Vehicles (VehicleID, Model, DriverID) VALUES (@id, @model, @driverId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", vehicleId);
                cmd.Parameters.AddWithValue("@model", model);
                cmd.Parameters.AddWithValue("@driverId", driverId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateVehicle(int vehicleId, string model, int driverId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Vehicles SET Model = @model, DriverID = @driverId WHERE VehicleID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", vehicleId);
                cmd.Parameters.AddWithValue("@model", model);
                cmd.Parameters.AddWithValue("@driverId", driverId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteVehicle(int vehicleId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Note: This might fail if there are foreign key constraints in VehicleUsage
                string query = "DELETE FROM Vehicles WHERE VehicleID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", vehicleId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region Fuel/Usage Methods
        public static void CaptureUsage(int vehicleId, decimal fuelUsed, decimal fuelCost, int startMileage, int endMileage, decimal speed)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO VehicleUsage (VehicleID, FuelUsed, FuelCost, StartMileage, EndMileage, Speed, DateCaptured) 
                                VALUES (@vId, @fuel, @cost, @start, @end, @speed, GETDATE())";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@vId", vehicleId);
                cmd.Parameters.AddWithValue("@fuel", fuelUsed);
                cmd.Parameters.AddWithValue("@cost", fuelCost);
                cmd.Parameters.AddWithValue("@start", startMileage);
                cmd.Parameters.AddWithValue("@end", endMileage);
                cmd.Parameters.AddWithValue("@speed", speed);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetVehicleReport()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        v.VehicleID AS [ID],
                        v.Model AS [Model],
                        d.FirstName + ' ' + d.LastName AS [Driver],
                        u.FuelUsed AS [Fuel (L)],
                        u.FuelCost AS [Cost],
                        (u.EndMileage - u.StartMileage) AS [Distance (km)],
                        u.Speed AS [Avg Speed],
                        u.DateCaptured AS [Date]
                    FROM VehicleUsage u
                    JOIN Vehicles v ON u.VehicleID = v.VehicleID
                    JOIN Drivers d ON v.DriverID = d.DriverID
                    ORDER BY u.DateCaptured DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }
            return dt;
        }
        #endregion
    }
}
