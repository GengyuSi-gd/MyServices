using System.Reflection;

namespace Common.AttributeHelper
{
    public class AttributeGetter
    {
        public static TAttribute GetAttribute<TClass, TAttribute>(string propertyName)
            where TAttribute : Attribute
        {
            return typeof(TClass).GetProperty(propertyName).GetCustomAttribute<TAttribute>();
        }

        public static TAttribute GetAttribute<TAttribute>(Type type, string propertyName)
            where TAttribute : Attribute
        {
            return type.GetProperty(propertyName).GetCustomAttribute<TAttribute>();
        }
    }
}
