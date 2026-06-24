namespace MaquinaCafe;

public class Bebida
{
    public string Nombre { get; set; }
    public int Precio { get; set; }
    public int Stock { get; set; }
}

public class MaquinaCafe
{
    private int _saldo;
    private Dictionary<string, Bebida> _menu;

    public int Saldo => _saldo;

    public MaquinaCafe()
    {
        _menu = new Dictionary<string, Bebida>();
        _menu["Cafe"] = new Bebida { Nombre = "Cafe", Precio = 100, Stock = 10 };
        _menu["Te"]   = new Bebida { Nombre = "Te",   Precio = 75,  Stock = 10 };
        _menu["Agua"] = new Bebida { Nombre = "Agua", Precio = 50,  Stock = 10 };
    }

    public void InsertarMoneda(int monto)
    {
        _saldo = _saldo + monto;
    }

    public bool SeleccionarBebida(string nombre)
    {
        if (!_menu.ContainsKey(nombre))
            throw new ArgumentException("No existe " + nombre);

        var bebida = _menu[nombre];

        if (_saldo < bebida.Precio)
            return false;

        if (bebida.Stock == 0)
            return false;

        _saldo = _saldo - bebida.Precio;
        bebida.Stock = bebida.Stock - 1;

        return true;
    }

    public int ObtenerCambio()
    {
        var cambio = _saldo;
        _saldo = 0;
        return cambio;
    }

    public void DevolverMonedas()
    {
        _saldo = 0;
    }

    public Dictionary<string, Bebida> ObtenerMenu()
    {
        return _menu;
    }
}
