namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student[] students = new Student[0];
            bool check = false;
            while (!check)
            {
                Console.WriteLine("1. Create new Student");
                Console.WriteLine("2. Delete Student");
                Console.WriteLine("3. Print All Students");
                Console.WriteLine("4. Print Fav Students (Grade > 91)");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                    restart:
                        Console.Write("Name: ");
                        string name = Console.ReadLine();

                        Console.Write("SurName: ");
                        string surname = Console.ReadLine();

                        Console.Write("Age: ");
                        int age = int.Parse(Console.ReadLine());

                        Console.Write("Grade: ");
                        int grade = int.Parse(Console.ReadLine());

                        if (age < 0)
                        {
                            Console.WriteLine("Age menfi ola bilmez : ");
                            goto restart;
                        }

                        if (grade < 0 || grade > 100)
                        {
                            Console.WriteLine("Grade 0 ile 100 arasında olmalıdır: ");
                            goto restart;
                        }

                        if (surname.Length < 3)
                        {
                            Console.WriteLine(" Surname min 3 simvol olmalıdır: ");
                            goto restart;
                        }
                        Student newStudent = new Student(name, surname, age, grade);

                        Array.Resize(ref students, students.Length + 1);
                        students[students.Length - 1] = newStudent;

                        Console.WriteLine("Yeni student elave olundu.");
                        break;

                    case "2":
                        Console.Write("Silinecek telebe: ");
                        int index = int.Parse(Console.ReadLine());

                        if (index > 0 && index < students.Length)
                        {
                            for (int i = index; i < students.Length - 1; i++)
                            {
                                students[i] = students[i + 1];
                            }
                            Array.Resize(ref students, students.Length - 1);
                            Console.WriteLine("Student silindi.");
                        }
                        else
                        {
                            Console.WriteLine(" Yanlış index daxil etdin,bele telebe yoxdur.");
                        }
                        break;

                    case "3":
                        if (students.Length == 0)
                        {
                            Console.WriteLine("Telebe yoxdur.");
                        }
                        else
                        {
                            Console.WriteLine("Bütün Telebeler: ");
                            for (int i = 0; i < students.Length; i++)
                            {
                                Console.WriteLine($" Name: {students[i].Name} Surname: {students[i].SurName}  Age: {students[i].Age}  Grade: {students[i].Grade}");
                            }
                        }
                        break;

                    case "4":
                        Console.WriteLine(" Fav Students (Grade >= 91) ");
                        bool found = false;
                        foreach (var item in students)
                        {
                            if (item.Grade >= 91)
                            {
                                Console.WriteLine($" Name: {item.Name} Surname: {item.SurName}  Grade: {item.Grade}");
                                found = true;
                            }
                        }
                        if (!found)
                            Console.WriteLine("Fav students tapılmadı.");
                        break;

                    case "0":
                        Console.WriteLine("Exit.");
                        return;

                    default:
                        Console.WriteLine("Yanlış seçim etdin.");
                        break;
                }
            }
        }
    } 
}
