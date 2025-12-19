using Microsoft.EntityFrameworkCore;
using TestAPInet9.DbContexts;

namespace TestAPInet9
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<TravellerContext>(
            dbContextOptions => dbContextOptions.UseSqlServer(
            builder.Configuration["ConnectionStrings:DefaultConnection"]));

            builder.Services.AddControllers();
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
