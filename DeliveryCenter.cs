using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7
{
    internal class DeliveryCenter
    {
        private string centerName = "Unknown Center";
        private Shipment?[] shipments = new Shipment?[20];
        private int count = 0;

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    centerName = value;
                }
            }
        }

       
        public Driver? Driver { get; set; }

        public DeliveryCenter()
        {
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }
                return default;
            }
            set
            {
                if (index >= 0 && index < count && value != null)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i] != null && shipments[i]!.TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (count >= shipments.Length)
            {
                return false;
            }

            shipments[count] = shipment;
            count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i] != null && shipments[i]!.TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null;
                    count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            if (Driver != null)
            {
                Console.WriteLine($"Driver : {Driver.FullName}");
            }
            else
            {
                Console.WriteLine("Driver : Not Assigned");
            }

            Console.WriteLine();
            Console.WriteLine("------------------------------------------");

            if (count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            // Dynamic Binding: بننادي PrintShipment() مباشرة من غير ما نعمل check على نوع الشحنة
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine();
                shipments[i]!.PrintShipment();

                if (i < count - 1)
                {
                    Console.WriteLine();
                    Console.WriteLine("------------------------------------------");
                }
            }
        }
    }
}