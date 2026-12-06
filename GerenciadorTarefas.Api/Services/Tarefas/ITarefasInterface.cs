using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Dto.Tarefas;
using GerenciadorTarefas.Api.Enums;

namespace GerenciadorTarefas.Api.Services.Tarefas
{
    public interface ITarefasInterface
    {
        Task<ResponseModel<List<TarefasModel>>> ListarTarefas();
        Task<ResponseModel<TarefasModel>> BuscarTarefaPorId(int idTarefa);
        Task<ResponseModel<TarefasModel>> CriarTarefa(TarefaCriacaoDto tarefaCriacaoDto);
        Task<ResponseModel<TarefasModel>> AtualizarTarefa(int idTarefa, TarefaEdicaoDto tarefaAtualizacaoDto);
        Task<ResponseModel<List<TarefasModel>>> DeletarTarefa(int tarefaId);
        Task<ResponseModel<List<TarefasModel>>> ListarTarefasPorUsuario(int usuarioId);
        Task<ResponseModel<TarefasModel>> AlterarStatusTarefa(int idTarefa, StatusTarefa novoStatus);
        
    }
}