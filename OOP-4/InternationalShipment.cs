using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_4
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            private set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (!string.IsNullOrWhiteSpace(destinationCountry))
            {
                _destinationCountry = destinationCountry;
            }

            if (customsFee >= 0)
            {
                _customsFee = customsFee;
            }
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"[Customs Report] Country: {DestinationCountry} | Fee: {CustomsFee} EGP");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");
            Console.WriteLine($"Tracking Code         : {TrackingCode}");
            Console.WriteLine($"Description           : {Description}");
            Console.WriteLine($"Weight                : {Weight} KG");
            Console.WriteLine($"Delivery Fee          : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country   : {DestinationCountry}");
            Console.WriteLine($"Customs Fee           : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost        : {EstimatedCost} EGP");
        }
    }

}
