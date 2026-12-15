using System;
using System.Collections.Generic;
using System.Text;

namespace TemperatureApp
{
    internal class TemperatureRecord
    {
        public int Day;
        public double Temp;

        public TemperatureRecord(int day, double temp)
        {
            Day = day;
            Temp = temp;
        }
    }
}
