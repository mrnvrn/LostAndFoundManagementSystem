using System;
using Microsoft.Data.SqlClient;

namespace LostAndFoundData
{
    public class ItemDBDataService
    {
        private readonly string _connectionString =
     @"Server=(localdb)\MSSQLLocalDB;Database=LostAndFoundDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public Item GetItem(string claimNumber)
        {
            if (string.IsNullOrWhiteSpace(claimNumber))
                return null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = "SELECT ClaimNumber, Description FROM Items WHERE ClaimNumber = @ClaimNumber";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ClaimNumber", claimNumber.Trim());

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Item
                            {
                                ClaimNumber = reader["ClaimNumber"].ToString(),
                                Description = reader["Description"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        public bool AddItem(Item item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.ClaimNumber))
                return false;

            if (GetItem(item.ClaimNumber) != null)
                return false;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = "INSERT INTO Items (ClaimNumber, Description) VALUES (@ClaimNumber, @Description)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ClaimNumber", item.ClaimNumber.Trim());
                    command.Parameters.AddWithValue("@Description", item.Description ?? string.Empty);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}