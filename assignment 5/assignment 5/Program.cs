using System;
using System.Security.Cryptography.X509Certificates;



#region Q1 THEORITICAL QUESTIONS

// A)  DeliveryAddress is a struct, which is a value type. When it is copied,
//all its values are copied into a new independent variable. Modifying the copy does not affect the original variable.

// B) Customer is a class, which is a reference type. When a Customer variable is copied, both variables refer to the same object in memory.
// Therefore, modifying the object through one variable affects the object accessed through the other variabl

#endregion 


#region Q2 THEORITICAL QUESTIONS

// A) All fields are public, allowing direct access from outside the struct.



//There is no validation to prevent invalid values.



//Any code can modify shipment information without restrictions.



//The design does not protect the internal state of the object





// B) Private fields hide the internal data from outside access, while public properties provide controlled access using get and set.
// Validation can be added inside the setter to reject invalid values and preserve the previous valid value.

#endregion  



// ======================================
// 1. DeliveryAddress Struct
// ======================================


struct DeliveryAddress
{
    public string Street;
    public string City;
    public int BuildingNumber;

    public DeliveryAddress(string street, string city, int buildingNumber)
    {
        Street = street;
        City = city;
        BuildingNumber = buildingNumber;
    }
    public string GetFullAddress()
    {
        return $"{Street}, {City}, {BuildingNumber}";
    }
}

// ======================================
// 2. Shipment Struct
// ======================================


struct shipment
{
    private string trackingCode;
    private string description;
    private double weight;

    // TrackingCode: Read Only
    public string TrackingCode
    {
        get { return trackingCode; }
    }

    //Description: read/write property with validation.
    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))

                description = value;
        }
    }

    //Weight: read/write property with validation.
    public double Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)

                weight = value;
        }
    }

    //● DeliveryFee: public getter and private setter.
    public double DeliveryFee { get; private set; }

    // Destination: public read/write property.

    public DeliveryAddress Destination { get; set; }

    //EstimatedCost: a calculated property
    public double EstimatedCost
    {
        get
        {


            return DeliveryFee + (weight * 5.0);
        }
    }

    // // Constructor 1: Tracking Code Only
    public shipment(string trackingCode)
    {
        this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)
            ? throw new ArgumentException("Tracking code cannot be null or empty.")
            : trackingCode;

        description = "unknown";
        weight = 1;
        DeliveryFee = 50;
        Destination = new DeliveryAddress("unknown", "unknown", 0);

    }

    //// Constructor 2: All Parameters
    public shipment(
      string trackingCode,
      string description,
      double weight,
      double deliveryFee,
      DeliveryAddress destination)
    {


        this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)
            ? "unknown"
            : trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = 50;
        Destination = destination;

        if (deliveryFee > 0)
        {
            DeliveryFee = (double)deliveryFee;
        }
    }

    // update delivery fee

    public void UpdateDeliveryFee(double newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    // print shipment information

    public void PrintShipmentInfo()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} kg");
        Console.WriteLine($"Delivery Fee: ${DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
    }


    // ======================================
    // 3. DeliveryCenter Struct
    // ======================================

    struct DeliveryCenter
    {
        private shipment[] shipments;
        private int Count;

        public DeliveryCenter()
        {
            shipments = new shipment[10];
            Count = 0;
        }

        // int indexers

        public shipment this[int index]
        {
            get
            {
                if (shipments != null && index >= 0 && index < 10)
                {
                    return shipments[index];
                }
                return default;
            }
            set
            {
                if (shipments != null && index >= 0 && index < 10)
                {
                    shipments[index] = value;


                    if (index >= Count)
                    {
                        Count = index + 1;
                    }
                }

            }
        }

        // string indexers
        public shipment this[string trackingCode]
        {
            get
            {
                if (shipments != null)
                {


                    for (int i = 0; i < Count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                        {

                        }
                        return shipments[i];
                    }
                }


                return default;
            }
        }

        // AddShipment method

        public bool AddShipment(shipment newShipment)
        {
            if (shipments == null || Count >= 10)
            {

                return false;
            }
            shipments[Count] = newShipment;
            Count++;
            return true;
        }
    }

    // ======================================
    // 4. Main Program
    // ======================================

    class Program
    {
        static string ReadText(string message)
        {
            string value;

            do
            {
                Console.Write(message);
                value = Console.ReadLine() ?? "";
            }
            while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        static double ReadPositiveDouble(string message)
        {
            double value;

            do
            {
                Console.Write(message);
            }
            while (!double.TryParse(Console.ReadLine(), out value)
                   || value <= 0);

            return value;
        }

        static decimal ReadPositiveDecimal(string message)
        {
            decimal value;

            do
            {
                Console.Write(message);
            }
            while (!decimal.TryParse(Console.ReadLine(), out value)
                   || value <= 0);

            return value;
        }

        static int ReadBuildingNumber()
        {
            int value;

            do
            {
                Console.Write("Building Number: ");
            }
            while (!int.TryParse(Console.ReadLine(), out value)
                   || value < 0);

            return value;
        }

        static shipment ReadShipment(int number)
        {
            Console.WriteLine("\nEnter Shipment " + number + " Data");

            string trackingCode =
                ReadText("Tracking Code: ");

            string description =
                ReadText("Description: ");

            double weight =
                ReadPositiveDouble("Weight: ");

            decimal fee =
                ReadPositiveDecimal("Delivery Fee: ");

            string city =
                ReadText("City: ");

            string street =
                ReadText("Street: ");

            int buildingNumber =
                ReadBuildingNumber();

            DeliveryAddress address =
                new DeliveryAddress(city, street, buildingNumber);

            shipment shipment = new shipment(
                trackingCode,
                description,
                weight,
              (double)fee,
                address
            );

            return shipment;
        }

        static void Main(string[] args)
        {
            // Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // Read and Add Three Shipments
            for (int i = 1; i <= 3; i++)
            {
                shipment shipment = ReadShipment(i);

                bool added = center.AddShipment(shipment);

                if (added)
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery Center is full.");
                }
            }

            // Print All Shipments using Integer Indexer
            Console.WriteLine("\n--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("\nShipment " + (i + 1));
                center[i].PrintShipmentInfo();
            }

            // Search using String Indexer
            Console.Write("\nEnter a tracking code to search: ");

            string searchCode = Console.ReadLine() ?? "";

            shipment found = center[searchCode];

            if (!string.IsNullOrEmpty(found.TrackingCode))
            {
                Console.WriteLine("\nShipment found:");
                found.PrintShipmentInfo();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // Demonstrate Struct Copy Behavior
            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress original =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            DeliveryAddress copied = original;

            copied.Street = "Makram Ebeid Street";
            copied.BuildingNumber = 20;

            Console.WriteLine("Original Address: " +
                original.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                copied.GetFullAddress());
        }
    }
}






