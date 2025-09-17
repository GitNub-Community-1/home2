using T1;

string a = Console.ReadLine();
string b = Console.ReadLine();
int c = int.Parse(Console.ReadLine());
Teacher teacher = new Teacher(a, b, c);
System.Console.WriteLine(teacher.Teach());
teacher.SetExperience(2);
System.Console.WriteLine(teacher.Teach());
