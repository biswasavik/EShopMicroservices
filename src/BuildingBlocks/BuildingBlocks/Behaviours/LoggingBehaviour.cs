using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace BuildingBlocks.Behaviours;

public class LoggingBehaviour<TRequest, TResponse>(ILogger<LoggingBehaviour<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IRequest<TResponse>
    where TResponse : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        logger.LogInformation("[Start] Handle request={RequestName} with content: {@Request} - Response: {@Response}", 
            typeof(TRequest).Name, request, typeof(TResponse).Name);

        var timer = new Stopwatch();
        timer.Start();

        var response = await next();
        
        timer.Stop();
        var timeTaken = timer.Elapsed;
        if (timeTaken.Seconds > 3)
        {
            logger.LogWarning("[PERFORMANCE: Long Running Request] Handle request={RequestName} took {Seconds}s with content: {@Request} - Response: {@Response}",
                typeof(TRequest).Name, timeTaken.TotalSeconds, request, typeof(TResponse).Name);
        }

        logger.LogInformation("[End] Handled request={RequestName} with response: {@Response}", typeof(TRequest).Name, response);

        return response;
    }
}
