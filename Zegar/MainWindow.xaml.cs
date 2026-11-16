using System;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Zegar
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private CultureInfo pl = new CultureInfo("pl-PL");


        private static readonly HttpClient client = new HttpClient();


        private const string UrlWarszawa =
            "https://api.open-meteo.com/v1/forecast?latitude=52.23&longitude=21.01" +
            "&current=temperature_2m,relative_humidity_2m,wind_speed_10m";

        private const string UrlKrakow =
            "https://api.open-meteo.com/v1/forecast?latitude=50.06&longitude=19.94" +
            "&current=temperature_2m,relative_humidity_2m,wind_speed_10m";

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
            await PobierzPogode(UrlWarszawa);
        }

        private async void btnKrakow_Click(object sender, RoutedEventArgs e)
        {
            await PobierzPogode(UrlKrakow);
        }


        private async Task PobierzPogode(string url)
        {
            txtWynik.Text = "";
            txtCzas.Text = "";
            txtStatus.Text = "Pobieram...";
            btnWarszawa.IsEnabled = false;
            btnKrakow.IsEnabled = false;

            Stopwatch sw = new Stopwatch();
            sw.Start();

            try
            {
                string json = await client.GetStringAsync(url);
                sw.Stop();

                double sekundy = sw.Elapsed.TotalSeconds;



                txtWynik.Text = json;
                txtStatus.Text = "Pobrano o " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                sw.Stop();
                txtStatus.Text = "Błąd: " + ex.Message;
            }
            finally
            {
                btnWarszawa.IsEnabled = true;
                btnKrakow.IsEnabled = true;
            }
        }
    }
}