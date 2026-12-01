using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// Builds the security report text and saves it to a file
    /// </summary>
    public class ReportGenerator
    {
        /// <summary>
        /// Builds a report with summary totals and every alert with the reason each one was flagged
        /// </summary>
        public string BuildReport(List<LoginAttempt> attempts, List<SecurityAlert> alerts)
        {
            if (attempts == null)
            {
                throw new ArgumentNullException(nameof(attempts));
            }
            if (alerts == null)
            {
                throw new ArgumentNullException(nameof(alerts));
            }

            int successes = 0;
            int failures = 0;
            HashSet<string> users = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> ipAddresses = new HashSet<string>();

            foreach (LoginAttempt attempt in attempts)
            {
                if (attempt.Success)
                {
                    successes++;
                }
                else
                {
                    failures++;
                }
                users.Add(attempt.Username);
                ipAddresses.Add(attempt.IpAddress);
            }

            StringBuilder report = new StringBuilder();
            report.AppendLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            report.AppendLine("             Login Security Report           ");
            report.AppendLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            report.AppendLine($"Generated: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            report.AppendLine();
            report.AppendLine("~~~ Summary ~~~");
            report.AppendLine($"Total Login Attempts: {attempts.Count}");
            report.AppendLine($"Successful:           {successes}");
            report.AppendLine($"Failed:               {failures}");
            report.AppendLine($"Unique Users:         {users.Count}");
            report.AppendLine($"Unique IP Addresses:  {ipAddresses.Count}");
            report.AppendLine($"Security Alerts:      {alerts.Count}");
            report.AppendLine();

            if (alerts.Count == 0)
            {
                report.AppendLine("No Suspicious activity was found.");
                return report.ToString();
            }

            /// Collect rule names in the order they first appear
            List<string> ruleNames = new List<string>();
            foreach (SecurityAlert alert in alerts)
            {
                if (!ruleNames.Contains(alert.RuleName))
                {
                    ruleNames.Add(alert.RuleName);
                }
            }

            /// One section per rule
            foreach (string ruleName in ruleNames)
            {
                report.AppendLine($"~~~ {ruleName} ~~~");
                foreach (SecurityAlert alert in alerts)
                {
                    if (alert.RuleName == ruleName)
                    {
                        report.AppendLine($"   [{alert.Level}] {alert.Subject}");
                        report.AppendLine($"   Reason: {alert.Reason}");
                    }
                }
                report.AppendLine();
            }

            return report.ToString();
        }

        /// <summary>
        /// Saves the report to a text file which replaces any previous report
        /// </summary>
        public void SaveReport(string reportText, string filePath)
        {
            File.WriteAllText(filePath, reportText);
        }
    }
}
