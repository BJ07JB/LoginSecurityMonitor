using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// A rule that check login attempts and returns any alerts it finds
    /// </summary>
    public interface ISecurityRule
    {
        /// <summary>
        /// Name for the rule
        /// </summary>
        string Name { get; }

        /// <summary>
        /// What the rule checks for
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Checks all the attempts and returns an alert for the issues found
        /// </summary>
        /// <param name="attempts">A list of login attempts that were made</param>
        /// <returns>Returns an alert for each problem it found<returns>
        List<SecurityAlert> Evaluate(List<LoginAttempt> attempts);
    }
}
