using OOP_4;

namespace OOP_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryAddress address = new DeliveryAddress("Cairo", "El Tahrir St", 15);
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter("Delivery Center", driver);

            StandardShipment std = new StandardShipment("SH001", "Laptop", 3.0m, 80m, address);
            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2.0m, 60m, address, 30m);
            InternationalShipment intl = new InternationalShipment("SH003", "Television", 8.0m, 120m, address, "Germany", 100m);

            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(intl);

            Console.WriteLine("==========================================");
            Console.WriteLine("E. PRINT ALL SHIPMENT DETAILS");
            Console.WriteLine("==========================================");
            center.PrintAllShipments();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("F. PRINT TRACKING STATUS VIA DELIVERYREPORT");
            Console.WriteLine("==========================================");
            DeliveryReport.PrintShipment(std);
            DeliveryReport.PrintShipment(exp);
            DeliveryReport.PrintShipment(intl);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("G. PRINT INSURANCE COST VIA DELIVERYREPORT");
            Console.WriteLine("==========================================");
            DeliveryReport.PrintInsurance(std);
            DeliveryReport.PrintInsurance(exp);
            DeliveryReport.PrintInsurance(intl);

            Console.WriteLine("\n==========================================");
            Console.WriteLine("H. ITRACKABLE[] ARRAY POLYMORPHISM");
            Console.WriteLine("==========================================");
            ITrackable[] trackableShipments = new ITrackable[] { std, exp, intl };

            foreach (ITrackable trackable in trackableShipments)
            {
                Console.WriteLine(trackable.GetTrackingStatus());
            }

            Console.WriteLine("\n==========================================");
            Console.WriteLine("I. IINSURABLE[] ARRAY POLYMORPHISM");
            Console.WriteLine("==========================================");
            IInsurable[] insurableShipments = new IInsurable[] { std, exp, intl };

            foreach (IInsurable insurable in insurableShipments)
            {
                Console.WriteLine($"Insurance Value: {insurable.CalculateInsurance():0.00} EGP");
            }

            Console.WriteLine("==========================================");
        }
    }
}
