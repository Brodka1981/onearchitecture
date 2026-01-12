using System;

namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    internal sealed class ViewModelCreationException : Exception
    {
        public ViewModelCreationException(string msg) : base(msg)
        { }
    }
}
