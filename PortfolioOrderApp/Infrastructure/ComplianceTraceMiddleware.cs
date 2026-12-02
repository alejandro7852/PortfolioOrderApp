using System.Diagnostics;

namespace PortfolioOrderApp.Infrastructure
{
    public class ComplianceTraceMiddleware
    {
        private const string StopwatchKey = "__RequestStopwatch";

        private readonly RequestDelegate _next;

        public ComplianceTraceMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Items[StopwatchKey] = Stopwatch.StartNew();

            try
            {
                await _next(context);
            }
            finally
            {
                var sw = context.Items[StopwatchKey] as Stopwatch;

                if (sw != null)
                {
                    sw.Stop();

                    Trace.WriteLine(string.Format(
                        "{0} tomo {1} ms",
                        context.Request.Path,
                        sw.ElapsedMilliseconds));
                }
            }
        }
    }
}
