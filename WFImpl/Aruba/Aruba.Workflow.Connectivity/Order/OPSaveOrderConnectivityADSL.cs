using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPSaveOrderConnectivityADSL : OperationBase<DTO.ConnectivityOrder, ReadModel.ConnectivityOrderResult, NullWorkflowOperationValidator<DTO.ConnectivityOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveOrderConnectivityADSL(DTO.ConnectivityOrder parameter, TECHNO_COMM_ModelInterface technoCommModelInterface, DELIVERY_ModelInterface deliveryModelInterface) : base(parameter)
        {
        }

        private readonly string _rootCategoryCode = ConfigurationManager.AppSettings["ADSL.CategoryCode"];
        private readonly string _salesAreaName = ConfigurationManager.AppSettings["ADSL.SaleAreaName"];
        private readonly string _tableNameLink = ConfigurationManager.AppSettings["ADSL.TableNameLink"];

        public override void Run()
        {
        }

        public override void Reverse()
        {
        }
    }
}