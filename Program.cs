var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(); // Required for the controller-based template

// 1. Minimum required services for Authentication/Authorization
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

var app = builder.Build();

// 2. Order matters: Setup routing first so the pipeline knows which endpoint is being targeted
app.UseRouting();

// 3. Authenticate and Authorize BEFORE executing the endpoint handler
app.UseAuthentication();
app.UseAuthorization();

// 4. Map the sensitive route and explicitly protect it
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
})).RequireAuthorization(); // Ensures unauthenticated calls return 401 Unauthorized

app.Run();










// var builder = WebApplication.CreateBuilder(args);

// // Add services to the container.

// builder.Services.AddControllers();

// var app = builder.Build();

// // Configure the HTTP request pipeline.

// app.UseHttpsRedirection();

// app.UseAuthorization();

// app.MapControllers();

// app.Run();

