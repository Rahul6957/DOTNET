using Dapper;
using MySql.Data.MySqlClient;
using DapperApp.Models;

namespace DapperApp;

public class EmployeeRepository
{
    private readonly string connectionString = "server=localhost;database=dapperdemodb;user=root;password=password;";

    // CREATE(add employee)
    public void AddEmployee(Employee employee)
    {
        using var connection = new MySqlConnection(connectionString);
        string sql = @"INSERT INTO employees (Id, Name, Email, Salary)VALUES (@Id, @Name, @Email, @Salary)";
        connection.Execute(sql, employee);
        Console.WriteLine("Employee added successfully!");
    }


    // READ - Get All Employee
    public List<Employee> GetAllEmployees()
    {
        using var connection = new MySqlConnection(connectionString);
        string sql = "SELECT * FROM employees";
        return connection.Query<Employee>(sql).ToList();
    }


    // READ - Get By Id
    public Employee? GetEmployeeById(int id)
    {
        using var connection = new MySqlConnection(connectionString);
        string sql = "SELECT * FROM employees WHERE Id = @Id";
        return connection.QueryFirstOrDefault<Employee>(sql,new { Id = id }  );
    }


    // UPDATE
    public void UpdateEmployee(Employee employee)
    {
        using var connection = new MySqlConnection(connectionString);

        string sql = @"UPDATE employees SET Name = @Name,  Email = @Email, Salary = @Salary WHERE Id = @Id";

        int rows = connection.Execute(sql, employee);
        if (rows > 0)
            Console.WriteLine("Employee updated successfully!");
        else
            Console.WriteLine("Employee not found!");
    }


    // DELETE
    public void DeleteEmployee(int id)
    {
        using var connection = new MySqlConnection(connectionString);
        string sql = "DELETE FROM employees WHERE Id = @Id";
        int rows = connection.Execute(sql,new { Id = id });

        if (rows > 0)
            Console.WriteLine("Employee deleted successfully!");
        else
            Console.WriteLine("Employee not found!");
    }
}