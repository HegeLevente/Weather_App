using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weather_App
{
    internal class WeatherInfo
    {
        public class coord
        {
            public double lon { get; set; }
            public double lat { get; set; }
        }

        public class weatcher
        {
            public string main { get; set; }
            public string description { get; set; }

            public string icon { get; set; }

        }

        public class main
        {
            public double temp { get; set; }
            public double pressure { get; set; }
            public double humidity { get; set; }

        }

        public class wind
        {
            public double speed { get; set; }

        }

        public class sys
        {
            public long sunrise { get; set; }

            public long sunset { get; set; }
        }

        public class root
        {
            public coord Coord { get; set; }
            public List<weatcher> Weather { get; set; }
            public main Main { get; set; }

            public wind Wind { get; set; }

            public sys Sys { get; set; }
        }

    }
}
