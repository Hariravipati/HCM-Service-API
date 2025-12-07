using Admin;
using Authentication;
using DBHelper.cs.Interfaces;
using OnBoardingService.Interfaces;
using OnBoardingService.Services;
using System.Runtime.Intrinsics.Arm;
using TheHRPayAdminPortalService.Implementations;
using TheHRPayAdminPortalService.Interfaces;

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
builder.Services.AddScoped<IClientSetup, ClientSetup>();
builder.Services.AddScoped<IDcaPayrollRulesSetup, DcaPayrollRulesSetup>();
builder.Services.AddScoped<IMasterData, MasterData>();
builder.Services.AddScoped<IOrganizationSetup, OrganizationSetup>();
builder.Services.AddScoped<IDapper, DPP>();
builder.Services.AddScoped<IDapperTransactionHelper, DapperTransactionHelper>();
builder.Services.AddScoped<IClientOnboardigMasters, ClientOnboardingMasters>();
//Functionality Services





builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
