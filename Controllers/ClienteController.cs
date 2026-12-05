using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaizesDoNordeste.Infrastructure.Data;
using RaizesDoNordesteAPI.Application.DTOs;
using RaizesDoNordesteAPI.Domain.Entities;

namespace RaizesDoNordesteAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClienteController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClienteController(AppDbContext context)
    {
        _context = context;
    }


    [HttpPost]
    public async Task<ActionResult<ClienteResponse>> Criar(ClienteRequest request)
    {
        var cliente = new Cliente
        {
            Nome = request.Nome,
            Email = request.Email
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        var response = new ClienteResponse
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email
        };

        return CreatedAtAction(nameof(ObterPorId), new { id = cliente.Id }, response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteResponse>>> Listar()
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .Select(c => new ClienteResponse { Id = c.Id, Nome = c.Nome, Email = c.Email })
            .ToListAsync();

        return Ok(clientes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteResponse>> ObterPorId(int id)
    {
        var cliente = await _context.Clientes
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ClienteResponse { Id = c.Id, Nome = c.Nome, Email = c.Email })
            .FirstOrDefaultAsync();

        return cliente is null ? NotFound() : Ok(cliente);
    }
}