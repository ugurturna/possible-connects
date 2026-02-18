using System;
using System.Net.Http;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string url = "https://v0-ddepinfo.vercel.app/";

        // 1️⃣ Önce GET isteği atalım
        using (HttpClient client = new HttpClient())
        {
            try
            {
                Console.WriteLine("GET isteği atılıyor...");

                HttpResponseMessage response = await client.GetAsync(url);
                string content = await response.Content.ReadAsStringAsync();

                Console.WriteLine("GET cevabı:");
                Console.WriteLine(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine("GET sırasında hata:");
                Console.WriteLine(ex.Message);
            }
        }

        // 2️⃣ Sonra browser açmayı deneyelim
        try
        {
            Console.WriteLine("Browser açılıyor...");

            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });

            Console.WriteLine("Browser başarıyla açıldı.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Browser açılamadı:");
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("İşlem tamamlandı.");
    }
}
