//Q1
//a) Overloading uses the same method name with different parameters. Overriding changes an inherited virtual method’s behavior.
//b) Static binding chooses the method at compile time. Dynamic binding chooses the override at runtime based on the object’s type.

//Q2
//a) A sealed class cannot be inherited.
//b) A sealed class blocks inheritance; a sealed method blocks further overriding.
//c) No. It is sealed to prevent derived classes from overriding it.
using System;

#region DeliveryAddress
public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber}, {Street}, {City}";
    }
}
#endregion

#region Driver
public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}
#endregion

#region Shipment
public class Shipment
{
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;
    public string TrackingCode => _trackingCode;

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }
    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }
    public DeliveryAddress Destination { get; private set; }

    public virtual decimal EstimatedCost =>
        DeliveryFee + (decimal)(Weight * 5);

    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50m,
            new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Invalid tracking code");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid description");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero");

        if (deliveryFee <= 0)
            throw new ArgumentException("Fee must be greater than zero");

        _trackingCode = trackingCode;
        _description = description;
        _weight = weight;
        _deliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }
    public void UpdateWeight(double newWeight)
    {
        if (newWeight <= 0)
            throw new ArgumentException("Weight must be greater than zero");

        Weight = newWeight;
    }
    public void UpdateWeight(double newWeight, double extraPackingWeight)
    {
        if (newWeight <= 0 || extraPackingWeight < 0)
            throw new ArgumentException("Invalid weight value");

        Weight = newWeight + extraPackingWeight;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
    }
}
#endregion

#region Shipment types
public class StandardShipment : Shipment
{
    public StandardShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        base.PrintShipment();
        Console.WriteLine("------------------------------------------");
    }
}

public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get { return _extraFee; }
        set
        {
            if (value >= 0)
                _extraFee = value;
        }
    }

    public override decimal EstimatedCost =>
        DeliveryFee + (decimal)(Weight * 5) + ExtraFee;

    public ExpressShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (extraFee < 0)
            throw new ArgumentException("Extra fee must be >= 0");

        _extraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        Console.WriteLine("------------------------------------------");
    }
}

public class InternationalShipment : Shipment
{
    private string _destinationCountry;
    private decimal _customsFee;

    public string DestinationCountry
    {
        get { return _destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public override decimal EstimatedCost =>
        DeliveryFee + (decimal)(Weight * 5) + CustomsFee;

    public InternationalShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (string.IsNullOrWhiteSpace(destinationCountry))
            throw new ArgumentException("Invalid destination country");

        if (customsFee < 0)
            throw new ArgumentException("Customs fee must be >= 0");

        _destinationCountry = destinationCountry;
        _customsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Description         : {Description}");
        Console.WriteLine($"Weight              : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee        : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee:0.##} EGP");
        Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
        Console.WriteLine("------------------------------------------");
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine(
            $"Customs report for {TrackingCode} to {DestinationCountry}.");
    }
}

public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee)
        : base(
            trackingCode,
            description,
            weight,
            deliveryFee,
            destination,
            destinationCountry,
            customsFee)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine(
            $"Priority customs report for {TrackingCode} to {DestinationCountry}.");
    }
}
public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}
#endregion

#region DeliveryHelper
public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}
#endregion

#region DeliveryCenter
public class DeliveryCenter
{
    private const int Capacity = 20;
    private readonly Shipment[] _shipments = new Shipment[Capacity];

    public string CenterName { get; set; }
    public Driver Driver { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= Capacity)
                return null;

            return _shipments[index];
        }
        set
        {
            if (index >= 0 && index < Capacity)
                _shipments[index] = value;
        }
    }
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i].TrackingCode == trackingCode)
                {
                    return _shipments[i];
                }
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        for (int i = 0; i < Capacity; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < Capacity; i++)
        {
            if (_shipments[i] != null &&
                _shipments[i].TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("==========================================");
        Console.WriteLine($"Driver : {Driver?.FullName}");
        Console.WriteLine("------------------------------------------");

        for (int i = 0; i < Capacity; i++)
        {
            if (_shipments[i] != null)
                _shipments[i].PrintShipment();
        }
    }
}
#endregion

#region Main
class Program
{
    static string Ask(string text)
    {
        Console.Write(text);
        return Console.ReadLine();
    }

    static DeliveryAddress ReadAddress()
    {
        string city = Ask("City: ");
        string street = Ask("Street: ");
        int building = int.Parse(Ask("Building number: "));

        return new DeliveryAddress(city, street, building);
    }

    static void Main()
    {
        Driver driver = new Driver(
            1,
            "Ahmed Mohamed",
            "01000000000");

        DeliveryCenter center = new DeliveryCenter(Ask("Center name: "));
        center.Driver = driver;

        Console.WriteLine("\nEnter Standard shipment");
        StandardShipment standard = new StandardShipment(
            Ask("Tracking code: "),
            Ask("Description: "),
            double.Parse(Ask("Weight: ")),
            decimal.Parse(Ask("Delivery fee: ")),
            ReadAddress());

        Console.WriteLine("\nEnter Express shipment");
        ExpressShipment express = new ExpressShipment(
            Ask("Tracking code: "),
            Ask("Description: "),
            double.Parse(Ask("Weight: ")),
            decimal.Parse(Ask("Delivery fee: ")),
            ReadAddress(),
            decimal.Parse(Ask("Extra fee: ")));

        Console.WriteLine("\nEnter International shipment");
        InternationalShipment international = new InternationalShipment(
            Ask("Tracking code: "),
            Ask("Description: "),
            double.Parse(Ask("Weight: ")),
            decimal.Parse(Ask("Delivery fee: ")),
            ReadAddress(),
            Ask("Destination country: "),
            decimal.Parse(Ask("Customs fee: ")));

        center.AddShipment(express);
        center.AddShipment(international);
        Console.WriteLine();
        center.PrintAllShipments();
        Console.WriteLine("\nPrinting Using DeliveryHelper...");
        DeliveryHelper.PrintShipmentDetails(standard);
        Console.WriteLine("Standard Shipment Printed Successfully.");
        DeliveryHelper.PrintShipmentDetails(express);
        Console.WriteLine("Express Shipment Printed Successfully.");
        DeliveryHelper.PrintShipmentDetails(international);
        Console.WriteLine("International Shipment Printed Successfully.");

        Console.WriteLine("\nUpdating Weight...");
        Console.WriteLine($"Original Weight : {standard.Weight:0.##} KG");

        standard.UpdateWeight(5);
        Console.WriteLine($"Updated Weight : {standard.Weight:0.##} KG");

        standard.UpdateWeight(5, 0.5);
        Console.WriteLine(
            $"Updated Weight After Packing : {standard.Weight:0.##} KG");

        Console.WriteLine("\nPrinting Using Shipment[]...");
        Shipment[] mixedShipments =
        {
            standard,
            express,
            international
        };

        foreach (Shipment shipment in mixedShipments)
            shipment.PrintShipment();

        Console.WriteLine("\nSealed class demonstration:");
        CompletedShipment completed = new CompletedShipment(
            "SH004",
            "Book",
            1,
            20m,
            new DeliveryAddress("Cairo", "Tahrir Street", 15));
        completed.PrintShipment();
        Console.WriteLine("\nSealed method demonstration:");
        PriorityInternationalShipment priority =
            new PriorityInternationalShipment(
                "SH005",
                "Camera",
                2,
                90m,
                new DeliveryAddress("Paris", "Rose Avenue", 10),
                "France",
                40m);
        priority.GenerateCustomsReport();
    }
}
#endregion
