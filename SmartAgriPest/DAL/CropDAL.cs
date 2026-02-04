using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.SqlClient;
using SmartAgriPest.Models;

namespace SmartAgriPest.DAL
{
    public class CropDAL
    {
        public static List<Crop> GetAll()
        {
            var list = new List<Crop>();

            using SqlConnection conn = DbHelper.GetConnection();
            string sql = "SELECT CropID, CropName FROM Crops";

            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();

            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Crop
                {
                    CropID = (int)rd["CropID"],
                    CropName = rd["CropName"].ToString()
                });
            }
            return list;
        }
    }
}
