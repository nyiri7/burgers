namespace burgers.Repositories;

public class LayerRepository
{
    private readonly Dictionary<string, int> layers = new Dictionary<string, int>
    {
        { "beef patty", 900 },
        { "chicken patty", 800 },
        { "veggie patty", 700 },
        { "cheddar", 200 },
        { "swiss", 250 },
        { "lettuce", 100 },
        { "tomato", 150 },
        { "onion", 100 },
        { "pickles", 120 }
    };

    private readonly Dictionary<string, int> buns = new Dictionary<string, int>
    {
        { "nature", 300 },
        { "sesame", 400 },
    };


    public Dictionary<string, int> GetLayers()
    {
        return layers;
    }

    public Dictionary<string, int> GetBuns()
    {
        return buns;
    }

}
