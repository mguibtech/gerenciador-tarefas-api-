using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Models;

namespace GerenciadorTarefas.Api.Dto.Tarefas
{
    public class TarefaCriacaoDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataConclusao { get; set; }
        public Enums.StatusTarefa Status { get; set; } = Enums.StatusTarefa.Pendente;

        public int? UsuarioId { get; set; }
        public UsuarioModel? Usuario { get; set; }
    }
}