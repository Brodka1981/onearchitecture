using System;
using System.ServiceModel;

namespace Aruba.ServiceReferences
{
    public interface IClientProxy_Factory<TChannel> 
        where TChannel : ICommunicationObject
    {
        IClientProxy<TChannel> Create(Uri endpointAddress_Uri);          
    }

    public class ClientProxy_Factory<TChannel> : IClientProxy_Factory<TChannel>
        where TChannel : ICommunicationObject
    {
        private readonly Lazy<ChannelFactory<TChannel>> channelFactory_Lazy;

        internal ClientProxy_Factory(string endPointConfigurationName = null)
        {
            this.channelFactory_Lazy = new Lazy<ChannelFactory<TChannel>>(() =>
            {
                return new ChannelFactory<TChannel>(endPointConfigurationName ?? "*");
            });
        }

        public virtual IClientProxy<TChannel> Create(Uri endpointAddress_Uri)
        {
            return new CBA_ClientProxy<TChannel>(this.channelFactory_Lazy.Value.CreateChannel(new EndpointAddress(endpointAddress_Uri)));                
        }
    }

}
