using System;

class Student
{
    public string name = "Rolex";
    public int age = 20;
    public DateTime dateOfBirth = new DateTime(2006, 5, 15);
    public string email = "rolex@gmail.com";
    public string address = "123 Main Street, C colony, Canada";

    public void DisplayBio()
    {
        Console.WriteLine("Student Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Date of Birth: " + dateOfBirth.ToShortDateString());
        Console.WriteLine("Email: " + email);
        Console.WriteLine("Address: " + address);
    }
}
