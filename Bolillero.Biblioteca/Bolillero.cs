public class Bolillero
{
    private List<int> _bolillasAdentro;
    private List<int> _bolillasAfuera;
    private IAzar _azar;

    public Bolillero(int cantidad, IAzar azar)
    {
        _bolillasAdentro = new List<int>();
        _bolillasAfuera = new List<int>();
        _azar = azar;

        for (int i = 0; i < cantidad; i++)
        {
            _bolillasAdentro.Add(i);
        }
    }

    public int SacarBolilla()
    {
        int index = _azar.Obtener(_bolillasAdentro.Count);
        int bolilla = _bolillasAdentro[index];

        _bolillasAdentro.RemoveAt(index);
        _bolillasAfuera.Add(bolilla);

        return bolilla;
    }

    public void ReingresarBolillas()
    {
        _bolillasAdentro.AddRange(_bolillasAfuera);
        _bolillasAfuera.Clear();
    }

    public bool Jugar(List<int> jugada)
    {
        foreach (var numero in jugada)
        {
            int sacada = SacarBolilla();
            if (sacada != numero)
                return false;
        }
        return true;
    }

    public int JugarNVeces(List<int> jugada, int veces)
    {
        int ganadas = 0;

        for (int i = 0; i < veces; i++)
        {
            if (Jugar(jugada))
                ganadas++;

            ReingresarBolillas();
        }

        return ganadas;
    }

    // Métodos útiles para los tests unitarios
    public int CantidadAdentro() => _bolillasAdentro.Count;
    public int CantidadAfuera() => _bolillasAfuera.Count;
}