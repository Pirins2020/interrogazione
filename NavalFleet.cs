using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interrogazione
{
    public class NavalFleet
    {
        public string? Name { get; set; }
        public int NumberOfDestroyers { get; set; }
        public int NumberOfSubmarines { get; set; }
        public int NumberOfAircraftCarriers { get; set; }
        public int NumberOfLandingCraft { get; set; }
        public int DestroyersLost = 0;
        public int SubmarinesLost = 0;
        public int AircraftCarriersLost = 0;
        public int LandingCraftLost = 0;
        public NavalFleet(int destroyers, int submarines, int aircraftCarriers, int numberOfLandingCraft)
        {
            NumberOfDestroyers = destroyers;
            NumberOfSubmarines = submarines;
            NumberOfAircraftCarriers = aircraftCarriers;
            NumberOfLandingCraft = numberOfLandingCraft;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Naval Fleet Name: {Name}");
            Console.WriteLine($"Number of Destroyers: {NumberOfDestroyers}");
            Console.WriteLine($"Number of Submarines: {NumberOfSubmarines}");
            Console.WriteLine($"Number of Aircraft Carriers: {NumberOfAircraftCarriers}");
        }
        public void DestroyerCasualities()
        {
            int i = 0;
            if (NumberOfDestroyers > 0 && Random.Shared.Next(0, 100) < 25)
            {
                int maxLoss = Random.Shared.Next(5, 7);
                i = Math.Min(NumberOfDestroyers, maxLoss);
                NumberOfDestroyers -= i;
                DestroyersLost += i;
            }
            Console.WriteLine($"Destroyers losses: {i}");
        }
        public void SubmarineCasualities()
        {
            int i = 0;
            if (NumberOfSubmarines > 0 && Random.Shared.Next(0, 100) < 10)
            {
                int maxLoss = Random.Shared.Next(5, 7);
                i = Math.Min(NumberOfSubmarines, maxLoss);
                NumberOfSubmarines -= i;
                SubmarinesLost += i;
            }
            Console.WriteLine($"Submarines losses: {i}");
        }
        public void AircraftCarrierCasualities()
        {
            int i = 0;
            if (NumberOfAircraftCarriers > 0 && Random.Shared.Next(0, 100) < 5)
            {
                int maxLoss = Random.Shared.Next(5, 7);
                i = Math.Min(NumberOfAircraftCarriers, maxLoss);
                NumberOfAircraftCarriers -= i;
                AircraftCarriersLost += i;
            }
            Console.WriteLine($"Aircraft Carriers losses: {i}");
        }

        public void LandingCraftCasualities()
        { 
            int maxLoss = Math.Min(NumberOfLandingCraft, 17);
            int i = maxLoss > 0 ? Random.Shared.Next(0, maxLoss + 1) : 0;
            NumberOfLandingCraft -= i;
            LandingCraftLost += i;
            Console.WriteLine($"Landing Craft losses: {i}");
        }

        public void NavalFleetCasualities()
        {
            DestroyerCasualities();
            SubmarineCasualities();
            AircraftCarrierCasualities();
            LandingCraftCasualities();
        }

        public void ReinforceNavalFleet()
        {
            int i = Random.Shared.Next(0, 2);
            NumberOfDestroyers += i;
            Console.WriteLine($"Reinforcements for Destroyers: {i}");
            i = Random.Shared.Next(0, 2);
            NumberOfSubmarines += i;
            Console.WriteLine($"Reinforcements for Submarines: {i}");
            i = Random.Shared.Next(0, 1);
            NumberOfAircraftCarriers += i;
            Console.WriteLine($"Reinforcements for Aircraft Carriers: {i}");
            i = Random.Shared.Next(0, 4);
            NumberOfLandingCraft += i;
            Console.WriteLine($"Reinforcements for Landing Craft: {i}");
        }

        public void RetreatNavalFleet()
        {
            Console.WriteLine("The naval fleet is retreating...");
        }

        public void PrintCasualities()
        {
            Console.WriteLine($"Total Destroyers lost: {DestroyersLost}");
            Console.WriteLine($"Total Submarines lost: {SubmarinesLost}");
            Console.WriteLine($"Total Aircraft Carriers lost: {AircraftCarriersLost}");
            Console.WriteLine($"Total Landing Craft lost: {LandingCraftLost}");
        }
    }
}
