namespace burgers.Entities
{
    public interface IBase
    {
        int Id { get; set; }
        int Price { get; set; }
        string Name { get; set; }
    }
}