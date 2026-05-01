using IsLabApp.Models;
using IsLabApp.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<NoteService>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok", timestamp = DateTime.UtcNow }));
app.MapGet("/version", (IConfiguration config) =>
{
    var name = config["App:Name"] ?? "IsLabApp";
    var version = config["App:Version"] ?? "0.0.1";
    return Results.Ok(new { name, version });
});

app.MapGet("/api/notes", (NoteService service) => Results.Ok(service.GetAll()));
app.MapGet("/api/notes/{id}", (int id, NoteService service) =>
    service.GetById(id) is Note note ? Results.Ok(note) : Results.NotFound());
app.MapPost("/api/notes", (Note note, NoteService service) =>
{
    if (string.IsNullOrWhiteSpace(note.Title) || string.IsNullOrWhiteSpace(note.Text))
        return Results.BadRequest("Title and Text required.");
    return Results.Created($"/api/notes/{note.Id}", service.Create(note));
});
app.MapDelete("/api/notes/{id}", (int id, NoteService service) =>
    service.Delete(id) ? Results.NoContent() : Results.NotFound());

app.Run();