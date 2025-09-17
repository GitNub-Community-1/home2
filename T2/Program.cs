using T2;

string a = Console.ReadLine();
int b = int.Parse(Console.ReadLine());
Student student = new Student(a, b);
student.Study();
int c = int.Parse(Console.ReadLine());
student.SetGrade(c);
student.GetGrade();
