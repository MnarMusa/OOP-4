using OOP_4;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_4
{
    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public DateTime CompletionDate { get; private set; }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, DateTime completionDate)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CompletionDate = completionDate;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m);

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} was completed on {CompletionDate:yyyy-MM-dd}.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Completion Date : {CompletionDate:yyyy-MM-dd HH:mm:ss}");
        }
    }
}

