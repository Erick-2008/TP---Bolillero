using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Bolillero.Biblioteca;

namespace Bolillero.Tests;

public class ReingresarTest
{
    [Fact]
    public void Reingresar()
    {
        var bolillero = new Bolillero(10, new AzarMock());

        bolillero.SacarBolilla();
        bolillero.ReingresarBolillas();

        Assert.Equal(10, bolillero.CantidadAdentro());
        Assert.Equal(0, bolillero.CantidadAfuera());
    }
}