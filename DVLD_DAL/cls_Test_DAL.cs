using System;
using System.Data.SqlClient;

namespace DVLD_DAL
{
    public class cls_Test_DAL
    {
        public static bool GetTestInfoByID(int TestID, ref int TestAppointmentID,
            ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;
            string query = "SELECT * FROM Tests WHERE TestID = @TestID";

            using (SqlConnection connection = new SqlConnection(cls_DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TestID", TestID);
                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            TestAppointmentID = (int)reader["TestAppointmentID"];
                            TestResult = (bool)reader["TestResult"];
                            Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : string.Empty;
                            CreatedByUserID = (int)reader["CreatedByUserID"];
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

        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass(int PersonID, int LicenseClassID,
            int TestTypeID, ref int TestID, ref int TestAppointmentID, ref bool TestResult,
            ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;
            string query = @"SELECT TOP 1 T.*
                             FROM Tests T
                             INNER JOIN TestAppointments TA ON T.TestAppointmentID = TA.TestAppointmentID
                             INNER JOIN LocalDrivingLicenseApplications L ON TA.LocalDrivingLicenseApplicationID = L.LocalDrivingLicenseApplicationID
                             INNER JOIN Applications A ON L.ApplicationID = A.ApplicationID
                             WHERE A.ApplicantPersonID = @PersonID
                               AND L.LicenseClassID = @LicenseClassID
                               AND TA.TestTypeID = @TestTypeID
                             ORDER BY T.TestID DESC";

            using (SqlConnection connection = new SqlConnection(cls_DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@PersonID", PersonID);
                command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
                command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            TestID = (int)reader["TestID"];
                            TestAppointmentID = (int)reader["TestAppointmentID"];
                            TestResult = (bool)reader["TestResult"];
                            Notes = reader["Notes"] != DBNull.Value ? (string)reader["Notes"] : string.Empty;
                            CreatedByUserID = (int)reader["CreatedByUserID"];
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

        public static int AddNewTest(int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            int testID = -1;

            // Recording a test result also locks its appointment in one transaction batch
            string query = @"INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                             VALUES (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID);
                             UPDATE TestAppointments SET IsLocked = 1 WHERE TestAppointmentID = @TestAppointmentID;
                             SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(cls_DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
                command.Parameters.AddWithValue("@TestResult", TestResult);
                command.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(Notes) ? (object)DBNull.Value : Notes);
                command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int id))
                        testID = id;
                }
                catch
                {
                    testID = -1;
                }
            }

            return testID;
        }

        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            byte count = 0;
            string query = @"SELECT COUNT(T.TestID)
                             FROM Tests T
                             INNER JOIN TestAppointments TA ON T.TestAppointmentID = TA.TestAppointmentID
                             WHERE TA.LocalDrivingLicenseApplicationID = @LocalAppID
                               AND T.TestResult = 1";

            using (SqlConnection connection = new SqlConnection(cls_DataAccessSettings.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@LocalAppID", LocalDrivingLicenseApplicationID);
                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && byte.TryParse(result.ToString(), out byte passed))
                        count = passed;
                }
                catch
                {
                    count = 0;
                }
            }

            return count;
        }
    }
}
