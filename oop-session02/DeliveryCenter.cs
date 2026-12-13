using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{
    internal class DeliveryCenter
    {

        private string centerName;

        public string CenterName
        {
            get { return centerName; }
            set {
                if (!string.IsNullOrWhiteSpace(value))
                
                    centerName = value;
                
                 }
        }

        private Shipment[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }


        public Shipment this[int index]
        {
            get
            {
                if (shipments != null && index >= 0 && index < shipments.Length)
                    return shipments[index];

                return default;
            }
            set
            {
                if (shipments != null && index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }


        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }


        public bool AddShipment(Shipment shipment)
        {
            if (shipments == null)
                shipments = new Shipment[20];

            if (string.IsNullOrWhiteSpace(shipment.TrackingCode))
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i]==null|| string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;

            
        }
        public void PrintAllShipment()
        {
            Console.WriteLine("=============================================");
            Console.WriteLine($"Delivery center  :  {centerName}");
            Console.WriteLine("=============================================\n\n");
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] is ExpressShipment)
                {
                    Console.WriteLine("Express Shipment\n\n");
                    shipments[i].PrintShipment();
                    Console.WriteLine($"\nExtraFee  : {((ExpressShipment)shipments[i]).ExtraFee}\n");
                }else if (shipments[i] is InternationalShipment)
                {
                    Console.WriteLine("International Shipment\n\n");
                    shipments[i].PrintShipment();
                    
                    Console.WriteLine($"Customs Fee  : {((InternationalShipment)shipments[i]).CustomsFee}");
                    Console.WriteLine($"Destination Country  : {((InternationalShipment)shipments[i]).DestinationCountry}\n\n");
                }
                else if(shipments[i] is StandardShipment)
                {
                    Console.WriteLine("standard Shipment\n\n");
                    shipments[i].PrintShipment();

                }



            }
            Console.WriteLine("\n-----------------------------------------------");
        }

        public bool RemoveShipment(string TrackingCode)
        {

            if (shipments == null || string.IsNullOrWhiteSpace(TrackingCode))
            {
                return false;
            }

            for (int i = 0; i <shipments?.Length; i++)
            {
              
                if (shipments!=null&& shipments[i].TrackingCode==TrackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
                
            }

            return false;
        }
    }
}
