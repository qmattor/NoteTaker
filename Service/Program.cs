using System.Text.Json.Serialization;
using NoteTaker.Service;
using NoteTaker.Shared;

// The NoteTaker API (ASP.NET Core minimal API). Runs on localhost for now; the same code
// is what gets deployed to the cloud later.
//   GET /outline      -> every goal and task, just enough to draw the tree
//   GET /pages/{id}   -> the page (summary + note) for a goal or task; 404 if unknown

// Single-user for now; the same id will come from real auth later.
Guid localUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");

// Same JSON shape as Shared's PageJson (snake_case, string enums).
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = PageJson.Options.PropertyNamingPolicy;
    foreach (JsonConverter converter in PageJson.Options.Converters)
        options.SerializerOptions.Converters.Add(converter);
});

NoteService service = new(new InMemoryNoteStore(), localUserId);
Seed(service);

WebApplication app = builder.Build();

app.MapGet("/outline", () => service.GetOutline());

app.MapGet("/pages/{id:guid}", (Guid id) =>
{
    Page? page = service.GetPage(id);
    return page is null ? Results.NotFound() : Results.Ok(page);
});

app.Run();

// Starter data so there is something to serve. The in-memory store resets on every start.
static void Seed(NoteService service)
{
    Goal goal = service.AddGoal("Welcome");
    TaskItem task = service.AddTask(goal.Id, "Connect to the API");
    service.CreateNote(task.Id, "Welcome");

    // A visible sign that the service is up: open this task's page.
    TaskItem check = service.AddTask(goal.Id, "Service is working");
    Note checkNote = service.CreateNote(check.Id, "Service check");
    checkNote.Blocks.Clear();
    checkNote.Blocks.Add(new TextBlock { Text = "If you can read this, the service is working and serving pages over HTTP." });
    checkNote.Blocks.Add(new CheckboxBlock { Text = "Connected to the NoteTaker API", IsChecked = true });
    service.Save(checkNote);
}
