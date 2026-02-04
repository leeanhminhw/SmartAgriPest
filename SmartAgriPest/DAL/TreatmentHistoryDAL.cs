using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;

using SmartAgriPest.Models;


namespace SmartAgriPest.DAL
{
    public class TreatmentHistoryDAL
    {
        public static void Insert(int userId, int diseaseId, int medicineId, string dosage, string note)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"INSERT INTO TreatmentHistory
                           (UserID, DiseaseID, MedicineID, DosageUsed, Note)
                           VALUES (@u,@d,@m,@dos,@n)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@d", diseaseId);
            cmd.Parameters.AddWithValue("@m", medicineId);
            cmd.Parameters.AddWithValue("@dos", dosage);
            cmd.Parameters.AddWithValue("@n", note);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static List<TreatmentHistoryView> GetHistory(int? userId = null)
        {
            var list = new List<TreatmentHistoryView>();
            using SqlConnection conn = DbHelper.GetConnection();

            string sql = @"
                SELECT u.Username, d.DiseaseName, m.MedicineName,
                       h.DosageUsed, h.Note, h.TreatmentDate
                FROM TreatmentHistory h
                JOIN Users u ON h.UserID = u.UserID
                JOIN Diseases d ON h.DiseaseID = d.DiseaseID
                JOIN Medicines m ON h.MedicineID = m.MedicineID";

            if (userId != null)
                sql += " WHERE h.UserID = @uid";

            SqlCommand cmd = new SqlCommand(sql, conn);
            if (userId != null)
                cmd.Parameters.AddWithValue("@uid", userId);

            conn.Open();
            var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new TreatmentHistoryView
                {
                    Username = rd["Username"].ToString(),
                    DiseaseName = rd["DiseaseName"].ToString(),
                    MedicineName = rd["MedicineName"].ToString(),
                    DosageUsed = rd["DosageUsed"].ToString(),
                    Note = rd["Note"].ToString(),
                    TreatmentDate = (System.DateTime)rd["TreatmentDate"]
                });
            }
            return list;
        }
    }
}
