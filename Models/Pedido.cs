namespace ApiPedidos.Models
{
    public enum StatusPedido
    {
        Novo,
        Pago,
        Cancelado
    }
    public class Pedido
    {
        public Guid Id { get; set; }
        public string ClienteNome { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public StatusPedido Status { get; set; }
        public decimal ValorTotal { get; set; }

        
        public List<ItemPedido> Itens { get; set; } = new();
    }
}
