using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace BackofficeApp.Utils
{
    // Esta classe substitui o BoolConverters nativo.
    // Ela é instanciável no XAML como um recurso e expõe os métodos SelectString e Not 
    // que são usados através da sintaxe ConverterMethod.
    public class CustomBoolConverter : IValueConverter
    {
        /// <summary>
        /// Implementa a funcionalidade BoolConverters.SelectString.
        /// Ex: ConverterParameter='ValorVerdadeiro|ValorFalso'
        /// </summary>
        public object SelectString(bool value, string? parameter)
        {
            if (string.IsNullOrEmpty(parameter))
            {
                return value.ToString()!;
            }

            // Divide o parâmetro na "|"
            var parts = parameter.Split('|', 2);
            if (parts.Length != 2)
            {
                return value.ToString()!;
            }

            return value ? parts[0] : parts[1];
        }

        /// <summary>
        /// Implementa a funcionalidade BoolConverters.Not (inversão booleana).
        /// </summary>
        public bool Not(bool value)
        {
            return !value;
        }

        // A implementação de IValueConverter é necessária para que a classe possa ser 
        // usada como um recurso XAML e para que o ConverterMethod funcione.
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // O Avalonia usará SelectString/Not diretamente, ignorando este método.
            return value;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}