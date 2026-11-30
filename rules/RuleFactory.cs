using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// A Rule Factory which creates security rules from a type name
    /// This removes the need for the caller to know concrete classes
    /// </summary>
    public static class RuleFactory
    {
        /// <summary>
        /// Creates a rule
        /// </summary>
        /// <param name="type">The name of the rule</param>
        /// <returns>The new security rule</returns>
        /// <exception cref="ArgumentNullException">Thrown if type is null</exception>
        /// <exception cref="ArgumentException">Thrown if type is not one of the valid rules named</exception>
        public static ISecurityRule CreateRule(string type)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            switch (type.Trim().ToLower())
            {
                case "failed":
                    return new RepeatedFailureRule();
                case "success_after_fail":
                    return new SuccessAfterFailureRule();
                case "high_ip_volume":
                    return new HighVolumeIPRule();
                default:
                    throw new ArgumentException($"Unknown rule type '{type}'.", nameof(type));
            }
        }
    }
}
