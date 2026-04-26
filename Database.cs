using System.Data.SqlClient;
using System.Xml.Linq;

namespace StudentDatabaseWPF
{
    internal class Database
    {
        // Declare SQL Connection
        string connectionString;
        SqlConnection cnn;
        //  This function Configure the database address
        public SqlConnection opensqlcon()
        {
            try
            {
                connectionString = "Data Source=MAHA-PC\\SQLEXPRESS;Initial Catalog=StudentDatabase;Integrated Security=True;Encrypt=False;";
                cnn = new SqlConnection(connectionString);
                cnn.Open();
                return cnn;
            }
            catch (Exception ex)
            {
                return cnn;
            }
        }
        public void closesqlcon()
        {
            cnn.Close();
        }
        public void insertQuery(string name, int regNumber, string department,string degreeTitle, string batch, float cgpa)
        {
            SqlCommand insertCommand = new SqlCommand();
            insertCommand.Connection = opensqlcon();
            insertCommand.CommandText = "INSERT INTO Student VALUES (@name, @regNumber, @department, @degreeTitle, @batch, @cgpa)";
            insertCommand.Parameters.AddWithValue("@name", name);
            insertCommand.Parameters.AddWithValue("@regNumber", regNumber);
            insertCommand.Parameters.AddWithValue("@department", department);
            insertCommand.Parameters.AddWithValue("@degreeTitle", degreeTitle);
            insertCommand.Parameters.AddWithValue("@batch", batch);
            insertCommand.Parameters.AddWithValue("@cgpa", Math.Round(cgpa,2));
            insertCommand.ExecuteNonQuery();
        }

        public List<Student> selectQuery()
        {
            List<Student> list = new List<Student>();

            SqlCommand selectCommand = new SqlCommand();
            selectCommand.Connection = opensqlcon();
            selectCommand.CommandText = "Select * from Student";
            selectCommand.ExecuteNonQuery();

            using (SqlDataReader reader = selectCommand.ExecuteReader())
            {
                while (reader.Read()) {
                    list.Add(new Student()
                    {
                        Name = reader.GetString(0),
                        RegNumber= (int)reader.GetValue(1),
                        Department = reader.GetString(2),
                        DegreeTitle = reader.GetString(3),
                        Batch = reader.GetString(4),
                        CGPA = (double)reader.GetValue(5),


                    });
                }

                return list;

            }
        }

        public void deleteQuery(int regNumber)
        {
            SqlCommand deleteCommand = new SqlCommand();
            deleteCommand.Connection = opensqlcon();
            deleteCommand.CommandText = "Delete from Student where RegNumber = @regNumber";
            deleteCommand.Parameters.AddWithValue("@regNumber", regNumber);
            deleteCommand.ExecuteNonQuery();

        }

        public void updateQuery(string name, int regNumber, string department, string degreeTitle, string batch, float cgpa)
        {
            SqlCommand updateCommand = new SqlCommand();
            updateCommand.Connection = opensqlcon();
            updateCommand.CommandText = "UPDATE Student SET StudentName = @name, Department = @department, DegreeTitle = @degreeTitle, BatchNo =  @batch, CGPA = @cgpa WHERE RegNumber = @regNumber";
            updateCommand.Parameters.AddWithValue("@name", name);
            updateCommand.Parameters.AddWithValue("@department", department);
            updateCommand.Parameters.AddWithValue("@degreeTitle", degreeTitle);
            updateCommand.Parameters.AddWithValue("@batch", batch);
            updateCommand.Parameters.AddWithValue("@cgpa", Math.Round(cgpa, 2));
            updateCommand.Parameters.AddWithValue("@regNumber", regNumber);
            updateCommand.ExecuteNonQuery();
        }

    }
}
