Console.WriteLine("Please Enter the Diameter");
double diameter = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Enter the Depth of the Pool");
double depth = Convert.ToDouble(Console.ReadLine());
double volume = Math.PI * Math.Pow((diameter / 2), 2) * depth;
Console.WriteLine($"The Volume of the Pool is {volume} cubic units");

if (volume > 1000)
{
    Console.WriteLine($"Mr. And Mrs. Smith The Volume is {volume:F2} m³, which is bigger 1000 m³.\nPlease enter smaller dimensions.");
}
else
{
    Console.WriteLine($"Mr. and Mrs. Smith, your pool will hold {volume:F2} cubic meters of water.");
}
static double GetPoolVolume(double diameter, double depth)
{
    double radius = diameter / 2;                               
    return Math.PI * Math.Pow((diameter / 2), 2) * depth;
}