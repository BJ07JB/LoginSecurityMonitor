using LoginSecurityMonitor;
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

            LoginAttempt bad = new LoginAttempt(3, "", new DateTime(2026, 6, 4), "192.168.1.31", false);
            try
            {
                bad.Validate();
            }
            catch (InvalidLoginException ex)
            {
                Console.WriteLine($"Record {ex.RecordId} invalid ({ex.FieldName}): {ex.Message}");
            }

            Console.ReadLine();

        }
    }
}
