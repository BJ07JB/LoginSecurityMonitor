using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{

    /// <summary>
    /// This is a security alert which shows up when a piece of suspicious activity was found by a security rule, with the reason it was flagged
    /// </summary>
    public class SecurityAlert
    {
        /// <summary>
        /// The name of the rule that raised the alert
        /// </summary>
        public string RuleName { get; }

        /// <summary>
        /// What exactly got flagged
        /// </summary>
        public string Subject { get; }

        /// <summary>
        /// an explanation of why it got flagged
        /// </summary>
        public string Reason { get; }

        /// <summary>
        /// How serious the alert is
        /// </summary>
        public AlertLevel Level { get; }

        /// <summary>
        /// How many login attempts were made
        /// </summary>
        public int AttemptCount { get; }

        /// <summary>
        /// Creates the alert
        /// </summary>
        /// <param name="ruleName">The name of the rule</param>
        /// <param name="subject">What went wrong</param>
        /// <param name="reason">Why something got flagged</param>
        /// <param name="level">How serious the issue is</param>
        /// <param name="attemptCount">The amount of attempts they made to log in</param>
        public SecurityAlert(string ruleName, string subject, string reason,  AlertLevel level, int attemptCount)
        {
            RuleName = ruleName;
            Subject = subject;
            Reason = reason;
            Level = level;
            AttemptCount = attemptCount;
        }

        /// <summary>
        /// Returns the alert as one line
        /// </summary>
        /// <returns>Return the raised alert</returns>
        public override string ToString()
        {
            return $"[{Level}] {RuleName} - {Subject}: {Reason}";
        }
    }
}
