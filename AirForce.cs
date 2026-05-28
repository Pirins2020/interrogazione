using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interrogazione
{
    public class AirForce
    {
        public string Name { get; set; }
        public int NumberOfFighters { get; set; }
        public int NumberOfBombers { get; set; }
        public int NumberOfHelicopters { get; set; }
        public int FightersLost = 0;    
        public int BombersLost = 0;
        public int HelicoptersLost = 0;

        public AirForce(string name, int fighters, int bombers, int helicopters)
        {
            Name = name;
            NumberOfFighters = fighters;
            NumberOfBombers = bombers;
            NumberOfHelicopters = helicopters;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Air Force Name: {Name}");
            Console.WriteLine($"Number of Fighters: {NumberOfFighters}");
            Console.WriteLine($"Number of Bombers: {NumberOfBombers}");
            Console.WriteLine($"Number of Helicopters: {NumberOfHelicopters}");
        }

        public void FighterCasualities()
        {
            int maxLoss = Math.Min(NumberOfFighters, 22);
            int i = maxLoss > 0 ? Random.Shared.Next(0, maxLoss + 1) : 0;
            NumberOfFighters -= i;
            FightersLost += i;
            Console.WriteLine($"Fighters losses: {i}");
        }

        public void BomberCasualities()
        {
            int maxLoss = Math.Min(NumberOfBombers, 11);
            int i = maxLoss > 0 ? Random.Shared.Next(0, maxLoss + 1) : 0;
            NumberOfBombers -= i;
            BombersLost += i;
            Console.WriteLine($"Bombers losses: {i}");
        }

        public void HelicopterCasualities()
        {
            int maxLoss = Math.Min(NumberOfHelicopters, 38);
            int i = maxLoss > 0 ? Random.Shared.Next(0, maxLoss + 1) : 0;
            NumberOfHelicopters -= i;
            HelicoptersLost += i;
            Console.WriteLine($"Helicopters losses: {i}");
        }

        public void AirForceCasualities()
        {
            FighterCasualities();
            BomberCasualities();
            HelicopterCasualities();
        }

        public void ReinforceAirForce()
        {
            int i = Random.Shared.Next(0, 3);
            NumberOfFighters += i;
            Console.WriteLine($"Fighters reinforcements: {i}");
            i = Random.Shared.Next(0, 2);
            NumberOfBombers += i;
            Console.WriteLine($"Bombers reinforcements: {i}");
            i = Random.Shared.Next(0, 5);
            NumberOfHelicopters += i;
            Console.WriteLine($"Helicopters reinforcements: {i}");
        }

        public void RetreatAirForce()
        {
            Console.WriteLine("The Air Force is retreating...");
            
        }

        public void PrintCasualties()
        {
            Console.WriteLine($"Fighters lost: {FightersLost}");
            Console.WriteLine($"Bombers lost: {BombersLost}");
            Console.WriteLine($"Helicopters lost: {HelicoptersLost}");
        }
    }
}
