#region Namespaces

using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Controllers.Blacklist.Validators;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Workflow.WebApi.Extensions;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

#endregion

namespace Aruba.Workflow.WebApi.Controllers.Blacklist
{
    public class BlacklistController : ApiControllerBase
    {
        #region Operations

        /// <summary>
        /// Checks if an item is contained or not in the Blacklist and so if it's allowed or not.
        /// </summary>
        /// <param name="item">
        /// The item value to check. 
        /// PhoneNumber must be indicated using the mandatory format +nn nnnnnnn (ex. +39 12345678). 
        /// IPAddress can be IPv4 or IPv6. 
        /// Wildcards are not supported.
        /// </param>
        /// <param name="itemTypeID">
        /// The item type ID to check. 
        /// This parameter refers to an enum which can assumes the following values: 
        /// PhoneNumber (1), 
        /// EMail (2), 
        /// IPAddress (3), 
        /// Domain (4).
        /// </param>
        /// <param name="performFormalValidation">
        /// enable formal validation (default true)
        /// </param>        
        /// <returns>
        /// An object of type BlacklistCheckItemResult indicating if the specified item is allowed or not.
        /// </returns>
        public ApiResponse<RM.Blacklist.BlacklistCheckItemResult> GetCheckItem(string item, int itemTypeID, bool? performFormalValidation=true)
        {
            return ExecuteAndCatch<RM.Blacklist.BlacklistCheckItemResult>(() =>
            {
                var readModel = new CUST_ReadModelInterface(UserContext);                

                if (performFormalValidation.GetValueOrDefault(true))
                {
                    var requestItem = new DTO.Blacklist.GetCheckItemRequest { Item = item, ItemTypeID = itemTypeID };
                    new GetCheckItemValidator(this).Validate(requestItem);
                }
                
                var result = readModel.GetBlacklistCheckItem(item, itemTypeID);

                return new ApiResponse<RM.Blacklist.BlacklistCheckItemResult>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        


        /// <summary>
        /// Gets all items contained in the Blacklist.
        /// </summary>
        /// <param name="pageNum">The page number to retrieve (the first page is 0).</param>
        /// <param name="pageSize">The maximum page size.</param>
        /// <param name="contains">A string that must match the whole or a part of Blacklist item value.</param>
        /// <param name="itemTypeID">
        /// The item type ID. 
        /// This parameter refers to an enum which can assumes the following values: 
        /// PhoneNumber (1), 
        /// EMail (2), 
        /// IPAddress (3), 
        /// Domain (4).</param>
        /// <param name="statusID">
        /// The item status ID. 
        /// This parameter refers to an enum which can assumes the following values: 
        /// Enabled (1, Not Allowed)
        /// Disabled (2, Allowed)
        /// Deleted (3, Allowed).</param>
        /// <param name="entryTypeID">
        /// The item entry type ID. 
        /// This parameter refers to an enum which can assumes the following values: 
        /// Manual (1)
        /// Auto (2).</param>
        /// <param name="sortBy">The field on which order the result. 
        /// This parameter can assume only the following values, case invariants: 
        /// "ItemID", 
        /// "Item", 
        /// "ItemTypeID", 
        /// "CreatedOnUtc", 
        /// "CreatedBy", 
        /// "Description". 
        /// Any other values are invalid.
        /// </param>
        /// <param name="sortMode">
        /// The sort mode. 
        /// Specify "ASC" for ascending order or "DESC" for descending order (case invariants). 
        /// Any other values are invalid.
        /// </param>
        /// <returns>
        /// An object of type BlacklistItemsResult containing a list of all items contained in the Blacklist.
        /// </returns>
        public ApiResponse<RM.Blacklist.BlacklistItemsResult> GetItems(int pageNum, int pageSize, string contains = null, int? itemTypeID = null, int? statusID = null, int? entryTypeID = null, string sortBy = null, string sortMode = null)
        {
            return ExecuteAndCatch<RM.Blacklist.BlacklistItemsResult>(() =>
            {
                var readModel = new CUST_ReadModelInterface(UserContext);

                var requestItem = new DTO.Blacklist.GetItemsRequest { PageNum = pageNum, PageSize = pageSize, Contains = contains, ItemTypeID = itemTypeID, StatusID = statusID, EntryTypeID = entryTypeID,  SortBy = sortBy, SortMode = sortMode };
                new GetItemsValidator(this).Validate(requestItem);

                var result = readModel.GetBlacklistItems(pageNum, pageSize, contains, itemTypeID, statusID, entryTypeID, sortBy, sortMode);

                return new ApiResponse<RM.Blacklist.BlacklistItemsResult>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Get details of a Blacklist item.
        /// </summary>
        /// <param name="itemID">
        /// The itemID of the item of which retrieve details. 
        /// </param>
        /// <returns>
        /// An object of type BlacklistItemDetailsResult that contains the specified item details.
        /// </returns>
        public ApiResponse<RM.Blacklist.BlacklistItemDetailsResult> GetItemDetails(int itemID)
        {
            return ExecuteAndCatch<RM.Blacklist.BlacklistItemDetailsResult>(() =>
            {
                var readModel = new CUST_ReadModelInterface(UserContext);

                var requestItem = new DTO.Blacklist.GetItemDetailsRequest { ItemID = itemID };
                new GetItemDetailsValidator(this).Validate(requestItem);

                var result = readModel.GetBlacklistItemDetails(itemID);

                return new ApiResponse<RM.Blacklist.BlacklistItemDetailsResult>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        /// <summary>
        /// Posts the CreateBlacklistItem request to add a new item to the Blacklist.
        /// </summary>
        /// <param name="value">
        /// The CreateBlacklistItem value to add to the Blacklist. 
        /// Item is a string representation. 
        /// ItemTypeID refers to an enum which can assumes the following values: 
        /// PhoneNumber (1), 
        /// EMail (2), 
        /// IPAddress (3), 
        /// Domain (4). 
        /// PhoneNumber must be indicated using the format +nn nnnnnnn (ex. +39 12345678). 
        /// IPAddress can be IPv4 or IPv6. CreatedBy is mandatory. 
        /// Fill the Description field with usefull info about the rule (ex. Spam, Cloud, ticket number, etc).
        /// </param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PostCreateItem([FromBody] DTO.Blacklist.CreateBlacklistItem value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Blacklist.CreateBlacklistItemInternal postItemInternal = new DTO.Blacklist.CreateBlacklistItemInternal(value);

                ExecuteWorkflow<DTO.Blacklist.CreateBlacklistItemInternal, bool>(postItemInternal, new PostCreateItemValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Posts the DeleteBlacklistItem request to remove an item from the Blacklist.
        /// </summary>
        /// <param name="value">The itemID to remove from the Blacklist.</param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not. 
        /// Success is returned also if ID doesn't exist.
        /// </returns>
        public ApiResponse PostDeleteItem([FromBody] DTO.Blacklist.DeleteBlacklistItem value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Blacklist.DeleteBlacklistItemInternal postDeleteItemInternal = new DTO.Blacklist.DeleteBlacklistItemInternal(value);

                ExecuteWorkflow<DTO.Blacklist.DeleteBlacklistItemInternal, bool>(postDeleteItemInternal, new PostDeleteItemValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Posts the EnableBlacklistItem request to enable/disable an item in the Blacklist.
        /// </summary>
        /// <param name="value">The itemID to enable/disable in the Blacklist.</param>
        /// <returns>
        /// A boolean indicating if the operation is completed with success or not.
        /// </returns>
        public ApiResponse PostEnableItem([FromBody] DTO.Blacklist.EnableBlacklistItem value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.Blacklist.EnableBlacklistItemInternal postEnableItemInternal = new DTO.Blacklist.EnableBlacklistItemInternal(value);

                ExecuteWorkflow<DTO.Blacklist.EnableBlacklistItemInternal, bool>(postEnableItemInternal, new PostEnableItemValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        #endregion

        #region ExecuteAndCatch

        private ApiResponse ExecuteAndCatch(Action action, Action onError = null)
        {
            var result = new ApiResponse();

            try
            {
                action.Invoke();
                result.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(MessageCodesBlacklist.ERR_BLACKLIST_GENERIC_ERROR);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        private ApiResponse<TOut> ExecuteAndCatch<TOut>(Func<ApiResponse<TOut>> function, Action onError = null)
        {
            var result = new ApiResponse<TOut>();

            try
            {
                var response = function.Invoke();

                result = new ApiResponse<TOut>(response);

                if (response.Success && response.Body != null)
                {
                    result.Body = response.Body;
                }

            }
            catch (WorkflowOperationException ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(MessageCodesBlacklist.ERR_BLACKLIST_GENERIC_ERROR);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        private void ExecuteAndIgnoreException(Action action)
        {
            try { action.Invoke(); }
            catch { }
        }

        #endregion
    }
}