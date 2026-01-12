using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterSetBoxStorageDisposed : OperationBase<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter>>
    {
        private readonly TECHNO_SERV_ModelInterface _technoServModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        private readonly DbContextTransaction _currentTransaction;

        public OPMyDatacenterSetBoxStorageDisposed(DTO.MyDatacenterBoxStorageSetServiceDisposedParameter parameter,
                                            TECHNO_SERV_ModelInterface technoServModelInterface,
                                            TECHNO_SERV_ReadModelInterface technoServReadModelInterface,
                                            DbContextTransaction currentTransaction = null) : base(parameter)
        {
            _technoServModelInterface = technoServModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;
            _currentTransaction = currentTransaction;
        }

        public override bool CanReverse
        {
            get
            {
                return true;
            }
        }

        public override bool CanRetry
        {
            get
            {
                return true;
            }
        }

        public override void Reverse()
        {
            if (_currentTransaction != null)
            {
                try
                {
                    _currentTransaction.Rollback();
                }
                catch
                {
                    //here if step OPSetInvoiceData fails but transaction already commited
                }
                _currentTransaction.Dispose();
            }

        }

        public override void Run()
        {
            try
            {
                //Messa offline su technorail
                
                _technoServModelInterface.DeleteServerDedicatiBoxStorage(Parameter.ServiceID);

                //Accodamento su provisioning
                _technoServModelInterface.EnqueueMyDatacenterBoxStorageProvisioningRequest(Parameter.ServiceID, null, DTO.Enums.DedicatedServerBoxStorageProvisioningType.ForceDeletionRequest);

                //Alla fine chiudere transaction:
                if (_currentTransaction != null)
                {
                    _currentTransaction.Commit();
                    _currentTransaction.Dispose();
                }

                try
                {


                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DEPROVISIONING, ex);
            }
        }
    }
}
