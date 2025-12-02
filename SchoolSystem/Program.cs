using System.Linq.Expressions;
using System.Numerics;

namespace SchoolSystem
{
    internal class Program
    {
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {

            //1. Students ( Add student, view).

            //2. Quiz (questions MCQ >> correct, incorrect + score).

            //3- Exit.

            while (true)
            {

                Console.WriteLine("Welcome to the School Management System");
                Console.WriteLine("================================================");

                Console.WriteLine("1. Students");
                Console.WriteLine("2. Quiz");
                Console.WriteLine("3. Exit");

                string userInput = Console.ReadLine();

                int choice = Convert.ToInt32(userInput);

                switch (choice)
                {
                    case 1:
                        //Students
                        StuDents();
                        break;
                    case 2:
                        Quiz();
                        //Quiz
                        break;
                    case 3:
                        //Exit
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;

                }
            }
        }

        static void StuDents()
        {
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View Students");
            Console.WriteLine("3.Back");

            Console.WriteLine("Choose: ");

            string choice = Console.ReadLine();
            Console.Clear();

            switch (choice)
            {
                case "1":
                    //Add student
                    AddStudent();
                    break;
                case "2":
                    //view student
                    ViewStudents();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid choice! Enter to try again.");
                    Console.ReadLine();
                    break;


            }

        }

        static void AddStudent()
        {
            Console.WriteLine("Enter name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter phone: ");
            string phone = Console.ReadLine();

            Console.WriteLine("Enter ID: ");
            string id = Console.ReadLine();

            students.Add(new Student(name, phone, id));


            Console.WriteLine("Student added successfully!");
        }

        static void ViewStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students added yet.");
                return;
            }

            Console.WriteLine("Students List:");
            Console.WriteLine("======================");

            foreach (var s in students)
            {
                Console.WriteLine($"Name: {s.Name}, Phone: {s.Phone}, ID: {s.ID}");
            }
        }

        static private void Quiz()
        {
            string[] questions = new string[3]
            {
                 "1. What is Samira Moussa's nationality ?",
                 "2. Which animal is called the king of the jungle ?",
                 "3. Where are the pyramids located ?"
            };

            string[,] choices = new string[,]
            {
                 {"A) Egyptian", "B) Syrian", "C) Moroccan"},
                 {"A) Lion", "B) Tiger", "C) Elephant"},
                 {"A) Luxor", "B) Giza",  "C) Aswan"}
            };

            string[] correctAnswers = { "A", "A", "B" };

            int score = 0;

            Console.WriteLine("Quiz Started!");
            Console.WriteLine("=========================");

            for (int i = 0; i < questions.Length; i++)
            {
                Console.WriteLine(questions[i]);
                Console.WriteLine(choices[i, 0]);
                Console.WriteLine(choices[i, 1]);
                Console.WriteLine(choices[i, 2]);


                Console.Write("Your answer: ");
                string answer = Console.ReadLine().Trim().ToUpper();


                if (answer == correctAnswers[i])
                {
                    Console.WriteLine("Correct!");
                    score++;
                }
                else
                {
                    Console.WriteLine($"Incorrect! Correct answer: {correctAnswers[i]}");
                }

                Console.WriteLine("----------------------------------");
            }

            Console.WriteLine($"Quiz completed! Your score is: {score} / {questions.Length}");


        }


        class Student

        {
            public string Name;
            public string Phone;
            public string ID;

            public Student(string name, string phone, string id)
            {
                Name = name;
                Phone = phone;
                ID = id;

            }
        }

    }

}



