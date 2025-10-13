using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsTimeTableDataAccess
    {
        public static bool GetTimeTableInfoByID(int TimeTableID, ref int ClassID, ref int CourseID, ref int TeacherID,
            ref string DayOfWeek, ref DateTime StartTime, ref DateTime EndTime)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from TimeTable where TimeTableID = @TimeTableID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TimeTableID", TimeTableID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;
                    ClassID = (int)Reader["ClassID"];
                    CourseID = (int)Reader["CourseID"];
                    TeacherID = (int)Reader["TeacherID"];
                    DayOfWeek = (string)Reader["DayOfWeek"];
                    StartTime = Reader["StartTime"] != DBNull.Value ? DateTime.Parse(Reader["StartTime"].ToString()) : DateTime.MinValue;
                    EndTime = Reader["EndTime"] != DBNull.Value ? DateTime.Parse(Reader["EndTime"].ToString()) : DateTime.MinValue;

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

        public static int AddNewTimeTable (int ClassID,  int CourseID,  int TeacherID,
             string DayOfWeek,  DateTime StartTime,  DateTime EndTime)
        {
            int TimTableID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into TimeTable(ClassID,CourseID,TeacherID,DayOfWeek,StartTime,EndTime) " +
                "Values(@ClassID,@CourseID,@TeacherID,@DayOfWeek,@StartTime,@EndTime) " +
                "Select SCOPE_IDENTITY()";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ClassID", ClassID);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
            Command.Parameters.AddWithValue("@DayOfWeek", DayOfWeek);
            Command.Parameters.AddWithValue("@StartTime", StartTime);
            Command.Parameters.AddWithValue("@EndTime", EndTime);
            
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    TimTableID = InsertedID;
                }
                else
                {
                    TimTableID = -1;
                }
            }
            catch (Exception ex)
            {
                TimTableID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return TimTableID;
        }

        public static bool UpdateTimeTable (int TimeTableID, int ClassID, int CourseID, int TeacherID,
             string DayOfWeek, DateTime StartTime, DateTime EndTime)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update TimeTable " +
                " set    ClassID = @ClassID," +
                "       CourseID = @CourseID," +
                "       TeacherID = @TeacherID," +
                "       DayOfWeek = @DayOfWeek," +
                "       StartTime = @StartTime," +
                "       EndTime = @EndTime " +
                " where TimeTableID = @TimeTableID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ClassID", ClassID);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
            Command.Parameters.AddWithValue("@DayOfWeek", DayOfWeek);
            Command.Parameters.AddWithValue("@StartTime", StartTime);
            Command.Parameters.AddWithValue("@EndTime", EndTime);
            Command.Parameters.AddWithValue("@TimeTableID", TimeTableID);
            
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

        public static bool DeleteTimeTable(int TimeTableID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete TimeTable where TimeTableID = @TimeTableID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TimeTableID", TimeTableID);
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

        public static DataTable GetAllTimeTable()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from TimeTable";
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

        public static bool IsTimeTableExist(int TimeTableID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from TimeTable where TimeTableID = @TimeTableID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@TimeTableID", TimeTableID);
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
