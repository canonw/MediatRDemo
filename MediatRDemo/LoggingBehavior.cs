namespace MediatRDemo;

public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        _logger.LogInformation("LoggingBehavior: Handling {TypeName}", typeof(TRequest).Name);
        var response = await next(cancellationToken);
        _logger.LogInformation("LoggingBehavior: Handled {TypeName}", typeof(TRequest).Name);
        return response;
    }
}