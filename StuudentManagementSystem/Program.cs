using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;


    class Student
    {
        public int Id;
        public string Name;
        public int Age;
        public string Course;
          
    }

internal class Program
{
    public string filePath = "students.json";
    public List<Student> students = new List<Student>();


    public int id;
    public string name;
    public int age;
    public string course;

    public void AddData()
    {

        LoadData(); 

        Console.Clear();
        Console.WriteLine("Enter Student ID: ");
        id = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Student Name: ");
        name = Console.ReadLine();
        Console.WriteLine("Enter Student Age: ");
        age = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Student Course: ");
        course = Console.ReadLine();


        Student s = new Student();
        s.Id = id;
        s.Name = name;
        s.Age = age;
        s.Course = course;

        students.Add(s);

        SaveData();
        Console.WriteLine("Student Details add successfully.");

        

    }
    public void SeeData()
    {
        LoadData();
       
        if (students.Count == 0)
        {
            Console.WriteLine("THERE ARE NO DETAILS PRESENT");
        }
        else
        {
            Console.WriteLine("DETAILS OF THE STUDENTS");
            foreach (var s in students)
            {
                Console.WriteLine("ID: " + s.Id);
                Console.WriteLine("Name: " + s.Name);
                Console.WriteLine("Age: " + s.Age);
                Console.WriteLine("Course: " + s.Course);
                Console.WriteLine("\n" );
            }
        }     
    }
    public void SaveData()
    {
        string json = JsonConvert.SerializeObject(students, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }
    public void LoadData()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            students = JsonConvert.DeserializeObject<List<Student>>(json) ?? new List<Student>();
        }
        else
        {
            students = new List<Student>();
        }
    }

    static void Main(string[] args)
    {
        Program program = new Program();
        program.LoadData();


        while (true)
        {
           
            Console.WriteLine("1.ADD DATA");
            Console.WriteLine("2.SEE SAVE DATA");
            Console.WriteLine("3.SAVE AND EXIT ");
            program.LoadData();
            
            Console.WriteLine("\n");
            Console.Write("Make a Choice: ");
            string choice = Console.ReadLine();
           



            switch (choice)
            {
                case "1":
                    program.AddData();
                    Console.WriteLine("\n");
                    break;

                case "2":
                    program.SeeData();
                    Console.WriteLine("\n");
                    break;

                case "3":
                    program.SaveData();
                    Console.WriteLine("\n");
                    return;

                default:
                    Console.WriteLine("PLEASE CHOOSE WITHIN THE CHOICE : ");
                    break;
            }

        }
    }
}
        
            
    

