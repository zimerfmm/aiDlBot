using aiDlBot.Modules.dlService;
using aiDlBot.Modules.dlService.Config;
using aiDlBot.Modules.dlService.Interfaces;
using AiDlBot.Modules.dlApi;
using Microsoft.Extensions.Caching.Memory;
using System.Net;

namespace aiDlBot.Modules.RegisterService
{
    public static class ServiceExtensions
    {
        public static IServiceCollection RegisterService(this IServiceCollection services)
        {
            var cookieContainer = new CookieContainer();

            var myUserInfo = new UserInfo
            {
                Id = "190780",
                Password = ""
            };
            services.AddSingleton(myUserInfo);
            services.AddSingleton(cookieContainer);
            services.AddMemoryCache();

            services.AddHttpClient<IDlAuthService, DlAuthService>()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    CookieContainer = cookieContainer,
                    UseCookies = true
                });

            services.AddHttpClient<IDlUserInitializer, DlUserInitializer>()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    CookieContainer = cookieContainer,
                    UseCookies = true
                });

            services.AddHttpClient<IDLCourseService, DLCourseService>()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    CookieContainer = cookieContainer,
                    UseCookies = true
                });

            services.AddHttpClient<IDLNodeService, DLNodeService>()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    CookieContainer = cookieContainer,
                    UseCookies = true
                });

            services.AddHttpClient<DLTaskService>()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    CookieContainer = cookieContainer,
                    UseCookies = true
                });

            return services;
        }
    }
}
