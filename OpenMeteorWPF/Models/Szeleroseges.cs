using System;
using System.Collections.Generic;
using System.Text;

namespace OpenMeteorWPF.Models
{
    public class Szeleroseges
    {
        public Hourly2 hourly2 { get; set; }

        public Szeleroseges(Hourly2 givenHourly)
        {

            this.hourly = givenHourly;
        }


    };


    public class Hourly2 {

        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }

        public List<double> windSpeed { get; set; }

         
    }



}
