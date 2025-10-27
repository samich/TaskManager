using Microsoft.EntityFrameworkCore;
using TaskAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Use InMemory database
builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseInMemoryDatabase("TaskDB"));

var app = builder.Build();

// Always use Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();

// Add health check endpoints
app.MapGet("/", () => "Task API Backend is running! Use /swagger for API documentation.");
app.MapGet("/health", () => "Healthy");
app.MapGet("/debug", () => new {
    Environment = app.Environment.EnvironmentName,
    Time = DateTime.UtcNow,
    MachineName = Environment.MachineName
});

// Initialize with sample data
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
        db.Database.EnsureCreated();

        if (!db.Tasks.Any())
        {
            db.Tasks.AddRange(
                new TaskItem { Title = "First Task", Description = "Learn Docker", IsCompleted = false },
                new TaskItem { Title = "Second Task", Description = "Deploy to Kubernetes", IsCompleted = true }
            );
            db.SaveChanges();
            Console.WriteLine("Sample data added successfully");
        }

        Console.WriteLine("Database initialized successfully");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database initialization failed: {ex.Message}");
        throw; // Re-throw to make the app crash visibly
    }
}

// Log startup
Console.WriteLine("Task API starting...");
Console.WriteLine($"Environment: {app.Environment.EnvironmentName}");
Console.WriteLine($"Content Root: {Environment.CurrentDirectory}");
Console.WriteLine("Application started successfully");

app.Run();