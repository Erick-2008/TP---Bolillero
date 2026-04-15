using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Bolillero.Biblioteca;

namespace Bolillero.Tests;

public class JugarGanaTest
{
    [Fact]
    public void JugarGana()
    {
        var bolillero = new Bolillero(10, new AzarMock());

        var jugada = new List<int> { 0, 1, 2, 3 };

        var resultado = bolillero.Jugar(jugada);

        Assert.True(resultado);
    }
}