using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.AUTH;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;


namespace Aruba.Interfaces.ReadModel
{
    [Obsolete("ASKME is deprecated.")]
    public class ASKME_ReadModelInterface : ModelInterfaceBase
    {

        Askme.AskmeClient client;
        public ASKME_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
            client = new Askme.AskmeClient(ConfigurationManager.AppSettings["Askme.Url"],
                       ConfigurationManager.AppSettings["Askme.Username"],
                       ConfigurationManager.AppSettings["Askme.Password"],
                       ConfigurationManager.AppSettings["Askme.GroupName"],
                       ConfigurationManager.AppSettings["Askme.ProductTypeKey"],
                       ConfigurationManager.AppSettings["Askme.ProductNameKey"],
                       ConfigurationManager.AppSettings["Askme.CacheExpired"],
                       ConfigurationManager.AppSettings["Askme.RequestTimeout"]);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public SupportRequestDetails GetSupportRequest(int idRequest, bool useMatricola = true)
        {
            List<Askme.Models.AskmeRequest> list;
            if (useMatricola)
            {
                list = client.GetRequestFromList(UserContext.UserName, idRequest);
            }
            else
            {
                list = client.GetRequestFromList(null, idRequest);
            }
            if (list == null)
                throw new InvalidOperationException(string.Format("There is no support request for current user {0} idRequest {1}", UserContext.UserName, idRequest.ToString()));

            Askme.Models.AskmeRequest askmeRequest;
            if (useMatricola)
            {
                askmeRequest = client.GetRequest(UserContext.UserName, idRequest);
            }
            else
            {
                askmeRequest = client.GetRequest(null, idRequest);
            }

            if (askmeRequest == null)
                throw new InvalidOperationException(string.Format("There is no support request for current user {0} idRequest {1}", UserContext.UserName, idRequest.ToString()));

            if (UserContext.Provider == AuthProviders.AuthProvider_Cloud && (askmeRequest.ServiceCode != "CLOUD" || askmeRequest.AssetCode != "CLOUD"))
                throw new InvalidOperationException(string.Format("There is no support request for current user {0} idRequest {1}", UserContext.UserName, idRequest.ToString()));

            return MapAskmeRequestDetails(askmeRequest);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public SupportRequestResult GetSupportRequests(string searchValue, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            List<SupportRequest> supportRequests = GetSupportRequests(UserContext.IDAnagraficaTechnorail.Value, UserContext.UserName);

            if (!string.IsNullOrEmpty(searchValue))
            {
                int requestId = 0;
                int.TryParse(searchValue, out requestId);
                supportRequests = supportRequests.Where(s => s.Subject.Contains(searchValue)
                                                        || s.Description.Contains(searchValue)
                                                        || (requestId > 0 && s.RequestId == requestId)
                                                        || (s.ProductName != null && s.ProductName.Contains(searchValue)))
                                                .ToList();

            }

            if (UserContext.Provider == AuthProviders.AuthProvider_Cloud)
            {
                supportRequests = supportRequests.Where(s => s.ServiceCode == "CLOUD" && s.AssetCode == "CLOUD").ToList();
            }

            var sortedRequests = supportRequests.OrderByAndSort(sortBy, sortMode, currentPage, pageSize);

            return new SupportRequestResult
            {
                CurrentPage = currentPage,
                TotRec = supportRequests.Count,
                SupportRequestList = sortedRequests
            };
        }

        [Obsolete("ASKME methods are deprecated.")]
        public SupportRequestResult GetSupportRequestsByParams(string productName, string productType, string assetCode, string serviceCode, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            List<SupportRequest> supportRequests = GetSupportRequests(UserContext.IDAnagraficaTechnorail.Value, UserContext.UserName);

            var query = supportRequests.AsQueryable();
            if (!string.IsNullOrEmpty(productName))
                query = query.Where(s => string.Compare(s.ProductName, productName, StringComparison.InvariantCultureIgnoreCase) == 0);
            if (!string.IsNullOrEmpty(productType))
                query = query.Where(s => string.Compare(s.ProductType, productType, StringComparison.InvariantCultureIgnoreCase) == 0);
            if (!string.IsNullOrEmpty(assetCode))
                query = query.Where(s => string.Compare(s.AssetCode, assetCode, StringComparison.InvariantCultureIgnoreCase) == 0);
            if (!string.IsNullOrEmpty(serviceCode))
                query = query.Where(s => string.Compare(s.ServiceCode, serviceCode, StringComparison.InvariantCultureIgnoreCase) == 0);

            supportRequests = query.ToList();

            if (UserContext.Provider == AuthProviders.AuthProvider_Cloud)
            {
                supportRequests = supportRequests.Where(s => s.ServiceCode == "CLOUD" && s.AssetCode == "CLOUD").ToList();
            }

            var sortedRequests = supportRequests.OrderByAndSort(sortBy, sortMode, currentPage, pageSize);

            return new SupportRequestResult
            {
                CurrentPage = currentPage,
                TotRec = supportRequests.Count,
                SupportRequestList = sortedRequests
            };
        }

        [Obsolete("ASKME methods are deprecated.")]
        public SupportRequestUser GetSupportRequestUser(string login)
        {
            //TODO Giacomo: Sentire Sante perché usava l'usercontext e non il parametro passato
            //Askme.Models.AskmeUser askmeUser = client.GetUserByUserCode(UserContext.UserName);
            Askme.Models.AskmeUser askmeUser = client.GetUserByUserCode(login);
            if (askmeUser == null)
                return null;

            return MapAskmeUser(askmeUser);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public SupportRequestUser GetSupportRequestAdmin(string userCode)
        {
            Askme.Models.AskmeUser askmeUser = client.GetAdminByCode(userCode);
            if (askmeUser == null)
                return null;

            return MapAskmeUser(askmeUser);
        }

        [Obsolete("ASKME methods are deprecated.")]
        public SupportRequestFileContent GetSupportRequestAttachment(int idRequest, int idFile)
        {
            List<Askme.Models.AskmeRequest> list = client.GetRequestFromList(UserContext.UserName, idRequest);
            if (list == null)
                throw new InvalidOperationException("There is no support request for current user");

            Askme.Models.AskmeRequest askmeRequest = client.GetRequest(UserContext.UserName, idRequest);
            if (askmeRequest == null)
                throw new InvalidOperationException("There is no support request for current user");

            if (UserContext.Provider == AuthProviders.AuthProvider_Cloud && (askmeRequest.ServiceCode != "CLOUD" || askmeRequest.AssetCode != "CLOUD"))
                throw new InvalidOperationException("There is no support request for current cloud user");

            var attachment = askmeRequest.Attachments.FirstOrDefault(f => f.FileId == idFile);
            if (attachment == null)
                throw new InvalidOperationException("There is no attachment for support request for current user");

            var askmeFileContent = client.GetAttachment(idRequest, attachment.FileId, attachment.Name);
            return new SupportRequestFileContent
            {
                FileId = attachment.FileId,
                Name = attachment.Name,
                Created = attachment.Date,
                Body = askmeFileContent.Body,
                Encoding = askmeFileContent.Encoding,
                Length = askmeFileContent.Length,
                Type = askmeFileContent.Type
            };
        }

        private List<SupportRequest> GetSupportRequests(int idAnagrafica, string userName)
        {
            var supportRequests = new List<SupportRequest>();

            List<Askme.Models.AskmeRequest> list = client.GetRequests(userName);
            if (list == null)
                return supportRequests;

            supportRequests = list.Select(s => MapAskmeRequest(s))
                .ToList();

            return supportRequests;
        }

        private SupportRequest MapAskmeRequest(Askme.Models.AskmeRequest askmeRequest)
        {
            return new SupportRequest
            {
                Created = askmeRequest.RequestDate,
                AssetCode = askmeRequest.AssetCode,
                CreatedBy = MapAskmeUser(askmeRequest.CreatedBy),
                Description = askmeRequest.Description,
                ProductName = askmeRequest.ProductName,
                ProductType = askmeRequest.ProductType,
                RequestTypeCode = askmeRequest.RequestTypeCode,
                TicketId = askmeRequest.TicketId,
                ServiceCode = askmeRequest.ServiceCode,
                Subject = askmeRequest.Subject,
                RequestId = askmeRequest.RequestId,
                Status = MapAskmeStatus(askmeRequest.AdvanceState)
            };
        }

        private SupportRequestDetails MapAskmeRequestDetails(Askme.Models.AskmeRequest askmeRequest)
        {
            SupportRequestDetails supportRequestDetail = new SupportRequestDetails(MapAskmeRequest(askmeRequest));
            supportRequestDetail.Comments = askmeRequest.Comments.Select(c => MapAskmeComment(c))
                                                            .OrderBy(s => s.Created)
                                                            .ToList();

            supportRequestDetail.Comments.RemoveAll(c => c.Type == SupportRequestCommentType.Unknown);


            foreach (var attachment in askmeRequest.Attachments.Select(f => MapAskmeFile(f))
                                                            .OrderBy(s => s.Created)
                                                            .ToList())
            {
                var comment = supportRequestDetail.Comments.FirstOrDefault(c => c.Created == attachment.Created);
                if (comment != null)
                    comment.Attachments.Add(attachment);
                else
                    supportRequestDetail.Attachments.Add(attachment);
            }
            supportRequestDetail.Comments.RemoveAll(c => string.IsNullOrEmpty(c.Note) && c.Attachments.Count == 0);
            return supportRequestDetail;
        }

        private SupportRequestUser MapAskmeUser(Askme.Models.AskmeUser askmeUser)
        {
            return new SupportRequestUser
            {
                Id = askmeUser.Id,
                Name = askmeUser.Name,
                Surname = askmeUser.Surname,
                UserCode = askmeUser.UserCode
            };
        }

        private SupportRequestComment MapAskmeComment(Askme.Models.AskmeComment askmeComment)
        {
            return new SupportRequestComment
            {
                Created = askmeComment.Date,
                CreatedBy = askmeComment.CreatedBy != null ? MapAskmeUser(askmeComment.CreatedBy) : null,
                Note = askmeComment.Note,
                Type = MapAskmeCommentType(askmeComment.Type)
            };
        }

        private SupportRequestFile MapAskmeFile(Askme.Models.AskmeFileInfo askmeFileInfo)
        {
            return new SupportRequestFile
            {
                Created = askmeFileInfo.Date,
                FileId = askmeFileInfo.FileId,
                Name = askmeFileInfo.Name
            };
        }

        private SupportRequestStatus MapAskmeStatus(string statusCode)
        {
            switch (statusCode)
            {
                case "P":
                    return SupportRequestStatus.InProgress;
                case "S":
                    return SupportRequestStatus.Suspended;
                case "D":
                    return SupportRequestStatus.Open;
                case "C":
                    return SupportRequestStatus.Resolved;
                default:
                    return SupportRequestStatus.InProgress;

            }
        }

        private SupportRequestCommentType MapAskmeCommentType(string typeCode)
        {
            switch (typeCode)
            {
                case "P":
                    return SupportRequestCommentType.ClientComment;
                case "S":
                    return SupportRequestCommentType.Suspension;
                case "R":
                    return SupportRequestCommentType.Reactivation;
                case "CR":
                    return SupportRequestCommentType.OperatorComment;
                case "D":
                    return SupportRequestCommentType.ClientComment;
                case "C":
                    return SupportRequestCommentType.Suspension;
                case "CRE":
                case "PC":
                case "T":
                    return SupportRequestCommentType.Unknown;
                default:
                    return SupportRequestCommentType.Unknown;

            }
        }
    }
}
