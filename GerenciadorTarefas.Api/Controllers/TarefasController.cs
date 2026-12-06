using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GerenciadorTarefas.Api.Dto.Tarefas;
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
        public async Task<ActionResult<ResponseModel<List<TarefasModel>>>> ListarTarefas()
        {
            var tarefas = await _tarefasInterface.ListarTarefas();
            return Ok(tarefas);
        }

        [HttpGet("ListarTarefasPorUsuario/{usuarioId}")]
        public async Task<ActionResult<ResponseModel<List<TarefasModel>>>> ListarTarefasPorUsuario(int usuarioId)
        {
            var tarefas = await _tarefasInterface.ListarTarefasPorUsuario(usuarioId);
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