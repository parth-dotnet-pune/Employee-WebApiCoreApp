using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace EmployeeClient
{
    class Program
    {
        static readonly HttpClient client = new HttpClient();

        static async Task Main(string[] args)
        {
            client.BaseAddress = new Uri("http://localhost:5120/");

            while (true)
            {
                Console.WriteLine("\n--- Employee CRUD Operations ---");
                Console.WriteLine("1. Get All Employees");
                Console.WriteLine("2. Get Employee By ID");
                Console.WriteLine("3. Add New Employee");
                Console.WriteLine("4. Update Employee");
                Console.WriteLine("5. Delete Employee");
                Console.WriteLine("6. Update Employee Email");
                Console.WriteLine("7. Get Employees By Department");
                Console.WriteLine("8. Exit");
                Console.Write("Choose an option: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await GetAllEmployees();
                        break;
                    case "2":
                        await GetEmployeeById();
                        break;
                    case "3":
                        await AddEmployee();
                        break;
                    case "4":
                        await UpdateEmployee();
                        break;
                    case "5":
                        await DeleteEmployee();
                        break;
                    case "6":
                        await UpdateEmployeeEmail();
                        break;
                    case "7":
                        await GetEmployeesByDepartment();
                        break;
                    case "8":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static async Task GetAllEmployees()
        {
            var response = await client.GetAsync("api/employee/all");
            var result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);
        }

        static async Task GetEmployeeById()
        {
            Console.Write("Enter Employee ID: ");
            var id = Console.ReadLine();
            var response = await client.GetAsync($"api/employee/{id}");
            var result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);
        }

        static async Task AddEmployee()
        {
            Console.Write("ID: ");
            var id = int.Parse(Console.ReadLine());
            Console.Write("Name: ");
            var name = Console.ReadLine();
            Console.Write("Department: ");
            var dept = Console.ReadLine();
            Console.Write("Mobile: ");
            var mobile = Console.ReadLine();
            Console.Write("Email: ");
            var email = Console.ReadLine();

            var employee = new
            {
                Id = id,
                Name = name,
                Department = dept,
                Mobile = mobile,
                Email = email
            };

            var json = JsonConvert.SerializeObject(employee);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/employee", content);
            Console.WriteLine(await response.Content.ReadAsStringAsync());
        }

        static async Task UpdateEmployee()
        {
            Console.Write("Enter Employee ID to update: ");
            var id = Console.ReadLine();
            Console.Write("New Name: ");
            var name = Console.ReadLine();
            Console.Write("New Department: ");
            var dept = Console.ReadLine();
            Console.Write("New Mobile: ");
            var mobile = Console.ReadLine();
            Console.Write("New Email: ");
            var email = Console.ReadLine();

            var updated = new
            {
                Id = int.Parse(id),
                Name = name,
                Department = dept,
                Mobile = mobile,
                Email = email
            };

            var json = JsonConvert.SerializeObject(updated);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"api/employee/{id}", content);
            Console.WriteLine(response.StatusCode);
        }

        static async Task DeleteEmployee()
        {
            Console.Write("Enter Employee ID to delete: ");
            var id = Console.ReadLine();
            var response = await client.DeleteAsync($"api/employee/{id}");
            Console.WriteLine(response.StatusCode);
        }
        static async Task UpdateEmployeeEmail()
        {
            Console.Write("Enter Employee ID: ");
            var id = Console.ReadLine();
            Console.Write("Enter New Email: ");
            var newEmail = Console.ReadLine();

            var json = JsonConvert.SerializeObject(newEmail);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PatchAsync($"api/employee/email/{id}", content);
            Console.WriteLine(response.StatusCode);
        }
        static async Task GetEmployeesByDepartment()
        {
            Console.Write("Enter Department Name: ");
            var dept = Console.ReadLine();

            var response = await client.GetAsync($"api/employee/bydept?department={dept}");
            var result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);
        }
    }
}
