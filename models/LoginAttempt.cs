using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// This shows a login attempt taken from the login data file
    /// </summary>
    public class  LoginAttempt : IComparable<LoginAttempt>
    {
        /// <summary>
        /// The ID of each login attempt
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The username that they have tried in the login attempt
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// The timestamp of the login attempt
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// The IPv4 address of the login attempt
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// States if the login attempt was successful or not
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// This is an empty constructor so that the JsonSerialiser can create an instance of this class
        /// and fill in the properties with the data from the JSON file
        /// </summary>
        public LoginAttempt() { }

        /// <summary>
        /// Creates a new login attempt with the given parameters
        /// </summary>
        /// <param name="id">Unique identifier for each attempt</param>
        /// <param name="username">The username they attempted to log in with</param>
        /// <param name="timestamp">The time of the attempt</param>
        /// <param name="ipAddress">The IPv4 address of the attempt</param>
        /// <param name="success">Whether or not the attempt was successful</param>
        public LoginAttempt(int id, string username, DateTime timestamp, string ipAddress, bool success)
        {
            Id = id;
            Username = username;
            Timestamp = timestamp;
            IpAddress = ipAddress;
            Success = success;
        }

        /// <summary>
        /// Returns the attempt as a string in the format: "#ID Timestamp Username IPAddress Success/Failed"
        /// </summary>
        /// <returns>Returns the attempt as one formatted line</returns>
        public override string ToString()
        {
            string result = Success ? "Success" : "Failed";
            return $"#{Id,-4} {Timestamp:dd/MM/yyyy HH:mm:ss} {Username,-10} {IpAddress,-15} {result}";
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                throw new InvalidLoginException("Username is missing.", Id, "Username");
            }

            if (Timestamp == default(DateTime))
            {
                throw new InvalidLoginException("Timestamp is missing.", Id, "Timestamp");
            }

            if (!InputValidator.IsValidIP(IpAddress))
            {
                throw new InvalidLoginException($"IP Address '{IpAddress}' is not a valid IPv4 address", Id, "IpAddress");
            }
        }

        /// <summary>
        /// Compares the attempts by usernames
        /// </summary>
        public int CompareTo(LoginAttempt other)
        {
            if (other == null)
            {
                return 1;
            }
            return string.Compare(Username, other.Username, StringComparison.OrdinalIgnoreCase);
        }
    }
}
