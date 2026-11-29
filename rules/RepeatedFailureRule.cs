using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// This will flag any login with three or more failed attempts
    /// </summary>
    public class RepeatedFailureRule : SecurityRule
    {
        private readonly int threshold;

        /// <summary>
        /// This creates the rule, the default threshold is 3 dailed attempts
        /// </summary>
        /// <param name="threshold">The number required to flag the user</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the threshold is less than 1</exception>
        public RepeatedFailureRule(int threshold = 3) : base("Repeated failed logins", $"Flags the user with {threshold} or more failed attempts.")
        {
            if (threshold < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(threshold), "Threshold must be atleast 1.");
            }
            this.threshold = threshold;
        }

        /// <inheritdoc/>
        public override List<SecurityAlert> Evaluate(List<LoginAttempt> attempts)
        {
            CheckNotNull(attempts);

            /// Counts failed attempts per every username
            Dictionary<string, int> failures = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (LoginAttempt attempt in attempts)
            {
                if (attempt.Success)
                {
                    continue;
                }

                if (failures.ContainsKey(attempt.Username))
                {
                    failures[attempt.Username]++;
                }
                else
                {
                    failures[attempt.Username] = 1;
                }
            }

            /// Creates an alert for each user that are above or at the threshold
            List<SecurityAlert> alerts = new List<SecurityAlert>();
            foreach(KeyValuePair<string, int> entry in failures)
            {
                if (entry.Value >= threshold)
                {
                    AlertLevel level = entry.Value >= threshold * 2 ? AlertLevel.High : AlertLevel.Medium;
                    string reason = $"{entry.Value} failed login attempts were made for this user (Threshold: {threshold} or more.)";
                    alerts.Add(new SecurityAlert(Name, entry.Key, reason, level, entry.Value));
                }
            }
            return alerts;
        }
    }
}
