using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADOdotNetTesting
{
    public class Service
    {
        //step_1
        private string GetConnectionString()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = ".\\SQL",
                InitialCatalog= "CSharpDb",
                UserID = "sa",
                Password="pyae",
                TrustServerCertificate= true
            };
            return builder.ConnectionString;
        }

        public void Read()
        {   //step_2
            using SqlConnection connection = new SqlConnection(GetConnectionString());
            
            string query = "SELECT * FROM [dbo].[Tbl_Students]";
            //step_3
            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            foreach (DataRow Row in dataTable.Rows)
            {
                Console.WriteLine($"Studnet Id : {Row["StudentId"]}");
                Console.WriteLine($"Student Name: {Row["StudentName"]}");
                Console.WriteLine($"Father Name: {Row["FatherName"]}");
                Console.WriteLine($"Student No : {Row["StudentNo"]}");
                Console.WriteLine($"Email: {Row["Email"]}");
                DateTime dob = Convert.ToDateTime(Row["DateOfBirth"]); 
                Console.WriteLine($"Date of Birth : {dob:dd-MMM-yyyy}");
                Console.WriteLine($"Mobile No: {Row["MobileNo"]}");
                
               
            }

        }

        public int Create(string studentName, string fatherName, string studentNo, string email, DateTime dob, string mobileNo)
        { 
            string query = @"INSERT INTO [dbo].[Tbl_Students] (StudentName, FatherName, StudentNo, Email, DateOfBirth, MobileNo,IsDelete) 
                             VALUES 
                           (@StudentName, @FatherName, @StudentNo, @Email, @DateOfBirth, @MobileNo,0);";

            using SqlConnection connection = new SqlConnection(GetConnectionString());
            connection.Open();
            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StudentName", studentName);
            command.Parameters.AddWithValue("@FatherName", fatherName);
            command.Parameters.AddWithValue("@StudentNo", studentNo);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@DateOfBirth", dob);
            command.Parameters.AddWithValue("@MobileNo", mobileNo);
            int result=command.ExecuteNonQuery();
            return result;



        }

    }
}
