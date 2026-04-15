using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Bolillero.Biblioteca;

namespace Bolillero.Tests;

public class JugarPierdeTest
{
    [Fact]
    public void JugarPierde()
    {
        var bolillero = new Bolillero(10, new AzarMock());

        var jugada = new List<int> { 4, 2, 1 };

        var resultado = bolillero.Jugar(jugada);

        Assert.False(resultado);
    }
}