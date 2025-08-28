using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using winFormsSchedule.Model;

namespace winFormsSchedule.Controller
{
    class DatabaseController
    {
        static string ConnectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={AppDomain.CurrentDomain.BaseDirectory}Database\DB_Schedule.mdf;Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True;";

        public static void AddCommitment(Commitment commitment)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                string q = "INSERT INTO COMMITMENTS (TITLE, DESCR, TIMEDATE) VALUES (@TITLE, @DESCR, @TIMEDATE)";

                using (SqlCommand cmd = new SqlCommand(q, connection))
                {
                    cmd.Parameters.AddWithValue("@TITLE", commitment.Title);
                    cmd.Parameters.AddWithValue("@DESCR", commitment.Descr);
                    cmd.Parameters.AddWithValue("@TIMEDATE", commitment.TimeDate);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Commitment> SelectCommitment()
        {
            List<Commitment> commitments = new List<Commitment>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                string q = "SELECT ID, TITLE, DESCR, TIMEDATE " +
                           "FROM COMMITMENTS " +
                           "WHERE TIMEDATE >= GETDATE()" +
                           "ORDER BY TIMEDATE ASC";

                using (SqlCommand command = new SqlCommand(q, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var commitment = new Commitment()
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Descr = reader.GetString(2),
                                TimeDate = reader.GetDateTime(3)
                            };

                            commitments.Add(commitment);
                        }
                    }
                }

                return commitments;
            }
        }
    }
}
