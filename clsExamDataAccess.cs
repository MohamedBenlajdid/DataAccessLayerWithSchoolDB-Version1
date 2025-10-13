using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsExamDataAccess
    {
        public static bool GetExamInfoByID(int ExamID, ref int CourseID, ref DateTime ExamDate, ref string ExamType,
            ref int MaxMarks)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Exams where ExamID = @ExamID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ExamID", ExamID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;
                    CourseID = (int)Reader["CourseID"];
                    ExamDate = (DateTime)Reader["ExamDate"];
                    ExamType = (string)Reader["ExamType"];
                    MaxMarks = int.Parse(Reader["MaxMarks"].ToString());
                    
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

        public static int AddNewExam(int CourseID,  DateTime ExamDate,  string ExamType,
             int MaxMarks)
        {
            int ExamID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into Exams(CourseID,ExamDate,ExamType,MaxMarks)" +
                "Values(@CourseID,@ExamDate,@ExamType,@MaxMarks)" +
                "Select SCOPE_IDENTITY()";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
            Command.Parameters.AddWithValue("@ExamDate", ExamDate);
            Command.Parameters.AddWithValue("@ExamType", ExamType);
            Command.Parameters.AddWithValue("@MaxMarks", MaxMarks);
            
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    ExamID = InsertedID;
                }
                else
                {
                    ExamID = -1;
                }
            }
            catch (Exception ex)
            {
                ExamID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return ExamID;
        }

        public static bool UpdateExam(int ExamID, int CourseID, DateTime ExamDate, string ExamType,
             int MaxMarks)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update Exams " +
                " set    CourseID = @CourseID," +
                "       ExamDate = @ExamDate," +
                "       ExamType = @ExamType," +
                "       MaxMarks = @MaxMarks " +
                " where ExamID = @ExamID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
            Command.Parameters.AddWithValue("@ExamDate", ExamDate);
            Command.Parameters.AddWithValue("@ExamType", ExamType);
            Command.Parameters.AddWithValue("@MaxMarks", MaxMarks);
            Command.Parameters.AddWithValue("@ExamID", ExamID);
            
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

        public static bool DeleteExam(int ExamID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Exams where ExamID = @ExamID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ExamID", ExamID);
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

        public static DataTable GetAllExams()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Exams";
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

        public static bool IsExamExist(int ExamID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Exams where ExamID = @ExamID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ExamID", ExamID);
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
