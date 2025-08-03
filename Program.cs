using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Th_L.Act._18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] passwords = new string[5];

                Console.WriteLine("Password Strength Checker");

                for (int i = 0; i < passwords.Length; i++)
                {
                    Console.Write($"Enter password #{i + 1}: ");
                    passwords[i] = Console.ReadLine();
                }

                Console.WriteLine("\n Password Evaluation:");

                foreach (string password in passwords)
                {
                    bool hasUpper = false, hasDigit = false, hasSpecial = false;

                    if (password.Length < 8)
                    {
                        Console.WriteLine($"Password: {password} → Invalid (Too short)");
                        continue;
                    }

                    foreach (char c in password)
                    {
                        if (char.IsUpper(c)) hasUpper = true;
                        else if (char.IsDigit(c)) hasDigit = true;
                        else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
                    }

                    if (hasUpper && hasDigit && hasSpecial)
                        Console.WriteLine($"Password: {password} → Strong");
                    else if (hasUpper || hasDigit || hasSpecial)
                        Console.WriteLine($"Password: {password} → Weak");
                    else
                        Console.WriteLine($"Password: {password} → Invalid (No required characters)");
                }
            
        }

    }
}

