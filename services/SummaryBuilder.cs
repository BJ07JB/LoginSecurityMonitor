using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// Builds totals for each user from a list of login attempts
    /// </summary
    public static class SummaryBuilder
    {
        /// <summary>
        /// Returns one UserSummary per username
        /// </summary>
        public static List<UserSummary> BuildUserSummaries(List<LoginAttempt> attempts)
        {
            if (attempts == null)
            {
                throw new ArgumentNullException(nameof(attempts));
            }

            Dictionary<string, UserSummary> summaries = new Dictionary<string, UserSummary>(StringComparer.OrdinalIgnoreCase);
            foreach (LoginAttempt attempt in attempts)
            {
                UserSummary summary;
                if (!summaries.TryGetValue(attempt.Username, out summary))
                {
                    summary = new UserSummary(attempt.Username);
                    summaries[attempt.Username] = summary;
                }

                summary.TotalAttempts++;
                if (!attempt.Success)
                {
                    summary.FailedAttempts++;
                }
            }

            return new List<UserSummary>(summaries.Values);
        }
    }
}
