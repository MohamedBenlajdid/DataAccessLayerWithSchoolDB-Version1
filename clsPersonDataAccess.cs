using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsPersonDataAccess
    {
        public static bool GetPersonInfoByID(int PersonID,ref string FirstName,ref string LastName,ref string Gender,
            ref DateTime DateOfBirth,ref string Phone,ref string Email,ref string Address)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Persons where PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query,Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if(Reader.Read())
                {
                    IsFound = true;
                    FirstName = (string)Reader["FirstName"];
                    LastName = (string)Reader["LastName"];
                    Gender = (string)Reader["Gender"];
                    DateOfBirth = (DateTime)Reader["DateOfBirth"];
                    Phone = (string)Reader["Phone"];
                    Email = (string)Reader["Email"];
                    Address = (string)Reader["Address"];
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
        
        public static int AddNewPerson(string FirstName,string LastName,string Gender,
            DateTime DateOfBirth ,string Phone,string Email,string Address)
        {
            int PersonID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into Persons(FirstName,LastName,Gender,DateOfBirth,Phone,Email,Address)" +
                "Values(@FirstName,@LastName,@Gender,@DateOfBirth,@Phone,@Email,@Address)" +
                "Select SCOPE_IDENTITY()";
            SqlCommand Command = new SqlCommand(Query,Connection);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@Gender", Gender);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Email", Email);
            Command.Parameters.AddWithValue("@Address", Address);
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if(Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    PersonID = InsertedID;
                }
                else
                {
                    PersonID = -1;
                }
            }
            catch(Exception ex)
            {
                PersonID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return PersonID;
        }

        public static bool UpdatePerson(int PersonID,string FirstName,string LastName,string Gender ,
            DateTime DateOfBirth,string Phone,string Email,string Address)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update Persons " +
                "set    FirstName = @FirstName," +
                "       LastName = @LastName," +
                "       Gender = @Gender," +
                "       DateOfBirth = @DateOfBirth," +
                "       Phone = @Phone," +
                "       Email = @Email," +
                "       Address = @Address " +
                "where PersonID = @PersonID";
            SqlCommand Command = new SqlCommand (Query,Connection);
            Command.Parameters.AddWithValue("@FirstName", FirstName);
            Command.Parameters.AddWithValue("@LastName", LastName);
            Command.Parameters.AddWithValue("@Gender", Gender);
            Command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            Command.Parameters.AddWithValue("@Phone", Phone);
            Command.Parameters.AddWithValue("@Email", Email);
            Command.Parameters.AddWithValue("@Address", Address);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                Connection.Open();
                RowsAffected = Command.ExecuteNonQuery();
               
            }
            catch(Exception ex)
            {
                RowsAffected = 0;
            }
            finally
            {
                Connection.Close();
            }

            return (RowsAffected > 0);
        }

        public static bool DeletePerson(int PersonID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Persons where PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query,Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                Connection.Open();
                RowsAffected = Command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                RowsAffected = 0;
            }
            finally
            {
                Connection.Close();
            }
            return (RowsAffected > 0);
        }

        public static DataTable GetAllPersons()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Persons";
            SqlCommand Command = new SqlCommand(Query,Connection);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if(Reader.HasRows)
                {
                    dt.Load(Reader);
                }
            }
            catch(Exception ex)
            {
                //Error Event :)
            }
            finally
            {
                Connection.Close(); 
            }
            return dt;
        }

        public static bool IsPersonExist(int PersonID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Persons where PersonID = @PersonID";
            SqlCommand Command = new SqlCommand(Query,Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if(Reader.Read())
                {
                    IsFound = true;
                }
                else
                {
                    IsFound = false;
                }
                Reader.Close();
            }
            catch(Exception ex)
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
