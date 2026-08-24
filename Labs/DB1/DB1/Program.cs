// using System;
// using MySql.Data.MySqlClient;

// class Program
// {
//     static void Main()
//     {
//         string connectionString ="server=localhost;database=StudentDB;user=root;password=password;";

//         MySqlConnection connection = new MySqlConnection(connectionString);

//         try
//         {
//             connection.Open();

//             string query = "SELECT * FROM Students";

//             MySqlCommand command = new MySqlCommand(query, connection);

//             MySqlDataReader reader = command.ExecuteReader();

//             while(reader.Read())
//             {
//                 Console.WriteLine(
//                     reader["Id"] + " " +
//                     reader["Name"] + " " +
//                     reader["Age"] + " " +
//                     reader["City"]);
//             }

//             reader.Close();

//             connection.Close();
//         }
//         catch(Exception ex)
//         {
//             Console.WriteLine(ex.Message);
//         }
//     }
// }



// // using System;
// // using MySql.Data.MySqlClient;

// // class Program
// // {
// //     static void Main()
// //     {
// //         string connectionString =
// //         "server=localhost;database=StudentDB;user=root;password=password;";

// //         MySqlConnection connection = new MySqlConnection(connectionString);

// //         try
// //         {
// //             connection.Open();

// //             // -----------------------------
// //             // STEP 1 : Display Existing Data
// //             // -----------------------------
// //             Console.WriteLine("Students Before Insert:");
// //             Console.WriteLine("------------------------");

// //             string selectQuery = "SELECT * FROM Students";

// //             MySqlCommand selectCommand =
// //             new MySqlCommand(selectQuery, connection);

// //             MySqlDataReader reader =
// //             selectCommand.ExecuteReader();

// //             while (reader.Read())
// //             {
// //                 Console.WriteLine(
// //                     reader["Id"] + " " +
// //                     reader["Name"] + " " +
// //                     reader["Age"] + " " +
// //                     reader["City"]);
// //             }

// //             reader.Close();   // Important!

// //             // -----------------------------
// //             // STEP 2 : Insert New Student
// //             // -----------------------------
// //             string insertQuery =
// //              "INSERT INTO Students(Name, Age, City) VALUES " +
// //             "('Rohan',22,'Pune')," +
// //             "('Tejas',28,'Mumbai')," +
// //             "('Anish',21,'Delhi')," +
// //             "('Priya',20,'Nagpur');";

// //             MySqlCommand insertCommand =
// //             new MySqlCommand(insertQuery, connection);

// //             int rows = insertCommand.ExecuteNonQuery();

// //             Console.WriteLine();
// //             Console.WriteLine(rows + " row inserted successfully.");
// //             Console.WriteLine();

         
// //             // Console.WriteLine("Students After Insert:");
// //             // Console.WriteLine("-----------------------");

// //             // MySqlCommand newSelectCommand =
// //             // new MySqlCommand(selectQuery, connection);

// //             // MySqlDataReader newReader =
// //             // newSelectCommand.ExecuteReader();

// //             // while (newReader.Read())
// //             // {
// //             //     Console.WriteLine(
// //             //         newReader["Id"] + " " +
// //             //         newReader["Name"] + " " +
// //             //         newReader["Age"] + " " +
// //             //         newReader["City"]);
// //             // }

// //             // newReader.Close();

// //             // connection.Close();
// //         }
// //         catch (Exception ex)
// //         {
// //             Console.WriteLine(ex.Message);
// //         }
// //     }
// // }


using System;
using MySql.Data.MySqlClient;

class Program
{
    static void Main()
    {
        // Change the password if your MySQL password is different
        string connectionString = "server=localhost;database=dapperdemodb;user=root;password=password;";

        MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            // Open connection
            connection.Open();
            Console.WriteLine("Connected to MySQL Successfully!");

            // Take input from user
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Enter City: ");
            string city = Console.ReadLine();

            // SQL Query
            string query = "INSERT INTO Students(Name, Age, City) VALUES(@name, @age, @city)";

            // Create Command
            MySqlCommand command = new MySqlCommand(query, connection);

            // Add Parameters
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@age", age);
            command.Parameters.AddWithValue("@city", city);

            // Execute Query
            int rowsAffected = command.ExecuteNonQuery();

            Console.WriteLine(rowsAffected + " row inserted successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n******** ERROR ********");
            Console.WriteLine(ex.ToString());   // Shows complete error details
        }
        finally
        {
            if (connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
                Console.WriteLine("Connection Closed.");
            }
        }
    }
}