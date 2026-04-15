using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Bolillero.Biblioteca;

namespace Bolillero.Tests;

public class GanarNVecesTest
{
    [Fact]
    public void GanarNVeces()
    {
        var bolillero = new Bolillero(10, new AzarMock());

        var jugada = new List<int> { 0, 1 };

        var ganadas = bolillero.JugarNVeces(jugada, 1);

        Assert.Equal(1, ganadas);
    }
}