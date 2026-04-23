using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MoveLens.Infrastructure.Persistence.Data;

public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../MoveLens.Api"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseSqlServer(
            configuration.GetConnectionString("DefaultConnection"),
            sql => sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));

        // IMediator مش محتاجه وقت الـ Migration
        return new AppDbContext(optionsBuilder.Options, new NullMediator());
    }
}


file sealed class NullMediator : IMediator
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
        => throw new NotSupportedException("NullMediator — design time only.");

    public Task Send<TRequest>(TRequest request, CancellationToken ct = default)
        where TRequest : IRequest
        => throw new NotSupportedException("NullMediator — design time only.");

    public Task<object?> Send(object request, CancellationToken ct = default)
        => throw new NotSupportedException("NullMediator — design time only.");

    public IAsyncEnumerable<TResponse> CreateStream<TResponse>(
        IStreamRequest<TResponse> request, CancellationToken ct = default)
        => throw new NotSupportedException("NullMediator — design time only.");

    public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken ct = default)
        => throw new NotSupportedException("NullMediator — design time only.");

    public Task Publish(object notification, CancellationToken ct = default)
        => Task.CompletedTask;

    public Task Publish<TNotification>(TNotification notification, CancellationToken ct = default)
        where TNotification : INotification
        => Task.CompletedTask;
}