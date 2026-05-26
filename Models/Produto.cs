using System.ComponentModel.DataAnnotations;

namespace ProjetoUsuario.Models
{
    public class Produto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [Display(Name = "Nome da Carne")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Código é obrigatório")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Categoria é obrigatória")]
        public string Categoria { get; set; } = string.Empty;

        [Display(Name = "Preço (opcional)")]
        public decimal? Preco { get; set; }

        [Display(Name = "Nome do Colaborador")]
        public string? FuncionarioResponsavel { get; set; }
    }
}