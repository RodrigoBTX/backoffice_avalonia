using System;
using ReactiveUI.Fody.Helpers;

namespace BackofficeApp.Models
{
    /// <summary>
    /// Representa um parâmetro de configuração ou definição da aplicação.
    /// Esta estrutura foi adaptada para corresponder ao output do 'sp_get_params'.
    /// </summary>
    public class Parametro : ICloneable
    {
        // Corresponde a 'str_nome'
        public string Nome { get; set; } = "";

        // Corresponde a 'str_id' (É um string, não um int como na versão anterior)
        public string Id { get; set; } = "";

        // Corresponde a 'int_tipo'
        public int Tipo { get; set; }

        // Corresponde a 'str_stamp_app'
        public string AppStamp { get; set; } = "";

        // Corresponde a 'str_stamp_setting'
        public string SettingStamp { get; set; } = "";

        // Propriedades para edição
        [Reactive] public string NovoValor { get; set; } = "";

        // Propriedade de controle de estado para o ViewModel
        public bool IsNew => string.IsNullOrEmpty(SettingStamp);

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public Parametro CloneParametro() => (Parametro)Clone();
    }
}