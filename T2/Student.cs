using System;

namespace T2;

public class Student
{
    private string fullname;
    private int age;
    private int grade;
    public Student()
    {
        fullname = "";
        age = 0;
        grade = 0;
    }
    public Student(string name, int age)
    {
        fullname = name;
        this.age = age;
    }
    public Student(string name, int age, int grade)
    {
        fullname = name;
        this.age = age;
        this.grade = grade;
    }
    public void Study()
    {
        System.Console.WriteLine($"{fullname} is studing");
    }
    public void SetGrade(int grd)
    {
        grade = grd;
    }
    public int GetGrade()
    {
        return grade;
    }
}
