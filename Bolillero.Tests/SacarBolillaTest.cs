using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Bolillero.Biblioteca;

namespace Bolillero.Tests
{
public class SacarBolillaTest;
[Fact]
public void SacarBolilla()
{
    var bolilla = _bolillero.SacarBolilla();

    Assert.Equal(0, bolilla);
    Assert.Equal(9, _bolillero.CantidadAdentro());
    Assert.Equal(1, _bolillero.CantidadAfuera());
}
}