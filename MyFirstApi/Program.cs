using BookStore.Api.Brokers.Storages;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore.;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BookStore.Api
{
    public partial class Program
    {
        private static void Main(string[] arge)
        {
            WebApplicationBuilder webApplicationBuilder = WebApplication.CreateBuilder(args);
            
            webApplicationBuilder.Services.AddControllers();
            webApplicationBuilder.Services.AddOpenApi();

            webApplicationBuilder.Services.DbContext<StorageBroker>(
                options => options.UseInMemoryDataBase("BookStoreDb")
            );

            webApplicationBuilder.Services.AddScoped<IStorageBroker, StorageBroker>();

            WebAppplication webApplication = webApplicationBuilder.Build();

            if(webApplication.Environment.IsDevelopment())
            {
                webApplication.MapOpenApi();
            }

                webApplication.UseHttpsRedirection();
                webApplication.UseAuthorization();
                webApplication.MapControllers();
                webApplication.Run();
        }
    }
}