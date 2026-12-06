using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Dto.Usuario;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Services.Usuario;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorTarefas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioInterface _usuarioInterface;
        public UsuarioController(IUsuarioInterface usuarioInterface)
        {
            _usuarioInterface = usuarioInterface;
        }

        [HttpGet("ListarUsuarios")]
        public async Task<ActionResult<ResponseModel<List<UsuarioModel>>>> ListarUsuarios( int pagina = 1, int tamanhoPagina = 10)
        {
            var usuarios = await _usuarioInterface.ListarUsuarios(pagina, tamanhoPagina);
            return Ok(usuarios);
        }

        [HttpGet("BuscarUsuarioPorId/{idUsuario}")]
        public async Task<ActionResult<ResponseModel<UsuarioModel>>> BuscarUsuarioPorId(int idUsuario)
        {
            var usuario = await _usuarioInterface.BuscarUsuarioPorId(idUsuario);
            return Ok(usuario);
        }

        [HttpGet("BuscarUsuarioPorIdTarefa/{idTarefa}")]
        public async Task<ActionResult<ResponseModel<UsuarioModel>>> BuscarUsuarioPorIdTarefa(int idTarefa)
        {
            var usuario = await _usuarioInterface.BuscarUsarioPorIdTarefa(idTarefa);
            return Ok(usuario);
        }

        [HttpPost("CriarUsuario")]
        public async Task<ActionResult<ResponseModel<List<UsuarioModel>>>> CriarUsuario([FromBody] UsuarioCriacaoDto usuarioCriacaoDto)
        {
            var usuario = await _usuarioInterface.CriarUsuario(usuarioCriacaoDto);
            return Ok(usuario);
        }

        [HttpPut("AtualizarUsuario/{idUsuario}")]
        public async Task<ActionResult<ResponseModel<List<UsuarioModel>>>> AtualizarUsuario(int idUsuario, [FromBody] UsuarioEdicaoDto usuarioAtualizacaoDto)
        {
            var usuario = await _usuarioInterface.AtualizarUsuario(idUsuario, usuarioAtualizacaoDto);
            return Ok(usuario);
        }

        [HttpDelete("DeletarUsuario/{idUsuario}")]
        public async Task<ActionResult<ResponseModel<List<UsuarioModel>>>> DeletarUsuario(int idUsuario)
        {
            var usuario = await _usuarioInterface.DeletarUsuario(idUsuario);
            return Ok(usuario);
        }

        [HttpGet("BuscarUsuarioPorEmail/{email}")]
        public async Task<ActionResult<ResponseModel<UsuarioModel>>> BuscarUsuarioPorEmail(string email)
        {
            var usuario = await _usuarioInterface.BuscarUsuarioPorEmail(email);
            return Ok(usuario);
        }

    }
}