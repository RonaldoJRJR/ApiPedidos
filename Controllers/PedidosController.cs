using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiPedidos.Data;
using ApiPedidos.Dtos;
using ApiPedidos.Models;

namespace ApiPedidos.Controllers;

[ApiController]
[Route("pedidos")]
public class PedidosController : ControllerBase
{
    private readonly AppDbContext _db;

    public PedidosController(AppDbContext db)
    {
        _db = db;
    }

    // POST /pedidos
    [HttpPost]
    public async Task<ActionResult<Pedido>> CriarPedido(PedidoInput input)
    {
        // 1. Validações básicas
        if (input.Itens == null || input.Itens.Count == 0)
            return BadRequest("O pedido deve conter pelo menos um item.");

        if (input.Itens.Any(i => i.Quantidade <= 0))
            return BadRequest("A quantidade de cada item deve ser maior que zero.");

        // 2. Criação do pedido
        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteNome = input.ClienteNome,
            DataCriacao = DateTime.UtcNow,
            Status = StatusPedido.Novo
        };

        // 3. Adiciona itens e calcula total
        decimal total = 0;
        foreach (var itemInput in input.Itens)
        {
            var item = new ItemPedido
            {
                Id = Guid.NewGuid(),
                PedidoId = pedido.Id,
                ProdutoNome = itemInput.ProdutoNome,
                Quantidade = itemInput.Quantidade,
                PrecoUnitario = itemInput.PrecoUnitario
            };
            total += item.Quantidade * item.PrecoUnitario;
            pedido.Itens.Add(item);
        }
        pedido.ValorTotal = total;

        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(ObterPedido), new { id = pedido.Id }, pedido);
    }

    // GET /pedidos/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Pedido>> ObterPedido(Guid id)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pedido == null)
            return NotFound();

        return pedido;
    }

    // GET /pedidos?status=Pago
    [HttpGet]
    public async Task<ActionResult<List<Pedido>>> ListarPedidos([FromQuery] StatusPedido? status)
    {
        IQueryable<Pedido> query = _db.Pedidos.Include(p => p.Itens);

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        var pedidos = await query.ToListAsync();
        return pedidos;
    }

    // PUT /pedidos/{id}/cancelar
    [HttpPut("{id:guid}/cancelar")]
    public async Task<IActionResult> CancelarPedido(Guid id)
    {
        var pedido = await _db.Pedidos.FindAsync(id);
        if (pedido == null)
            return NotFound();

        if (pedido.Status == StatusPedido.Pago)
            return BadRequest("Pedidos com status 'Pago' não podem ser cancelados.");

        pedido.Status = StatusPedido.Cancelado;
        await _db.SaveChangesAsync();

        return NoContent(); 
    }

    // PUT /pedidos/{id}/pagar
    [HttpPut("{id:guid}/pagar")]
    public async Task<IActionResult> PagarPedido(Guid id)
    {
        var pedido = await _db.Pedidos.FindAsync(id);
        if (pedido == null)
            return NotFound();

        if (pedido.Status == StatusPedido.Pago)
            return BadRequest("Este pedido já está pago.");

        if (pedido.Status == StatusPedido.Cancelado)
            return BadRequest("Não é possível pagar um pedido cancelado.");

        pedido.Status = StatusPedido.Pago;
        await _db.SaveChangesAsync();

        return NoContent(); 
    }
}
