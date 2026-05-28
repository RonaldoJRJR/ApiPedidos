namespace ApiPedidos.Dtos
{
    public class PedidoInput
    {
        public string ClienteNome { get; set; } = string.Empty;
        public List<ItemPedidoInput> Itens { get; set; } = new();
    }

    public class ItemPedidoInput
    {
        public string ProdutoNome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}
