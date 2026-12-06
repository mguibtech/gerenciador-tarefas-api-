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
        public async Task<ResponseModel<TarefasModel>> AlterarStatusTarefa(int idTarefa, StatusTarefa novoStatus)
        {
            ResponseModel<TarefasModel> resposta = new ResponseModel<TarefasModel>();
            try
            {
                var tarefa = await _context.Tarefas.FirstOrDefaultAsync(tarefaBanco => tarefaBanco.Id == idTarefa);
                if (tarefa == null)
                {
                    resposta.Mensagem = "Tarefa não encontrada.";
                    resposta.Status = false;
                    return resposta;
                }
                tarefa.DataConclusao = novoStatus == StatusTarefa.Concluida ? DateTime.Now : null;
                tarefa.Status = novoStatus;
                _context.Tarefas.Update(tarefa);
                await _context.SaveChangesAsync();

                resposta.Dados = tarefa;
                resposta.Status = true;
                resposta.Mensagem = "Status da tarefa alterado com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<TarefasModel>> AtualizarTarefa(int idTarefa, TarefaEdicaoDto tarefaAtualizacaoDto)
        {
            ResponseModel<TarefasModel> resposta = new ResponseModel<TarefasModel>();
            try
            {
                var tarefa = await _context.Tarefas.FirstOrDefaultAsync(tarefaBanco => tarefaBanco.Id == idTarefa);
                if (tarefa == null)
                {
                    resposta.Mensagem = "Tarefa não encontrada.";
                    resposta.Status = false;
                    return resposta;
                }

                tarefa.Titulo = tarefaAtualizacaoDto.Titulo;
                tarefa.Descricao = tarefaAtualizacaoDto.Descricao;
                tarefa.Status = tarefaAtualizacaoDto.Status;
                tarefa.DataConclusao = tarefaAtualizacaoDto.Status == StatusTarefa.Concluida ? DateTime.Now : null;

                _context.Tarefas.Update(tarefa);
                await _context.SaveChangesAsync();

                resposta.Dados = tarefa;
                resposta.Status = true;
                resposta.Mensagem = "Tarefa atualizada com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<TarefasModel>> BuscarTarefaPorId(int idTarefa)
        {
            ResponseModel<TarefasModel> resposta = new ResponseModel<TarefasModel>();
            try
            {
                var tarefa = await _context.Tarefas
                    .Include(t => t.Usuario)
                    .FirstOrDefaultAsync(tarefaBanco => tarefaBanco.Id == idTarefa);
                if (tarefa == null)
                {
                    resposta.Mensagem = "Tarefa não encontrada.";
                    resposta.Status = false;
                    return resposta;
                }   
                resposta.Dados = tarefa;
                resposta.Status = true;
                resposta.Mensagem = "Tarefa encontrada.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<TarefasModel>> CriarTarefa(TarefaCriacaoDto tarefaCriacaoDto)
        {
            ResponseModel<TarefasModel> resposta = new ResponseModel<TarefasModel>();
            try
            {
                UsuarioModel? usuario = null;
                if (tarefaCriacaoDto.UsuarioId.HasValue)
                {
                    usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == tarefaCriacaoDto.UsuarioId.Value);
                    if (usuario == null)
                    {
                        resposta.Mensagem = "Usuário não encontrado.";
                        resposta.Status = false;
                        return resposta;
                    }
                }

                var novaTarefa = new TarefasModel
                {
                    Titulo = tarefaCriacaoDto.Titulo,
                    Descricao = tarefaCriacaoDto.Descricao,
                    Status = StatusTarefa.Pendente,
                    DataCriacao = DateTime.Now,
                    UsuarioId = tarefaCriacaoDto.UsuarioId,
                    Usuario = usuario
                };

                _context.Tarefas.Add(novaTarefa);
                await _context.SaveChangesAsync();

                resposta.Dados = novaTarefa;
                resposta.Status = true;
                resposta.Mensagem = "Tarefa criada com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<TarefasModel>>> DeletarTarefa(int tarefaId)
        {
            ResponseModel<List<TarefasModel>> resposta = new ResponseModel<List<TarefasModel>>();
            try
            {
                var tarefa = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == tarefaId);
                if (tarefa == null)
                {
                    resposta.Mensagem = "Tarefa não encontrada.";
                    resposta.Status = false;
                    return resposta;
                }

                _context.Tarefas.Remove(tarefa);
                await _context.SaveChangesAsync();

                resposta.Dados = await _context.Tarefas.Include(t => t.Usuario).ToListAsync();
                resposta.Status = true;
                resposta.Mensagem = "Tarefa deletada com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<TarefasModel>>> ListarTarefas(StatusTarefa? status = null, int pagina = 1, int tamanhoPagina = 10)
        {
            ResponseModel<List<TarefasModel>> resposta = new ResponseModel<List<TarefasModel>>();
            try
            {
                var query = _context.Tarefas.Include(t => t.Usuario).AsQueryable();

                if (status.HasValue)
                    query = query.Where(t => t.Status == status.Value);

                var tarefas = await query
                    .Skip((pagina - 1) * tamanhoPagina)
                    .Take(tamanhoPagina)
                    .ToListAsync();

                if (tarefas.Count == 0)
                {
                    resposta.Dados = tarefas;
                    resposta.Status = false;
                    resposta.Mensagem = "Nenhuma tarefa encontrada.";
                    return resposta;
                }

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

        public async Task<ResponseModel<List<TarefasModel>>> ListarTarefasPorUsuario(int usuarioId, StatusTarefa? status = null, int pagina = 1, int tamanhoPagina = 10)
        {
            ResponseModel<List<TarefasModel>> resposta = new ResponseModel<List<TarefasModel>>();
            try
            {
                var query = _context.Tarefas
                    .Include(t => t.Usuario)
                    .Where(t => t.UsuarioId == usuarioId)
                    .AsQueryable();

                if (status.HasValue)
                    query = query.Where(t => t.Status == status.Value);

                var tarefas = await query
                    .Skip((pagina - 1) * tamanhoPagina)
                    .Take(tamanhoPagina)
                    .ToListAsync();

                if (tarefas.Count == 0)
                {
                    resposta.Dados = tarefas;
                    resposta.Status = false;
                    resposta.Mensagem = "Nenhuma tarefa encontrada para o usuário especificado.";
                    return resposta;
                }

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
    }
}