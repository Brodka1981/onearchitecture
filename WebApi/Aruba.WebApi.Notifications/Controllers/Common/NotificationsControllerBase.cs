using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Notifications.Controllers.Common.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;

namespace Aruba.WebApi.Notifications.Controllers.Common
{
    public abstract class NotificationsControllerBase : ApiControllerBase
    {
        protected virtual MessageCode DefaultGenericError
        {
            get { return MessageCodesGeneric.NOTIFICATIONS_GENERIC_ERROR; }
        }

        #region ExecuteAndCatch

        protected ApiResponse ExecuteAndCatch(Action action, Action onError = null, MessageCode genericError = null)
        {
            var result = new ApiResponse();

            if (genericError == null)
                genericError = DefaultGenericError;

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
                result.SetMessageCode(DefaultGenericError);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        protected ApiResponse<TOut> ExecuteAndCatch<TOut>(Func<ApiResponse<TOut>> function, Action onError = null, MessageCode genericError = null)
        {
            var result = new ApiResponse<TOut>();

            if (genericError == null)
                genericError = DefaultGenericError;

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
                result.SetMessageCode(DefaultGenericError);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        protected void ExecuteAndIgnoreException(Action action)
        {
            try { action.Invoke(); }
            catch { }
        }

        #endregion

        #region  Common Validation Code

        protected void ValidatePaginationAndSortingParameters<T>(int pageNum, int pageSize, string sortBy, string sortMode,
            Expression<Func<T, object>>[] excludedFields = null, Expression<Func<T, object>>[] includeFields = null) where T : class
        {
            ValidatePaginationAndSortingParameters<T>(pageNum, pageSize, sortBy, sortMode,
                MessageCodesGeneric.VLD_INVALID_PAGING,
                MessageCodesGeneric.VLD_INVALID_SORT_FIELD,
                MessageCodesGeneric.VLD_INVALID_SORT_MODE,
                excludedFields, includeFields);
        }

        protected void ValidatePaginationAndSortingParameters<T>(int pageNum, int pageSize, string sortBy, string sortMode,
            MessageCode invalidPaginationMessageCode, MessageCode invalidSortFieldMessageCode, MessageCode invalidSortModeMessageCode,
            Expression<Func<T, object>>[] excludedFields = null, Expression<Func<T, object>>[] includeFields = null) where T : class
        {
            PaginationParametersValidator.Validate(pageNum, pageSize, invalidPaginationMessageCode);
            SortingParametersValidator.Validate<T>(sortBy, sortMode, invalidSortFieldMessageCode, invalidSortModeMessageCode, excludedFields, includeFields);
        }

        protected void ValidateSortMode(string sortMode)
        {
            SortingParametersValidator.ValidateSortMode(sortMode, MessageCodesGeneric.VLD_INVALID_SORT_MODE);
        }

        #endregion
    }
}