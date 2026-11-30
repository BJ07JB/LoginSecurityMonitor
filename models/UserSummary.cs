using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// All the total for one user
    /// </summary>
    public class UserSummary
    {
        /// <summary>
        /// The username
        /// </summary>
        public string Username { get; }

        /// <summary>
        /// All attempts made by the user
        /// </summary>
        public int TotalAttempts { get; set; }

        /// <summary>
        /// All the failed attempts by the user
        /// </summary>
        public int FailedAttempts { get; set; }

        /// <summary>
        /// Creates an empty summary for the user
        /// </summary>
        public UserSummary(string username)
        {
            Username = username;
        }

        /// <summary>
        /// Returhs the summary as one line
        /// </summary
        public override string ToString()
        {
            return $"{Username,-10} {TotalAttempts,6} {FailedAttempts,8}";
        }
    }
}
