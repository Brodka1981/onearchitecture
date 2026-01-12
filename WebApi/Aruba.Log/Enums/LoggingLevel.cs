using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Log
{
    public enum LoggingLevel : byte
    {
        All = 0,
        /// <summary>
        /// Used for debugging.
        /// </summary>
        Debug = 1,
        /// <summary>
        /// Used for informational purposes.
        /// </summary>
        Info = 2,
        /// <summary>
        /// Flag as a warning.
        /// </summary>
        Warning = 3,
        /// <summary>
        /// Flag as an error.
        /// </summary>
        Error = 4,
        /// <summary>
        /// Flag as fatal.
        /// </summary>
        Fatal = 5
    }
}
