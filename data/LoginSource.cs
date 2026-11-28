using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{

    /// <summary>
    /// Loads the login attempts from the JSON file and returns them as a list
    /// </summary>
    public interface LoginSource
    {
        List<LoginAttempt> LoadAttempts();
    }
}
