using System.ComponentModel.DataAnnotations;
using TechToysDomain.Base;

namespace TechToysDomain
{
    public class Fornecedor : BaseEntity
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100)]
        public String Nome { get; set; } = string.Empty;
        public String Email { get; set; } = string.Empty;
        public String Telefone { get; set; } = string.Empty;
        public String Site { get; set; } = string.Empty;
        public override string ToString()
        {
            return $"[ID: {Id}] Nome: {Nome} | Email: {Email} | Telefone: {Telefone} | Site: {Site}";
        }
    }
}
