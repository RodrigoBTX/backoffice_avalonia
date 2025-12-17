using Avalonia.Data.Converters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace BackofficeApp.Utils
{
    // Classe estática para fornecer métodos de conversão comuns relacionados a coleções,
    // que são usados com a sintaxe {x:Static ...}.
    public static class CollectionConverters
    {
        // Converte o Count (int) ou uma coleção (ICollection) para um booleano
        // indicando se é nulo ou vazio/zero.
        public static bool IsNullOrEmpty(object? value)
        {
            if (value is null)
            {
                return true;
            }

            // Se for um Count (int)
            if (value is int count)
            {
                return count == 0;
            }

            // Se for uma coleção
            if (value is ICollection collection)
            {
                return collection.Count == 0;
            }

            // Para qualquer outro tipo, assumimos que não está vazio
            return false;
        }
    }
}