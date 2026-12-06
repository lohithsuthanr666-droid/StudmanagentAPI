var builder = WebApplication.CreateBuilder(args);

// Register controllers.
builder.Services.AddControllers();

// Register Swagger/OpenAPI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Turn on Swagger and its web page.
app.UseSwagger();
app.UseSwaggerUI();

// Opening the base address redirects to the Swagger page.
app.MapGet("/", () => Results.Redirect("/swagger"));

app.UseAuthorization();

// Connect controller routes.
app.MapControllers();

app.Run();
