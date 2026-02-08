namespace ASP.NETCoreWebApp.Middleware
{
    public class CheckMidleware
    {
        //RequestDelegate is a function used to pass the HTTP request to the
        //next step in the pipeline
        // _next refernce of that function
        private readonly RequestDelegate _next;

        //_next holds the reference of the next middleware
        //in the request pipeline.
        public CheckMidleware(RequestDelegate next)
        {
            _next = next;
        }


        // Task means it is perform asynchronously
        //Invoke - when request comes Invoke is the first function is to run
        public async Task Invoke(HttpContext context)
        {
            // it runs before controller
            Console.WriteLine("Request incoming ...");

            await _next(context);   // sends to next middleware

            // it runs after controller
            Console.WriteLine("Response going...");
        }
    }
}
