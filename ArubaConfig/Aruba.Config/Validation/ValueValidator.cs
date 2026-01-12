using System;
using Aruba.Config.Validation.ValueValidators;
using Aruba.Config.Entities;

namespace Aruba.Config.Validation
{
    internal abstract class ValueValidator
    {
        readonly ValueValidator nextValidator;

        internal ValueValidator() { }

        internal ValueValidator(ValueValidator nextValidator)
        {
            this.nextValidator = nextValidator;
        }

        internal bool ValidateValue(object value, Type valueType, ValidationRule rule)
        {
            var result = this.PerformValidation(value, valueType, rule);
            if (result && this.nextValidator != null)
            {
                result = this.nextValidator.ValidateValue(value, valueType, rule);
            }
            return result;
        }

        protected abstract bool PerformValidation(object value, Type valueType, ValidationRule rule);

        internal static ValueValidator GetValidator(Type valueType, bool isValueMandatory)
        {
            if (valueType == null)
            {
                throw new ArgumentNullException("valueType");
            }
            ValueValidator validator = null;
            switch (GetValidationMethod(valueType))
            {
                case ValueValidationMethod.Numeric:
                    validator = new NumericValueValidator();
                    break;
                case ValueValidationMethod.Text:
                    validator = new TextValueValidator();
                    break;
                case ValueValidationMethod.Date:
                    validator = new DateValueValidator();
                    break;
                case ValueValidationMethod.Reference:
                    validator = new ReferenceValueValidator();
                    break;
                case ValueValidationMethod.SafeString:
                    validator = new SafeStringValueValidator();
                    break;
                case ValueValidationMethod.Unsupported:
                    validator = new UnsupportedValueValidator();
                    break;
            }
            if (isValueMandatory)
            {
                validator = new RequiredValueValidator(validator);
            }
            return validator;
        }

        internal static ValueValidationMethod GetValidationMethod(Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException("type");
            }
            var typeCode = Type.GetTypeCode(type);
            if (typeCode == TypeCode.Object && type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                typeCode = Type.GetTypeCode(type.GetGenericArguments()[0]);
            }
            switch (typeCode)
            {
                case TypeCode.Byte:
                case TypeCode.SByte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                case TypeCode.Boolean:
                    return ValueValidationMethod.Numeric;

                case TypeCode.String:
                case TypeCode.Char:
                    return ValueValidationMethod.Text;

                case TypeCode.DateTime:
                    return ValueValidationMethod.Date;

                case TypeCode.Object:
                    if (type.Name == "SecureString")
                        return ValueValidationMethod.SafeString;
                    return ValueValidationMethod.Reference;

                default:
                    return ValueValidationMethod.Unsupported;
            }
        }
    }
}