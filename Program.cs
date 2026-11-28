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
            Logger logger = Logger.GetInstance();
            logger.Log("System started");

            string[] files = { @"data\logins.json", @"data\logins_invalid_records.json", @"data\logins_malformed.json", @"data\nothing.json" };
            foreach (string file in files)
            {
                JSONLoginSource source = new JSONLoginSource(file);
                try
                {
                    List<LoginAttempt> attempts = source.LoadAttempts();
                    Console.WriteLine($"{file}: loaded {attempts.Count}, skipped {source.SkippedRecords}");
                }
                catch (LoginFileException ex)
                {
                    Console.WriteLine($"{file}: Error {ex.Message}");
                }
            }

            Console.ReadLine();
        }
    }
}
