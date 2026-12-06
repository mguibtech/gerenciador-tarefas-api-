using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Data;
using GerenciadorTarefas.Api.Dto.Tarefas;
using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Models;
using Microsoft.EntityFrameworkCore;


namespace GerenciadorTarefas.Api.Services.Tarefas
{
    public class TarefasService : ITarefasInterface
    {
         private readonly AppDbContext _context;
        public TarefasService(AppDbContext context)
        {
            _context = context;
        }
        public Task<ResponseModel<TarefasModel>> AlterarStatusTarefa(int idTarefa, StatusTarefa novoStatus)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<TarefasModel>> AtualizarTarefa(int idTarefa, TarefaEdicaoDto tarefaAtualizacaoDto)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<TarefasModel>> BuscarTarefaPorId(int idTarefa)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<UsuarioModel>> BuscarUsuarioPorEmail(string email)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<TarefasModel>> CriarTarefa(TarefaCriacaoDto tarefaCriacaoDto)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<TarefasModel>> DeletarTarefa(int tarefaId)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseModel<List<TarefasModel>>> ListarTarefas()
        {
            ResponseModel<List<TarefasModel>> resposta = new ResponseModel<List<TarefasModel>>();
            try
            {
                var tarefas = await _context.Tarefas
                    .Include(t => t.Usuario)
                    .ToListAsync();

                resposta.Dados = tarefas;
                resposta.Status = true;
                resposta.Mensagem = "Tarefas listadas com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public Task<ResponseModel<List<TarefasModel>>> ListarTarefasPorUsuario(int usuarioId)
        {
            throw new NotImplementedException();
        }
    }
}