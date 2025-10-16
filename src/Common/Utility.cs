using System.Text;
using Newtonsoft.Json;

namespace Common
{
    public static class Utility
    {
        public static string SerializeToJson<T>(this T obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        public static T DeserializeFromJsonBytes<T>(byte[] jsonBytes)
        {
            var jsonString = Encoding.UTF8.GetString(jsonBytes);
            return JsonConvert.DeserializeObject<T>(jsonString);
        }
    }
}
