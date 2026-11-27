using LoginSecurityMonitor.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<LoginAttempt> loginAttempts = new List<LoginAttempt>();
            loginAttempts.Add(new LoginAttempt(1, "Niki", new DateTime(2026, 10, 2, 6, 8, 43), "192.168.1.31", false));
            loginAttempts.Add(new LoginAttempt(2, "Niki", new DateTime(2026, 10, 2, 6, 10, 43), "192.168.1.31", true));

            foreach (LoginAttempt attempt in loginAttempts)
            {
                Console.WriteLine(attempt);
            }
            Console.ReadLine();
        }
    }
}
