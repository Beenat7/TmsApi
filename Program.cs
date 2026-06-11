var builder = WebApplication.CreateBuilder(args);

// Add framework services
builder.Services.AddControllers();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddSingleton<EnrollmentWorker>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();


var app = builder.Build();

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart(); // Crashes process on startup if validations fail


// --- PIPELINE REGISTRATION ORDER ---

// 1. Outer Wrapper: Custom Request Logger acts first to trace everything
app.UseMiddleware<RequestLoggingMiddleware>();

// 2. Error Handling Slot: Ready to catch downstream bugs and format as ProblemDetails later
app.UseExceptionHandler("/error"); 

app.UseHttpsRedirection();

// 3. Routing Layer
app.UseRouting();

// 4. Security Layer
app.UseAuthentication();
app.UseAuthorization();

// 5. Endpoints Layer (Mapped Last)
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
})).RequireAuthorization();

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

