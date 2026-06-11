using Microsoft.Extensions.DependencyInjection;

public class EnrollmentWorker
{
    private readonly IServiceScopeFactory _scopeFactory;

    public EnrollmentWorker(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public void ProcessBatch()
    {
        // Create a short-lived scope that disposes cleanly when finished
        using var scope = _scopeFactory.CreateScope();
        
        // Resolve the scoped service from this scope's context provider
        var enrollmentService = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();
        
        // Safely perform batch operations here...
    }
}