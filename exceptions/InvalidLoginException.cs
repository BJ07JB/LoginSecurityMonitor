using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// This is thrown when a single login record has a missing or invalid value
    /// </summary>
    public class InvalidLoginException : Exception
    {
        /// <summary>
        /// the ID of the record that has the invalid value
        /// </summary>
        public int RecordId { get; }

        /// <summary>
        /// The name of the field that has the invalid value
        /// </summary>
        public string FieldName { get; }

        /// <summary>
        /// Creates the exception with the given message, record ID, and field name
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception</param>
        /// <param name="recordId">The ID of the record that has the invalid value</param>
        /// <param name="fieldName">The name of the field that has the invalid value</param>
        public InvalidLoginException(string message, int recordId, string fieldName)
            : base(message)
        {
            RecordId = recordId;
            FieldName = fieldName;
        }
    }
}
