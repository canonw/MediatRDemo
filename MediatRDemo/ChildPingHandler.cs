namespace MediatRDemo;

public record ChildPing(string Message) : IRequest<string>;

public class ChildPingHandler(ILogger<ChildPingHandler> logger) : IRequestHandler<ChildPing, string>
{
    private readonly ILogger<ChildPingHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public Task<string> Handle(ChildPing request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling ChildPing with message: {Message}", request.Message);
        return Task.FromResult($"Pong: {request.Message}");
    }
}