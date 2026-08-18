using OOP_4;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_4
{
   
}
public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        if (shipment is StandardShipment)
        {
            Console.WriteLine("Standard Shipment Printed Successfully.\n");
        }
        else if (shipment is ExpressShipment)
        {
            Console.WriteLine("Express Shipment Printed Successfully.\n");
        }
        else if (shipment is InternationalShipment)
        {
            Console.WriteLine("International Shipment Printed Successfully.\n");
        }
        else if (shipment != null)
        {
            Console.WriteLine($"{shipment.GetType().Name} Printed Successfully.\n");
        }
    }
}