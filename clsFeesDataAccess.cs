using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer_SchoolProject
{
    public class clsFeesDataAccess
    {
        public static bool GetFeeInfoByID(int FeeID, ref int StudentID, ref double Amount, ref DateTime DueDate,
            ref DateTime PaymentDate, ref string Status, ref int PaymentID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Fees where FeeID = @FeeID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@FeeID", FeeID);
            try
            {
                Connection.Open();
                SqlDataReader Reader = Command.ExecuteReader();
                if (Reader.Read())
                {
                    IsFound = true;
                    StudentID = (int)Reader["StudentID"];
                    Amount = Convert.ToDouble(Reader["Amount"].ToString());
                    DueDate = (DateTime)Reader["DueDate"];
                    PaymentDate = (DateTime)Reader["PaymentDate"];
                    Status = (string)Reader["Status"];
                    PaymentID = int.Parse(Reader["PaymentID"].ToString());
                    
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

        public static int AddNewFee(int StudentID,  double Amount,  DateTime DueDate,
             DateTime PaymentDate,  string Status,  int PaymentID)
        {
            int FeeID = -1;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Insert into Fees(StudentID,Amount,DueDate,PaymentDate,Status,PaymentID) " +
                "Values(@StudentID,@Amount,@DueDate,@PaymentDate,@Status,@PaymentID) " +
                "Select SCOPE_IDENTITY()";

            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            Command.Parameters.AddWithValue("@Amount", Amount);
            Command.Parameters.AddWithValue("@DueDate", DueDate);
            Command.Parameters.AddWithValue("@PaymentDate", PaymentDate);
            Command.Parameters.AddWithValue("@Status", Status);
            Command.Parameters.AddWithValue("@PaymentID", PaymentID);
            
            try
            {
                Connection.Open();
                object Result = Command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    FeeID = InsertedID;
                }
                else
                {
                    FeeID = -1;
                }
            }
            catch (Exception ex)
            {
                FeeID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return FeeID;
        }

        public static bool UpdateFee(int FeeID, int StudentID, double Amount, DateTime DueDate,
             DateTime PaymentDate, string Status, int PaymentID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Update Fees " +
                " set    StudentID = @StudentID," +
                "       Amount = @Amount," +
                "       DueDate = @DueDate," +
                "       PaymentDate = @PaymentDate," +
                "       Status = @Status," +
                "       PaymentID = @PaymentID " +
                "where FeeID = @FeeID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@StudentID", StudentID);
            Command.Parameters.AddWithValue("@Amount", Amount);
            Command.Parameters.AddWithValue("@DueDate", DueDate);
            Command.Parameters.AddWithValue("@PaymentDate", PaymentDate);
            Command.Parameters.AddWithValue("@Status", Status);
            Command.Parameters.AddWithValue("@PaymentID", PaymentID);
            Command.Parameters.AddWithValue("@FeeID", FeeID);
            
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

        public static bool DeleteFee(int FeeID)
        {
            int RowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Delete Fees where FeeID = @FeeID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@FeeID", FeeID);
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

        public static DataTable GetAllFees()
        {
            DataTable dt = new DataTable();
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select * from Fees";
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

        public static bool IsFeeExist(int FeeID)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessPath.ConnectionString);
            string Query = "Select Found=1 from Fees where FeeID = @FeeID";
            SqlCommand Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@FeeID", FeeID);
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
