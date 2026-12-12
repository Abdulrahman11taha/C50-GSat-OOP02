using System.Collections;
using System.Diagnostics.Metrics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP02
{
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
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    #region P02 Q1 Shipment_Class 


    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingCode = value;
                }
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public Shipment(string trackingCode)
        {
            _trackingCode = "DEFAULT-000";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }

    #endregion


    #region P02 Q3  DeliveryCenter_Class
    public class DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName, int capacity = 20)
        {
            CenterName = centerName;
            _shipments = new Shipment[capacity];
            _count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (_shipments != null && index >= 0 && index < _count)
                {
                    return _shipments[index];
                }
                return null;
            }
            set
            {
                if (_shipments != null && index >= 0 && index < _count)
                {
                    _shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (_shipments != null)
                {
                    for (int i = 0; i < _count; i++)
                    {
                        if (_shipments[i].TrackingCode == trackingCode)
                        {
                            return _shipments[i];
                        }
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_count < _shipments.Length)
            {
                _shipments[_count] = shipment;
                _count++;
                return true;
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }
                    _shipments[_count - 1] = null;
                    _count--;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("==========================================");
            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine("==========================================");
            }
        }
    }

    #endregion

    #region P02 Q2  Create Three Shipment Types
    //StandardShipment
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }
    //ExpressShipment
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }

    //InternationalShipment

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
                {
                    _destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = "Unknown";
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }
    }
    #endregion




    internal class Program
    {
        static void Main(string[] args)
        {
            #region P01 Q1
            //Question 1
            //Answer the following questions: 
            //a) What is the difference between a class and a struct? 
            // 1. class is a Reference Type which stored in heap while struct is a value type stored in stack.
            //2.Class supports inheritance and can be null while srtuct doesn't supports inheritance and can not be null
            //3.struct is used in small data while class is used in big data
            //b) Why are classes more suitable than structs for large applications?
            // Classes are better for large apps because they are reference types, so different parts of the program can share and update the same object without copying all its data.
            #endregion

            #region P01 Q2
            //a) Which class is the parent class?    Shipment
            //b) Which class is the child class?        ExpressShipment
            //c) What members are inherited by ExpressShipment?         TrackingCode property , object ,To string , Equals 
            //d) Why is inheritance better than duplicating the same code in multiple classes? 
            //1.Code Reusability
            //2.Easy Maintenance
            //3.Clean & Scalable
            #endregion

            #region P02 Q5
            // Build a Console Application that performs the following: 
            //1.Create a DeliveryCenter. 
            //2.Read the center name from the user. 
            //3.Create one StandardShipment. 
            //4.Create one ExpressShipment. 
            //5.Create one InternationalShipment. 
            //6.Read all shipment data from the user. 
            //7.Add the shipments to the delivery center. 
            //8.Print all shipments. 
            //9.Search for a shipment using the existing tracking code indexer.
            //10.Remove one shipment using its tracking code.
            //11.Print the remaining shipments.
            Console.WriteLine("Enter Delivery Center Name:");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\n--- Enter Standard Shipment Data ---");
            Console.Write("Tracking Code: ");
            string stdCode = Console.ReadLine();
            Console.Write("Description: ");
            string stdDesc = Console.ReadLine();
            Console.Write("Weight: ");
            decimal stdWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal stdFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string stdCity = Console.ReadLine();
            Console.Write("Street: ");
            string stdStreet = Console.ReadLine();
            Console.Write("Building Number: ");
            int stdBuilding = int.Parse(Console.ReadLine());

            StandardShipment stdShipment = new StandardShipment(
                stdCode, stdDesc, stdWeight, stdFee,
                new DeliveryAddress(stdCity, stdStreet, stdBuilding)
            );

            Console.WriteLine("\n--- Enter Express Shipment Data ---");
            Console.Write("Tracking Code: ");
            string expCode = Console.ReadLine();
            Console.Write("Description: ");
            string expDesc = Console.ReadLine();
            Console.Write("Weight: ");
            decimal expWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal expFee = decimal.Parse(Console.ReadLine());
            Console.Write("Extra Fee: ");
            decimal expExtraFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string expCity = Console.ReadLine();
            Console.Write("Street: ");
            string expStreet = Console.ReadLine();
            Console.Write("Building Number: ");
            int expBuilding = int.Parse(Console.ReadLine());

            ExpressShipment expShipment = new ExpressShipment(
                expCode, expDesc, expWeight, expFee,
                new DeliveryAddress(expCity, expStreet, expBuilding),
                expExtraFee
            );

            Console.WriteLine("\n--- Enter International Shipment Data ---");
            Console.Write("Tracking Code: ");
            string intCode = Console.ReadLine();
            Console.Write("Description: ");
            string intDesc = Console.ReadLine();
            Console.Write("Weight: ");
            decimal intWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal intFee = decimal.Parse(Console.ReadLine());
            Console.Write("Destination Country: ");
            string intCountry = Console.ReadLine();
            Console.Write("Customs Fee: ");
            decimal intCustomsFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string intCity = Console.ReadLine();
            Console.Write("Street: ");
            string intStreet = Console.ReadLine();
            Console.Write("Building Number: ");
            int intBuilding = int.Parse(Console.ReadLine());

            InternationalShipment intShipment = new InternationalShipment(
                intCode, intDesc, intWeight, intFee,
                new DeliveryAddress(intCity, intStreet, intBuilding),
                intCountry, intCustomsFee
            );

            if (center.AddShipment(stdShipment)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(expShipment)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(intShipment)) Console.WriteLine("Shipment Added Successfully.");

            Console.WriteLine();
            center.PrintAllShipments();

            Console.WriteLine("\nEnter Tracking Code to Search:");
            string searchCode = Console.ReadLine();
            Shipment found = center[searchCode];
            if (found != null)
            {
                Console.WriteLine($"Found: {found.TrackingCode} - {found.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\nEnter Tracking Code to Remove:");
            string removeCode = Console.ReadLine();
            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("==========================================");
            for (int i = 0; i < 20; i++)
            {
                if (center[i] != null)
                {
                    Console.WriteLine($"Tracking Code: {center[i].TrackingCode}");
                }
            }
        
            #endregion
}
    }
}
