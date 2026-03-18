// using Domain;
// using Infrastructure;

// StudentService service = new StudentService();
// while (true)
// {
//     System.Console.WriteLine("1. Add Student");
//     System.Console.WriteLine("2. View all Student");
//     System.Console.WriteLine("3. Find Student by Id");
//     System.Console.WriteLine("4. Update Student");
//     System.Console.WriteLine("5. Delete Student");
//     System.Console.WriteLine("6. Student Count");

//     string choise = Console.ReadLine();
//     if (choise == "1")
//     {
//         System.Console.Write("Name ");
//         string name = Console.ReadLine();
//         System.Console.Write("Age ");
//         int age = Convert.ToInt32(Console.ReadLine());

//         Student student = new Student(0, name, age);
//         service.Create(student);
//     }
//     else if (choise == "2")
//     {
//         List<Student> list = service.GetAll();
//         if (list.Count == 0){
//         System.Console.WriteLine("No students found");
//         }
//         else
//         {
//             foreach (var b in list)
//             {
//                 b.GetInfo();
//             }
//         }
//     }
//     else if (choise == "3")
//     {
//         Console.Write("ID: ");
//         int id = Convert.ToInt32(Console.ReadLine());
//         Student s = service.GetStudent(id);
//         if (s != null)
//             s.GetInfo();
//         else
//             Console.WriteLine("Student not found!");
//     }
//     else if (choise == "4")
//     {
//         Console.Write("ID: ");
//         int id = Convert.ToInt32(Console.ReadLine());
//         Console.Write("New Name: ");
//         string name = Console.ReadLine();
//         Console.Write("New Age: ");
//         int age = Convert.ToInt32(Console.ReadLine());

//         service.Update(id, name, age);
//     }
//     else if (choise == "5")
//     {
//         Console.Write("ID: ");
//         int id = Convert.ToInt32(Console.ReadLine());
//         service.Delete(id);
//     }
//     else if (choise == "6")
//     {
//         Console.WriteLine($"Total students: {service.Count()}");
//     }
// }


// =================== HomeTask ==========================

using Domain;
using Infrastructure;

StudentService service = new StudentService();
while (true)
{
    System.Console.WriteLine("1. Add Student");
    System.Console.WriteLine("2. Update Student");
    System.Console.WriteLine("3. Find Student");
    System.Console.WriteLine("4. Delete Student");

    string choise = Console.ReadLine();
    if (choise == "1")
    {
        System.Console.Write("Enter Name: ");
        string name = Console.ReadLine();
        System.Console.Write("Enter LastName: ");
        string lastname = Console.ReadLine();
        System.Console.Write("Enter your birthdate: ");
        DateTime birthDate = Convert.ToDateTime(Console.ReadLine());
        System.Console.Write("Enter your Addre: ");
        string address = Console.ReadLine();

        Student student = new Student(0, name, lastname, birthDate, address);
        service.Create(student);
    }
}