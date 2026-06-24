using MaquinaCafe;

namespace MaquinaCafe.Tests;

[TestFixture]
public class MaquinaCafeTests
{
    private MaquinaCafe _maquina;

    [SetUp]
    public void Inicializar()
        => _maquina = new MaquinaCafe();

    // TC-01: Insertar monedas
    [Test]
    public void InsertarMoneda_DebeAcumularSaldo()
    {
        // Arrange
        // (maquina inicializada en SetUp)

        // Act
        _maquina.InsertarMoneda(25);

        // Assert
        Assert.AreEqual(25, _maquina.Saldo);
    }

    // TC-02: Seleccionar bebida con saldo suficiente
    [Test]
    public void SeleccionarBebida_SaldoSuficiente_RetornaTrue()
    {
        // Arrange
        _maquina.InsertarMoneda(100);

        // Act
        var resultado = _maquina.SeleccionarBebida("Cafe");

        // Assert
        Assert.IsTrue(resultado);
    }

    // TC-03: Saldo insuficiente
    [Test]
    public void SeleccionarBebida_SaldoInsuficiente_RetornaFalse()
    {
        // Arrange
        _maquina.InsertarMoneda(50);

        // Act
        var resultado = _maquina.SeleccionarBebida("Cafe");

        // Assert
        Assert.IsFalse(resultado);
    }

    // TC-04: Devolver cambio
    [Test]
    public void ObtenerCambio_DebeRetornarDiferencia()
    {
        // Arrange
        _maquina.InsertarMoneda(150);
        _maquina.SeleccionarBebida("Cafe"); // Cafe cuesta 100, quedan 50

        // Act
        var cambio = _maquina.ObtenerCambio();

        // Assert
        Assert.AreEqual(50, cambio);
    }

    // TC-05: Bebida no disponible
    [Test]
    public void SeleccionarBebida_BebidaNoExiste_LanzaArgumentException()
    {
        // Arrange
        _maquina.InsertarMoneda(100);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _maquina.SeleccionarBebida("Jugo"));
    }

    // TC-06: Menu de bebidas
    [Test]
    public void ObtenerMenu_DebeContenerBebidasConfiguradas()
    {
        // Arrange
        // (maquina inicializada en SetUp)

        // Act
        var menu = _maquina.ObtenerMenu();

        // Assert
        Assert.IsTrue(menu.ContainsKey("Cafe"));
        Assert.IsTrue(menu.ContainsKey("Te"));
        Assert.IsTrue(menu.ContainsKey("Agua"));
        Assert.AreEqual(100, menu["Cafe"].Precio);
        Assert.AreEqual(75,  menu["Te"].Precio);
        Assert.AreEqual(50,  menu["Agua"].Precio);
    }

    // TC-07: Devolver monedas
    [Test]
    public void DevolverMonedas_DebeReiniciarSaldo()
    {
        // Arrange
        _maquina.InsertarMoneda(100);

        // Act
        _maquina.DevolverMonedas();

        // Assert
        Assert.AreEqual(0, _maquina.Saldo);
    }

    // TC-08: Stock agotado
    [Test]
    public void SeleccionarBebida_StockAgotado_RetornaFalse()
    {
        // Arrange: agotar el stock de Cafe (10 unidades)
        for (int i = 0; i < 10; i++)
        {
            _maquina.InsertarMoneda(100);
            _maquina.SeleccionarBebida("Cafe");
        }
        _maquina.InsertarMoneda(100);

        // Act
        var resultado = _maquina.SeleccionarBebida("Cafe");

        // Assert
        Assert.IsFalse(resultado);
    }
}
