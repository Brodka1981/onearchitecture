using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    sealed class DefaultExpressionEvaluator : IExpressionEvaluator
    {
        public static readonly DefaultExpressionEvaluator Instance 
            = new DefaultExpressionEvaluator();

        enum ComparisonKind
        {
            StringComparison, 
            NumberComparison
        }
        
        static readonly NumberFormatInfo ConstantValueNumberFormatInfo 
            = new NumberFormatInfo()
            {
                NumberDecimalSeparator = ",",
                CurrencyDecimalSeparator = ",",
                NumberGroupSeparator = ".",
                CurrencyGroupSeparator = "."
            };

        private DefaultExpressionEvaluator()
        { }

        private static bool IsOp2Numeric(string constantValue)
        {
            return TryParseOp2ToNumber(constantValue) != null;
        }

        private static bool IsOp1Numeric(string parameterValue)
        {
            var numericRegex =
                new Regex(@"/^(\s*[^0-9-+\s]*\s*)?((?:[-+]? ?)(?:0|(?:[1-9]\d{0,2}(?:(\.|,|'|’|\u202F|\u00A0|\s)?\d{3})*))(?:(,|\.)\d+)?)(\s*[^0-9-+\s]*\s*)?$/");

            return numericRegex.IsMatch(parameterValue);
        }

        private static decimal? TryParseOp1ToNumber(NotificationParameter parameter, VisitingContext context)
        {
            try
            {
                var parameterValue = parameter.ParameterValue ?? string.Empty;

                if (parameter.ParameterTypeID == (int)ParameterTypes.Int ||
                    parameter.ParameterTypeID == (int)ParameterTypes.Decimal)
                {
                    return JsonSerializer.StringToObject<decimal>(parameterValue);
                }
                else
                {

                    var culturesIsoCodes = new List<string>(context.CulturesIsoCodes ?? Enumerable.Empty<string>());
                    if (!string.IsNullOrEmpty(context.PreferredCultureIsoCode))
                    {
                        culturesIsoCodes.Insert(0, context.PreferredCultureIsoCode);
                        culturesIsoCodes = culturesIsoCodes.Distinct(StringComparer.CurrentCultureIgnoreCase).ToList();
                    }
                    if (!culturesIsoCodes.Any())
                    {
                        culturesIsoCodes.Add(""); // invariant culture
                    }

                    decimal numValue = 0M;
                    CultureInfo culture = null;
                    foreach (var cultureIsoCode in culturesIsoCodes)
                    {
                        try
                        {
                            culture = new CultureInfo(cultureIsoCode);
                            if (decimal.TryParse(parameterValue, NumberStyles.Any, culture, out numValue))
                                return numValue;
                        }
                        catch (CultureNotFoundException)
                        {
                            continue;
                        }
                    }
                }

                if (context.ValueCastingIssuesAsError)
                    throw new InvalidCastException($"Cannot cast {parameterValue} to number");

                return null;
            }
            catch (Exception)
            {
                if (context.ValueCastingIssuesAsError)
                    throw;

                return null;
            }
        }

        private static decimal? TryParseOp2ToNumber(string constantValue)
        {
            try
            {
                decimal numValue;
                if (!decimal.TryParse(constantValue, NumberStyles.Any, ConstantValueNumberFormatInfo, out numValue))
                    return null;

                return numValue;
            }
            catch
            {
                return null;
            }
        }

        private static ComparisonKind InferComparisonKind(string constantValue)
        {            
            return IsOp2Numeric(constantValue) ?
                ComparisonKind.NumberComparison : 
                ComparisonKind.StringComparison;
        }
        
        public bool Evaluate(ConditionBranch branch, VisitingContext context, IParametersResolver parametersResolver)
        {
            if (parametersResolver == null)
                return true;

            NotificationParameter parameter;
            if (!parametersResolver.TryGetParameterByName(branch.ParameterName, out parameter))
                return true;

            var comparisonKind = InferComparisonKind(branch.ConstantValue);

            object val1 = null, val2 = null;

            switch (comparisonKind)
            {
                case ComparisonKind.StringComparison:
                    val1 = parameter.ParameterValue ?? string.Empty;
                    val2 = branch.ConstantValue.RemoveLeadingAndTrailingChar('"');
                    break;

                case ComparisonKind.NumberComparison:
                    val1 = TryParseOp1ToNumber(parameter, context) ?? 0M;
                    val2 = TryParseOp2ToNumber(branch.ConstantValue) ?? 0M;
                    break;
            }

            var op1 = Expression.Constant(val1);
            var op2 = Expression.Constant(val2);

            Expression comparisonExpression = null;
            switch (branch.ComparisonSign)
            {
                case ComparisonSign.Equal:
                    comparisonExpression = Expression.Equal(op1, op2);
                    break;
                case ComparisonSign.NotEqual:
                    comparisonExpression = Expression.NotEqual(op1, op2);
                    break;
                case ComparisonSign.GreaterThan:
                    comparisonExpression = Expression.GreaterThan(op1, op2);
                    break;
                case ComparisonSign.GreaterOrEqualThan:
                    comparisonExpression = Expression.GreaterThanOrEqual(op1, op2);
                    break;
                case ComparisonSign.LessThan:
                    comparisonExpression = Expression.LessThan(op1, op2);
                    break;
                case ComparisonSign.LessOrEqualThan:
                    comparisonExpression = Expression.LessThanOrEqual(op1, op2);
                    break;
                default:
                    return false;
            }

            var lambda = Expression.Lambda<Func<bool>>(comparisonExpression, null);
            var result = lambda.Compile()();
            return result;
        }
    }
}
