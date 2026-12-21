using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SporSalonuTakip.Core;
using SporSalonuTakip.Data;
using SporSalonuTakip.Services;
using System;
using System.IO;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var host = CreateHostBuilder().Build();

            // Veritabanını oluştur, örnek verileri yükle ve süresi dolan üyelikleri güncelle
            var dbContext = host.Services.GetRequiredService<SporSalonuDbContext>();
            SeedData.Baslat(dbContext);
            host.Services.GetRequiredService<UyeServisi>().SuresiDolanlariGuncelle();

            Application.Run(new AccordionTabbedShellForm(host.Services));
        }

        static IHostBuilder CreateHostBuilder()
        {
            var dbYolu = Path.Combine(AppContext.BaseDirectory, "sporsalonu.db");

            var builder = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddDbContext<SporSalonuDbContext>(
                        options => options.UseSqlite($"Data Source={dbYolu}"),
                        ServiceLifetime.Singleton,
                        ServiceLifetime.Singleton);

                    services.AddSingleton(typeof(IRepository<>), typeof(GenericRepository<>));
                    services.AddSingleton<UyeServisi>();
                    services.AddSingleton<OdemeServisi>();
                    services.AddSingleton<RaporServisi>();
                    services.AddSingleton<IAiAsistanServisi>(_ => new GeminiAiAsistanServisi());

                    services.AddTransient<Views.OzetView>();
                    services.AddTransient<Views.UyelerView>();
                    services.AddTransient<Views.AntrenorlerView>();
                    services.AddTransient<Views.PaketlerView>();
                    services.AddTransient<Views.OdemelerView>();
                    services.AddTransient<Views.GirisKayitlariView>();
                    services.AddTransient<Views.AiAsistanView>();


                });

            return builder;
        }
    }
}
