using MachineVision.Model;
using System.Data.SqlClient;
using System.Configuration;

namespace MachineVision.Services
{

    public class DatabaseService
    {
        string connectionString = ConfigurationManager.ConnectionStrings["MachineVisionDB"].ConnectionString;
   
        public void SaveResult(InspectionResult result)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO InspectionResults
                                (ImageName, Result, BrightnessScore, Timestamp)
                                VALUES
                                (@ImageName, @Result, @BrightnessScore, @Timestamp)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ImageName", result.ImageName);
                cmd.Parameters.AddWithValue("@Result", result.Result);
                cmd.Parameters.AddWithValue("@BrightnessScore", result.BrightnessScore);
                cmd.Parameters.AddWithValue("@Timestamp", result.Timestamp);

                cmd.ExecuteNonQuery();
            }
        }

        //public List<InspectionResult> GetHistory()
        //{
        //    List<InspectionResult> list = new List<InspectionResult>();

        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        conn.Open();

        //        string query = "SELECT * FROM InspectionResults ORDER BY Id DESC";

        //        SqlCommand cmd = new SqlCommand(query, conn);

        //        SqlDataReader reader = cmd.ExecuteReader();

        //        while (reader.Read())
        //        {
        //            list.Add(new InspectionResult
        //            {
        //                Id = (int)reader["Id"],
        //                ImageName = reader["ImageName"].ToString(),
        //                Result = reader["Result"].ToString(),
        //                BrightnessScore = (int)reader["BrightnessScore"],
        //                Timestamp = (DateTime)reader["Timestamp"]
        //            });
        //        }
        //    }

        //    return list;
        //}


        public List<InspectionResult> GetHistory()
        {
            List<InspectionResult> results = new List<InspectionResult>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT ImageName, Result, Timestamp FROM InspectionResults";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    results.Add(new InspectionResult
                    {
                        ImageName = reader["ImageName"].ToString(),
                        Result = reader["Result"].ToString(),
                        Timestamp = Convert.ToDateTime(reader["Timestamp"])
                    });
                }
            }

            return results;
        }
    }
}
