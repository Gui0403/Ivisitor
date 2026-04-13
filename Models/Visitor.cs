using System.ComponentModel.DataAnnotations;

namespace IVisitor.Models
{
    public class VisitorModel
    {
        public int Id { get; set; }
        public DateTime VisitEntry { get; set; }
        public DateTime VisitExit { get; set; }

        [Required(ErrorMessage = "O campo do Posto é obrigatório.")]
        public string? posto { get; set; }

        [Required(ErrorMessage = "O campo do Nome é obrigatório.")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O campo da OM é obrigatório.")]
        public string? om { get; set; }

        [Required(
            ErrorMessage = "O campo do IDT é obrigatório. E deve ter 10 Digitos Exemplo: 1234567890."
        )]
        public int? Idt { get; set; }

        [Required(ErrorMessage = "O campo do Visitado é obrigatório.")]
        public string? visitado { get; set; }
    }
}
