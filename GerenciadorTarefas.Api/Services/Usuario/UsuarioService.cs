using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Data;
using GerenciadorTarefas.Api.Dto.Usuario;
using GerenciadorTarefas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefas.Api.Services.Usuario
{
    public class UsuarioService : IUsuarioInterface
    {

        private readonly AppDbContext _context;
        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseModel<List<UsuarioModel>>> AtualizarUsuario(int idUsuario, UsuarioEdicaoDto usuarioAtualizacaoDto)
        {
            ResponseModel<List<UsuarioModel>> resposta = new ResponseModel<List<UsuarioModel>>();
            try
            {
                var usuario = await _context.Usuarios.FirstOrDefaultAsync(usuarioBanco => usuarioBanco.Id == idUsuario);
                if (usuario == null)
                {
                    resposta.Mensagem = "Usuário não encontrado.";
                    return resposta;
                }

                usuario.Nome = usuarioAtualizacaoDto.Nome;
                usuario.Sobrenome = usuarioAtualizacaoDto.Sobrenome;
                usuario.Email = usuarioAtualizacaoDto.Email;

                _context.Usuarios.Update(usuario);
                await _context.SaveChangesAsync();

                resposta.Dados = await _context.Usuarios.ToListAsync();
                resposta.Status = true;
                resposta.Mensagem = "Usuário atualizado com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<UsuarioModel>> BuscarUsarioPorIdTarefa(int idTarefa)
        {
            ResponseModel<UsuarioModel> resposta = new ResponseModel<UsuarioModel>();
            try
            {
                var tarefa = await _context.Tarefas
                    .Include(a => a.Usuario)
                    .FirstOrDefaultAsync(tarefaBanco => tarefaBanco.Id == idTarefa);

                if (tarefa == null)
                {
                    resposta.Mensagem = "Usuario não encontrado.";
                    resposta.Status = false;
                    return resposta;
                }
                resposta.Dados = tarefa.Usuario;
                resposta.Status = true;
                resposta.Mensagem = "Usuário encontrado com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<UsuarioModel>> BuscarUsuarioPorId(int idUsuario)    
        {
            ResponseModel<UsuarioModel> resposta = new ResponseModel<UsuarioModel>();
            try
            {
                var usuario = await _context.Usuarios.FirstOrDefaultAsync(usuarioBanco => usuarioBanco.Id == idUsuario);
                if (usuario == null)
                {
                    resposta.Mensagem = "Usuário não encontrado.";
                    resposta.Status = false;
                    return resposta;
                }
                resposta.Dados = usuario;
                resposta.Status = true;
                resposta.Mensagem = "Usuário encontrado com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<UsuarioModel>>> CriarUsuario(UsuarioCriacaoDto usuarioCriacaoDto)
        {
            ResponseModel<List<UsuarioModel>> resposta = new ResponseModel<List<UsuarioModel>>();
            try
            {
                var usuario = new UsuarioModel
                {
                    Nome = usuarioCriacaoDto.Nome,
                    Sobrenome = usuarioCriacaoDto.Sobrenome,
                    Email = usuarioCriacaoDto.Email
                };

                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                resposta.Dados = await _context.Usuarios.ToListAsync();
                resposta.Status = true;
                resposta.Mensagem = "Usuário criado com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<UsuarioModel>>> ListarUsuarios(int pagina = 1, int tamanhoPagina = 10)
        {
            ResponseModel<List<UsuarioModel>> resposta = new ResponseModel<List<UsuarioModel>>();
            try
            {
                var usuarios = await _context.Usuarios.Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToListAsync();

                resposta.Dados = usuarios;
                resposta.Status = true;
                resposta.Mensagem = "Usuários listados com sucesso.";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<UsuarioModel>>> DeletarUsuario(int usuarioId)
        {
            ResponseModel<List<UsuarioModel>> resposta = new ResponseModel<List<UsuarioModel>>();
            try
            {
                var usuario = await _context.Usuarios.FirstOrDefaultAsync(usuarioBanco => usuarioBanco.Id == usuarioId);
                if (usuario == null)
                {
                    resposta.Mensagem = "Usuário não encontrado.";
                    return resposta;
                }

                var tarefasDoUsuario = await _context.Tarefas
                    .Where(t => t.UsuarioId == usuarioId)
                    .ToListAsync();

                foreach (var tarefa in tarefasDoUsuario)
                {
                    tarefa.UsuarioId = null;
                }

                _context.Remove(usuario);
                await _context.SaveChangesAsync();

                resposta.Dados = await _context.Usuarios.ToListAsync();
                resposta.Status = true;
                resposta.Mensagem = "Usuário deletado com sucesso!";
                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<UsuarioModel>> BuscarUsuarioPorEmail(string email)
        {
            ResponseModel<UsuarioModel> resposta = new ResponseModel<UsuarioModel>();
            try
            {
                var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
                if (usuario == null)
                {
                    resposta.Mensagem = "Usuário não encontrado.";
                    return resposta;
                }

                resposta.Dados = usuario;
                resposta.Status = true;
                resposta.Mensagem = "Usuário encontrado com sucesso.";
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