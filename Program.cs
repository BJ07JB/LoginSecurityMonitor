using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// This is the entry point for the main menu of the Login Security Monitoring system
    /// </summary>
    internal class Program
    {
        private static readonly string DefaultFile = Path.Combine("Data", "logins.json");
        private const string ReportFile = "report.txt";

        private static readonly Logger logger = Logger.GetInstance();
        private static List<LoginAttempt> attempts = new List<LoginAttempt>();
        private static List<SecurityAlert> alerts = new List<SecurityAlert>();
        private static bool analysisRun = false;

        static void Main(string[] args)
        {
            logger.Log("System Started.");

            bool running = true;
            while (running)
            {
                ShowMenu();
                int choice = InputValidator.MenuChoice("Please enter your choice (1 - 6) : ", 1, 6);
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        LoadData();
                        break;
                    case 2:
                        if (HasData()) AnalyseData();
                        break;
                    case 3:
                        if (HasData()) SearchData();
                        break;
                    case 4:
                        if (HasData()) SortData();
                        break;
                    case 5:
                        if (HasData()) ViewReport();
                        break;
                    case 6:
                        running = false;
                        break;
                }
            }

            logger.Log("System Closed.");
        }

        /// <summary>
        /// This will print the main menu
        /// </summary>
        private static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("~~~ Login Security Monitor ~~~");
            Console.WriteLine("1) Load login data");
            Console.WriteLine("2) Analyse login activity");
            Console.WriteLine("3) Search login attempts");
            Console.WriteLine("4) Sort login data");
            Console.WriteLine("5) View security report");
            Console.WriteLine("6) Exit");
        }

        /// <summary>
        /// This asks for the file path of the data they wish to load, and shows it
        /// Also keeps the previously loaded data if loading a new one fails
        /// </summary>
        private static void LoadData()
        {
            Console.WriteLine($"Enter the path of the login file (press enter for {DefaultFile}): ");
            string path = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(path))
            {
                path = DefaultFile;
            }
            path = path.Trim().Trim('"');

            JSONLoginSource source = new JSONLoginSource(path);
            try
            {
                List<LoginAttempt> loaded = source.LoadAttempts();
                if (loaded.Count == 0)
                {
                    logger.LogError($"No valid login receords were found in '{path}'.");
                    return;
                }

                attempts = loaded;
                alerts = new List<SecurityAlert>();
                analysisRun = false;
                logger.Log($"Loaded {attempts.Count} login attempt(s) from '{path}'. {source.SkippedRecords} invalid record(s) skipped.");
                PrintAttempts(attempts);
            }
            catch (LoginFileException ex)
            {
                logger.LogError(ex.Message);
                Console.WriteLine("The data coudln't be loaded. Any previously loaded data has been kept.");
            }
        }

        /// <summary>
        /// Checks whether the user has loaded login data, returns false and tells the user to do so if they haven't
        /// </summary>
        /// <returns>Returns true if data is loaded, false if it hasn't</returns>
        private static bool HasData()
        {
            if (attempts.Count > 0)
            {
                return true;
            }
            Console.WriteLine("No login data has been loaded. Please choose option 1 first.");
            return false;
        }

        /// <summary>
        /// prints a list of attempts
        /// </summary>
        private static void PrintAttempts(List<LoginAttempt> list)
        {
            Console.WriteLine($"{"Id",5} {"Date/Time",-20} {"Username",-10} {"IP address",-15} Result");
            Console.WriteLine(new string('-', 62));
            foreach (LoginAttempt attempt in list)
            {
                Console.WriteLine(attempt);
            }
            Console.WriteLine($"({list.Count} record(s))");
        }

        private static void AnalyseData()
        {
            SecurityAnalyser analyser = new SecurityAnalyser();
            analyser.AddRule(RuleFactory.CreateRule("failed"));
            analyser.AddRule(RuleFactory.CreateRule("success_after_fail"));
            analyser.AddRule(RuleFactory.CreateRule("high_IP_volume"));
            analyser.Register(new LogAlertObserver());

            alerts = analyser.Analyse(attempts);
            analysisRun = true;
            logger.Log($"Analysis complete: {alerts.Count} alert(s) raised.");

            if (alerts.Count == 0)
            {
                Console.WriteLine("No suspicious activity was found.");
                return;
            }

            foreach (SecurityAlert alert in alerts)
            {
                Console.WriteLine(alert);
            }
        }

        private static void SortData()
        {
            Console.WriteLine("Sort by:");
            Console.WriteLine("1) Username (A-Z)");
            Console.WriteLine("2) Date/Time (Oldest first)");
            Console.WriteLine("3) Number of failed attempts (most first)");
            Console.WriteLine("4) Back");
            int choice = InputValidator.MenuChoice("Enter your choice (1-4): ", 1, 4);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    List<LoginAttempt> byUsername = new List<LoginAttempt>(attempts);
                    Sorter.BubbleSort(byUsername);
                    PrintAttempts(byUsername);
                    logger.Log("Login data sorted by username.");
                    break;

                case 2:
                    List<LoginAttempt> byDate = new List<LoginAttempt>(attempts);
                    Sorter.InsertionSort(byDate, (x,y) => x.Timestamp.CompareTo(y.Timestamp));
                    PrintAttempts(byDate);
                    logger.Log("Login data sorted by date/time.");
                    break;

                case 3:
                    List<UserSummary> summaries = SummaryBuilder.BuildUserSummaries(attempts);
                    Sorter.InsertionSort(summaries, (x, y) =>
                    {
                        int result = y.FailedAttempts.CompareTo(x.FailedAttempts);
                        if (result != 0)
                        {
                            return result;
                        }
                        return string.Compare(x.Username, y.Username, StringComparison.OrdinalIgnoreCase);
                    });

                    Console.WriteLine($"{"Username",-10} {"Total",6} {"Failed",8}");
                    Console.WriteLine(new string('-', 26));
                    foreach (UserSummary summary in summaries)
                    {
                        Console.WriteLine(summary);
                    }
                    logger.Log("Users sorted by number of failed attempts.");
                    break;

                case 4:
                    return;
            }
        }

        /// <summary>
        /// Lets the user search by username (Binary Search) or IP Address (Linear Search)
        /// </summary>
        private static void SearchData()
        {
            Console.WriteLine("Search by:");
            Console.WriteLine("1) Username");
            Console.WriteLine("2) IP address");
            Console.WriteLine("3) Back");

            int choice = InputValidator.MenuChoice("Enter your choice (1-3): ", 1, 3);

            List<LoginAttempt> results;
            string term;
            if (choice == 1)
            {
                term = InputValidator.NotEmpty("Enter Username: ");
                List<LoginAttempt> sorted = new List<LoginAttempt>(attempts);
                Sorter.BubbleSort(sorted);
                results = SearchService.FindAllByUsernameSorted(sorted, term);
            }
            else if (choice == 2)
            {
                term = InputValidator.NotEmpty("Enter IP Address: ");
                if (!InputValidator.IsValidIP(term))
                {
                    Console.WriteLine($"'{term}' is not a valid IPv4 address (Example: 192.168.1.20).");
                    return;
                }
                results = SearchService.SearchByIP(attempts, term);
            }
            else
            {
                return;
            }
            // Shows the results in time order
            Sorter.InsertionSort(results, (x,y) => x.Timestamp.CompareTo(y.Timestamp));

            Console.WriteLine();
            logger.Log($"Search for '{term}' returned {results.Count} result(s).");
            if (results.Count == 0)
            {
                Console.WriteLine($"No login attempts were found for '{term}'.");
            }
            else
            {
                PrintAttempts(results);
            }
        }

        /// <summary>
        /// Shows the security report and saves it to report.txt
        /// </summary>
        private static void ViewReport()
        {
            if (!analysisRun)
            {
                Console.WriteLine("Analysis has not been run on this data yet. Running now...");
                AnalyseData();
                Console.WriteLine();
            }

            ReportGenerator generator = new ReportGenerator();
            string report = generator.BuildReport(attempts, alerts);
            Console.WriteLine(report);

            try
            {
                generator.SaveReport(report, ReportFile);
                logger.Log($"Security report saved to '{ReportFile}'.");
            }
            catch (IOException ex)
            {
                logger.LogError("The report could not be saved." + ex.Message);
            } 
            catch (UnauthorizedAccessException ex)
            {
                logger.LogError("No permission to save the report." + ex.Message);
            }
        }
    }
}
