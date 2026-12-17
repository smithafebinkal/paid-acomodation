using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pgvector.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StarlingHome.Api.Configuration;
using StarlingHome.Api.Data;
using StarlingHome.Api.Services;
using StarlingHome.Api.Services.AI;
using StarlingHome.Api.Services.Background;
using StarlingHome.Api.Services.Enquiry;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var cs = Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:Postgres.");
builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(cs, npgsql => npgsql.UseVector()));

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Configure Jwt:Key (32+ characters).");
var issuer = builder.Configuration["Jwt:Issuer"] ?? "StarlingHome";
var audience = builder.Configuration["Jwt:Audience"] ?? "StarlingHomeWeb";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = true, ValidIssuer = issuer,
        ValidateAudience = true, ValidAudience = audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30)
    };
});
builder.Services.AddAuthorization();

var origins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:3000"];
builder.Services.AddCors(o => o.AddPolicy("Website", p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.Configure<GeminiOptions>(
    builder.Configuration.GetSection(GeminiOptions.SectionName));
builder.Services.Configure<AccommodationEmbeddingOptions>(
    builder.Configuration.GetSection(AccommodationEmbeddingOptions.SectionName));
builder.Services.Configure<AccommodationSearchOptions>(
    builder.Configuration.GetSection(AccommodationSearchOptions.SectionName));
builder.Services.AddHttpClient<IEnquiryUnderstandingAgent, EnquiryUnderstandingAgent>();
builder.Services.AddHttpClient<IEmailDraftGenerator, GeminiEmailDraftGenerator>();
builder.Services.AddHttpClient<IEmbeddingService, GeminiEmbeddingService>((serviceProvider, httpClient) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<GeminiOptions>>().Value;
    var timeoutSeconds = options.TimeoutSeconds > 0 ? options.TimeoutSeconds : 60;
    httpClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
});
builder.Services.AddScoped<IAccommodationEmbeddingService, AccommodationEmbeddingService>();
builder.Services.AddScoped<IAccommodationSearchService, AccommodationSearchService>();
builder.Services.AddScoped<EnquiryReplyAgent>();
builder.Services.AddScoped<IEnquiryProcessor, EnquiryProcessor>();
builder.Services.AddScoped<IRoomAvailabilityService, RoomAvailabilityService>();
builder.Services.AddHostedService<EnquiryProcessingWorker>();

var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.UseCors("Website");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db);
    }
    catch (Exception ex)
    {
        app.Logger.LogCritical(ex,
            "Database startup failed. Configure DATABASE_URL or ConnectionStrings:Postgres and verify that PostgreSQL is reachable.");
    }
}
app.Run();
