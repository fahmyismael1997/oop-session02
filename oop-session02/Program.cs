namespace oop_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions

            #region Question 1
            /*Answer the following questions: 
              a) What is the difference between a class and a struct? 
              b) Why are classes more suitable than structs for large applications?*/

            //a-class is a refrence typy,stored in heap,make copy to refrence ,support inheritance,when create ref of class is ponint to null
            //  struct is a value type , stored in stack, make copy to values , not support inheritance,when creat ref struct is not point to null can point null whis struct? structName

            //b-becuase class can implement 4 concept of OOP  
            #endregion

            #region Question 2
            /*a) Which class is the parent class? //Shipment is a parent class
             * 
              b) Which class is the child class? //ExpressShipment is child class

              c) What members are inherited by ExpressShipment? //Tracking code 

              d) Why is inheritance better than duplicating the same code in multiple classes?
               --Because it is easy to maintain, and you can control who accesses the members 
            
             */

            #endregion


            #endregion


            #region Part 02 : Practical

            DeliveryCenter center = new DeliveryCenter();
            Console.WriteLine("Enter Delivery Center Name");
            center.CenterName = Console.ReadLine();

            DeliveryAddress address = new DeliveryAddress();
            Console.WriteLine("Enter Building Number");
            address.BuildingNumber = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Street");
            address.Street = Console.ReadLine();
            Console.WriteLine("Enter City");
            address.City = Console.ReadLine();

            // Standard Shipment
            Console.WriteLine("Enter Standard Shipment Tracking Code");
            string stdCode = Console.ReadLine();
            Console.WriteLine("Enter Standard Shipment Description");
            string stdDesc = Console.ReadLine();
            Console.WriteLine("Enter Standard Shipment Weight");
            decimal stdWeight = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Enter Standard Shipment Cost");
            decimal stdCost = decimal.Parse(Console.ReadLine());
            StandardShipment standardShipment = new StandardShipment(stdCode, stdDesc, stdWeight, stdCost, address);

            // Express Shipment
            Console.WriteLine("Enter Express Shipment Tracking Code");
            string expCode = Console.ReadLine();
            Console.WriteLine("Enter Express Shipment Description");
            string expDesc = Console.ReadLine();
            Console.WriteLine("Enter Express Shipment Weight");
            decimal expWeight = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Enter Express Shipment Cost");
            decimal expCost = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Enter Express Shipment Extra Fee");
            decimal expFee = decimal.Parse(Console.ReadLine());
            ExpressShipment expressShipment = new ExpressShipment(expCode, expDesc, expWeight, expCost, address, expFee);

            // International Shipment
            Console.WriteLine("Enter International Shipment Tracking Code");
            string intlCode = Console.ReadLine();
            Console.WriteLine("Enter International Shipment Description");
            string intlDesc = Console.ReadLine();
            Console.WriteLine("Enter International Shipment Weight");
            decimal intlWeight = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Enter International Shipment Cost");
            decimal intlCost = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Enter Destination Country");
            string intlCountry = Console.ReadLine();
            Console.WriteLine("Enter Customs Fee");
            decimal intlCustoms = decimal.Parse(Console.ReadLine());
            InternationalShipment internationalShipment = new InternationalShipment(intlCode, intlDesc, intlWeight, intlCost, address, intlCountry, intlCustoms);

            bool add = center.AddShipment(standardShipment);
            add = center.AddShipment(expressShipment);
            add = center.AddShipment(internationalShipment);

            Console.Clear();

            center.PrintAllShipment();

            Console.WriteLine("--------------------------------------------");

            Console.WriteLine("Enter Tracking Code to Remove");
            string codeToRemove = Console.ReadLine();
            center.RemoveShipment(codeToRemove);

            center.PrintAllShipment();
            #endregion
        }
    }
}
