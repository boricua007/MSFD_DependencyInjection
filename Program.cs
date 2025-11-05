var builder = WebApplication.CreateBuilder(args);

// Register the custom service with the dependency injection container
builder.Services.AddSingleton<IMyService, MyService>();   // Singleton lifetime for demonstration - one instance throughout the app's lifetime
// builder.Services.AddScoped<IMyService, MyService>();   // Scoped lifetime for demonstration - one instance per request
// builder.Services.AddTransient<IMyService, MyService>();   // Transient lifetime for demonstration - a new instance each time it is requested

var app = builder.Build();



// Middleware to demonstrate service usage and logging
app.Use(async (context, next) =>
{
    var myService = context.RequestServices.GetRequiredService<IMyService>();

    myService.LogCreation("First Middleware.");
    await next.Invoke();
});

app.Use(async (context, next) =>
{
    var myService = context.RequestServices.GetRequiredService<IMyService>();

    myService.LogCreation("Second Middleware.");
    await next.Invoke();
});

app.Use(async (context, next) =>
{
    var myService = context.RequestServices.GetRequiredService<IMyService>();

    myService.LogCreation("Third Middleware.");
    await next.Invoke();
});



// Endpoint to demonstrate service usage and logging
app.MapGet("/", (IMyService myService) =>
{
    myService.LogCreation("Creating a new request...");
    return Results.Ok("Check the console for log output.");
});

app.Run();




// Create a custom service by defining an interface and its implementation
public interface IMyService
{
    void LogCreation(string message);
}


// Implementation of the custom service
public class MyService : IMyService
{
    private readonly int _serviceId;
    public MyService()
    {
        _serviceId = new Random().Next(100000, 999999);
    }

    public void LogCreation(string message)
    {
        Console.WriteLine($" {message} - Service ID: {_serviceId} ");
    }
}