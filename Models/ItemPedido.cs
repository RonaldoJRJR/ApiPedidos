using System.Text.Json.Serialization;
namespace ApiPedidos.Models
{
    public class ItemPedido
    {
        public Guid Id { get; set; }
        public Guid PedidoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        // Navegação inversa
        [JsonIgnore]
        public Pedido Pedido { get; set; } = null!;
    }
}
