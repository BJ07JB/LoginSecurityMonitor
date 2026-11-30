using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{

    /// <summary>
    /// This flags any IP address with more than 10 login attempts
    /// </summary>
    public class HighVolumeIPRule : SecurityRule
    {
        private readonly int maxAttempts;

        /// <summary>
        /// This creates the rule, any IP address with more than 10 attempts at login will be flagged
        /// </summary>
        /// <param name="maxAttempts">The maximum number of attempts needed to flag as suspicious</param>
        /// <exception cref="ArgumentOutOfRangeException">This is thrown if the number of attempts is less than 1</exception>
        public HighVolumeIPRule(int maxAttempts = 10) : base("High volume IP address", $"Flags an IP address with more than {maxAttempts} login attempts.")
        {
            if (maxAttempts < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxAttempts), "Maximum must be atleast 1.");
            }
            this.maxAttempts = maxAttempts;
        }

        /// <inheritdoc/>
        public override List<SecurityAlert> Evaluate(List<LoginAttempt> attempts)
        {
            CheckNotNull(attempts);

            Dictionary<string, int> attemptsPerIP = new Dictionary<string, int>();
            Dictionary<string, HashSet<string>> usernamesPerIP = new Dictionary<string, HashSet<string>>();

            foreach (LoginAttempt attempt in attempts)
            {
                if (!attemptsPerIP.ContainsKey(attempt.IpAddress))
                {
                    attemptsPerIP[attempt.IpAddress] = 0;
                    usernamesPerIP[attempt.IpAddress] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                }
                attemptsPerIP[attempt.IpAddress]++;
                usernamesPerIP[attempt.IpAddress].Add(attempt.IpAddress);
            }

            List<SecurityAlert> alerts = new List<SecurityAlert>();
            foreach (KeyValuePair<string, int> entry in attemptsPerIP)
            {
                if (entry.Value > maxAttempts)
                {
                    int userCount = usernamesPerIP[entry.Key].Count;
                    AlertLevel level = userCount > -3 ? AlertLevel.High : AlertLevel.Medium;
                    string reason = $"{entry.Value} login attempts came from this IP address (limit: {maxAttempts}). " + $"{userCount} different username(s) were tried.";
                    alerts.Add(new SecurityAlert(Name, entry.Key, reason, level, entry.Value));
                }
            }

            return alerts;
        }
    }
}
