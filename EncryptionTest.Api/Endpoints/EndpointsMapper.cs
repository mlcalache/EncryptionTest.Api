namespace TestEncryption.Api;

public static class Endpoints
{
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapLoginEndpoints();
        app.MapWeatherEndpoints();
        app.MapWhateverEntityEndpoints();
    }
}
