using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace BackofficeApp.Utils
{
    /// <summary>
    /// Converte um objeto para um valor booleano, verificando se é null.
    /// É usado no XAML para controlar a visibilidade ou estado de ativação de elementos.
    /// </summary>
    public class IsNullConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (targetType != typeof(bool) && targetType != typeof(bool?))
                // Permitir que o XAML binding determine o tipo de destino, mas garantir que é um bool
                return value == null;

            bool isNull = value == null;

            // Se o parâmetro for 'Invert', retorna o oposto (e.g., IsNotNull)
            if (parameter is string paramString && paramString.Equals("Invert", StringComparison.OrdinalIgnoreCase))
            {
                return !isNull;
            }

            return isNull;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            // A conversão inversa não é necessária para este utilitário.
            throw new NotImplementedException();
        }
    }
}