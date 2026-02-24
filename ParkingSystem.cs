using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_7._4
{
    enum CarType
    {
        Big = 1,
        Medium,
        Small
    }
    internal class ParkingSystem
    {
        public CarType CarType { get; set; }
        public int AvailableBigSlots { get; set; }
        public int AvailableMediumSlots { get; set; }
        public int AvailableSmallSlots { get; set; }

        public ParkingSystem(int availableBigSlots, int availableMediumSlots, int availableSmallSlots)
        {
            AvailableBigSlots = availableBigSlots;
            AvailableMediumSlots = availableMediumSlots;
            AvailableSmallSlots = availableSmallSlots;
        }
        public bool AddCar(int CarType)
        {
            if (CarType < 1 || CarType > 3)
            {
                Console.WriteLine("Invalid car type.");
                return false;
            }

            switch (CarType)
            {
                case 1:
                    if (AvailableBigSlots > 0)
                    {
                        AvailableBigSlots--;
                        Console.WriteLine("true");
                        return true;
                    }
                    break;
                case 2:
                    if (AvailableMediumSlots > 0)
                    {
                        AvailableMediumSlots--;
                        Console.WriteLine("true");
                        return true;
                    }
                    break;
                case 3:
                    if (AvailableSmallSlots > 0)
                    {
                        AvailableSmallSlots--;
                        Console.WriteLine("true");
                        return true;
                    }
                    break;
 
            }
            Console.Write("false : ");
            Console.WriteLine("No available slot");
            return false;

        }

    }
}
