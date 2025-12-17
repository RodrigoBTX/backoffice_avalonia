using ReactiveUI.Fody.Helpers;
using System;

namespace BackofficeApp.Models
{
    /// <summary>
    /// Representa um utilizador da aplicação. Contém dados persistentes e propriedades 
    /// temporárias para a edição (como a NovaPassword).
    /// </summary>
    public class Utilizador : ICloneable
    {
        // --- Propriedades Persistentes (Mapeadas para a Base de Dados) ---
        public string Stamp { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Iniciais { get; set; } = string.Empty;
        public int Pin { get; set; }

        public bool IsAdmin { get; set; }
        public bool IsBackoffice { get; set; }
        public bool IsWorker { get; set; }

        // --- Propriedades de Edição (Usadas no ViewModel) ---

        /// <summary>
        /// Propriedade temporária usada para receber a nova password no formulário de edição/criação.
        /// O valor não é persistido no modelo após a gravação na DB.
        /// Este campo resolve o erro CS1061 'NovaPassword'.
        /// </summary>
        [Reactive]
        public string NovaPassword { get; set; } = string.Empty;

        // Propriedade de controle de estado para o ViewModel
        public bool IsNew => string.IsNullOrEmpty(Stamp);

        // --- Métodos de Suporte ---
        public override string ToString() => Nome;

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public Utilizador CloneUtilizador() => (Utilizador)Clone();
    }
}