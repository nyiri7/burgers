namespace Burgers.Console.Repositories;
using Burgers.Domain.Burgers;

public class LayerRepository
{
    private readonly List<BurgerLayer> layers = new List<BurgerLayer>
    {
        new BurgerLayer("beef patty", 900, LayerType.General),
        new BurgerLayer("chicken patty", 800, LayerType.General),
        new BurgerLayer("veggie patty", 700, LayerType.General),
        new BurgerLayer("cheddar", 200, LayerType.General),
        new BurgerLayer("swiss", 250, LayerType.General),
        new BurgerLayer("lettuce", 100, LayerType.General),
        new BurgerLayer("tomato", 150, LayerType.General),
        new BurgerLayer("onion", 100, LayerType.General),
        new BurgerLayer("pickles", 120, LayerType.General)
    };

    private readonly List<BurgerLayer> buns = new List<BurgerLayer>
    {
        new BurgerLayer("nature", 300, LayerType.Bun),
        new BurgerLayer("sesame", 400, LayerType.Bun),
    };


    public List<BurgerLayer> GetLayers()
    {
        return layers;
    }

    public List<BurgerLayer> GetBuns()
    {
        return buns;
    }

}
