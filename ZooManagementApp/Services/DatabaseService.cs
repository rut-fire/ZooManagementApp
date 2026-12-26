using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace ZooManagementApp.Services
{
    public class DatabaseService
    {
        public static string ConnectionString =
            @"Server=LAPTOP-UMJF3CDP;Database=ZooDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static bool AuthenticateUser(string username, string password)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                string query = @"
                    SELECT u.Id, u.FullName, r.RoleName
                    FROM Users u
                    JOIN Roles r ON u.RoleId = r.Id
                    WHERE u.Username = @username AND u.Password = @password";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            UserSession.UserId = reader.GetInt32(0);
                            UserSession.Username = username;
                            UserSession.FullName = reader.GetString(1);
                            UserSession.RoleName = reader.GetString(2);
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}
