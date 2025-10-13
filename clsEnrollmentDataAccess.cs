using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsEnrollmentDataAccess
    {
        public static bool GetEnrollmentInfoByID(int EnrollmentID, ref int StudentID, ref int CourseID,
            ref string Status, ref DateTime EnrollmentDate,ref int PaymentID,ref string Remarks)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Enrollments where EnrollmentID = @EnrollmentID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@EnrollmentID", EnrollmentID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;

                    StudentID = (int)Reader["StudentID"];
                    EnrollmentDate = (DateTime)Reader["EnrollmentDate"];
                    Status = (string)Reader["Status"];
                    CourseID = (int)Reader["CourseID"];
                    PaymentID = (int)Reader["PaymentID"];
                    Remarks = (string)Reader["Remarks"];

                }
                else
                {
                    IsFound = false;
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsFound;
        }

        public static int AddNewEnrollment( int StudentID,  int CourseID,
             string Status,  DateTime EnrollmentDate,  int PaymentID,  string Remarks)
        {
            int EnrollmentID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into Enrollments(StudentID,CourseID,Status,EnrollmentDate,PaymentID,Remarks)" +
                "Values(@StudentID,@CourseID,@Status,@EnrollmentDate,@PaymentID,@Remarks)" +
                "Select Scope_Identity()";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
            Command.Parameters.AddWithValue("@Status", Status);
            Command.Parameters.AddWithValue("@EnrollmentDate", EnrollmentDate);
            Command.Parameters.AddWithValue("@PaymentID", PaymentID);
            Command.Parameters.AddWithValue("@Remarks", Remarks);
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    EnrollmentID = InsertedID;
                }

            }
            catch (Exception ex)
            {
                // Error Handling Like EnrollmentID = -1 : wrong.
            }
            finally
            {
                Connection.Close();
            }
            return EnrollmentID;
        }

        public static bool UpdateEnrollment(int EnrollmentID ,int StudentID, int CourseID,
             string Status, DateTime EnrollmentDate, int PaymentID, string Remarks)
        {
            int RowsAffecte = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update Enrollments" +
                " set        StudentID = @StudentID ," +
                "           CourseID = @CourseID," +
                "           Status = @Status," +
                "           EnrollmentDate = @EnrollmentDate," +
                "           PaymentID = @PaymentID," +
                "           Remarks = @Remarks " +
                " where EnrollmentID = @EnrollmentID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
            Command.Parameters.AddWithValue("@Status", Status);
            Command.Parameters.AddWithValue("@EnrollmentDate", EnrollmentDate);
            Command.Parameters.AddWithValue("@PaymentID", PaymentID);
            Command.Parameters.AddWithValue("@Remarks", Remarks);
            Command.Parameters.AddWithValue("@EnrollmentID", EnrollmentID);
            try
            {
                Connection.Open();
                RowsAffecte = Command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                RowsAffecte = 0;
            }
            finally
            {
                Connection.Close();
            }
            return (RowsAffecte > 0);
        }

        public static bool DeleteEnrollment(int EnrollmentID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Enrollments where EnrollmentID = @EnrollmentID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@EnrollmentID", EnrollmentID);
            try
            {
                Connection.Open();
                RowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                RowsAffected = 0;
            }
            finally
            {
                Connection.Close();
            }
            return (RowsAffected > 0);
        }

        public static DataTable GetAllEnrollments()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Enrollments";
            SqlCommand Command = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                // dt = null , for exemple.
            }
            finally
            {
                Connection.Close();
            }
            return dt;
        }

        public static bool IsEnrollmentExist(int EnrollmentID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Enrollments where EnrollmentID = @EnrollmentID ";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@EnrollmentID", EnrollmentID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;
                }
                else
                {
                    IsFound = false;
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }
            return IsFound;
        }
    }
}
