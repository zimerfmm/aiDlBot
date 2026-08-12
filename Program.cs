using aiDlBot.Modules.dlService;
using aiDlBot.Modules.dlService.Config;
using aiDlBot.Modules.dlService.Interfaces;
using aiDlBot.Modules.dlService.Models;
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
    var authService = scope.ServiceProvider.GetRequiredService<IDlUserInitializer>();

    var userInfo = await authService.GetUserInfoAsync(scope.ServiceProvider.GetRequiredService<UserInfo>());

    DLNodeTree mainTreeId = await scope.ServiceProvider.GetRequiredService<IDLNodeService>().InitNodesByCourseId("1450");

    List<int> lst = DLTreeParse.Parse(mainTreeId);

    DLTaskData dLTask = await scope.ServiceProvider.GetRequiredService<DLTaskService>().SendSolution(lst[0], """
        unsigned __bits(8) IN1[28];    // массив с указанием размера (без __in нельзя)
        unsigned __out __bits(16) OUT1;     // результат 2 байта

        void main()
        {
            unsigned __bits(16) count = 0;
            unsigned __bits(8) i = 0;
            unsigned __bits(8) current;
            unsigned __bits(8) next;

            while (1) {
                current = IN1[i];

                if (current == '#') {
                    break;
                }

                next = IN1[i + 1];

                if (next == '#') {
                    break;
                }

                if (current == 'A' && next == 'B') {  // используем символы вместо ASCII
                    count = count + 1;
                }

                i = i + 1;

                if (i >= 27) break;  // защита от выхода за границы
            }

            OUT1 = count;
        }
        """, ".mpc");

}


app.MapControllers();

app.Run();