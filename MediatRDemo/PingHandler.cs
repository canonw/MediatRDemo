namespace MediatRDemo;

public record Ping(string Message) : IRequest<string>;

public class PingHandler(ILogger<PingHandler> logger, IMediator mediator) : IRequestHandler<Ping, string>
{
    private readonly ILogger<PingHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

    public async Task<string> Handle(Ping request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Handling Ping with message: {Message}", request.Message);
        // return Task.FromResult($"Pong: {request.Message}");

        // TODO: Test child
        var result2 = await _mediator.Send(new ChildPing(request.Message + "3"), cancellationToken);
        return $"Pong: {request.Message}; ChildPong: {result2}";
    }
}