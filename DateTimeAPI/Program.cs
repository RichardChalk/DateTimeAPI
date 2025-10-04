
namespace DateTimeAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            // Returnerar current date and time i både UTC och 'local time'
            // Exempel på Endpoint
            // https://localhost:7185/now
            app.MapGet("/now", () => new
            {
                // 'DateTimeOffset' representerar ett datum och klockslag inklusive
                // tidszonsförskjutningen från UTC (t.ex. 2025-10-03 17:20:00 +02:00),
                // så du vet exakt vilken “väggtid” det var och hur den förhåller sig till UTC
                // https://learn.microsoft.com/sv-se/dotnet/api/system.datetimeoffset?view=net-9.0
                utc = DateTimeOffset.UtcNow,
                local = DateTimeOffset.Now
            });

            app.Run();
        }
    }
}
