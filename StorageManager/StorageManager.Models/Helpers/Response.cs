using System.Net;

namespace StorageManager.Models.Helpers
{
    public class Response
    {
        public object Data { get; set; }

        public HttpStatusCode StatusCode { get; set; }

        public Response(object data, HttpStatusCode statusCode)
        {
            Data = data;
            StatusCode = statusCode;
        }
    }
}
