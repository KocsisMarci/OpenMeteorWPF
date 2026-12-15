using System;
using System.Collections.Generic;
using System.Text;

namespace OpenMeteorWPF.Models
{
    public class Szeleroseges
    {
        public Hourly2 hourly2 { get; set; }

        public Szeleroseges(Hourly2 hourly2)  //sokáig givenHourly volt a neve, és emiatt hibát kaptam
        {

            this.hourly2 = hourly2;
        }


    };


    public class Hourly2 {

        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }

        public List<double> wind_speed_10m { get; set; } 
		//Sokáig hibára futott, mert nem a hourly windspeedet pipáltam be hanem a currentet


	}



}
