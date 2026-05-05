using Notification_System_CRUD.Models;
using Notification_System_CRUD.Interfaces;
using Notification_System_CRUD.Repositories;
using Notification_System_CRUD.Services;

using System.Reflection.Metadata;
using System.Runtime.CompilerServices;


class Program
{
    static void Main(string[] args)
    {

        var repository = new UserRepository();
        var service = new UserService(repository);

        
        while (true)
        {   
            Console.WriteLine();
            Console.WriteLine("-------User CRUD Operations-------");
            Console.WriteLine("1. Create User");
            Console.WriteLine("2. View Users");
            Console.WriteLine("3. Update User");
            Console.WriteLine("4. Delete User");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");

            int choice =int.Parse(Console.ReadLine()!);

            if (choice ==5)
            {
                Console.WriteLine("Exiting... Bye!");
                break;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine()!);

                    Console.Write("Name: ");
                    string name=Console.ReadLine()!;

                    Console.Write("Email: ");
                    string email=Console.ReadLine()!;

                    Console.Write("Phone Number: ");
                    string phoneNumber=Console.ReadLine()!;

                    service.CreateUser(new User(id,name,email,phoneNumber));
                    Console.WriteLine("User created successfully");
                    break;

                case 2:
                    var users=service.GetUsers();
                    foreach (var u in users)
                    {
                        Console.WriteLine($"ID: {u.Id},Name: {u.Name}, Email: {u.Email}, Phone: {u.PhoneNumber}");
                    }
                    break;

                case 3:
                    Console.Write("Enter UserId to update: " );
                    int updateId=int.Parse(Console.ReadLine()!);

                    Console.Write("New Name: " );
                    string newName=Console.ReadLine()!;

                    Console.Write("New Email: ");
                    string newEmail=Console.ReadLine()!;

                    Console.Write("New Phone Number: ");
                    string newPhoneNumber=Console.ReadLine()!;

                    service.UpdateUser(new User(updateId,newName,newEmail,newPhoneNumber));
                    Console.WriteLine("User updated successfully");
                    break;

                case 4:
                    Console.Write("Enter UserId to delete: ");
                    int deleteId=int.Parse(Console.ReadLine()!);
                    service.DeleteUser(deleteId);
                    Console.WriteLine("User deleted successfully");
                    break;      

                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;

            }
        } 
    }
}