using DapperApp;
using DapperApp.Models;

EmployeeRepository repository = new EmployeeRepository();

while (true)
{
    Console.WriteLine("\n===== EMPLOYEE CRUD =====");
    Console.WriteLine("1. Add Employee");
    Console.WriteLine("2. Get All Employees");
    Console.WriteLine("3. Get Employee By Id");
    Console.WriteLine("4. Update Employee");
    Console.WriteLine("5. Delete Employee");
    Console.WriteLine("6. Exit");

    Console.Write("Enter choice: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        // CREATE
        case 1:

            Console.Write("Enter Id: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Console.ReadLine()!;

            Console.Write("Enter Email: ");
            string email = Console.ReadLine()!;

            Console.Write("Enter Salary: ");
            decimal salary = Convert.ToDecimal(Console.ReadLine());

            Employee employee = new Employee
            {Id = id, Name = name,Email = email,Salary = salary};

            repository.AddEmployee(employee);

            break;


        // READ ALL
        case 2:

            List<Employee> employees =
                repository.GetAllEmployees();

            foreach (var emp in employees)
            {
                Console.WriteLine(
                    $"{emp.Id} | {emp.Name} | {emp.Email} | {emp.Salary}"
                );
            }

            break;


        // READ BY ID
        case 3:

            Console.Write("Enter Id: ");
            int searchId = Convert.ToInt32(Console.ReadLine());

            Employee? found =
                repository.GetEmployeeById(searchId);

            if (found != null)
            {
                Console.WriteLine($"Id: {found.Id}");
                Console.WriteLine($"Name: {found.Name}");
                Console.WriteLine($"Email: {found.Email}");
                Console.WriteLine($"Salary: {found.Salary}");
            }
            else
            {
                Console.WriteLine("Employee not found!");
            }

            break;


        // UPDATE
        case 4:

            Console.Write("Enter Id: ");
            int updateId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter New Name: ");
            string newName = Console.ReadLine()!;

            Console.Write("Enter New Email: ");
            string newEmail = Console.ReadLine()!;

            Console.Write("Enter New Salary: ");
            decimal newSalary =
                Convert.ToDecimal(Console.ReadLine());

            Employee updatedEmployee = new Employee
            {
                Id = updateId,
                Name = newName,
                Email = newEmail,
                Salary = newSalary
            };

            repository.UpdateEmployee(updatedEmployee);

            break;


        // DELETE
        case 5:

            Console.Write("Enter Id: ");
            int deleteId = Convert.ToInt32(Console.ReadLine());
            repository.DeleteEmployee(deleteId);
            break;


        // EXIT
        case 6:

            return;


        default:

            Console.WriteLine("Invalid choice!");

            break;
    }
}