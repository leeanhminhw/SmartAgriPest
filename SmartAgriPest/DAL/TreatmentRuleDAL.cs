using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using SmartAgriPest.Models;
using System.Collections.Generic;

using System.Data;

namespace SmartAgriPest.DAL
{
    public class TreatmentRuleDAL
    {
        public static DataTable GetByDisease(int diseaseId)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"
                SELECT r.RuleID,
                       r.MedicineID,
                       m.MedicineName,
                       r.Dosage,
                       r.Frequency,
                       r.Note
                FROM TreatmentRules r
                JOIN Medicines m ON r.MedicineID = m.MedicineID
                WHERE r.DiseaseID = @did";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@did", diseaseId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static void Insert(int diseaseId, int medicineId, string dosage, string frequency, string note)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            string sql = @"INSERT INTO TreatmentRules
                           (DiseaseID, MedicineID, Dosage, Frequency, Note)
                           VALUES (@d,@m,@dos,@f,@n)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@d", diseaseId);
            cmd.Parameters.AddWithValue("@m", medicineId);
            cmd.Parameters.AddWithValue("@dos", dosage);
            cmd.Parameters.AddWithValue("@f", frequency);
            cmd.Parameters.AddWithValue("@n", note);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
