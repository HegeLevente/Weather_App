using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Net;

namespace Weather_App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void search_Click(object sender, EventArgs e)
        {
            getWeather();
        }
        string Api_Key = "30a34cc73f3ccca2485f8bff8c168ae1";
        void getWeather()
        {
            using (WebClient client = new WebClient())
            {
                string url = string.Format("http://api.openweathermap.org/data/2.5/weather?q={0}&APPID={1}", City.Text, Api_Key);
                var json = client.DownloadString(url);
                WeatherInfo.root Info = JsonConvert.DeserializeObject<WeatherInfo.root>(json);

                iconPic.ImageLocation = "http://openweathermap.org/img/w/" + Info.Weather[0].icon + ".png";
                conditionLabel.Text = Info.Weather[0].main;
                detailsLabel.Text = Info.Weather[0].description;
                sunsetLabel.Text = convertDate(Info.Sys.sunset).ToShortTimeString();
                sunriseLabel.Text = convertDate(Info.Sys.sunrise).ToShortTimeString();
                windSpeedLabel.Text = Info.Wind.speed.ToString();
                pressureLabel.Text = Info.Main.pressure.ToString();
            }
        }
        DateTime convertDate(long milisec)
        {
            DateTime firstDay = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc).ToLocalTime();
            firstDay = firstDay.AddMilliseconds(milisec).ToLocalTime();
            return firstDay;
        }
    }
}
