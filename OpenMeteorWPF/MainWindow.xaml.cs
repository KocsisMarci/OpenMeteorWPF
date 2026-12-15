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



            //MessageBox.Show("Hajnali hő:" + hetnapos.hourly.temperature_2m[0].ToString());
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

            List<string> megfeleloek = new List<string> { };


            int adott = napszam.SelectedIndex;

            string latitude = "48.1033"; //Pontos vesszőt kellett volna használnom, amúgy ez kiszedhető lehetne, mert ezt adtam végül default Textnek  a lat-nak

            string longitude = "20.7781"; //Pontos vesszőt kellett volna használnom, amúgy ez kiszedhető lehetne, mert ezt adtam végül default Textnek  a longi-nak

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

            szeleroseges = await SzelerosegesService.GetSzeleroseges(url);



            int mennyi = 0;

			List<string> megfeleloTimeok = new List<string> { };

            int index = 0;
			foreach (var elem in szeleroseges.hourly.time) {
                mennyi++;

                string idopont = elem.Split('T')[1];

                string oraResze = idopont.Split(':')[0];


                List<string> adottak = new List<string> {"04","05","06","07","08","09","010"};

               
                if (adottak.Contains(oraResze))
                {

                    string homerseklet = szeleroseges.hourly.temperature_2m[index].ToString();
                    string szeleroseg = szeleroseges.hourly.wind_speed_10m[index].ToString();

                    string ido = elem.Split('T')[0] + " " + elem.Split('T')[1];

                    string teljesCsapat = "Dátum: " + ido + " hőmérséklet: " + homerseklet + " °C szélerőség: " + szeleroseg + " km/h";
					megfeleloTimeok.Add(teljesCsapat);

					//MessageBox.Show("Tartalmazza");
				}
				else
                {
                    //MessageBox.Show("Nem tartalmazza");
                }

                //MessageBox.Show(megfeleloNapok.Count.ToString());
                //MessageBox.Show(megfeleloIdok.Count.ToString());

                index++;
            }

			idok.ItemsSource = megfeleloTimeok.Distinct().ToList();

            idok.Items.Refresh();


		}
    } 
}