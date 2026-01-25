var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMcpServer()
    .WithHttpTransport(
        options => options.EventStreamStore = new SimpleSseEventStreamStore()
    )
    .WithTools<RandomNumberTools>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapMcp();

app.Run();
