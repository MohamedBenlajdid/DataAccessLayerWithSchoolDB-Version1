using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsGradesDataAccess
    {
        public static bool GetGradeInfoByID(int GradeID, ref int ExamID, ref int StudentID, ref double MarkObtained)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Grades where GradeID = @GradeID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@GradeID", GradeID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;
                    ExamID = (int)Reader["ExamID"];
                    StudentID = (int)Reader["StudentID"];
                    MarkObtained = int.Parse(Reader["MarkObtained"].ToString());
                    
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

        public static int AddNewGrade(int ExamID,  int StudentID,  double MarkObtained)
        {
            int GradeID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into Grades(ExamID,StudentID,MarkObtained) " +
                "Values(@ExamID,@StudentID,@MarkObtained) " +
                "Select SCOPE_IDENTITY()";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ExamID", ExamID);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            Command.Parameters.AddWithValue("@MarkObtained", MarkObtained);
            
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    GradeID = InsertedID;
                }
                else
                {
                    GradeID = -1;
                }
            }
            catch (Exception ex)
            {
                GradeID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return GradeID;
        }

        public static bool UpdateGrade(int GradeID, int ExamID,  int StudentID,  double MarkObtained)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update Grades " +
                "set    ExamID = @ExamID," +
                "       StudentID = @StudentID," +
                "       MarkObtained = @MarkObtained " +
                " where GradeID = @GradeID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ExamID", ExamID);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            Command.Parameters.AddWithValue("@MarkObtained", MarkObtained);
            Command.Parameters.AddWithValue("@GradeID", GradeID);
            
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

        public static bool DeleteGrade(int GradeID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Grades where GradeID = @GradeID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@GradeID", GradeID);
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

        public static DataTable GetAllGrades()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Grades";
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

        public static bool IsGradeExist(int GradeID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Grades where GradeID = @GradeID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@GradeID", GradeID);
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
