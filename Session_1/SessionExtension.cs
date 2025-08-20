using Newtonsoft.Json;
namespace Session_1
{
    public static class SessionExtension
    {
        public static void Setobject<T>(this ISession session,string key, T value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        public static T GetObject<T>(this ISession session,string key) 
        {
            var value = session.GetString(key);
            if(value == null)
            {
                return default(T);
            }
            else
            {
                return JsonConvert.DeserializeObject<T>(value);
            }
        
        }
    }
}
