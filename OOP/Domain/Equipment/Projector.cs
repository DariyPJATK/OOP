namespace OOP.Domain.Equipment;

public class Projector : Equipment
{
    public int Lumes { get; set; }
    public string Resolution { get; set; }
    
    public Projector(string name, int lumes, string resolution) : base(name)
    {
        Lumes = lumes;
        Resolution = resolution;
    }
    
}