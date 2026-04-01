using System;

public interface IAccount
{
    bool PasswordChecker(string password);
    void ShowInfo();
}

public class User : IAccount
{
    private static int _idCounter = 0;

    public int Id { get; }
    public string Fullname { get; set; }
    public string Email { get; set; }

    private string _password;

    public string Password
    {
        get { return _password; }
        set
        {
            if (PasswordChecker(value))
            {
                _password = value;
            }
            else
            {
                throw new Exception("Password şərtlərə uyğun deyil!");
            }
        }
    }

    public User(string fullname, string email, string password)
    {
        _idCounter++;
        Id = _idCounter;

        Fullname = fullname;
        Email = email;

        Password = password;
    }

    public bool PasswordChecker(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            return false;

        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;

        foreach (char c in password)
        {
            if (char.IsUpper(c)) hasUpper = true;
            if (char.IsLower(c)) hasLower = true;
            if (char.IsDigit(c)) hasDigit = true;
        }

        return hasUpper && hasLower && hasDigit;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Id: {Id}");
        Console.WriteLine($"Fullname: {Fullname}");
        Console.WriteLine($"Email: {Email}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            User user1 = new User("Ali Veliyev", "ali@gmail.com", "Test1234");
            user1.ShowInfo();

            Console.WriteLine("----------------");

            User user2 = new User("Nigar Memedova", "nigar@gmail.com", "Password1");
            user2.ShowInfo();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}