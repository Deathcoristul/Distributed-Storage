using FluentScheduler;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using StorageManager;
using StorageManager.Contexts;
using StorageManager.Models;
using StorageManager.Registries;
using StorageManager.Services;
using System.Text;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(o =>
{
    o.AddPolicy("FullyOpenCorsPolicy", builder =>
    {
        builder.SetIsOriginAllowed(a => true)
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();
    });
});

builder.Services.AddControllers();

builder.Host.UseSerilog((context, services, configuration) => {
    configuration.ReadFrom.Configuration(context.Configuration)
      .ReadFrom.Services(services)
      .Enrich.FromLogContext();
});
builder.Services.AddDbContext<StorageDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StorageDb")));

string? jwtSecret = builder.Configuration["Jwt:Secret"];
string? jwtIssuer = builder.Configuration["Jwt:Issuer"];
string? jwtAudience = builder.Configuration["Jwt:Audience"];

// scope factory should be for background work
builder.Services.AddSingleton(sp => sp.GetRequiredService<IServiceScopeFactory>());

builder.Services.AddScoped<IUacService, UacService>();
builder.Services.AddScoped<IFileService, FileService>();

if (jwtSecret != null)
{
    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true
        };
    });
}
builder.Services.AddOpenApi();

WebApplication app = builder.Build();

List<StorageNode>? nodes = builder.Configuration.GetSection("StorageNodes").Get<List<StorageNode>>();
if (nodes != null)
{
    using IServiceScope scope = app.Services.CreateScope();
    StorageDbContext db = scope.ServiceProvider.GetRequiredService<StorageDbContext>();

    if (db.StorageNodes.Any())
    {
        db.StorageNodes.RemoveRange(db.StorageNodes);
        db.SaveChanges();
    }

    IEnumerable<StorageNode> entities = nodes.Select(o => new StorageNode
    {
        NodeId = o.NodeId,
        IPAddress = o.IPAddress,
        Port = o.Port,
        IsAlive = o.IsAlive
    });
    db.StorageNodes.AddRange(entities);
    db.SaveChanges();

    Utils.REPLICATION_FACTOR = entities.Count();
}
JobManager.Initialize(new FluentRegistry(app));
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("FullyOpenCorsPolicy");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
