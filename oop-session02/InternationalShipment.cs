using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{
    internal class InternationalShipment:Shipment
    {
		private string destinationCountry;

		public string DestinationCountry
        {
			get { return destinationCountry; }
			set {if(!(string.IsNullOrEmpty(value)&&string.IsNullOrWhiteSpace(value))) 
				destinationCountry = value; }
		}

		decimal customsFee;

       

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal custemFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;

        }

        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + CustomsFee; } }

    }
}
