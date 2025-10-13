using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsStudentDataAccess
    {
        public static bool GetStudentInfoByID1(int StudentID,ref string FirstName,ref string LastName,ref char Gender,
            ref DateTime DateOfBirth,ref string Phone,ref string Email,ref string Address,ref string GuardanName,
            ref string GuardanPhone)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select FirstName,LastName,Gender,DateOfBirth,Phone,Email,Address,GuardanName," +
                "GuardanPhone from Persons join Student on Persons.PersonID = Students.PersonID " +
                "where StudentID = @StudentID";
            SqlCommand Command = new SqlCommand(Query,Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if(Reader.Read())
                {
                    IsFound = true;
                    FirstName = (string)Reader["FistName"];
                    LastName = (string)Reader["LastName"];
                    Gender = (char)Reader["Gender"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Phone = (string)Reader["Phone"];
                    Email = (string)Reader["Email"];
                    Address = (string)Reader["Address"];
                    GuardanName = (string)Reader["GuardanName"];
                    GuardanPhone = (string)Reader["GuardanPhone"];
                }
                else
                {
                    IsFound = false;
                }

                Reader.Close();
            }
            catch (Exception ex)
            {
                IsFound=false;
            }
            finally
            {
                Connection.Close();
            }
            return IsFound;
        }

        public static bool GetStudentInfoByID(int StudentID, ref int PersonID ,ref string GuardanName,
            ref string GuardanPhone)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select PersonID,GuardanName,GuardanPhone from Students " +
                "where StudentID = @StudentID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)Reader["PersonID"];
                    GuardanName = (string)Reader["GuardanName"];
                    GuardanPhone = (string)Reader["GuardanPhone"];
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

        public static int AddNewStudent(int PersonID, string GuardanName, string GuardanPhone)
        {
            int StudentID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            
            string Query = "Insert Into Students(PersonID,GuardanName,GuardanPhone)" +
                " Values(@PersonID,@GuardanName,@GuardanPhone) " +
                "Select SCOPE_IDENTITY();";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@GuardanName", GuardanName);
            Command.Parameters.AddWithValue("@GuardanPhone", GuardanPhone);
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if(Result != null && int.TryParse(Result.ToString(),out int InsertedID))
                {
                    StudentID = InsertedID;
                }
                else
                {
                    StudentID = -1;
                }
                
            }
            catch(Exception ex)
            {
                StudentID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return StudentID;
        }

        public static bool UpdateStudent(int StudentID,int PersonID,string GuardanName,  string GuardanPhone)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update Students " +
                "set  PersonID = @PersonID ," +
                "     GuardanName = @GuardanName," +
                "     GuardanPhone = @GuardanPhone " +
                "where StudentID = @StudentID ";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@GuardanName", GuardanName);
            Command.Parameters.AddWithValue("@GuardanPhone", GuardanPhone);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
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

        public static bool DeleteStudent(int StudentID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Students where StudentID = @StudentID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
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

        public static DataTable GetAllStudents()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Students ";
            SqlCommand Command = new SqlCommand(Query, Connection);
            
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if(Reader.HasRows)
                {
                    dt.Load(Reader);
                }
                Reader.Close();
            }
            catch (Exception ex)
            {
                // dt = null;
            }
            finally
            {
                Connection.Close();
            }
            return dt;
        }

        public static bool IsStudentExist(int StudentID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Students where StudentID = @StudentID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            try
            {
                Connection.Open();
                SqlDataReader Read = Command.ExecuteReader();
                if(Read.Read())
                {
                    IsFound = true;
                }
                else
                {
                    IsFound = false;
                }
                Read.Close();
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
