using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using SmartAgriPest.Models;

namespace SmartAgriPest.DAL
{
    public class MedicineDAL
    {
        public static List<Medicine> GetAll()
        {
            var list = new List<Medicine>();

            using SqlConnection conn = DbHelper.GetConnection();
            string sql = "SELECT * FROM Medicines";

            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();

            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Medicine
                {
                    MedicineID = (int)rd["MedicineID"],
                    MedicineName = rd["MedicineName"].ToString(),
                    ActiveIngredient = rd["ActiveIngredient"].ToString(),
                    UsageInstruction = rd["UsageInstruction"].ToString(),
                    SafetyPeriod = rd["SafetyPeriod"].ToString()
                });
            }
            return list;
        }

        public static void Insert(string name, string active, string usage, string safety)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"INSERT INTO Medicines
                           (MedicineName, ActiveIngredient, UsageInstruction, SafetyPeriod)
                           VALUES (@n,@a,@u,@s)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@a", active);
            cmd.Parameters.AddWithValue("@u", usage);
            cmd.Parameters.AddWithValue("@s", safety);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static void Update(int id, string name, string active, string usage, string safety)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"UPDATE Medicines
                           SET MedicineName=@n,
                               ActiveIngredient=@a,
                               UsageInstruction=@u,
                               SafetyPeriod=@s
                           WHERE MedicineID=@id";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@a", active);
            cmd.Parameters.AddWithValue("@u", usage);
            cmd.Parameters.AddWithValue("@s", safety);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static void Delete(int id)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = "DELETE FROM Medicines WHERE MedicineID=@id";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
