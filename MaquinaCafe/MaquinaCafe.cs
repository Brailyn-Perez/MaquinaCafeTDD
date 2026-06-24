namespace MaquinaCafe;

public class Bebida
{
    public string Nombre { get; set; }
    public int Precio { get; set; }
    public int Stock { get; set; }
}

public class MaquinaCafe
{
    public int Saldo => 0;

    public void InsertarMoneda(int monto) { }

    public bool SeleccionarBebida(string nombre) => false;

    public int ObtenerCambio() => 0;

    public void DevolverMonedas() { }

    public Dictionary<string, Bebida> ObtenerMenu() => new();
}
