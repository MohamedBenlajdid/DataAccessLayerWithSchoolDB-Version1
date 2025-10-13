using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsClassDataAccess
    {
        public static bool GetClassInfoByID(int ClassID,ref string ClassName,ref string Section,ref int RoomNumber,
            ref int TeacherID,ref int AcademicYear,ref int Capacity,ref string Remarks)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select ClassName,Section,RoomNumber,TeacherID,AcademicYear,Capacity,Remarks " +
                " from Classes where ClassID = @ClassID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ClassID", ClassID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;
                    ClassName = (string)Reader["ClassName"];
                    Section = (string)Reader["Section"];
                    RoomNumber = (int)Reader["RoomNumber"];
                    TeacherID = (int)Reader["TeacherID"];
                    AcademicYear = (int)Reader["AcademicYear"];
                    Capacity = (int)Reader["Capacity"];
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

        public static int AddNewClass( string ClassName,  string Section,  int RoomNumber,
             int TeacherID,  int AcademicYear,  int Capacity,  string Remarks)
        {
            int PersonID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into Classes(ClassName,Section,RoomNumber,TeacherID,AcademicYear,Capacity,Remarks)" +
                "Values(@ClassName,@Section,@RoomNumber,@TeacherID,@AcademicYear,@Capacity,@Remarks)" +
                "Select SCOPE_IDENTITY()";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ClassName", ClassName);
            Command.Parameters.AddWithValue("@Section", Section);
            Command.Parameters.AddWithValue("@RoomNumber", RoomNumber);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
            Command.Parameters.AddWithValue("@AcademicYear", AcademicYear);
            Command.Parameters.AddWithValue("@Capacity", Capacity);
            Command.Parameters.AddWithValue("@Remarks", Remarks);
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

        public static bool UpdateClass(int ClassID, string ClassName, string Section, int RoomNumber,
             int TeacherID, int AcademicYear, int Capacity, string Remarks)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update Classes " +
                "set    ClassName = @ClassName," +
                "       Section = @Section," +
                "       RoomNumber = @RoomNumber," +
                "       TeacherID = @TeacherID," +
                "       AcademicYear = @AcademicYear," +
                "       Capacity = @Capacity," +
                "       Remarks = @Remarks" +
                " where ClassID = @ClassID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ClassName", ClassName);
            Command.Parameters.AddWithValue("@Section", Section);
            Command.Parameters.AddWithValue("@RoomNumber", RoomNumber);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
            Command.Parameters.AddWithValue("@AcademicYear", AcademicYear);
            Command.Parameters.AddWithValue("@Capacity", Capacity);
            Command.Parameters.AddWithValue("@Remarks", Remarks);
            Command.Parameters.AddWithValue("@ClassID", ClassID);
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

        public static bool DeleteClass(int ClassID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Classes where ClassID = @ClassID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ClassID", ClassID);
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

        public static DataTable GetAllClasses()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Classes";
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

        public static bool IsClassExist(int ClassID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Classes where ClassID = @ClassID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@ClassID", ClassID);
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
