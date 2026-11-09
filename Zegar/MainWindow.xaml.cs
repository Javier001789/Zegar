using System;
using System.Globalization;
using System.Windows;
using System.Windows.Threading;

namespace Zegar
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private CultureInfo pl = new CultureInfo("pl-PL");

        public MainWindow()
        {
            InitializeComponent();

            // показать время сразу, а не 00:00:00
            Odswiez();

            // таймер раз в секунду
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
        }
    }
}