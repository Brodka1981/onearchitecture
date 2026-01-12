using Aruba.Interfaces.PAT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.PAT
{
    public interface IPATClient
    {
        bool IsAuthenticated { get; }

        #region Sync

        AuthenticationResult Authenticate();
        bool UnAuthenticate();
        Ticket AddProactiveTicket(ProactiveTicketInfo info);

        #endregion

        #region Async

        Task<AuthenticationResult> AuthenticateAsync();
        Task<bool> UnAuthenticateAsync();
        Task<Ticket> AddProactiveTicketAsync(ProactiveTicketInfo info);

        #endregion

    }
}
