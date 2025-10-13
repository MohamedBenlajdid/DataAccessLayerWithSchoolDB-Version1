using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsTeacherDataAccess
    {
        public static bool GetTeacherInfoByID(int TeacherID,ref int PersonID,ref DateTime HireDate,
            ref string SubjectSpecialization,ref double Salary)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Teachers where TeacherID = @TeacherID";
            SqlCommand Command = new SqlCommand(Query,Connection);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;

                    PersonID = (int)Reader["PersonID"];
                    HireDate = (DateTime)Reader["HireDate"];
                    SubjectSpecialization = (string)Reader["SubjectSpecialization"];
                    Salary =( Reader["Salary"] == DBNull.Value ? 0.0 : Convert.ToDouble(Reader["Salary"]));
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

        public static int AddNewTeacher(int PersonID,DateTime HireDate,string SubjectSpecialization,double Salary)
        {
            int TeacherID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into Teachers(PersonID,HireDate,SubjectSpecialization,Salary)" +
                "Values(@PersonID,@HireDate,@SubjectSpecialization,@Salary)" +
                "Select Scope_Identity()";
            SqlCommand Command = new SqlCommand(Query,Connection);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@HireDate", HireDate);
            Command.Parameters.AddWithValue("@SubjectSpecialization", SubjectSpecialization);
            Command.Parameters.AddWithValue("@Salary", Salary);
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(),out int InsertedID))
                {
                    TeacherID = InsertedID;
                }
                
            }
            catch(Exception ex)
            {
                // Error Handling Like TeacherID = -1 : wrong.
            }
            finally
            {
                Connection.Close();
            }
            return TeacherID;
        }

        public static bool UpdateTeacher(int TeacherID, int PersonID, DateTime HireDate, 
            string SubjectSpecialization, double Salary)
        {
            int RowsAffecte = 0;
            SqlConnection Connection = new SqlConnection (clsDataAccessPath.ConnectionString);
            string Query = "Update Teachers " +
                "set        PersonID = @PersonID ," +
                "           HireDate = @HireDate," +
                "           SubjectSpecialization = @SubjectSpecialization," +
                "           Salary = @Salary " +
                "where TeacherID = @TeacherID";
            SqlCommand Command = new SqlCommand(Query,Connection);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@HireDate", HireDate);
            Command.Parameters.AddWithValue("@SubjectSpecialization", SubjectSpecialization);
            Command.Parameters.AddWithValue("@Salary",Salary);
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

        public static bool DeleteTeacher(int TeacherID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Teachers where TeacherID = @TeacherID";
            SqlCommand Command = new SqlCommand (Query,Connection);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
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
                Connection.Close ();
            }
            return (RowsAffected > 0);
        }
            
        public static DataTable GetAllTeachers()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Teachers";
            SqlCommand Command = new SqlCommand (Query,Connection);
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
            catch(Exception ex)
            {
                // dt = null , for exemple.
            }
            finally
            {
                Connection.Close();
            }
            return dt;
        }

        public static bool IsTeacherExist(int TeacherID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Teachers where TeacherID = @TeacherID ";
            SqlCommand Command = new SqlCommand (Query,Connection);
            Command.Parameters.AddWithValue("@TeacherID", TeacherID);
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
            catch (Exception ex)
            {
                IsFound=false;
            }
            finally
            {
                Connection.Close ();
            }
            return IsFound;
        }


    }
}
