using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// This rule will flag a successful login that comes after three or more failed login attempts made by the same user.
    /// </summary>
    public class SuccessAfterFailureRule : SecurityRule
    {
        private readonly int threshold;

        /// <summary>
        /// This creates the rule, the default value is 3 attempts before a successful login is flagged
        /// </summary>
        /// <param name="threshold">The minimum number required to flag a successful login attempt as suspicious</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the threshold amount is less than 1</exception>
        public SuccessAfterFailureRule(int threshold = 3) : base("Success after failed logins", $"Flags a successful login that follows {threshold} or more consecutive failed attempts.")
        {
            if (threshold < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(threshold), "Threshold must be atleast 1.");
            }
            this.threshold = threshold;
        }

        ///<inheritdoc/>
        public override List<SecurityAlert> Evaluate(List<LoginAttempt> attempts)
        {
            CheckNotNull(attempts);

            /// Group the attempts by username
            Dictionary<string, List<LoginAttempt>> attemptsByUser = new Dictionary<string, List<LoginAttempt>>(StringComparer.OrdinalIgnoreCase);
            foreach (LoginAttempt attempt in attempts)
            {
                if (!attemptsByUser.ContainsKey(attempt.Username))
                {
                    attemptsByUser[attempt.Username] = new List<LoginAttempt>();
                }
                attemptsByUser[attempt.Username].Add(attempt);
            }

            List<SecurityAlert> alerts = new List<SecurityAlert>();
            foreach (KeyValuePair<string, List<LoginAttempt>> entry in  attemptsByUser)
            {
                List<LoginAttempt> userAttempts = entry.Value;

                /// Sorts each user's attempts by time to ensure the failed attempts were made consecutively
                Sorter.InsertionSort(userAttempts, (x,y) => x.Timestamp.CompareTo(y.Timestamp));

                int consecutiveFailures = 0;
                foreach (LoginAttempt attempt in userAttempts)
                {
                    if (!attempt.Success)
                    {
                        consecutiveFailures++;
                    }
                    else
                    {
                        if (consecutiveFailures >= threshold)
                        {
                            string reason = $"Successful login at {attempt.Timestamp:dd:MM:yyyy HH:mm:ss} from {attempt.IpAddress}" +
                                $" came after {consecutiveFailures} failed attempts. Password might have been guessed.";
                            alerts.Add(new SecurityAlert(Name, entry.Key, reason, AlertLevel.High, consecutiveFailures + 1));
                        }
                        consecutiveFailures = 0;
                    }
                }
            }
            return alerts;
        }
    }
}
