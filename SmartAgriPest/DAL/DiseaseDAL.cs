using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using SmartAgriPest.Models;
using System.Collections.Generic;

namespace SmartAgriPest.DAL
{
    public class DiseaseDAL
    {
        public static List<Disease> GetAll()
        {
            var list = new List<Disease>();

            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"
                SELECT d.DiseaseID, d.DiseaseName, d.CropID, c.CropName, d.Symptoms
                FROM Diseases d
                JOIN Crops c ON d.CropID = c.CropID";

            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();

            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Disease
                {
                    DiseaseID = (int)rd["DiseaseID"],
                    DiseaseName = rd["DiseaseName"].ToString(),
                    CropID = (int)rd["CropID"],
                    CropName = rd["CropName"].ToString(),
                    Symptoms = rd["Symptoms"].ToString()
                });
            }
            return list;
        }

        public static void Insert(string name, int cropId, string symptoms)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"INSERT INTO Diseases(DiseaseName, CropID, Symptoms)
                           VALUES (@n,@c,@s)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@c", cropId);
            cmd.Parameters.AddWithValue("@s", symptoms);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static void Update(int id, string name, int cropId, string symptoms)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"UPDATE Diseases 
                           SET DiseaseName=@n, CropID=@c, Symptoms=@s
                           WHERE DiseaseID=@id";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@c", cropId);
            cmd.Parameters.AddWithValue("@s", symptoms);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static void Delete(int id)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = "DELETE FROM Diseases WHERE DiseaseID=@id";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
