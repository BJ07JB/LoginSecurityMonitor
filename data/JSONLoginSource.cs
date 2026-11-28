using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace LoginSecurityMonitor
{

    /// <summary>
    /// This loads the login attempts from the JSON files
    /// </summary>
    public class JSONLoginSource : LoginSource
    {
        private readonly string filePath;

        /// <summary>
        /// Creates a data source for the JSON file
        /// </summary>
        /// <param name="filePath">The path to the JSON file</param>
        /// <exception cref="ArgumentException">This is thrown if the filePath is empty</exception>
        public JSONLoginSource(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("FilePath cannot be empty or whitespace.", nameof(filePath));
            }
            this.filePath = filePath;
        }

        /// <summary>
        /// This reads the file and converts it to a list of LoginAttempt objects
        /// </summary>
        /// <returns>Returns attempts</returns>
        public List<LoginAttempt> LoadAttempts()
        {
            string json = File.ReadAllText(filePath);
            List<LoginAttempt> attempts = JsonSerializer.Deserialize<List<LoginAttempt>>(json);
            return attempts;
        }
    }
}
