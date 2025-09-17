using System;

namespace T1;

public class Teacher
{
    private string fullname;
    private string subject;
    private int experiense;
    public Teacher()
    {
        fullname = "";
        subject = "";
        experiense = 0;
    }
    public Teacher(string name, string sub)
    {
        fullname = name;
        subject = sub;
    }
    public Teacher(string name, string sub, int exp)
    {
        fullname = name;
        subject = sub;
        experiense = exp;
    }
    public string Teach()
    {
        return $"{fullname} is teaching {subject}";
    }
    public void SetExperience(int years)
    {
        experiense = years;
    }
    public int GetExper()
    {
        return experiense;
    }
}
