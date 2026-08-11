using aiDlBot.Modules.dlService;
using aiDlBot.Modules.dlService.Config;
using aiDlBot.Modules.RegisterService;
using AiDlBot.Modules.dlApi;
using AiDlBot.Modules.dlApi.Models;
using System.Net;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.RegisterService();

var app = builder.Build();

app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    var authService = scope.ServiceProvider.GetRequiredService<DlUserInitializer>();

    var userInfo = await authService.GetUserInfoAsync(scope.ServiceProvider.GetRequiredService<UserInfo>());

    var mainTreeId = await scope.ServiceProvider.GetRequiredService<DLNodeService>().InitNodesByCourseId("1450");
}


app.MapControllers();

app.Run();