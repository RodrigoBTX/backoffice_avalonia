using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace BackofficeApp.Utils
{
    // Converte um booleano em uma string com base no ConverterParameter: 'TrueValue|FalseValue'
    // Esta classe substitui a funcionalidade BoolConverters.SelectString.
    public class BoolToStringConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool boolValue && parameter is string paramString)
            {
                // Divide o parâmetro na "|" (espera 'ValorSeVerdadeiro|ValorSeFalso')
                var parts = paramString.Split('|', 2);
                if (parts.Length == 2)
                {
                    return boolValue ? parts[0] : parts[1];
                }
            }
            // Retorna o valor original ou string por defeito se a conversão falhar.
            return value?.ToString();
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}