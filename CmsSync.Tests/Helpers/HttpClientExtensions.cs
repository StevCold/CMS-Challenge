using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace CmsSync.Tests.Helpers
{
    /// <summary>
    /// helper methods for setting Basic Auth headers on HttpClient.
    /// </summary>
    public static class HttpClientExtensions
    {
        public static void SetCmsAuth(this HttpClient client, string username, string password)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
        }

        public static void SetUserAuth(this HttpClient client, string email, string password)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{email}:{password}")));
        }

        public static void ClearAuth(this HttpClient client)
        {
            client.DefaultRequestHeaders.Authorization = null;
        }
    }
}
