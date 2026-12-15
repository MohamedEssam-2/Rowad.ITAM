using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Comman.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse>(ILogger<TRequest>_logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    {
   
        public async Task<TResponse> Handle(TRequest request,RequestHandlerDelegate<TResponse> next,CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;

            _logger.LogInformation("Handling Request: {RequestName}", requestName);

            var timer = Stopwatch.StartNew();

            var response = await next();

            timer.Stop();

            if (timer.ElapsedMilliseconds > 500)
            {
                _logger.LogWarning("Long Running Request: {RequestName} ({ElapsedMilliseconds} ms)",
                    requestName, timer.ElapsedMilliseconds);
            }

            _logger.LogInformation("Handled Request: {RequestName}", requestName);

            return response;
        }
        }
    }
