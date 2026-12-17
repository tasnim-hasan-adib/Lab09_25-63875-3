using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Data
{
    public class UserRepository
    {
    
        public User Login(string username, string password, out string error)
        {
            error = "";
            string sql = @"SELECT u.UserId, u.FullName, u.Username, u.Email, u.Role, u.Status,
                                  s.ShopId, s.ShopName
                           FROM Users u
                           LEFT JOIN Shops s ON s.OwnerId = u.UserId
                           WHERE u.Username = @username AND u.PasswordHash = @hash";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        error = "Wrong username or password.";
                        return null;
                    }

                    string status = reader["Status"].ToString();
                    if (status == "Pending")
                    {
                        error = "Your account is waiting for Super Admin approval.";
                        return null;
                    }
                    if (status == "Suspended")
                    {
                        error = "Your account has been suspended. Contact the Super Admin.";
                        return null;
                    }

                    int id = (int)reader["UserId"];
                    string name = reader["FullName"].ToString();
                    string email = reader["Email"].ToString();
                    string role = reader["Role"].ToString();

                    if (role == "SuperAdmin")
                        return new SuperAdmin(id, name, username, email);
                    if (role == "ShopOwner")
                    {
                        int shopId = reader["ShopId"] == DBNull.Value ? 0 : (int)reader["ShopId"];
                        string shopName = reader["ShopName"] == DBNull.Value ? "" : reader["ShopName"].ToString();
                        return new ShopOwner(id, name, username, email, shopId, shopName);
                    }
                    return new Customer(id, name, username, email);
                }
            }
        }

        public bool UsernameExists(string username)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @username",
                new SqlParameter("@username", username));
            return (int)count > 0;
        }

        public bool EmailExists(string email)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email = @email",
                new SqlParameter("@email", email));
            return (int)count > 0;
        }

        public int Register(string fullName, string username, string password, string email,
                            string phone, string role, string shopName, string location)
        {
            string sql = @"INSERT INTO Users (FullName, Username, PasswordHash, Email, Phone, Role, Status)
                           VALUES (@name, @username, @hash, @email, @phone, @role, @status);
                           DECLARE @newId INT = SCOPE_IDENTITY();
                           IF @role = 'ShopOwner'
                               INSERT INTO Shops (OwnerId, ShopName, Location)
                               VALUES (@newId, @shop, @location);
                           SELECT @newId;";

            object newId = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@name", fullName),
                new SqlParameter("@username", username),
                new SqlParameter("@hash", PasswordHasher.Hash(password)),
                new SqlParameter("@email", email),
                new SqlParameter("@phone", phone),
                new SqlParameter("@role", role),
                new SqlParameter("@status", role == "ShopOwner" ? "Pending" : "Active"),
                new SqlParameter("@shop", (object)shopName ?? DBNull.Value),
                new SqlParameter("@location", (object)location ?? DBNull.Value));

            return Convert.ToInt32(newId);
        }

        public DataTable GetAllUsers(string keyword, string roleFilter, string statusFilter)
        {
            string sql = @"SELECT u.UserId, u.FullName, u.Username, u.Email, u.Phone,
                                  u.Role, u.Status, ISNULL(s.ShopName, '') AS ShopName, u.CreatedAt
                           FROM Users u
                           LEFT JOIN Shops s ON s.OwnerId = u.UserId
                           WHERE 1 = 1";

            List<SqlParameter> parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND (u.FullName LIKE @kw OR u.Username LIKE @kw OR u.Email LIKE @kw)";
                parameters.Add(new SqlParameter("@kw", "%" + keyword.Trim() + "%"));
            }
            if (roleFilter != "All" && !string.IsNullOrWhiteSpace(roleFilter))
            {
                sql += " AND u.Role = @role";
                parameters.Add(new SqlParameter("@role", roleFilter));
            }
            if (statusFilter != "All" && !string.IsNullOrWhiteSpace(statusFilter))
            {
                sql += " AND u.Status = @status";
                parameters.Add(new SqlParameter("@status", statusFilter));
            }

            sql += " ORDER BY u.UserId";
            return DbHelper.GetDataTable(sql, parameters.ToArray());
        }

        public bool ChangeStatus(int userId, string newStatus)
        {
            string sql = "UPDATE Users SET Status = @status WHERE UserId = @id AND Role <> 'SuperAdmin'";
            int rows = DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@status", newStatus),
                new SqlParameter("@id", userId));
            return rows > 0;
        }
    }
}
