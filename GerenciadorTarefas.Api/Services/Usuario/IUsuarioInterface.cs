using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Dto.Usuario;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Dto;


namespace GerenciadorTarefas.Api.Services.Usuario
{
    public interface IUsuarioInterface
    {
        Task<ResponseModel<List<UsuarioModel>>> ListarUsuarios( int pagina = 1, int tamanhoPagina = 10);
        Task<ResponseModel<UsuarioModel>> BuscarUsuarioPorId(int idUsuario);
        Task<ResponseModel<UsuarioModel>> BuscarUsarioPorIdTarefa(int idTarefa);
        Task<ResponseModel<List<UsuarioModel>>> CriarUsuario(UsuarioCriacaoDto usuarioCriacaoDto);
        Task<ResponseModel<List<UsuarioModel>>> AtualizarUsuario(int idUsuario, UsuarioEdicaoDto usuarioAtualizacaoDto);
        Task<ResponseModel<List<UsuarioModel>>> DeletarUsuario(int usuarioId);
        Task<ResponseModel<UsuarioModel>> BuscarUsuarioPorEmail(string email);
    }
}