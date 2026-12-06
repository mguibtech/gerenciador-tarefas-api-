using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefas.Api.Dto.Tarefas
{
    public class TarefaEdicaoDto
    {
        
        [Required (ErrorMessage = "O campo Titulo é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo Titulo deve ter entre 2 e 100 caracteres.")]
        public string Titulo { get; set; } = string.Empty;
        
        [Required (ErrorMessage = "O campo Descrição é obrigatório.")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "O campo Descrição deve ter entre 10 e 200 caracteres.")]
        public string Descricao { get; set; } = string.Empty;
        
        public Enums.StatusTarefa Status { get; set; } = Enums.StatusTarefa.Pendente;

        public int? UsuarioId { get; set; }
    }
}