using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Models;

namespace GerenciadorTarefas.Api.Dto.Tarefas
{
    public class TarefaEdicaoDto
    {
        
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        
        public Enums.StatusTarefa Status { get; set; } = Enums.StatusTarefa.Pendente;

        public int? UsuarioId { get; set; }
    }
}