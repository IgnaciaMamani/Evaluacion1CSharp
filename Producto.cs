namespace Evaluacion1CSharp
{
    public class Producto
    {
        public string Nombre { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }

        public decimal Subtotal
        {
            get
            {
                return PrecioUnitario * Cantidad;
            }
        }

        public Producto(string nombre, decimal precioUnitario, int cantidad)
        {
            Nombre = nombre;
            PrecioUnitario = precioUnitario;
            Cantidad = cantidad;
        }
    }
}
