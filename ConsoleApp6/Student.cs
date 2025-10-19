namespace ConsoleApp6
{
    internal class Student
    {
        public string Name;
        public string SurName;
        public int Age;
        public int Grade;
        public Student(string name,string surname,int age,int grade)
        {
            Name = name;
            if(surname.Length>=3)
              SurName = surname;
            if (age>0)
                Age = age;
            else Console.WriteLine("yas menfi olammaz");
            if (grade >= 0 && grade <= 100)
                Grade = grade;
            else Console.WriteLine("Grade 100 ile 0 arasinda olmalidir");
          
        }
        public void PrintInfo()
        {
            Console.WriteLine($"{Name} {SurName}  {Age}  {Grade}");
        }
    }
}
