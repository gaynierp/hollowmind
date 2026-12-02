using WebRPG.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// TODO: Register API controllers so JavaScript can call GameController.
builder.Services.AddControllers();

// TODO: Restrict this policy to the final client URL before deployment.
builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// TODO: This service keeps the controller thin and owns the current Game object.
builder.Services.AddSingleton<GameService>();

// TODO: Keep OpenAPI while learning and testing the API in the browser.
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// TODO: Keep HTTPS enabled for deployment; local frontend testing can use the HTTP profile.
app.UseHttpsRedirection();
app.UseCors("ClientPolicy");
app.MapControllers();

app.Run();

