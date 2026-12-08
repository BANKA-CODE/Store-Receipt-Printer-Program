using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace The_Receipt_V2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("Enter item name: ");
            string itemName = Console.ReadLine();

            Console.Write("\nItem Price:(R)");
            bool isPriceValid = double.TryParse(Console.ReadLine(), out double dPrice);

            Console.Write("\nQuantity: ");
            bool isQuantityValid =int.TryParse(Console.ReadLine(),out int iQuantity);

            Console.Write("\nAre you a student(Y/N): ");
            string sAnswer = Console.ReadLine().ToUpper();


            if (!IsValidInput(dPrice, iQuantity) || !isPriceValid ||
                !isQuantityValid || (sAnswer!="Y" && sAnswer != "N"))
            {
                Console.WriteLine("Invalid Input!");
                Console.ReadKey();
                return;
            }
           
            
                double total = CalculateTotal(dPrice, iQuantity, sAnswer);
                string discount = GetDiscountLabel(sAnswer);

                PrintReceipt(itemName, dPrice, iQuantity, discount, total);
                
            Console.ReadKey();
        }


        private static bool IsValidInput(double price, int Quantity)
        {
            if (price <= 0 || Quantity <= 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        private static double CalculateTotal( double price , int quantity , string Answer)
        {


            if (Answer == "Y")
            {
                double total = (price * quantity) - ((price * quantity) * 0.10);
                return total;

            }   
            else
            {

                return price * quantity;

            }
        }
     private static string GetDiscountLabel(string Answer)
        {
            if(Answer != "Y")
            {
                return "No discount!!";
            }
            else
            {
                return "Discount granted";
            }
        }
     private static void PrintReceipt(string name , double Price, int Quantity , string discount, double total)
        {
            Console.WriteLine($"\nName:{name}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Quantity: {Quantity}");
            Console.WriteLine($"Discount: {discount}");
            Console.WriteLine($"Total:{total:F2}");
            
        }
    }
}
