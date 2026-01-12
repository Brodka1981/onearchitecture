using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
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
    public class OPMyDatacenterBoxStorageUsedSpaceHistory : OperationBase<DTO.MyDatacenterBoxStorageUsedSpaceHistoryParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageUsedSpaceHistoryParameter>>
    {
        private readonly TECHNO_SERV_ModelInterface _technoServModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;
        //private readonly DbContextTransaction _currentTransaction;

        public OPMyDatacenterBoxStorageUsedSpaceHistory(DTO.MyDatacenterBoxStorageUsedSpaceHistoryParameter parameter) : base(parameter)
        {
            ArubaTechnorailDAL dalTechnorail = new ArubaTechnorailDAL();

            _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext, dalTechnorail);
            _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext, dalTechnorail);

            try
            {
                List<DedicatedServerBoxStorageDataToBeStoricized> recordsToBeStoricized = _technoServReadModelInterface.GetMyDatacenterBoxStorageDataToBeStoricized();
                if(recordsToBeStoricized.Count > 0 )
                {
                    _technoServModelInterface.BeginTransaction();
                    var savingDate = DateTime.Now;
                    foreach (var record in recordsToBeStoricized)
                    {
                        decimal storageUsedSpaceAmountGB = 0;
                        long storageTotalSpaceAmountGB = 0;
                        string apiError = null;
                        //Getting Stats:
                        try
                        {
                            var stats = _technoServReadModelInterface.GetBoxStorageStats(record.BoxStorageName);
                            storageUsedSpaceAmountGB = Convert.ToDecimal(stats.RawTotalUsedSpace / (Math.Pow(1024, 3))); //converting Bytes in GB
                            storageTotalSpaceAmountGB = Convert.ToInt64(stats.RawTotalDiskSpace / (Math.Pow(1024, 3)));

                            //round to 2 decimals:
                            storageUsedSpaceAmountGB = Math.Round(storageUsedSpaceAmountGB, 2, MidpointRounding.AwayFromZero);
                        }
                        catch(Exception ex)
                        {
                            storageUsedSpaceAmountGB = 0;
                            apiError = $"{ex.Message} -- {ex.StackTrace}";
                            if(ex.InnerException != null)
                            {
                                apiError += $"\n  -- INNER EXCEPTION: {ex.InnerException.Message} - {ex.InnerException.StackTrace}";
                            }
                        }
                        
                        var usedSpaceHistory = new DTO.MyDatacenterBoxStorageUsedSpaceHistory()
                        {
                            ArticleID = record.ArticleID,
                            BoxStorageID = record.BoxStorageID,
                            HistoryDate = savingDate,
                            StorageTotalSpaceAmountGB = storageTotalSpaceAmountGB,
                            StorageUsedSpaceAmountGB = storageUsedSpaceAmountGB,
                            UsedSpaceHistoryID = record.UsedSpaceHistoryID,
                            Error = apiError
                        };

                        //Saving to DB:
                        _technoServModelInterface.SaveBoxStorageUsedSpaceHistory(usedSpaceHistory);
                    }

                    _technoServModelInterface.CommitTransaction();
                }

            }
            catch(Exception ex) 
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_USEDSPACE_HISTORY.AddPar(ex.Message), ex);
            }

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
            _technoServModelInterface.RollbackTransaction();
        }

        public override void Run()
        {
            //check
            try
            {

                _technoServModelInterface.BeginTransaction();

                //Alla fine chiudere transaction:
                _technoServModelInterface.CommitTransaction();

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
