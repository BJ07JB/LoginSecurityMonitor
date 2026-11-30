using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// Runs a set of security rules over the login data and collects alerts
    /// </summary>
    public class SecurityAnalyser
    {
        private readonly List<ISecurityRule> rules = new List<ISecurityRule>();
        private readonly List<IAlertObserver> observers = new List<IAlertObserver>();

        /// <summary>
        /// Registers an observer to be told about every alert
        /// </summary>
        /// <param name="observer">The observer to be registered</param>
        /// <exception cref="ArgumentNullException">Thrown if the registered observer is null</exception>
        public void Register(IAlertObserver observer)
        {
            if (observer == null)
            {
                throw new ArgumentNullException(nameof(observer));
            }
            observers.Add(observer);
        }
        /// <summary>
        /// Tells every registered observer about an alert
        /// </summary>
        /// <param name="alert">A raised alert</param>
        private void Notify(SecurityAlert alert)
        {
            foreach (IAlertObserver observer in observers)
            {
                observer.OnAlertRaised(alert);
            }
        }

        /// <summary>
        /// Adds a rule to be run
        /// </summary>
        /// <param name="rule">The security rule it needs to add</param>
        /// <exception cref="ArgumentNullException">Thrown if the security rule is null</exception>
        public void AddRule(ISecurityRule rule)
        {
            if (rule == null)
            {
                throw new ArgumentNullException(nameof(rule));
            }
            rules.Add(rule);
        }

        /// <summary>
        /// Runs every rule and returns all alerts found
        /// </summary>
        /// <param name="attempts">A list of login attempts</param>
        /// <returns>Returns all the alerts that it had found. Returns nothing if no alerts are found</returns>
        /// <exception cref="ArgumentNullException">Thrown if attempts is null</exception>
        public List<SecurityAlert> Analyse(List<LoginAttempt> attempts)
        {
            if (attempts == null)
            {
                throw new ArgumentNullException(nameof(attempts));
            }

            List<SecurityAlert> allAlerts = new List<SecurityAlert>();
            foreach (ISecurityRule rule in rules)
            {
                List<SecurityAlert> ruleAlerts = rule.Evaluate(attempts);
                foreach (SecurityAlert alert in ruleAlerts)
                {
                    allAlerts.Add(alert);
                    Notify(alert);
                }
            }
            return allAlerts;
        }
    }
}
