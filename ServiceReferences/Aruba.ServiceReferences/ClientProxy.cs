using System;
using System.ServiceModel;

namespace Aruba.ServiceReferences
{
    // get ideas from http://www.johandekoning.nl/index.php/2011/06/02/unittesting-with-wcf-client-dependency/

    public interface IClientProxy<TCommunicationObject> : IDisposable
        where TCommunicationObject : ICommunicationObject
    {
        TResult Execute<TResult>(Func<TCommunicationObject, TResult> operation);
    }

    public class CBA_ClientProxy<TCommunicationObject> : IClientProxy<TCommunicationObject>
        where TCommunicationObject : ICommunicationObject
    {
        private readonly TCommunicationObject communicationObject;

        public CBA_ClientProxy(TCommunicationObject communicationObject)
        {
            this.communicationObject = communicationObject;
        }

        public TResult Execute<TResult>(Func<TCommunicationObject, TResult> operation)
        {
            return operation(communicationObject);
        }

        /// <summary>
        /// UseWcfSafeRelease
        /// </summary>
        /// <remarks>
        /// get ideas Autofac 
        /// </remarks>
        public void Dispose()
        {
            ICommunicationObject communicationObject = (ICommunicationObject)((object)this.communicationObject);
            try
            {
                if (communicationObject.State == CommunicationState.Faulted)
                {
                    communicationObject.Abort();
                }
                else
                {
                    communicationObject.Close();
                }
            }
            catch (TimeoutException)
            {
                communicationObject.Abort();
            }
            catch (CommunicationException)
            {
                communicationObject.Abort();
            }
            catch (Exception)
            {
                communicationObject.Abort();
                throw;
            }
        }
    }
}
