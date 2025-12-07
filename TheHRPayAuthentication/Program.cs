using Authentication;
using DBHelper.cs.Interfaces;
using TheHRPayAuthenticationService.Interfaces;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddAuthentication("BasicAuthentication")
    .AddScheme<BasicAuthenticationOptions, CustomAuthenticationHandler>("BasicAuthentication", null);
// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
   
});



//Globol Services
builder.Services.AddMemoryCache();
builder.Services.AddScoped<ICustomAuthenticationManager, CustomAuthenticationManager>();
builder.Services.AddScoped<IConnectionStringService, ConnectionStringService>();
builder.Services.AddScoped<IDapper, DPP>();

//Functionality Services
builder.Services.AddScoped<ITheHRPayRoles, TheHRPayRoles>();
builder.Services.AddScoped<IRoleAuthentication, RoleAuthentication>();
builder.Services.AddScoped<IMenu, Menu>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
 
    app.UseSwagger();
    app.UseSwaggerUI();
 

app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.UseAuthentication(); // Make sure this comes before UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();
