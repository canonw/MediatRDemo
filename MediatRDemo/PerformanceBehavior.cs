using System.Diagnostics;

namespace MediatRDemo;

public class PerformanceBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
    private readonly Stopwatch _timer;

    public PerformanceBehavior(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
        _timer = new Stopwatch();
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        _logger.LogInformation("PerformanceBehavior: Handling {TypeName}", typeof(TRequest).Name);
        _timer.Start();
        var response = await next(cancellationToken);
        _timer.Stop();
        _logger.LogInformation("PerformanceBehavior: Handled {TypeName}", typeof(TRequest).Name);

        if (_timer.ElapsedMilliseconds > 500)
        {
            _logger.LogWarning("Long Running Request: {TypeName} ({ElapsedMilliseconds} milliseconds)",
                typeof(TRequest).Name,
                _timer.ElapsedMilliseconds);
        }

        return response;
    }
}
