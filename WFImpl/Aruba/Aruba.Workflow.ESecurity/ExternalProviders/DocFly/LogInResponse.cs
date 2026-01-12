using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly
{
    public class LogInResponse
    {
        public UserData data { get; set; }
        public string   status { get; set; }
        public string   message { get; set; }
    }

    public class UserData
    {
        public AuthInfo     data { get; set; }
        public User         user { get; set; }
        public string       homeNodeRef { get; set; }
        public int          totArchive { get; set; }
        public int          totUsers { get; set; }
        public long         diskSpaceUsed { get; set; }
        public bool         toReset { get; set; }
        public bool         hasPlugins { get; set; }
        public string       ip { get; set; }
        public long         timestamp { get; set; }
        public bool         changePassword { get; set; }
        public string[]     nodeTickets { get; set; }
        public bool         superuser { get; set; }
        public bool         master { get; set; }
        public object[]     arcTypes { get; set; }
        public string       humanDiskSpaceUsed { get; set; }
        public string       token { get; set; }
    }

    public class AuthInfo
    {
        public string       ticket { get; set; }
        public bool         impersonating { get; set; }
    }

    public class User
    {
        public string       userName { get; set; }
        public bool         disableAccount { get; set; }
        //public bool         enabled { get; set; } //From API version 2.5 this field will be a string. Commented to resolve misalignment between DEV and PROD.
        public bool         toReset { get; set; }
        public string       expiration { get; set; }
        public long          diskSpace { get; set; }
        public int          subUsersNumber { get; set; }
        public int          subUsersLimit { get; set; }
        public int          ownerFoldersNumber { get; set; }
        public int          ownerFoldersCreated { get; set; }
        public int          subClassesNumber { get; set; }
        public int          subClassesLimit { get; set; }
        public int          autoUpgrade { get; set; }
        public long          diskUsed { get; set; }
        public string       ownerName { get; set; }
        public string       gruppo { get; set; }
        public RegisteredOffice   sedeLegale { get; set; }
        public bool         hasPlugins { get; set; }
        public bool         pubblicaAmministrazione { get; set; }
        public object[]     arcTypes { get; set; }
        public int          statoUtente { get; set; }
        public bool         inizializzaArchivio { get; set; }
        public bool         inviaEmailCredenziali { get; set; }
    }

    public class RegisteredOffice
    {
    }
}
