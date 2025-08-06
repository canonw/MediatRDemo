using Microsoft.Extensions.DependencyInjection;

namespace MediatRDemoUnitTests;

public class PingHandlerTests
{
    // private readonly FakeLogger<PingHandler> _logger;
    private readonly ServiceCollection _services;
    private readonly IServiceProvider _serviceProvider;
    private readonly IRequestHandler<ChildPing, string> _mockChildPingHandler = Substitute.For<IRequestHandler<ChildPing, string>>();

    public PingHandlerTests()
    {
        var options = new FakeLogCollectorOptions();
        options.FilteredLevels.Add(LogLevel.Debug);
        var collection = FakeLogCollector.Create(options);

        _services = new ServiceCollection();
        _services.AddFakeLogging();

        // Need this.
        // _services.AddMediatR(cfg =>
        //     cfg.RegisterServicesFromAssemblies(typeof(PingHandler).Assembly));
        _services.AddMediatR(typeof(Ping));
        // _services.AddTransient<IRequestHandler<ChildPing, string>>(_ => _mockChildPingHandler);
        _services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
        _services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

        _serviceProvider = _services.BuildServiceProvider();
    }

    [Fact]
    public async Task Handle_ShouldReturnPongMessage()
    {
        // Arrange
        var serviceProvider = _services.BuildServiceProvider();
        var logger = serviceProvider.GetFakeLogCollector();
        var input = new Ping("Hello");
        var sut = serviceProvider.GetRequiredService<IMediator>();

        // Act
        var actual = await sut.Send(input, CancellationToken.None);

        // Assert
        actual.ShouldNotBeNull();
        actual.ShouldBe("Pong: Hello; ChildPong: Pong: Hello3");

        //// Log verification from all behaviors and handler
        logger.GetSnapshot()
            .Where(w => w.Level >= LogLevel.Information)
            .Select(x => x.Message)
            .ShouldBe(
            [
                "PerformanceBehavior: Handling Ping",
                "LoggingBehavior: Handling Ping",
                "Handling Ping with message: Hello",
                "PerformanceBehavior: Handling ChildPing",
                "LoggingBehavior: Handling ChildPing",
                "Handling ChildPing with message: Hello",
                "LoggingBehavior: Handled ChildPing",
                "PerformanceBehavior: Handled ChildPing",
                "LoggingBehavior: Handled Ping",
                "PerformanceBehavior: Handled Ping"
            ]);
    }


    [Fact]
    public async Task Handle_ShouldReturnPongMessage2()
    {
        // Arrange
        // Mocked override
        // _services.AddScoped<IRequestHandler<ChildPing, string>>(_ => _mockChildPingHandler);
        var serviceDescriptor = _services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(IRequestHandler<ChildPing, string>));
        // var serviceDescriptor2 = _services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(ChildPingHandler));
        _services.Remove(serviceDescriptor!);
        _services.AddTransient<IRequestHandler<ChildPing, string>>(_ => _mockChildPingHandler);
        serviceDescriptor = _services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(IRequestHandler<ChildPing, string>));
        
        var serviceProvider = _services.BuildServiceProvider();

        var logger = serviceProvider.GetFakeLogCollector();

        _mockChildPingHandler.Handle(Arg.Any<ChildPing>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult("Mocked"));

        var input = new Ping("Hello");
        var sut = _serviceProvider.GetRequiredService<IMediator>();

        // Act
        var actual = await sut.Send(input, CancellationToken.None);

        // Assert
        await _mockChildPingHandler.Received(1).Handle(Arg.Any<ChildPing>(), Arg.Any<CancellationToken>());

        actual.ShouldNotBeNull();
        actual.ShouldBe("Pong: Hello");

        //// Log verification from all behaviors and handler
        logger.GetSnapshot()
            .Where(w => w.Level >= LogLevel.Information)
            .Select(x => x.Message)
            .ShouldBe(
                [
                    "PerformanceBehavior: Handling Ping",
                    "LoggingBehavior: Handling Ping",
                    "Handling Ping with message: Hello",
                    "LoggingBehavior: Handled Ping",
                    "PerformanceBehavior: Handled Ping"
                ]
            );
    }
}
