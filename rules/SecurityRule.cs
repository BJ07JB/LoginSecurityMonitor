using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    public abstract class SecurityRule : ISecurityRule
    {
        ///<inheritdoc/>
        public string Name { get; }

        ///<inheritdoc/>
        public string Description { get; }

        /// <summary>
        /// Called by the subclasses to set the name and description
        /// </summary>
        protected SecurityRule(string name, string description)
        {
            Name = name;
            Description = description;
        }

        ///<inheritdoc/>
        public abstract List<SecurityAlert> Evaluate(List<LoginAttempt> attempts);

        /// <summary>
        /// Thrown if the list is null
        /// </summary>
        protected static void CheckNotNull(List<LoginAttempt> attempts)
        {
            if (attempts == null)
            {
                throw new ArgumentNullException(nameof(attempts));
            }
        }
    }
}
