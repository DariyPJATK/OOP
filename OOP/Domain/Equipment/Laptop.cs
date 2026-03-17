namespace OOP.Domain.Equipment;

public class Laptop : Equipment
{
    public string Cpu { get; set; }
    public int RamGb { get; set; }
    
    public Laptop(string name, string cpu, int ramGb) : base(name)
    {
        Cpu = cpu;
        RamGb = ramGb;
    }
}