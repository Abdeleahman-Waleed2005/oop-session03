//Q-1 overloading, overriding and Binding.

//A- Method Overloading: Same method name with different parameters in the same class.
// - Method Overriding: A child class provides a new implementation of a parent virtual method.
//B- tatic Binding: Method is selected at compile time.
//- Dynamic Binding: Method is selected at runtime based on the actual object type.

//Q-2 sealed classes and methods

//A- A sealed class prevents other classes from inheriting from it.
//B- Sealed Class: Prevents inheritance.
//- Sealed Method: Prevents further overriding.
//C- No, a sealed method cannot be overridden because it stops further modification in child classes.



using System;

// Q1 - Create DeliveryAddress struct
public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return BuildingNumber + ", " + Street + ", " + City;
    }
}

// Q2 - Create Shipment base class
public class Shipment
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;

    public string TrackingCode
    {
        get { return trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                trackingCode = value;
        }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    // Q3 - Virtual EstimatedCost property
    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    // Q4 - Constructor
    public Shipment(string trackingCode, string description,
        decimal weight, decimal deliveryFee,
        DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    // Q5 - UpdateWeight overloading
    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        if (newWeight > 0 && extraPackingWeight >= 0)
            Weight = newWeight + extraPackingWeight;
    }

    // Q6 - Virtual PrintShipment
    public virtual void PrintShipment()
    {
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Weight        : " + Weight + " KG");
        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}

// Q7 - StandardShipment class
public class StandardShipment : Shipment
{
    public StandardShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nStandard Shipment");
        base.PrintShipment();
    }
}

// Q8 - ExpressShipment class
public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; set; }

    public ExpressShipment(string code, string desc,
        decimal weight, decimal fee, decimal extraFee,
        DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
        ExtraFee = extraFee;
    }

    // Override EstimatedCost
    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + ExtraFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nExpress Shipment");
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Weight        : " + Weight + " KG");
        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
        Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}

// Q9 - InternationalShipment class
public class InternationalShipment : Shipment
{
    public string DestinationCountry { get; set; }
    public decimal CustomsFee { get; set; }

    public InternationalShipment(string code, string desc,
        decimal weight, decimal fee, string country,
        decimal customsFee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
        DestinationCountry = country;
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5) + CustomsFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nInternational Shipment");
        Console.WriteLine("Tracking Code      : " + TrackingCode);
        Console.WriteLine("Description        : " + Description);
        Console.WriteLine("Weight             : " + Weight + " KG");
        Console.WriteLine("Delivery Fee       : " + DeliveryFee + " EGP");
        Console.WriteLine("Destination Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee        : " + CustomsFee + " EGP");
        Console.WriteLine("Estimated Cost     : " + EstimatedCost + " EGP");
    }

    // Q10 - Virtual GenerateCustomsReport
    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("Customs Report: " + TrackingCode);
    }
}

// Q11 - PriorityInternationalShipment class
public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string code, string desc,
        decimal weight, decimal fee, string country,
        decimal customsFee, DeliveryAddress address)
        : base(code, desc, weight, fee, country, customsFee, address)
    {
    }

    // Sealed method
    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("Priority Customs Report Generated.");
    }
}

// Q12 - Sealed CompletedShipment class
public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
    }
}

// Q13 - Create Driver class
public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(int id, string name, string phone)
    {
        DriverId = id;
        FullName = name;
        PhoneNumber = phone;
    }
}

// Q14 - Create DeliveryCenter class
public class DeliveryCenter
{
    public string CenterName { get; set; }

    // Aggregation
    public Driver Driver { get; set; }

    private Shipment[] shipments = new Shipment[20];
    private int count = 0;

    // Integer indexer
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < count)
                return shipments[index];

            return null;
        }
        set
        {
            if (index >= 0 && index < count && value != null)
                shipments[index] = value;
        }
    }

    // String indexer
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                    return shipments[i];
            }

            return null;
        }
    }

    public DeliveryCenter(string name)
    {
        CenterName = name;
    }

    // AddShipment method
    public bool AddShipment(Shipment shipment)
    {
        if (count >= shipments.Length || shipment == null)
            return false;

        shipments[count] = shipment;
        count++;
        return true;
    }

    // RemoveShipment method
    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == trackingCode)
            {
                for (int j = i; j < count - 1; j++)
                    shipments[j] = shipments[j + 1];

                shipments[count - 1] = null;
                count--;
                return true;
            }
        }

        return false;
    }

    // Q15 - Dynamic Binding
    public void PrintAllShipments()
    {
        Console.WriteLine("\n================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("================================");

        if (Driver != null)
            Console.WriteLine("Driver : " + Driver.FullName);

        for (int i = 0; i < count; i++)
        {
            shipments[i].PrintShipment();
        }
    }
}

// Q16 - Create static DeliveryHelper
public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}

// Main Method
public class Program
{
    public static void Main(string[] args)
    {
        // Q17 - Create Driver
        Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

        // Q18 - Create DeliveryCenter
        DeliveryCenter center = new DeliveryCenter("Main Center");

        center.Driver = driver;

        // Q19 - Create DeliveryAddress
        DeliveryAddress address1 =
            new DeliveryAddress("Cairo", "Nasr City", 10);

        DeliveryAddress address2 =
            new DeliveryAddress("Giza", "Dokki", 20);

        // Q20 - Create StandardShipment
        StandardShipment standard = new StandardShipment(
            "SH001", "Laptop", 3, 80, address1);

        // Q21 - Create ExpressShipment
        ExpressShipment express = new ExpressShipment(
            "SH002", "Mobile Phone", 2, 60, 30, address1);

        // Q22 - Create InternationalShipment
        InternationalShipment international =
            new InternationalShipment(
                "SH003", "Television", 8, 120,
                "Germany", 100, address2);

        // Q23 - Add shipments
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        // Q24 - Print all shipments
        center.PrintAllShipments();

        // Q25 - Print using DeliveryHelper
        Console.WriteLine("\nPrinting Using DeliveryHelper...");

        DeliveryHelper.PrintShipmentDetails(standard);
        DeliveryHelper.PrintShipmentDetails(express);
        DeliveryHelper.PrintShipmentDetails(international);

        // Q26 - Demonstrate UpdateWeight overloading
        Console.WriteLine("\nUpdating Weight...");

        Console.WriteLine("Original Weight: " + standard.Weight);

        standard.UpdateWeight(5);
        Console.WriteLine("Updated Weight: " + standard.Weight);

        standard.UpdateWeight(5, 0.5m);
        Console.WriteLine("Updated Weight After Packing: " + standard.Weight);

        // Q27 - Shipment array with mixed types
        Console.WriteLine("\nPrinting Using Shipment[]...");

        Shipment[] allShipments =
        {
            standard,
            express,
            international
        };

        foreach (Shipment shipment in allShipments)
        {
            shipment.PrintShipment();
        }

        // Q28 - Demonstrate sealed class
        CompletedShipment completed =
            new CompletedShipment("SH004", "Book", 1, 20, address1);

        // CompletedShipment cannot be inherited.

        // Q29 - Demonstrate sealed method
        PriorityInternationalShipment priority =
            new PriorityInternationalShipment(
                "SH005", "Computer", 4, 100,
                "France", 50, address2);

        priority.GenerateCustomsReport();

        // Q30 - Demonstrate indexers
        Console.WriteLine("\nUsing Indexers:");

        center[0].PrintShipment();
        center["SH002"].PrintShipment();
    }
}