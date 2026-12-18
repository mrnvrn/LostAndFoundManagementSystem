using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace LostAndFoundData
{
    public class ItemDBDataService
    {
        private readonly string _connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=LostAndFoundDB;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=60;";

        public string GenerateClaimNumber()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"SELECT ISNULL(MAX(TRY_CAST(SUBSTRING(ClaimNumber, 4, 10) AS INT)), 0)
                                 FROM Items WHERE ClaimNumber LIKE 'LF-%'";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    int last = Convert.ToInt32(command.ExecuteScalar());
                    return "LF-" + (last + 1).ToString("000");
                }
            }
        }

        public Item GetItem(string claimNumber)
        {
            if (string.IsNullOrWhiteSpace(claimNumber))
                return null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"SELECT ClaimNumber, ItemName, Category, LocationFound, DateFound,
                                        Description, Status, ClaimantName, ClaimantContact,
                                        DateClaimed, ReleasedBy
                                 FROM Items WHERE ClaimNumber = @ClaimNumber";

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
                                ItemName = reader["ItemName"].ToString(),
                                Category = reader["Category"].ToString(),
                                LocationFound = reader["LocationFound"].ToString(),
                                DateFound = Convert.ToDateTime(reader["DateFound"]),
                                Description = reader["Description"].ToString(),
                                Status = reader["Status"].ToString(),
                                ClaimantName = reader["ClaimantName"] as string,
                                ClaimantContact = reader["ClaimantContact"] as string,
                                DateClaimed = reader["DateClaimed"] as DateTime?,
                                ReleasedBy = reader["ReleasedBy"] as string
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

                string query = @"INSERT INTO Items
                                 (ClaimNumber, ItemName, Category, LocationFound, DateFound, Description, Status)
                                 VALUES
                                 (@ClaimNumber, @ItemName, @Category, @LocationFound, @DateFound, @Description, 'Unclaimed')";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ClaimNumber", item.ClaimNumber.Trim());
                    command.Parameters.AddWithValue("@ItemName", item.ItemName ?? string.Empty);
                    command.Parameters.AddWithValue("@Category", item.Category ?? "Others");
                    command.Parameters.AddWithValue("@LocationFound", item.LocationFound ?? string.Empty);
                    command.Parameters.AddWithValue("@DateFound", item.DateFound.Date);
                    command.Parameters.AddWithValue("@Description", item.Description ?? string.Empty);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Item> SearchItems(string keyword, string category, string status)
        {
            List<Item> results = new List<Item>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"SELECT ClaimNumber, ItemName, Category, LocationFound, DateFound, Status
                                 FROM Items
                                 WHERE (@Keyword = ''
                                        OR ItemName LIKE '%' + @Keyword + '%'
                                        OR ClaimNumber LIKE '%' + @Keyword + '%'
                                        OR LocationFound LIKE '%' + @Keyword + '%'
                                        OR Description LIKE '%' + @Keyword + '%')
                                   AND (@Category = 'All' OR Category = @Category)
                                   AND (@Status = 'All' OR Status = @Status)
                                 ORDER BY DateFound DESC, ClaimNumber DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Keyword", (keyword ?? string.Empty).Trim());
                    command.Parameters.AddWithValue("@Category", string.IsNullOrWhiteSpace(category) ? "All" : category);
                    command.Parameters.AddWithValue("@Status", string.IsNullOrWhiteSpace(status) ? "All" : status);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(new Item
                            {
                                ClaimNumber = reader["ClaimNumber"].ToString(),
                                ItemName = reader["ItemName"].ToString(),
                                Category = reader["Category"].ToString(),
                                LocationFound = reader["LocationFound"].ToString(),
                                DateFound = Convert.ToDateTime(reader["DateFound"]),
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }

            return results;
        }

        public bool ClaimItem(string claimNumber, string claimantName, string claimantContact, string releasedBy)
        {
        
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"UPDATE Items
                                 SET Status = 'Claimed',
                                     ClaimantName = @ClaimantName,
                                     ClaimantContact = @ClaimantContact,
                                     DateClaimed = GETDATE(),
                                     ReleasedBy = @ReleasedBy
                                 WHERE ClaimNumber = @ClaimNumber AND Status = 'Unclaimed'";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ClaimNumber", claimNumber.Trim());
                    command.Parameters.AddWithValue("@ClaimantName", claimantName.Trim());
                    command.Parameters.AddWithValue("@ClaimantContact", claimantContact.Trim());
                    command.Parameters.AddWithValue("@ReleasedBy", releasedBy);

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}