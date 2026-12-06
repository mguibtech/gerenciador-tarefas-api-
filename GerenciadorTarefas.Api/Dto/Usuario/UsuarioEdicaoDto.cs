using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefas.Api.Dto.Usuario
{
    public class UsuarioEdicaoDto
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo Nome deve ter entre 2 e 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Sobrenome é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo Sobrenome deve ter entre 2 e 100 caracteres.")]
        public string Sobrenome { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "O campo Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O campo Email deve ser um endereço de email válido.")]
        public string Email { get; set; } = string.Empty;
    }
}