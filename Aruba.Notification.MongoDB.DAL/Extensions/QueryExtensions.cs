using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Notification.MongoDB.DAL.Extensions
{
    public static class QueryExtensions
    {
        private static string GetSortMethod(string sortMode)
        {
            if (string.IsNullOrEmpty(sortMode))
                sortMode = "ASC";

            if (sortMode.ToUpper() == "ASC")
                return "OrderBy";
            else if (sortMode.ToUpper() == "DESC")
                return "OrderByDescending";

            throw new ArgumentException("Invalid sortMode", "sortMode");
        }

        public static IQueryable<T> SortBy<T>(this IQueryable<T> source, string propertyName, string sortMode)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            if (String.IsNullOrEmpty(propertyName))
                throw new ArgumentNullException("propertyName");

            var methodName = GetSortMethod(sortMode);

            ParameterExpression parameter = Expression.Parameter(source.ElementType, String.Empty);
            MemberExpression property = Expression.Property(parameter, propertyName);
            LambdaExpression lambda = Expression.Lambda(property, parameter);
            Expression methodCallExpression = Expression.Call(typeof(Queryable), methodName,
                                                new Type[] { source.ElementType, property.Type },
                                                source.Expression, Expression.Quote(lambda));

            return source.Provider.CreateQuery<T>(methodCallExpression);
        }
    }
}
