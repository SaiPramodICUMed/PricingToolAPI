using System.Reflection;

namespace PricingTool.API.Models.Util.Converter
{
    public enum TimeZoneConversionDirection
    {
        FromUTC,
        ToUTC
    }

    public class ModelConverterCurrency : Attribute
    {

    }

    public class ModelConverter
    {
        private static string emptyTimeZoneName = "empty";
        private static TimeZoneInfo EmptyTimeZoneInfo = TimeZoneInfo.CreateCustomTimeZone(emptyTimeZoneName, new TimeSpan(), emptyTimeZoneName, emptyTimeZoneName);

        public static TP Convert<T, TP>(T sourceObject) where TP : T
        {
            return Convert<T, TP>(sourceObject, EmptyTimeZoneInfo);
        }

        public static List<TP> Convert<T, TP>(List<T> sourceObject) where TP : T
        {
            return Convert<T, TP>(sourceObject, EmptyTimeZoneInfo);
        }

        public static List<TP> Convert<T, TP>(List<T> sourceObject, string tziId, TimeZoneConversionDirection tzConversionDirection = TimeZoneConversionDirection.FromUTC) where TP : T
        {
            return Convert<T, TP>(sourceObject, TimeZoneInfo.FindSystemTimeZoneById(tziId));
        }

        public static List<T> Convert<T>(List<T> sourceObject, string tziId, TimeZoneConversionDirection tzConversionDirection = TimeZoneConversionDirection.FromUTC)
        {
            return Convert<T>(sourceObject, TimeZoneInfo.FindSystemTimeZoneById(tziId), tzConversionDirection);
        }

        public static TP Convert<T, TP>(T sourceObject, string tziId, TimeZoneConversionDirection tzConversionDirection = TimeZoneConversionDirection.FromUTC) where TP : T
        {
            return Convert<T, TP>(sourceObject, TimeZoneInfo.FindSystemTimeZoneById(tziId), tzConversionDirection);
        }

        public static T Convert<T>(T sourceObject, string tziId, TimeZoneConversionDirection tzConversionDirection = TimeZoneConversionDirection.FromUTC)
        {
            return Convert<T>(sourceObject, TimeZoneInfo.FindSystemTimeZoneById(tziId), tzConversionDirection);
        }

        public static List<TP> Convert<T, TP>(List<T> sourceObject, TimeZoneInfo tzi, TimeZoneConversionDirection tzConversionDirection = TimeZoneConversionDirection.FromUTC) where TP : T
        {
            List<TP> result = new List<TP>();

            foreach (T item in sourceObject)
            {
                result.Add(Convert<T, TP>(item, tzi, tzConversionDirection));
            }

            return result;
        }

        public static List<T> Convert<T>(List<T> sourceObject, TimeZoneInfo tzi, TimeZoneConversionDirection tzConversionDirection = TimeZoneConversionDirection.FromUTC)
        {
            List<T> result = new List<T>();

            foreach (T item in sourceObject)
            {
                result.Add(Convert(item, tzi, tzConversionDirection));
            }

            return result;
        }

        public static TP Convert<T, TP>(T sourceObject, TimeZoneInfo tzi, TimeZoneConversionDirection tzConversionDirection = TimeZoneConversionDirection.FromUTC) where TP : T
        {
            return (TP)Activator.CreateInstance(typeof(TP), (object)Convert(sourceObject, tzi, tzConversionDirection));
        }

        public static T Convert<T>(T sourceObject, TimeZoneInfo tzi, TimeZoneConversionDirection tzConversionDirection = TimeZoneConversionDirection.FromUTC)
        {
            if (sourceObject != null && tzi.StandardName != emptyTimeZoneName)
            {
                // get all the fields in the source class
                List<FieldInfo> fieldsOfSourceClass = new List<FieldInfo>();

                var st = sourceObject.GetType();

                while (st.BaseType != null && st.BaseType != typeof(object))
                {
                    fieldsOfSourceClass.AddRange(st.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly));
                    st = st.BaseType;
                }

                // iterate through fields of the source class
                foreach (FieldInfo fi in fieldsOfSourceClass)
                {
                    Type t = Nullable.GetUnderlyingType(fi.FieldType) ?? fi.FieldType;

                    if (t != typeof(DateTime))
                        continue;

                    object value = fi.GetValue(sourceObject);

                    if (value == null)
                        continue;

                    DateTime dateTimeValue = (DateTime)value;

                    if (dateTimeValue.Kind == DateTimeKind.Local && tzConversionDirection == TimeZoneConversionDirection.FromUTC || dateTimeValue.Kind == DateTimeKind.Utc && tzConversionDirection == TimeZoneConversionDirection.ToUTC)
                    {
                        continue;
                    }

                    DateTime safeValue = dateTimeValue;

                    switch (tzConversionDirection)
                    {
                        case TimeZoneConversionDirection.FromUTC:
                            safeValue = TimeZoneInfo.ConvertTimeFromUtc(dateTimeValue, tzi);
                            break;
                        case TimeZoneConversionDirection.ToUTC:
                            safeValue = TimeZoneInfo.ConvertTimeToUtc(dateTimeValue, tzi);
                            break;
                    }

                    fi.SetValue(sourceObject, safeValue);
                }
            }

            return sourceObject;
        }

        public static void convertCurrency(object item, Type type, bool toBase, decimal exchangeRate = 1)
        {
            if (exchangeRate == 0)
                throw new Exception("Exchange rate can't be zero.");

            var properties = type.GetProperties();
            if (toBase)
            {
                // convert to base currency
                foreach (PropertyInfo property in properties)
                {
                    if (!property.CanRead) { continue; }
                    if (property.GetCustomAttributes(typeof(ModelConverterCurrency), false).Count() > 0)
                    {
                        decimal propertyValue = (decimal)property.GetValue(item, null);
                        property.SetValue(item, propertyValue / exchangeRate, null);
                    }
                }
            }
            else
            {
                // convert to custom currency
                foreach (PropertyInfo property in properties)
                {
                    if (!property.CanRead) { continue; }
                    if (property.GetCustomAttributes(typeof(ModelConverterCurrency), false).Count() > 0)
                    {
                        decimal propertyValue = (decimal)property.GetValue(item, null);
                        property.SetValue(item, propertyValue * exchangeRate, null);
                    }
                }
            }
        }
    }
}
