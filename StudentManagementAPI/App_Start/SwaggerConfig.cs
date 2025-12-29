using System.Web.Http;
using WebActivatorEx;
using StudentManagementAPI;
using Swashbuckle.Application;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace StudentManagementAPI
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                    {
                        c.SingleApiVersion("v1", "StudentManagementAPI");
                    })
                .EnableSwaggerUi(c =>
                    {
                    });
        }
    }
}
