using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ClubRegistrationWithDB
{
    public class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;
        public DataTable dataTable;
        public BindingSource bindingSource;
        private string connectionString;
        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        public ClubRegistrationQuery()
        {
            connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=BantigueClubDB;Integrated Security=True;Connect Timeout=30";
            sqlConnect = new SqlConnection(connectionString);
            dataTable = new DataTable();
            bindingSource = new BindingSource();
            EnsureDatabase();
        }

        private void EnsureDatabase()
        {
            string masterConnection = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30";
            using (SqlConnection connection = new SqlConnection(masterConnection))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("IF DB_ID('BantigueClubDB') IS NULL CREATE DATABASE BANTIGUECLUBDB", connection))
                {
                    command.ExecuteNonQuery();
                }
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string createTable = @"IF OBJECT_ID('dbo.ClubMembers','U') IS NULL
CREATE TABLE dbo.ClubMembers
(
    ID INT NOT NULL PRIMARY KEY,
    StudentId BIGINT NOT NULL,
    FirstName VARCHAR(50) NOT NULL,
    MiddleName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Age INT NOT NULL,
    Gender VARCHAR(50) NOT NULL,
    Program VARCHAR(50) NOT NULL
)";
                using (SqlCommand command = new SqlCommand(createTable, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool DisplayList()
        {
            string ViewClubMembers = "SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers";
            sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnect);
            dataTable.Clear();
            sqlAdapter.Fill(dataTable);
            bindingSource.DataSource = dataTable;
            return true;
        }

        public bool RegisterStudent(int ID, long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand("INSERT INTO ClubMembers VALUES(@ID, @StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)", sqlConnect);
            sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar, 50).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar, 50).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar, 50).Value = Program;
            sqlConnect.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnect.Close();
            return true;
        }

        public DataTable GetMembers()
        {
            DataTable members = new DataTable();
            using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers ORDER BY ID", sqlConnect))
            {
                adapter.Fill(members);
            }
            return members;
        }

        public DataRow GetMember(long studentId)
        {
            using (SqlCommand command = new SqlCommand("SELECT TOP 1 StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers WHERE StudentId=@StudentId", sqlConnect))
            {
                command.Parameters.Add("@StudentId", SqlDbType.BigInt).Value = studentId;
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table.Rows.Count == 0 ? null : table.Rows[0];
                }
            }
        }

        public bool UpdateStudent(long StudentID, string FirstName, string MiddleName, string LastName, int Age, string Gender, string Program)
        {
            string query = "UPDATE ClubMembers SET FirstName=@FirstName, MiddleName=@MiddleName, LastName=@LastName, Age=@Age, Gender=@Gender, Program=@Program WHERE StudentId=@StudentID";
            using (SqlCommand command = new SqlCommand(query, sqlConnect))
            {
                command.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
                command.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = FirstName;
                command.Parameters.Add("@MiddleName", SqlDbType.VarChar, 50).Value = MiddleName;
                command.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = LastName;
                command.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
                command.Parameters.Add("@Gender", SqlDbType.VarChar, 50).Value = Gender;
                command.Parameters.Add("@Program", SqlDbType.VarChar, 50).Value = Program;
                sqlConnect.Open();
                int affected = command.ExecuteNonQuery();
                sqlConnect.Close();
                return affected > 0;
            }
        }

        public int GetNextID()
        {
            using (SqlCommand command = new SqlCommand("SELECT ISNULL(MAX(ID),0) + 1 FROM ClubMembers", sqlConnect))
            {
                sqlConnect.Open();
                int id = Convert.ToInt32(command.ExecuteScalar());
                sqlConnect.Close();
                return id;
            }
        }
    }
}
