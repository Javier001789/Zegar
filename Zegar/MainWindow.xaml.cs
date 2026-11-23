using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Zegar
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private CultureInfo pl = new CultureInfo("pl-PL");

        
        private static readonly HttpClient client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        private const string UrlWarszawa =
            "https://api.open-meteo.com/v1/forecast?latitude=52.23&longitude=21.01" +
            "&current=temperature_2m,wind_speed_10m,weather_code";

        private const string UrlKrakow =
            "https://api.open-meteo.com/v1/forecast?latitude=50.06&longitude=19.94" +
            "&current=temperature_2m,wind_speed_10m,weather_code";

        public MainWindow()
        {
            InitializeComponent();

            Odswiez();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => Odswiez();
            timer.Start();
        }

        private void Odswiez()
        {
            DateTime teraz = DateTime.Now;
            txtGodzina.Text = teraz.ToString("HH:mm:ss");
            txtData.Text = teraz.ToString("dddd, d MMMM yyyy", pl);
            txtTydzien.Text = "Tydzień " + ISOWeek.GetWeekOfYear(teraz);
        }

        private async void btnWarszawa_Click(object sender, RoutedEventArgs e)
        {
            await PobierzPogode(UrlWarszawa, "Warszawa");
        }

        private async void btnKrakow_Click(object sender, RoutedEventArgs e)
        {
            await PobierzPogode(UrlKrakow, "Kraków");
        }

       
        private async Task PobierzPogode(string url, string miasto)
        {
            WyczyscWynik();
            txtStatus.Text = "Pobieram...";
            btnWarszawa.IsEnabled = false;
            btnKrakow.IsEnabled = false;

            try
            {
                string json = await client.GetStringAsync(url);

                
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    JsonElement root = doc.RootElement;
                    JsonElement current = root.GetProperty("current");
                    JsonElement units = root.GetProperty("current_units");

                    double temperatura = current.GetProperty("temperature_2m").GetDouble();
                    double wiatr = current.GetProperty("wind_speed_10m").GetDouble();
                    int kod = current.GetProperty("weather_code").GetInt32();

                    string jednostkaTemp = units.GetProperty("temperature_2m").GetString();
                    string jednostkaWiatr = units.GetProperty("wind_speed_10m").GetString();

                   
                    txtMiasto.Text = miasto;
                    txtTemperatura.Text = temperatura.ToString("0.0", pl) + " " + jednostkaTemp;
                    txtWiatr.Text = "Wiatr: " + wiatr.ToString("0.0", pl) + " " + jednostkaWiatr;
                    txtOpis.Text = OpisPogody(kod);
                }

                txtStatus.Text = "Pobrano o " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception)
            {
              
                WyczyscWynik();
                txtBlad.Text = "Nie udało się pobrać pogody";
                txtStatus.Text = "";
            }
            finally
            {
                btnWarszawa.IsEnabled = true;
                btnKrakow.IsEnabled = true;
            }
        }

        private void WyczyscWynik()
        {
            txtMiasto.Text = "";
            txtTemperatura.Text = "";
            txtWiatr.Text = "";
            txtOpis.Text = "";
            txtBlad.Text = "";
        }

        
        private string OpisPogody(int kod)
        {
            return kod switch
            {
                0 => "Bezchmurnie",
                >= 1 and <= 3 => "Zachmurzenie",
                45 or 48 => "Mgła",
                >= 61 and <= 65 => "Deszcz",
                >= 71 and <= 75 => "Śnieg",
                95 => "Burza",
                _ => "Nieznana pogoda"
            };
        }
    }
}