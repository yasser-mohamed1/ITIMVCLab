using System.Text;

namespace BookStore.Web.Middlewares
{
    public class RequestLogMiddleware
    {
        public RequestDelegate Next { get; set; }

        public RequestLogMiddleware(RequestDelegate request)
        {
            Next = request;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine(context.Request.Path);

            await Next(context);
        }
    }
}
