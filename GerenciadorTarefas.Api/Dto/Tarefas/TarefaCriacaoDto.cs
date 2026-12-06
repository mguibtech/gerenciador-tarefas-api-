using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Models;

namespace GerenciadorTarefas.Api.Dto.Tarefas
{
    public class TarefaCriacaoDto
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int? UsuarioId { get; set; }
    }
}