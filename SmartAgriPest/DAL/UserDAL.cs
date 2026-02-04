using Microsoft.Data.SqlClient;
using SmartAgriPest.Models;

namespace SmartAgriPest.DAL
{
    public class UserDAL
    {
        public static User Login(string username, string password)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"
                SELECT u.UserID, u.Username, r.RoleName
                FROM Users u
                JOIN Roles r ON u.RoleID = r.RoleID
                WHERE u.Username = @u AND u.PasswordHash = @p AND u.IsActive = 1";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            conn.Open();
            var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                return new User
                {
                    UserID = (int)rd["UserID"],
                    Username = rd["Username"].ToString(),
                    RoleName = rd["RoleName"].ToString()
                };
            }
            return null;
        }
    }
}
