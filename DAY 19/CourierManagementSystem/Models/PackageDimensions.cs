using CourierManagement.Interfaces;

namespace CourierManagement.Models;

public struct PackageDimensions : IMeasurable
{
    public double Length { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    public PackageDimensions(double length, double width, double height)
    {
        if (length <= 0 || width <= 0 || height <= 0)
            throw new ArgumentException("Dimensions must be greater than zero.");

        Length = length;
        Width = width;
        Height = height;
    }

    public double CalculateVolume()
    {
        return Length * Width * Height;
    }

    public double CalculateVolumetricWeight()
    {
        return CalculateVolume() / 5000;
    }

    public void DisplayDimensions()
    {
        Console.WriteLine($"Length: {Length} cm");
        Console.WriteLine($"Width: {Width} cm");
        Console.WriteLine($"Height: {Height} cm");
        Console.WriteLine($"Volume: {CalculateVolume()} cm³");
        Console.WriteLine($"Volumetric Weight: {CalculateVolumetricWeight()} kg");
    }
}