using DesafioAPI.Application.ManagerPorts;
using DesafioAPI.Domain.DTO;
using Microsoft.AspNetCore.Mvc;

namespace DesafioAPI.Controller.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ILogger<ClientesController> _logger;
    private readonly IClienteManager _clienteManager;

    public ClientesController(ILogger<ClientesController> logger, IClienteManager clienteManager)
    {
        _logger = logger;
        _clienteManager = clienteManager;
    }

    [HttpPost]
    public async Task<ActionResult<ClienteDTO>> Post(ClienteDTO cliente)
    {
        var response = await _clienteManager.CreateCliente(cliente);

        if (response.Sucess) return Created("", response.Data);

        return BadRequest(response);
    }

    [HttpGet]
    public async Task<ActionResult<ClienteDTO>> Get()
    {
        var response = await _clienteManager.GetCliente();

        if (response.Sucess) return Ok(response.Data);

        return NotFound(response);
    }
}
