using WebRPG.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// STEPS:
// 1. Register controllers with AddControllers().
// 2. Call MapControllers() below so routes such as /api/game/state work.
builder.Services.AddControllers();

// STEPS:
// 1. Keep this open policy while developing the local Client folder.
// 2. When deploying, replace AllowAnyOrigin() with the real frontend URL.
// 3. Keep AllowAnyHeader() and AllowAnyMethod() only if the frontend needs them.
builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// STEPS:
// 1. Register GameService with dependency injection.
// 2. Let GameController receive it in its constructor.
// 3. Keep one game instance during this simple single-player MVP.
builder.Services.AddSingleton<GameService>();

// STEPS:
// 1. Keep OpenAPI enabled while testing endpoints.
// 2. Open the generated API document when you need to inspect routes.
// 3. Remove it only if the final project no longer needs API documentation.
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// STEPS:
// 1. Use the HTTP launch profile while testing the local Client folder.
// 2. Keep HTTPS redirection for a deployed application.
// 3. If the browser reports a local redirect problem, run the HTTPS profile instead.
app.UseHttpsRedirection();
app.UseCors("ClientPolicy");
app.MapControllers();

app.Run();

