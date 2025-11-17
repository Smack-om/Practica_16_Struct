using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Temperature_16_4
{
    internal struct Weather
    {
        public string city;
        public double? Temperature;

        public Weather(string city, double? Temperature)
        {
            this.city = city;
            this.Temperature = Temperature;
        }

        public override string ToString()
        {
            if (Temperature == null) return $"{city}: Нет данных";
            return $"{city}: {Temperature}°C";
        }
    }
}
