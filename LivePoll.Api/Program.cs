using LivePoll.Api.Data;
using LivePoll.Api.Models;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Register services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// The connection string comes from appsettings.json: ConnectionStrings:Default
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// 2. API docs page (only when running in Development)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// 3. Serve the vote page from the wwwroot folder
app.UseDefaultFiles();
app.UseStaticFiles();

// 4. Endpoints
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

// 5. Create the tables and one demo poll, if the database is empty.
// If PostgreSQL is not running, the app stops here with an error.
// (In Module 4 we replace EnsureCreated with EF Core migrations.)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Polls.Any())
    {
        var poll = new Poll { Question = "Which database do you prefer for .NET apps?" };
        poll.Options.Add(new PollOption { Text = "PostgreSQL" });
        poll.Options.Add(new PollOption { Text = "SQL Server" });
        poll.Options.Add(new PollOption { Text = "MySQL" });

        db.Polls.Add(poll);
        db.SaveChanges();
    }
}

app.Run();
