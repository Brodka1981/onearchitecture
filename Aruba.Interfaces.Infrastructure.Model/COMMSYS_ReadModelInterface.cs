using Aruba.Business.Infrastructure.Model.ReadModel.Operator;
using Aruba.Infrastructure.DAL;
using Aruba.Interfaces.Common;
using System.Linq;
using System.Collections.Generic;

namespace Aruba.Interfaces.Infrastructure.Model
{
    public class COMMSYS_ReadModelInterface : InfrastructureModelInterfaceBase
    {
        ArubaCommSysReadDAL dalCommSys = new ArubaCommSysReadDAL();

        public COMMSYS_ReadModelInterface(UserContext userContext)
                : base(userContext)
        { }

        protected void SetDal(ArubaCommSysReadDAL dal)
        {
            dalCommSys = dal;
        }

        public List<OperatorSubject> GetOperatorSubjects()
        {
            return RemapInfrastructureSqlException(() =>
            {
                var subjects = dalCommSys.Context.Infrastructure_GetOperatorSubjects()
                    .Select(s => new OperatorSubject
                    {
                        SubjectId = s.SubjectId,
                        SubjectCode = s.SubjectCode
                    }).ToList();

                return subjects;
            });
        }
    }
}
