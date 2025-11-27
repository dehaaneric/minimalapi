namespace MinimalApiVersioning.Endpoints
{
    public static class PatientEndpoints
    {
        public static void MapPatientEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/patients", () => Results.Ok("List of patients"));
            app.MapGet("/patients/{id}", (int id) =>
            {
                return Results.Ok(new Patient(id, $"Patient {id}"));
            });
        }
    }

    public sealed record Patient(int Id, string Name);
}
