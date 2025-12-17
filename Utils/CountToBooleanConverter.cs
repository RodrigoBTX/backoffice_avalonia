using Avalonia.Data.Converters;
using System;
using System.Collections;
using System.Globalization;

// IMPORTANTE: O namespace deve corresponder a 'clr-namespace:BackofficeApp.Utils' no XAML.
namespace BackofficeApp.Utils
{
    /// <summary>
    /// Converte a contagem de uma coleção (ou um int) para um booleano:
    /// Retorna True se a contagem for 0 (vazia/nula), caso contrário False.
    /// </summary>
    public class CountToBooleanConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            int count = -1; // Usar -1 para indicar que não foi possível determinar a contagem

            if (value is int intValue)
            {
                count = intValue;
            }
            // Verifica se é uma coleção que implementa a interface ICollection (como ObservableCollection)
            else if (value is ICollection collection)
            {
                count = collection.Count;
            }

            // Retorna True se a contagem for 0 ou se o valor for null
            return count == 0 || value == null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}