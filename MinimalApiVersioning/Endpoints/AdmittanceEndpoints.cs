namespace MinimalApiVersioning.Endpoints
{
    public static class AdmittanceEndpoints
    {
        public static void MapAdmittanceEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/admittances", () => Results.Ok("List of admittances"));
            
            app.MapGet("/admittances/{id}", (int id) => Results.Ok($"Admittance details for ID: {id} v1")).MapToApiVersion(1);
            app.MapGet("/admittances/{id}", (int id) => Results.Ok($"Admittance details for ID: {id} v2")).MapToApiVersion(2);
        }
    }
}
