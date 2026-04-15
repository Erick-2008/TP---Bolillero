public class AzarRandom : IAzar
{
    private Random _random = new Random();

    public int Obtener(int max)
    {
        return _random.Next(max);
    }
}