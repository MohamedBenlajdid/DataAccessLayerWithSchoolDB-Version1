using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsAttendenceDataAccess
    {
        public static bool GetAttendenceInfoByID(int AttendenceID, ref int StudentID, ref int CourseID,
            ref DateTime AttendenceDate, ref string Status)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select StudentID,CourseID,AttendenceDate,Status" +
                " from Attendences where AttendenceID = @AttendenceID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@AttendenceID", AttendenceID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;
                    StudentID = (int)Reader["StudentID"];
                    CourseID = (int)Reader["CourseID"];
                    AttendenceDate = (DateTime)Reader["AttendenceDate"];
                    Status = (string)Reader["Status"];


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

        public static int AddNewAttendence( int StudentID,  int CourseID,
             DateTime AttendenceDate,  string Status)
        {
            int AttendenceID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into Attendences(StudentID,CourseID,AttendenceDate,Status)" +
                "Values(@StudentID,@CourseID,@AttendenceDate,@Status)" +
                "Select SCOPE_IDENTITY()";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
            Command.Parameters.AddWithValue("@AttendenceDate", AttendenceDate);
            Command.Parameters.AddWithValue("@Status", Status);
            
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    AttendenceID = InsertedID;
                }
                else
                {
                    AttendenceID = -1;
                }
            }
            catch (Exception ex)
            {
                AttendenceID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return AttendenceID;
        }

        public static bool UpdateAttendence(int AttendenceID,int StudentID, int CourseID,
             DateTime AttendenceDate, string Status)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update Attendences " +
                " set    StudentID = @StudentID," +
                "       CourseID = @CourseID," +
                "       AttendenceDate = @AttendenceDate," +
                "       Status = @Status " +
                " where AttendenceID = @AttendenceID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
            Command.Parameters.AddWithValue("@AttendenceDate", AttendenceDate);
            Command.Parameters.AddWithValue("@Status", Status);
            Command.Parameters.AddWithValue("@AttendenceID", AttendenceID);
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

        public static bool DeleteAttendence(int AttendenceID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Attendences where AttendenceID = @AttendenceID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@AttendenceID", AttendenceID);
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

        public static DataTable GetAllAttendences()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Attendences";
            SqlCommand Command = new SqlCommand(Query, Connection);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows)
                {
                    dt.Load(Reader);
                }
            }
            catch (Exception ex)
            {
                //Error Event :)
            }
            finally
            {
                Connection.Close();
            }
            return dt;
        }

        public static bool IsAttendenceExist(int AttendenceID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Attendences where AttendenceID = @AttendenceID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@AttendenceID", AttendenceID );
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
