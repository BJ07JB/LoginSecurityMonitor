using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{

    /// <summary>
    /// Helper method to check values and reading valid input from the user
    /// </summary>
    public static class InputValidator
    {

        /// <summary>
        /// Checks whether the string is a valid IPv4 address. It needs four parts that are separated by a dot, each a whole number from 0 to 255
        /// </summary>
        /// <param name="ip">The IP address to check</param>
        /// <returns>True if the address is valid, otherwise it will return false</returns>
        public static bool IsValidIP(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip))
            {
                return false;
            }

            string[] parts = ip.Trim().Split('.');
            if (parts.Length != 4)
            {
                return false;
            }

            foreach (string part in parts)
            {
                if (part.Length == 0 || part.Length > 3)
                {
                    return false;
                }

                foreach (char c in part)
                {
                    if (c < '0' || c > '9')
                    {
                        return false;
                    }
                }

                int value = int.Parse(part);
                if (value > 255)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
