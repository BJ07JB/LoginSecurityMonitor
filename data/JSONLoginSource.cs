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
    /// Also reports file issues with the Login file exception
    /// </summary>
    public class JSONLoginSource : LoginSource
    {
        private readonly string filePath;
        private readonly Logger logger = Logger.GetInstance();

        /// <summary>
        /// Shows how many of the records were skipped as invalid during the load
        /// </summary>
        public int SkippedRecords { get; private set; }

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
        /// Loads and validates the login attempts from the JSON file
        /// </summary>
        /// <returns>Returns the valid login attempts</returns>
        /// <exception cref="LoginFileException">This is thrown if the cannot be read, is missing, is not a valid JSON or has no record</exception>
        public List<LoginAttempt> LoadAttempts()
        {
            SkippedRecords = 0;

            if (!File.Exists(filePath))
            {
                throw new LoginFileException($"The file '{filePath}' wasn't found.", filePath);
            }

            List<LoginAttempt> rawAttempts;
            try
            {
                string json = File.ReadAllText(filePath);
                rawAttempts = JsonSerializer.Deserialize<List<LoginAttempt>>(json);
            }
            catch (JsonException ex)
            {
                throw new LoginFileException($"The file '{filePath}' doesn't have a valid JSON Login. {ex.Message}", filePath, ex);
            }
            catch (IOException ex)
            {
                throw new LoginFileException($"The file '{filePath}' couldn't be read. {ex.Message}", filePath, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new LoginFileException($"No permission to read '{filePath}'.", filePath, ex);
            }

            if (rawAttempts == null || rawAttempts.Count == 0)
            {
                throw new LoginFileException($"The file '{filePath}' doesn't contain any login records.", filePath);
            }

            List<LoginAttempt> validAttempts = new List<LoginAttempt>();
            foreach (LoginAttempt attempt in rawAttempts)
            {
                try
                {
                    if (attempt == null)
                    {
                        throw new InvalidLoginException("The record is empty.", 0, "Record");
                    }
                    attempt.Validate();
                    validAttempts.Add(attempt);
                }
                catch (InvalidLoginException ex)
                {
                    SkippedRecords++;
                    logger.Log($"Skipped record {ex.RecordId}: {ex.Message} (field: {ex.FieldName})");
                }
            }

            return validAttempts;
        }
    }
}
