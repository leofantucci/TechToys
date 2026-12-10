using System.ComponentModel.DataAnnotations;
using TechToysDomain.Base;

namespace TechToysDomain
{
    public class Item : BaseEntity
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100)]
        public String Nome { get; set; } = string.Empty;
        public String Unidade_Medida { get; set; } = string.Empty;
    }
}
