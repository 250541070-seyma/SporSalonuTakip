using System.Threading.Tasks;

namespace SporSalonuTakip.Core
{
    public interface IAiAsistanServisi
    {
        bool YapilandirildiMi { get; }
        Task<string> AntrenmanPlaniOnerAsync(Uye uye, string? ekNot = null);
        Task<string> BeslenmeOnerisiGetirAsync(Uye uye, string? ekNot = null);
        Task<string> SerbestSoruSorAsync(string soru, string? uyeOzeti = null);
    }
}
