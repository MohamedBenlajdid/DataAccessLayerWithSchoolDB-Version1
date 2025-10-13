using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsCourseDataAccess
    {
        public static bool GetCourseInfoByID(int CourseID, ref string CourseCode, ref string CourseName, ref string Description,
            ref int CreditsHours, ref int ClassID, ref int TeacherID, ref int AcademicYear,ref bool IsActive)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select CourseCode,CourseName,Description,CreditsHours,ClassID,TeacherID,AcademicYear,IsActive" +
                " from Courses where CourseID = @CourseID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;
                    CourseCode = (string)Reader["CourseCode"];
                    CourseName = (string)Reader["CourseName"];
                    Description = (string)Reader["Description"];
                    CreditsHours = (int)Reader["CreditsHours"];
                    ClassID = (int)Reader["ClassID"];
                    TeacherID = (int)Reader["TeacherID"];
                    AcademicYear = (int)Reader["AcademicYear"];
                    IsActive = (bool)Reader["IsActive"];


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

        public static int AddNewCourse(  string CourseCode,  string CourseName,  string Description,
             int CreditsHours,  int ClassID,  int TeacherID,  int AcademicYear,  bool IsActive)
        {
            int PersonID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into Courses(CourseCode,CourseName,Description,CreditsHours,ClassID,TeacherID,AcademicYear,IsActive)" +
                "Values(@CourseCode,@CourseName,@Description,@CreditsHours,@ClassID,@TeacherID,@AcademicYear,@IsActive) " +
                "Select SCOPE_IDENTITY()";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CourseCode", CourseCode);
            Command.Parameters.AddWithValue("@CourseName", CourseName);
            Command.Parameters.AddWithValue("@Description", Description);
            Command.Parameters.AddWithValue("@CreditsHours", CreditsHours);
            Command.Parameters.AddWithValue("@ClassID", ClassID);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
            Command.Parameters.AddWithValue("@AcademicYear", AcademicYear);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    PersonID = InsertedID;
                }
                else
                {
                    PersonID = -1;
                }
            }
            catch (Exception ex)
            {
                PersonID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return PersonID;
        }

        public static bool UpdateCourse(int CourseID,string CourseCode, string CourseName, string Description,
             int CreditsHours, int ClassID, int TeacherID, int AcademicYear, bool IsActive)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update Courses " +
                "set    CourseCode = @CourseCode," +
                "       CourseName = @CourseName," +
                "       Description = @Description," +
                "       CreditsHours = @CreditsHours," +
                "       ClassID = @ClassID," +
                "       TeacherID = @TeacherID," +
                "       AcademicYear = @AcademicYear," +
                "       IsActive = @IsActive" +
                " where CourseID = @CourseID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CourseCode", CourseCode);
            Command.Parameters.AddWithValue("@CourseName", CourseName);
            Command.Parameters.AddWithValue("@Description", Description);
            Command.Parameters.AddWithValue("@CreditsHours", CreditsHours);
            Command.Parameters.AddWithValue("@ClassID", ClassID);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
            Command.Parameters.AddWithValue("@AcademicYear", AcademicYear);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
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

        public static bool DeleteCourse(int CourseID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Courses where CourseID = @CourseID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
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

        public static DataTable GetAllCourses()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Courses";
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

        public static bool IsCourseExist(int CourseID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Courses where CourseID = @CourseID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@CourseID", CourseID);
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
