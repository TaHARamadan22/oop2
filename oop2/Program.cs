namespace oop2
{
    internal class Program
    {
        
        
            static void Main(string[] args)
            {
                StudentManagementSystem system = new StudentManagementSystem();
                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n--- Student Management System ---");
                    Console.WriteLine("1. Add Student");
                    Console.WriteLine("2. View Students");
                    Console.WriteLine("3. Search Student");
                    Console.WriteLine("4. Update Student");
                    Console.WriteLine("5. Delete Student");
                    Console.WriteLine("6. Add Course");
                    Console.WriteLine("7. Add Instructor");
                    Console.WriteLine("8. Enroll Student in Course");
                    Console.WriteLine("9. View Courses");
                    Console.WriteLine("10. View Instructors");
                    Console.WriteLine("0. Exit");

                    Console.Write("Choose: ");
                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Console.Write("ID: ");
                            int id = int.Parse(Console.ReadLine());
                            Console.Write("Name: ");
                            string name = Console.ReadLine();
                            Console.Write("Age: ");
                            int age = int.Parse(Console.ReadLine());

                            system.AddStudent(new Student { Id = id, Name = name, Age = age });
                            break;

                        case 2:
                            system.ViewStudents();
                            break;

                        case 3:
                            Console.Write("Student ID: ");
                            int sid = int.Parse(Console.ReadLine());
                            var student = system.GetStudentById(sid);
                            Console.WriteLine(student != null
                                ? $"Name: {student.Name}, Age: {student.Age}"
                                : "Student not found");
                            break;

                        case 0:
                            running = false;
                            break;
                    }
                }
            }
        

    }
}
