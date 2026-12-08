using Loans.Api;
using Loans.Domain.Core;
using Loans.Domain.Logic;

var print = args.Contains("--print", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--print").ToArray());
builder.Services.AddControllers();
builder.Services.AddSingleton<IOwnershipSource, SampleOwnershipSource>();
builder.Services.AddSingleton<IOwnershipAllocator, OwnershipAllocator>();
builder.Services.AddSingleton<OwnershipDataReceivedHandler>();
builder.Services.AddSingleton<InMemoryAllocationStore>();
builder.Services.AddSingleton<IOwnershipEventPublisher, InProcessOwnershipEventPublisher>();

await using var app = builder.Build();
var source = app.Services.GetRequiredService<IOwnershipSource>();
var publisher = app.Services.GetRequiredService<IOwnershipEventPublisher>();
publisher.Publish(new OwnershipDataReceived(source.GetRows()));

if (print)
{
    var store = app.Services.GetRequiredService<InMemoryAllocationStore>();
    AllocationConsolePrinter.Print(store.GetLatest().Rows, Console.Out);
    return;
}

app.MapControllers();

await app.RunAsync();
