using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Bolillero.Biblioteca;

namespace Bolillero.Tests
{
public class BolilleroTest
{
    private Bolillero _bolillero;

    public Bolillero()
    {
        _bolillero = new Bolillero(10, new AzarMock());
    }
}
}