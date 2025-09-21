using Forms.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Forms.Middleware
{
    internal class DatabaseConnection
    {
        private readonly SqlConnection _connection;
        public SqlConnection Connection { get { return _connection; } }
        private string database_uri = "Server=localhost;Database=People;Integrated Security=True;TrustServerCertificate=True;";
        public DatabaseConnection()
        {
            this._connection = new SqlConnection();
        }
        public void connect()
        {
            Connection.ConnectionString = this.database_uri;
            Connection.Open();
            string createTableStatement = """
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='people' AND xtype='U')
                BEGIN
                    CREATE TABLE people (
                        Fullname VARCHAR(255) NOT NULL,
                        Address VARCHAR(255) NOT NULL,
                        Email VARCHAR(255) PRIMARY KEY,
                        Phone VARCHAR(10) NOT NULL
                    );
                END
                """;

            SqlCommand createTable = new SqlCommand(createTableStatement, Connection);
            createTable.ExecuteNonQuery();
        }

        public void disconnect()
        {
            Connection.Close();
            MessageBox.Show("Database disconnected", "Exiting", MessageBoxButtons.OK);
        }

        public bool addPerson(Person person)
        {
            try
            {
                string addPerson = @"INSERT INTO people VALUES(@Fullname, @Address, @Email, @Phone)";
                SqlCommand addPersonCmd = new SqlCommand(addPerson, Connection);
                addPersonCmd.Parameters.AddWithValue("@Fullname", person.Name);
                addPersonCmd.Parameters.AddWithValue("@Address", person.Address);
                addPersonCmd.Parameters.AddWithValue("@Email", person.Email);
                addPersonCmd.Parameters.AddWithValue("@Phone", person.Phone);

                addPersonCmd.ExecuteNonQuery();
                return true;
            }
            catch { 
                return false;
            }
        }

        public void removePerson(string email)
        {
            string removePerson = "DELETE FROM people WHERE Email = @Email";
            SqlCommand removePersonCmd = new SqlCommand(removePerson, Connection);
            removePersonCmd.Parameters.AddWithValue("@Email", email);
            removePersonCmd.ExecuteNonQuery();
        }

        public bool updatePerson(string email, Person updatedPerson)
        {
            try
            {
                string query = "UPDATE people SET FullName=@FullName, Address=@Address, Email=@Email, Phone=@Phone WHERE Email=@EmailO";
                using (SqlCommand cmd = new SqlCommand(query, Connection))
                {
                    cmd.Parameters.AddWithValue("@EmailO", email);
                    cmd.Parameters.AddWithValue("@FullName", updatedPerson.Name);
                    cmd.Parameters.AddWithValue("@Address", updatedPerson.Address);
                    cmd.Parameters.AddWithValue("@Email", updatedPerson.Email);
                    cmd.Parameters.AddWithValue("@Phone", updatedPerson.Phone);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch(Exception e) {
                MessageBox.Show(e.ToString());
                return false;
            }
        }

        public List<Person> getPeopleList()
        {
            string query = "SELECT * FROM people ORDER BY FullName";
            List<Person> people = new List<Person>();
            using (SqlCommand cmd = new SqlCommand(query, Connection))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Person person = new Person(reader.GetString(0), reader.GetString(1),
                                                reader.GetString(2), reader.GetString(3));
                    people.Add(person);
                }
            }

            return people;
        }
    }
}
