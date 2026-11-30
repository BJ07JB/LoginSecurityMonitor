using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// Gets told whenever a security alert is raised
    /// </summary>
    public interface IAlertObserver
    {
        /// <summary>
        /// This is called once for each raised alert
        /// </summary>
        void OnAlertRaised(SecurityAlert alert);
    }
}
