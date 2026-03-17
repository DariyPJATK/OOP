namespace OOP.Domain.Equipment;

public class Camera : Equipment
{
    public int Megapixels { get; set; }
    public bool IsMirroless{ get; set; }

    public Camera(string name, int megapixels, bool isMirroless) : base(name)
    {
        Megapixels = megapixels;
        IsMirroless = isMirroless;
    }
}