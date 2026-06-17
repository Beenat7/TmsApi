using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Scalar.AspNetCore;
using TmsApi;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. DI CONTAINER HOST PARAMETERS
// ==========================================
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;   // Fails fast if singletons try to capture scoped services
    options.ValidateOnBuild = true;  // Validates service container relationships during application startup
});

// ==========================================
// 2. CORE SERVICE REGISTRATIONS
// ==========================================
builder.Services.AddControllers();    // Configures MVC Controller infrastructure services
builder.Services.AddOpenApi();        // Registers engine dependencies needed to emit OpenAPI metadata documents
builder.Services.AddProblemDetails(); // Configures standardized RFC 9457 JSON exception templates

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

// Internal Solution Domain Components
builder.Services.AddSingleton<EnrollmentWorker>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

// Microservice Options Binding & Startup Guardrails
builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart(); // Stops application execution immediately if configuration blocks contain invalid values


var app = builder.Build();


// ==========================================
// 3. MIDDLEWARE EXECUTION PIPELINE
// ==========================================

// 1. Outer Log Wrapper tracking all inbound HTTP operations
app.UseMiddleware<RequestLoggingMiddleware>();

// 2. Environment Toggle Strategy (Exercise 7)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();              // Serves the metadata JSON document at /openapi/v1.json
    app.MapScalarApiReference();   // Mounts interactive interface tools at /scalar/v1
}
else
{
    app.UseExceptionHandler();     // Production standard error interception without leaking traces
}

// Intercepts empty status responses (e.g., bare 404s) and applies the ProblemDetails format
app.UseStatusCodePages();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// ==========================================
// 4. ENDPOINT ROUTING DEFINITIONS
// ==========================================

// Legacy Endpoint
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
})).RequireAuthorization();

// Dedicated Error Pathway Endpoint for ProblemDetails verification (Exercise 6)
app.MapGet("/api/error", () =>
{
    throw new TmsDatabaseException("Simulated database failure for ProblemDetails testing");
});

// 5. Register Controller Routes Last
app.MapControllers();

app.Run();









// var builder = WebApplication.CreateBuilder(args);

// // Add framework services
// builder.Services.AddControllers();
// builder.Services.AddAuthentication();
// builder.Services.AddAuthorization();

// builder.Services.AddSingleton<EnrollmentWorker>();
// builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();


// var app = builder.Build();

// builder.Host.UseDefaultServiceProvider(options =>
// {
//     options.ValidateScopes = true;
//     options.ValidateOnBuild = true;
// });

// builder.Services.AddOptions<PaymentOptions>()
//     .BindConfiguration("Payments")
//     .ValidateDataAnnotations()
//     .ValidateOnStart(); // Crashes process on startup if validations fail


// // --- PIPELINE REGISTRATION ORDER ---

// // 1. Outer Wrapper: Custom Request Logger acts first to trace everything
// app.UseMiddleware<RequestLoggingMiddleware>();

// // 2. Error Handling Slot: Ready to catch downstream bugs and format as ProblemDetails later
// app.UseExceptionHandler("/error"); 

// app.UseHttpsRedirection();

// // 3. Routing Layer
// app.UseRouting();

// // 4. Security Layer
// app.UseAuthentication();
// app.UseAuthorization();

// // 5. Endpoints Layer (Mapped Last)
// app.MapGet("/api/assessments/results", () => Results.Ok(new
// {
//     courseCode = "CS-101",
//     studentId = "S-001",
//     letterGrade = "A"
// })).RequireAuthorization();

// app.Run();






