using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// Search methods for login attempts
    /// </summary>
    public static class SearchService
    {
        /// <summary>
        /// Linear search: Checks every attempt and return those who match
        /// </summary>
        /// <returns>Returns everyone who's username matches</returns>
        public static List<LoginAttempt> SearchByUsername(List<LoginAttempt> attempts, string username)
        {
            CheckArguments(attempts, username);

            List<LoginAttempt> results = new List<LoginAttempt>();
            foreach (LoginAttempt attempt in attempts)
            {
                if (string.Equals(attempt.Username, username.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(attempt);
                }
            }
            return results;
        }

        /// <summary>
        /// Linear search: Returns every attempt from a given IP address
        /// </summary>
        /// <returns>Return all attempts from an IP address</returns>
        public static List<LoginAttempt> SearchByIP(List<LoginAttempt> attempts, string ipAddress)
        {
            CheckArguments(attempts, ipAddress);

            List<LoginAttempt> results = new List<LoginAttempt>();
            foreach (LoginAttempt attempt in attempts)
            {
                if (attempt.IpAddress == ipAddress.Trim())
                {
                    results.Add(attempt);
                }
            }
            return results;
        }

        /// <summary>
        /// Binary Search: finds the index of one attempt with the given username
        /// List must be already sorted by username
        /// </summary>
        /// <returns>Returns the index of one attempt</returns>
        public static int BinarySearchUsername(List<LoginAttempt> sortedAttempts, string username)
        {
            CheckArguments(sortedAttempts, username);

            int low = 0;
            int high = sortedAttempts.Count - 1;

            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                int comparison = string.Compare(sortedAttempts[mid].Username, username.Trim(), StringComparison.OrdinalIgnoreCase);

                if (comparison == 0)
                {
                    return mid;
                }
                else if (comparison < 0)
                {
                    low = mid + 1; // Target is in the right half
                }
                else
                {
                    high = mid - 1; // Target is in the left half
                }
            }

            return -1;
        }

        /// <summary>
        /// Binary Search: Looks to find a match, looks left and right and collects every attempt by that user
        /// </summary>
        public static List<LoginAttempt> FindAllByUsernameSorted(List<LoginAttempt> sortedAttempts, string username)
        {
            List<LoginAttempt> results = new List<LoginAttempt>();
            int index = BinarySearchUsername(sortedAttempts, username);
            if (index == -1)
            {
                return results;
            }

            string target = username.Trim();
            int start = index;
            while (start > 0 && string.Equals(sortedAttempts[start - 1].Username, target, StringComparison.OrdinalIgnoreCase))
            {
                start--;
            }

            int end = index;
            while (end < sortedAttempts.Count - 1 && string.Equals(sortedAttempts[end + 1].Username, target, StringComparison.OrdinalIgnoreCase))
            {
                end++;
            }

            for (int i = start; i <= end; i++)
            {
                results.Add(sortedAttempts[i]);
            }
            return results;
        }

        private static void CheckArguments(List<LoginAttempt> attempts, string term)
        {
            if (attempts == null)
            {
                throw new ArgumentNullException(nameof(attempts));
            }
            if (term == null)
            {
                throw new ArgumentNullException(nameof(term));
            }
        }
    }
}
