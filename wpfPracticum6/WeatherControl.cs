using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace wpfPracticum6
{
    internal class WeatherControl : DependencyObject
    {
        static readonly DependencyProperty TemperatureProperty;
        int temperature;
        string windDirection;
        int windSpeed;

        public int Temperature
        {
            get => (int)GetValue(TemperatureProperty);
            set => SetValue(TemperatureProperty, value);
        }
        enum precipitation
        {
            sunny = 0,
            cloudy = 1,
            rainy = 2,
            snowy = 3,
        }

        static WeatherControl()
        {
            TemperatureProperty = DependencyProperty.Register(

                nameof(Temperature),
                typeof(int),
                typeof(WeatherControl),
                new FrameworkPropertyMetadata(
                    0,
                    FrameworkPropertyMetadataOptions.Journal |
                    FrameworkPropertyMetadataOptions.AffectsMeasure,
                    null,
                    new CoerceValueCallback(TempCoerce)),
                new ValidateValueCallback(TempValid));
        }

        private static bool TempValid(object value)
        {
            int b = (int)value;
            if (b > 50 || b < -50)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private static object TempCoerce(DependencyObject d, object baseValue)
        {
            int b = (int)baseValue;
            if (b > 50 || b < -50)
            {
                return 0;
            }
            else
            {
                return baseValue;
            }
        }
    }
}
