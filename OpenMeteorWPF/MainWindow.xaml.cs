using OpenMeteorWPF.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using OpenMeteorWPF.Services;
using System.ComponentModel.DataAnnotations;
namespace OpenMeteorWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Hetnapos hetnapos = null;

        Szeleroseges szeleroseges = null;
        HttpClient client=new HttpClient();
        string hetnapos_url = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&hourly=temperature_2m,snowfall,precipitation";
        public MainWindow()
        {
            InitializeComponent();

            LoadOpenMeteo();
        }

        private async void LoadOpenMeteo() {
             hetnapos = await HetnaposService.GetHetNapos(hetnapos_url);

            List<string> napok = new List<string> { };

            List<string> orak = new List<string> { };
            if (hetnapos != null) {

                foreach (var a in hetnapos.hourly.time) {
                    napok.Add(a.Split('T')[0]);
                    orak.Add(a.Split('T')[1]);
                    a.Split('T');
                }

                nap.ItemsSource = napok.Distinct().ToList();
                ora.ItemsSource = orak.Distinct().ToList();
                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
                getHo();
            }



            MessageBox.Show("Hajnali hő:" + hetnapos.hourly.temperature_2m[0].ToString());
        }

        private void getHo()
        {
            if (hetnapos != null) {

                try
                {
                    int index = nap.SelectedIndex * 24 + ora.SelectedIndex;
                    fok.Content = hetnapos.hourly.temperature_2m[index] + " °C";
					csap.Content = hetnapos.hourly.precipitation[index] + " mm";

				}

				catch (ArgumentOutOfRangeException ex) { 
                
                }
            }
       
        }


        private void napChanged(object sender, RoutedEventArgs e) {
            getHo();
        }

        private void oraChanged(object sender, RoutedEventArgs e)
        {
            getHo();
        }



        private async void keres(object sender, RoutedEventArgs e) {
            //azért csináltam új url változót, hogy az órai munkát ne piszkáljam meg.

            int adott = napszam.SelectedIndex;

            string latitude = "48.1033"; //Pontos vesszőt kellett volna használnom

            string longitude = "20.7781"; //Pontos vesszőt kellett volna használnom

			if (lat.Text != "" && longi.Text != "") {
                latitude = lat.Text;
                longitude = longi.Text;
            }

            //Ha valamelyik üres, akkor alapértelmezetten Miskolcról kérdezek le adatokat.

            string url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&hourly=temperature_2m,wind_speed_10m&forecast_days=";

            //Igazából rájöttem arra, hogyha csak a napok számát váltjuk akkor csak az egyenlőség jel után van változás
            switch (adott) {
                case 0:
                    url += "1";
                    break;

                case 1:
                    url += "4";
                    break;

                case 2:
                    url += "7";
                    break;

                case 3:
                    url += "14";
                    break;

                case 4:
                    url += "16";
                    break;

                default:
                    url+="7";
                    break;
            }

            MessageBox.Show(url);
            szeleroseges = await SzelerosegesService.GetSzeleroseges(url);

			MessageBox.Show(szeleroseges.ToString());




		}
    } 
}