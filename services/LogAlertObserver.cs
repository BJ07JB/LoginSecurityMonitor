using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    /// <summary>
    /// Logs every security alert in the log file
    /// </summary>
    public class LogAlertObserver : IAlertObserver
    {
        private readonly Logger logger = Logger.GetInstance();

        /// <inheritdoc/>
        public void OnAlertRaised(SecurityAlert alert)
        {
            /// This only writes to the file as the system already prints on screen
            logger.Log("ALERT " + alert, false);
        }
    }
}
