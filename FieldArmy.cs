using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interrogazione
{
    public class FieldArmy
    {
        public string Name { get; set; }
        public int NumberOfSoldiers { get; set; }
        public int NumberOfTanks { get; set; }
        public int NumberOfCamions { get; set; }
        public int NumberOfArtillery { get; set; }
        public int NumberOfSPAA { get; set; }

        public int SoldiersLost = 0;
        public int TanksLost = 0;
        public int CamionsLost = 0;
        public int ArtilleryLost = 0;
        public int SPAALost = 0;
        public FieldArmy(string name, int soldier, int tanks, int camions, int artillery, int spaa)
        {
            Name = name;
            NumberOfSoldiers = soldier;
            NumberOfTanks = tanks;
            NumberOfCamions = camions;
            NumberOfArtillery = artillery;
            NumberOfSPAA = spaa;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Army Name: {Name}");
            Console.WriteLine($"Number of Soldiers: {NumberOfSoldiers}");
            Console.WriteLine($"Number of Tanks: {NumberOfTanks}");
            Console.WriteLine($"Number of Camions: {NumberOfCamions}");
            Console.WriteLine($"Number of Artillery: {NumberOfArtillery}");
            Console.WriteLine($"Number of SPAA: {NumberOfSPAA}");
        }


        private static readonly Func<int, int, double, int> CalculateCasualties = (currentUnits, maxBaseLoss, multiplier) =>
        {
            int maxLoss = Math.Min(currentUnits, (int)(maxBaseLoss * multiplier));
            return maxLoss > 0 ? Random.Shared.Next(0, maxLoss + 1) : 0;
        };


        public bool IsDefeated => NumberOfSoldiers <= 0;
        public int TotalEquipment => NumberOfTanks + NumberOfCamions + NumberOfArtillery + NumberOfSPAA;


        public bool HasHeavyEquipment() => new[] { NumberOfTanks, NumberOfArtillery, NumberOfSPAA }.Any(qty => qty > 0);



        public void SoldierCasualities(double multiplier = 2.5)
        {
            int i = CalculateCasualties(NumberOfSoldiers, 3300, multiplier);
            NumberOfSoldiers -= i;
            SoldiersLost += i;
            Console.WriteLine($"Soldiers losses: {i}");
        }

        public void TankCasualities(double multiplier = 2.5)
        {
            int i = CalculateCasualties(NumberOfTanks, 55, multiplier);
            NumberOfTanks -= i;
            TanksLost += i;
            Console.WriteLine($"Tanks losses: {i}");
        }

        public void CamionCasualities(double multiplier = 2.5)
        {
            int i = CalculateCasualties(NumberOfCamions, 165, multiplier);
            NumberOfCamions -= i;
            CamionsLost += i;
            Console.WriteLine($"Camions losses: {i}");
        }

        public void ArtilleryLosses(double multiplier = 2.5)
        {
            int i = CalculateCasualties(NumberOfArtillery, 55, multiplier);
            NumberOfArtillery -= i;
            ArtilleryLost += i;
            Console.WriteLine($"Artillery losses: {i}");
        }

        public void SPAALosses(double multiplier = 2.5)
        {
            int i = CalculateCasualties(NumberOfSPAA, 27, multiplier);
            NumberOfSPAA -= i;
            SPAALost += i;
            Console.WriteLine($"SPAA losses: {i}");
        }

        public void Reinforcements()
        {
            int soldiers = Random.Shared.Next(0, 50);
            int tanks = Random.Shared.Next(0, 5);
            int camions = Random.Shared.Next(0, 10);
            int artillery = Random.Shared.Next(0, 5);
            int spaa = Random.Shared.Next(0, 3);
            NumberOfSoldiers += soldiers;
            NumberOfTanks += tanks;
            NumberOfCamions += camions;
            NumberOfArtillery += artillery;
            NumberOfSPAA += spaa;
            Console.WriteLine($"Reinforcements: {soldiers} soldiers, {tanks} tanks, {camions} camions, {artillery} artillery, {spaa} SPAA");
        }

        public void Retreat()
        {
            int soldiers = Random.Shared.Next(0, Math.Min(NumberOfSoldiers, 275) + 1);
            int tanks = Random.Shared.Next(0, Math.Min(NumberOfTanks, 27) + 1);
            int camions = Random.Shared.Next(0, Math.Min(NumberOfCamions, 55) + 1);
            int artillery = Random.Shared.Next(0, Math.Min(NumberOfArtillery, 27) + 1);
            int spaa = Random.Shared.Next(0, Math.Min(NumberOfSPAA, 16) + 1);
            NumberOfSoldiers -= soldiers;
            NumberOfTanks -= tanks;
            NumberOfCamions -= camions;
            NumberOfArtillery -= artillery;
            NumberOfSPAA -= spaa;
            Console.WriteLine($"Retreat: {soldiers} soldiers, {tanks} tanks, {camions} camions, {artillery} artillery, {spaa} SPAA");
        }

        public void GeneralCasualities(double multiplier = 1.5)
        {
            SoldierCasualities(multiplier);
            TankCasualities(multiplier);
            CamionCasualities(multiplier);
            ArtilleryLosses(multiplier);
            SPAALosses(multiplier);
        }

        public void PrintCasualties()
        {
            Console.WriteLine($"Total Soldiers Lost: {SoldiersLost}");
            Console.WriteLine($"Total Tanks Lost: {TanksLost}");
            Console.WriteLine($"Total Camions Lost: {CamionsLost}");
            Console.WriteLine($"Total Artillery Lost: {ArtilleryLost}");
            Console.WriteLine($"Total SPAA Lost: {SPAALost}");
        }
    }
}
