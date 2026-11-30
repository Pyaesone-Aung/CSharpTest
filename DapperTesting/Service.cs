using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperTesting
{
    internal class Service
    {
        private string GetConnectionString()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = ".\\SQL",
                InitialCatalog = "CSharpDb",
                UserID = "sa",
                Password = "pyae",
                TrustServerCertificate = true
            };

            return builder.ConnectionString;
        }

        public  void Read()
        {
            using IDbConnection connection = new SqlConnection(GetConnectionString());
            connection.Open();
            string query = "SELECT * FROM [dbo].[Tbl_Students]";
            var items=connection.Query<StudentMap>(query).ToList();

            foreach (var item in items)
            {
                Console.WriteLine($"Student Name: {item.StudentName}");
                Console.WriteLine($"Father Name: {item.FatherName}");
                Console.WriteLine($"Student No : {item.StudentNo}");
                Console.WriteLine($"Email: {item.Email}");
                DateTime dob = Convert.ToDateTime(item.DateOfBirth);
                Console.WriteLine($"Date of Birth : {dob:dd-MMM-yyyy}");
                Console.WriteLine($"Mobile No: {item.MobileNo}");
            }
        }

        public int Create(StudentMap student)
        {
            using IDbConnection connection = new SqlConnection(GetConnectionString());
            connection.Open();
            string query = @"INSERT INTO [dbo].[Tbl_Students] 
                            (StudentName, FatherName, StudentNo, Email, DateOfBirth, MobileNo,IsDelete)
                            VALUES (@StudentName, @FatherName, @StudentNo, @Email, @DateOfBirth, @MobileNo,0)";
            int rowsAffected = connection.Execute(query, student);
            return rowsAffected;

        }
        
    }
}
