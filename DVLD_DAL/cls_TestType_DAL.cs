using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DAL
{
    public class cls_TestType_DAL
    {
        public static bool GetTestTypeInfoByID(int TestTypeID,
            ref string Title, ref string Description, ref float Fees)
        {
            bool isFound = false;
            string query = "SELECT * FROM TestTypes WHERE TestTypeID = @TestTypeID";

            using (SqlConnection connection = new SqlConnection(cls_DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            Title = (string)reader["TestTypeTitle"];
                            Description = (string)reader["TestTypeDescription"];
                            Fees = Convert.ToSingle(reader["TestTypeFees"]);
                        }
                    }
                }
                catch
                {
                    isFound = false;
                }
            }

            return isFound;
        }

        public static DataTable GetAllTestTypes()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM TestTypes ORDER BY TestTypeID";

            using (SqlConnection connection = new SqlConnection(cls_DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                            dt.Load(reader);
                    }
                }
                catch
                {
                }
            }

            return dt;
        }

        public static bool UpdateTestType(int TestTypeID, string Title, string Description, float Fees)
        {
            int rowsAffected = 0;
            string query = @"UPDATE TestTypes SET
                             TestTypeTitle = @Title,
                             TestTypeDescription = @Description,
                             TestTypeFees = @Fees
                             WHERE TestTypeID = @TestTypeID";

            using (SqlConnection connection = new SqlConnection(cls_DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
                command.Parameters.AddWithValue("@Title", Title);
                command.Parameters.AddWithValue("@Description", Description);
                command.Parameters.AddWithValue("@Fees", Fees);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch
                {
                    return false;
                }
            }

            return rowsAffected > 0;
        }
    }
}
