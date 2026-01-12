using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System;

namespace Aruba.WebApi.Infrastructure.Controllers.Common.Validators
{
    public static class SortingParametersValidator
    {
        public static void Validate<T>(string sortBy, string sortMode, MessageCode invalidSortFieldMessageCode,
            MessageCode invalidSortModeMessageCode) where T : class
        {
            Validate<T>(sortBy, sortMode, invalidSortFieldMessageCode, invalidSortModeMessageCode, null, null);
        }

        public static void Validate<T>(string sortBy, string sortMode, MessageCode invalidSortFieldMessageCode,
            MessageCode invalidSortModeMessageCode, Expression<Func<T, object>>[] excludedFields, Expression<Func<T, object>>[] includeFields) where T : class
        {
            //IEnumerables aren't valid properties for sorting (strings are char enumerables).
            var validProperties = typeof(T).GetProperties()
                .Where(p => p.PropertyType == typeof(string) || !typeof(IEnumerable).IsAssignableFrom(p.PropertyType))
                .Select(p => p.Name.ToUpper());


            if (excludedFields != null)
                validProperties = validProperties.Except(excludedFields.Select(GetFieldName));

            if (includeFields != null)
                validProperties = validProperties.Union(includeFields.Select(GetFieldName));


            if (!string.IsNullOrWhiteSpace(sortBy) && !validProperties.Contains(sortBy.ToUpper()))
                throw new WorkflowOperationException(invalidSortFieldMessageCode.AddPar(string.Join(", ", validProperties)));

            var sortModes = new[] { "ASC", "DESC" };
            if (!string.IsNullOrWhiteSpace(sortMode) && !sortModes.Contains(sortMode.ToUpper()))
                throw new WorkflowOperationException(invalidSortModeMessageCode);
        }

        private static string GetFieldName<T>(Expression<Func<T, object>> ex)
        {
            if (ex.Body is MemberExpression)
            {
                return ((MemberExpression)ex.Body).Member.Name.ToUpperInvariant();
            }
            else
            {
                var unaryExpr = (UnaryExpression)ex.Body;
                return ((MemberExpression)unaryExpr.Operand).Member.Name.ToUpperInvariant();
            }
        }
    }
}