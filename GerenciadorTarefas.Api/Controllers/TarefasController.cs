using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Dto.Tarefas;
using GerenciadorTarefas.Api.Enums;
using GerenciadorTarefas.Api.Models;
using GerenciadorTarefas.Api.Services.Tarefas;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorTarefas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        private readonly ITarefasInterface _tarefasInterface;
        public TarefasController(ITarefasInterface tarefasInterface)
        {
            _tarefasInterface = tarefasInterface;
        }
        
        [HttpGet("ListarTarefas")]
        public async Task<ActionResult<ResponseModel<List<TarefasModel>>>> ListarTarefas(
            [FromQuery] StatusTarefa? status = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanhoPagina = 10
        )
        {
            var tarefas = await _tarefasInterface.ListarTarefas(status, pagina, tamanhoPagina);
            return Ok(tarefas);
        }

        [HttpGet("BuscarTarefaPorId/{idTarefa}")]
        public async Task<ActionResult<ResponseModel<TarefasModel>>> BuscarTarefaPorId(int idTarefa)
        {
            var tarefa = await _tarefasInterface.BuscarTarefaPorId(idTarefa);
            return Ok(tarefa);
        }

        [HttpPut("AtualizarTarefa/{idTarefa}")]
        public async Task<ActionResult<ResponseModel<TarefasModel>>> AtualizarTarefa(int idTarefa, TarefaEdicaoDto tarefaAtualizacaoDto)
        {
            var tarefa = await _tarefasInterface.AtualizarTarefa(idTarefa, tarefaAtualizacaoDto);
            return Ok(tarefa);
        }

        [HttpPatch("AlterarStatusTarefa/{idTarefa}")]
        public async Task<ActionResult<ResponseModel<TarefasModel>>> AlterarStatusTarefa(int idTarefa, [FromBody] StatusTarefa novoStatus)
        {
            var tarefa = await _tarefasInterface.AlterarStatusTarefa(idTarefa, novoStatus);
            return Ok(tarefa);
        }

        [HttpGet("ListarTarefasPorUsuario/{usuarioId}")]
        public async Task<ActionResult<ResponseModel<List<TarefasModel>>>> ListarTarefasPorUsuario(
            int usuarioId,
            [FromQuery] StatusTarefa? status = null, 
            [FromQuery] int pagina = 1, 
            [FromQuery] int tamanhoPagina = 10)
        {
            var tarefas = await _tarefasInterface.ListarTarefasPorUsuario(usuarioId, status, pagina, tamanhoPagina);
            return Ok(tarefas);
        }

        [HttpPost("CriarTarefa")]
        public async Task<ActionResult<ResponseModel<TarefasModel>>> CriarTarefa(TarefaCriacaoDto tarefaCriacaoDto)
        {
            var tarefa = await _tarefasInterface.CriarTarefa(tarefaCriacaoDto);
            return Ok(tarefa);
        }

        [HttpDelete("DeletarTarefa/{tarefaId}")]
        public async Task<ActionResult<ResponseModel<List<TarefasModel>>>> DeletarTarefa(int tarefaId)
        {
            var tarefa = await _tarefasInterface.DeletarTarefa(tarefaId);
            return Ok(tarefa);
        }
    }
}