using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interrogazione
{
    public class War
    {
        public State Attaker = new State("Cina");
        public DefenderState Defender = new DefenderState("Taiwan");

        public void StartWar()
        { 
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("==================================================================");
            Console.WriteLine("                 INIZIO DELLA CAMPAGNA MILITARE                   ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();
            
            // Stampiamo le informazioni iniziali
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- STATO INIZIALE ATTACCANTE ({Attaker.Name}) ---");
            Console.ResetColor();
            Attaker.Army.PrintInfo();
            Attaker.AirForce.PrintInfo();
            Attaker.Fleet.PrintInfo();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n--- STATO INIZIALE DIFENSORE ({Defender.Name}) ---");
            Console.ResetColor();
            Defender.Army.PrintInfo();
            Defender.AirForce.PrintInfo();
            Defender.Fleet.PrintInfo();

            System.Threading.Thread.Sleep(1000);

            
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n==================================================================");
            Console.WriteLine("                         BOMBARDAMENTO                            ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();
            Console.WriteLine("La Cina avvia un bombardamento con aerei e artiglieria.");
            
            int bombardament = Random.Shared.Next(1, 9);
            for (int i = 1; i <= bombardament; i++)
            {
                if (Attaker.Army.NumberOfSoldiers <= 0 || Defender.Army.NumberOfSoldiers <= 0)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"\n--- BOMBARDAMENTO ROUND {i} ---");
                Console.ResetColor();

                
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n[La {Attaker.Name}] lancia un bombardamento");
                Console.ResetColor();
                
                Defender.Army.SoldierCasualities();
                Defender.Army.CamionCasualities();
                if (Random.Shared.Next(0, 100) < 40) Defender.Army.TankCasualities();
                if (Random.Shared.Next(0, 100) < 20) Defender.Army.ArtilleryLosses();
                if (Random.Shared.Next(0, 100) < 15) Defender.Army.SPAALosses();

                
                if (Defender.Army.NumberOfSPAA > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[{Defender.Name}] usa le difese antiaeree contro gli aerei nemici");
                    Console.ResetColor();
                    Attaker.AirForce.FighterCasualities();
                    if (Random.Shared.Next(0, 100) < 15) Attaker.AirForce.BomberCasualities();
                    if (Random.Shared.Next(0, 100) < 40) Attaker.AirForce.HelicopterCasualities();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"[{Defender.Name}] non ha SPAA operative");
                    Console.ResetColor();
                }

                
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[{Defender.Name}] risponde al fuoco");
                Console.ResetColor();
                Attaker.Army.SoldierCasualities();
                Attaker.Army.CamionCasualities();
                if (Random.Shared.Next(0, 100) < 30) Attaker.Army.TankCasualities();
                if (Random.Shared.Next(0, 100) < 20) Attaker.Army.ArtilleryLosses();
                if (Random.Shared.Next(0, 100) < 15) Attaker.Army.SPAALosses();

                
                if (Attaker.Army.NumberOfSPAA > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"[La {Attaker.Name}] usa le difese antiaeree");
                    Console.ResetColor();
                    Defender.AirForce.FighterCasualities();
                    if (Random.Shared.Next(0, 100) < 40) Defender.AirForce.HelicopterCasualities();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"[Attaccante {Attaker.Name}] non ha SPAA operative");
                    Console.ResetColor();
                }

                System.Threading.Thread.Sleep(600);
            }

            
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n==================================================================");
            Console.WriteLine("                        BATTAGLIA NAVALE                          ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();
            Console.WriteLine("Le flotte si scontrano in mare aperto supportate dalle aviazioni.");

            bool navalBattleAttackerWins = false;
            int numberOfNavalRounds = 1;  
            while (navalBattleAttackerWins == false && Attaker.Fleet.NumberOfDestroyers > 0 && Defender.Fleet.NumberOfDestroyers > 0)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"\n--- SCONTRO AERONAVALE ROUND {numberOfNavalRounds} ---");
                Console.ResetColor();

                
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[La {Attaker.Name}] fa avanzare le navi e lancia attacchi aerei");
                Console.ResetColor();
                if (Random.Shared.Next(0, 100) < 80) Defender.Fleet.DestroyerCasualities();
                if (Random.Shared.Next(0, 100) < 80) Defender.AirForce.FighterCasualities();
                if (Random.Shared.Next(0, 100) < 40) Defender.AirForce.HelicopterCasualities();

                
                if (Random.Shared.Next(0, 100) < 3)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Un sottomarino di Taipei è stato individuato.");
                    Console.ResetColor();
                    Defender.Fleet.SubmarineCasualities();
                }
                

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[{Defender.Name}] risponde al fuoco");
                Console.ResetColor();
                Attaker.Fleet.DestroyerCasualities();
                if (Random.Shared.Next(0, 100) < 80) Attaker.AirForce.FighterCasualities();
                if (Random.Shared.Next(0, 100) < 30) Attaker.AirForce.BomberCasualities();
                if (Random.Shared.Next(0, 100) < 40) Attaker.AirForce.HelicopterCasualities();

                
                if (Random.Shared.Next(0, 100) < 3) 
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Un sottomarino della Cina è stato silurato.");
                    Console.ResetColor();
                    Attaker.Fleet.SubmarineCasualities();
                }
                if (Random.Shared.Next(0, 100) < 1) // 1%
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Una portaerei della Cina è stata colpita.");
                    Console.ResetColor();
                    Attaker.Fleet.AircraftCarrierCasualities();
                }

                double attakerNavalPct = (double)Attaker.Fleet.NumberOfDestroyers / 160.0 * 100.0;
                double defenderNavalPct = (double)Defender.Fleet.NumberOfDestroyers / 80.0 * 100.0;
                if (attakerNavalPct > 50.0 && defenderNavalPct < 50.00)
                {
                    navalBattleAttackerWins = true;
                    break;
                }

                numberOfNavalRounds++;

                System.Threading.Thread.Sleep(600);
            }

            Attaker.Fleet.PrintCasualities();
            Defender.Fleet.PrintCasualities();
            double attakerNavalPower = (Attaker.Fleet.NumberOfAircraftCarriers * 100.0) +
                                       (Attaker.Fleet.NumberOfSubmarines * 25.0) +
                                       (Attaker.Fleet.NumberOfDestroyers * 10.0) +
                                       (Attaker.AirForce.NumberOfFighters * 2.0) +
                                       (Attaker.AirForce.NumberOfBombers * 5.0) +
                                       (Attaker.AirForce.NumberOfHelicopters * 3.0);

            double defenderNavalPower = (Defender.Fleet.NumberOfAircraftCarriers * 100.0) +
                                        (Defender.Fleet.NumberOfSubmarines * 25.0) +
                                        (Defender.Fleet.NumberOfDestroyers * 10.0) +
                                        (Defender.AirForce.NumberOfFighters * 2.0) +
                                        (Defender.AirForce.NumberOfBombers * 5.0) +
                                        (Defender.AirForce.NumberOfHelicopters * 3.0);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n------------------------------------------------------------------");
            Console.WriteLine($"RISULTATO GUERRA NAVALE:");
            Console.WriteLine($"Potenza Navale Attaccante ({Attaker.Name}): {attakerNavalPower}");
            Console.WriteLine($"Potenza Navale Difensore ({Defender.Name}): {defenderNavalPower}");
            Console.WriteLine("------------------------------------------------------------------");
            Console.ResetColor();

            bool attakerWinsNaval = attakerNavalPower > defenderNavalPower;

            if (!attakerWinsNaval)
            {
                
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[VITTORIA NAVALE DIFENSORE] Il Difensore ({Defender.Name}) ha respinto la flotta nemica!");
                Console.WriteLine($"L'Attaccante ({Attaker.Name}) ha perso la superiorità marittima ed è costretto alla ritirata generale!");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Attaker.Fleet.RetreatNavalFleet();
                Attaker.AirForce.RetreatAirForce();
                Attaker.Army.Retreat();
                Console.ResetColor();

                TerminaCampagna(false);
                return;
            }

            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[VITTORIA NAVALE ATTACCANTE] L'Attaccante ({Attaker.Name}) ha conquistato il controllo del mare!");
            Console.WriteLine("La flotta d'invasione si avvicina alle coste. Viene dato il via allo Sbarco!");
            Console.ResetColor();

            System.Threading.Thread.Sleep(1000);

            
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n==================================================================");
            Console.WriteLine("             SCENARIO 3: LO SBARCO ANFIBIO E INVASIONE            ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();
            Console.WriteLine("Le forze terrestri dell'Attaccante sbarcano affrontando il Difensore.");
            Console.WriteLine("In questo scenario totale, tutti i tipi di risorse possono subire perdite.");

            int attackCounter = 1;
            while(Attaker.accordoDiPace == false && Defender.accordoDiPace == false || Attaker.resa == false || Defender.capitolazione == false)
            {
                if (Attaker.Army.NumberOfSoldiers <= 0 || Defender.Army.NumberOfSoldiers <= 0) break;

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"\n--- SCONTRO TERRESTRE DI SBARCO ROUND {attackCounter} ---");
                Console.ResetColor();

                
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[La {Attaker.Name} combatte per stabilire una testa di ponte]:");
                Console.ResetColor();
                Attaker.Army.SoldierCasualities();
                
                int k = Random.Shared.Next(0, 4);
                switch (k)
                {
                    case 0:
                        Attaker.Army.SoldierCasualities();
                        
                        break;
                    case 1:
                        Attaker.Army.SoldierCasualities();
                        Attaker.Army.SoldierCasualities();

                        
                        break;
                    case 2:
                        Attaker.Army.SoldierCasualities();
                        Attaker.Army.SoldierCasualities();
                        Attaker.Army.SoldierCasualities();
                        
                        break;
                    case 3:
                        Attaker.Army.SoldierCasualities();
                        Attaker.Army.SoldierCasualities();
                        break;

                }
                Attaker.Army.CamionCasualities();
                Attaker.Fleet.LandingCraftCasualities();
                if (Random.Shared.Next(0, 100) < 60) Attaker.Army.TankCasualities();
                if (Random.Shared.Next(0, 100) < 30) Attaker.Army.ArtilleryLosses();
                if (Random.Shared.Next(0, 100) < 30) Attaker.AirForce.FighterCasualities();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[{Defender.Name} contrattacca furiosamente sulle spiagge]:");
                Console.ResetColor();
                Defender.Army.SoldierCasualities();
                Defender.Army.CamionCasualities();
                
                if (Random.Shared.Next(0, 100) < 50) Defender.Army.TankCasualities();
                if (Random.Shared.Next(0, 100) < 30) Defender.Army.ArtilleryLosses();
                if (Random.Shared.Next(0, 100) < 20) Defender.AirForce.FighterCasualities();

                //Rinforzi o rifornimenti casuali
                if (Random.Shared.Next(0, 100) < 20)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n--- EVENTO TATTICO DI RINFORZI ---");
                    Console.ResetColor();
                    if (Random.Shared.Next(0, 3) == 0)
                    {
                        Console.WriteLine($"[La {Attaker.Name}] riceve rinforzi freschi sulla spiaggia!");
                        Attaker.Army.Reinforcements();
                    }
                    else
                    {
                        Console.WriteLine($"[{Defender.Name}] riceve rifornimenti e truppe di riserva!");
                        Defender.Army.Reinforcements();
                    }
                }

                double AttakerSoldiersPct = (double)Attaker.Army.NumberOfSoldiers / 450000.0 * 100.0;
                double DefenderSoldiersPct = (double)Defender.Army.NumberOfSoldiers / 130000.0 * 100.0;
                int probabilityOfNegotation = Random.Shared.Next(0, 3000);
                if (AttakerSoldiersPct > 50.0 && AttakerSoldiersPct <= 60.0 && DefenderSoldiersPct > 50.00 && DefenderSoldiersPct <= 60.00 && probabilityOfNegotation == 1234 )
                {
                    Attaker.accordoDiPace = true;
                    Defender.accordoDiPace = true;
                    break;
                }
                else if (AttakerSoldiersPct > 35.00 && AttakerSoldiersPct <= 50.00 && probabilityOfNegotation < 123 )
                { 
                    Attaker.resa = true;
                    break;
                }
                else if (DefenderSoldiersPct > 35.00 && DefenderSoldiersPct <= 50.00 && probabilityOfNegotation < 123)
                {
                    Defender.capitolazione = true;
                    break;
                }
                else if (AttakerSoldiersPct <= 35.00)
                {
                    Attaker.resa = true;
                    break;
                }
                else if (DefenderSoldiersPct <= 35.00)
                {
                    Defender.capitolazione = true;
                    break;
                }

                attackCounter++;

                System.Threading.Thread.Sleep(600);
            }

            
            double finalAttakerSoldiersPct = (double)Attaker.Army.NumberOfSoldiers / 450000.0 * 100.0;
            double finalDefenderSoldiersPct = (double)Defender.Army.NumberOfSoldiers / 130000.0 * 100.0;

            bool defenderWinsGround = finalDefenderSoldiersPct > finalAttakerSoldiersPct || Attaker.Army.NumberOfSoldiers <= 0;

            if (defenderWinsGround)
            {
                
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[RITIRATA ANFIBIA] Il Difensore ({Defender.Name}) ha difeso con successo le sue coste!");
                Console.WriteLine($"L'invasione dell'Attaccante ({Attaker.Name}) è fallita. Le forze sopravvissute battono in ritirata!");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Attaker.Army.Retreat();
                Attaker.Fleet.RetreatNavalFleet();
                Attaker.AirForce.RetreatAirForce();
                Console.ResetColor();

                TerminaCampagna(true);
            }
            else
            {
                // Se vince ** ****
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[CONQUISTA COMPLETATA] L'Attaccante ({Attaker.Name}) ha conquistato la testa di ponte e sconfitto le difese terrestri!");
                Console.WriteLine($"Il Difensore ({Defender.Name}) è stato sopraffatto. La campagna d'invasione ha avuto successo!");
                Console.ResetColor();

                TerminaCampagna(true);
            }
        }

        private void TerminaCampagna(bool sbarcoAvvenuto)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n==================================================================");
            Console.WriteLine("                     FINE DELLA SIMULAZIONE                       ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();

            Console.WriteLine("\nRiepilogo finale  delle perdite subite:");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- PERDITE TOTALI ATTACCANTE ({Attaker.Name}) ---");
            Console.ResetColor();
            Attaker.Army.PrintCasualties();
            Attaker.AirForce.PrintCasualties();
            Attaker.Fleet.PrintCasualities();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n---  PERDITE TOTALI DIFENSORE ({Defender.Name}) ---");
            Console.ResetColor();
            Defender.Army.PrintCasualties();
            Defender.AirForce.PrintCasualties();
            Defender.Fleet.PrintCasualities();

            double finalAttakerSoldiersPct = (double)Attaker.Army.NumberOfSoldiers / 450000.0 * 100.0;
            double finalDefenderSoldiersPct = (double)Defender.Army.NumberOfSoldiers / 130000.0 * 100.0;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=================== VERDETTO FINALE CAMPAGNA ===================");
            if (Attaker.accordoDiPace == true && Defender.accordoDiPace == true)
            {
                Console.WriteLine($"Le due nazioni hanno scelto di negoziare un accordo di pace prima che la situazione degenerasse ulteriormente. La guerra si conclude con un compromesso diplomatico.{finalAttakerSoldiersPct}, {finalDefenderSoldiersPct}");
            }
            else if (Attaker.resa)
            {
                Console.WriteLine($"L'Attaccante ({Attaker.Name}) ha deciso di arrendersi prima che le perdite diventassero insostenibili. Il Difensore ({Defender.Name}) vince la guerra!");
            }
            else if (Defender.capitolazione)
            {
                Console.WriteLine($"Il Difensore ({Defender.Name}) ha capitolato sotto la pressione dell'invasione. L'Attaccante ({Attaker.Name}) conquista la vittoria totale!");
            }
            else if (Attaker.Army.NumberOfSoldiers <= 0 && Defender.Army.NumberOfSoldiers <= 0)
            {
                Console.WriteLine("Entrambe le nazioni hanno esaurito interamente le loro truppe a terra. È un pareggio devastante!");
            }
            else if (!sbarcoAvvenuto)
            {
                Console.WriteLine($"La guerra termina nello Scenario 2. Il Difensore ({Defender.Name}) trionfa respingendo l'invasore in mare!");
            }
            else if (Attaker.Army.NumberOfSoldiers <= 0)
            {
                Console.WriteLine($"Il Difensore ({Defender.Name}) ha sterminato le truppe da sbarco nemiche e ha vinto la guerra!");
            }
            else if (Defender.Army.NumberOfSoldiers <= 0)
            {
                Console.WriteLine($"L'Attaccante ({Attaker.Name}) ha sbaragliato completamente la resistenza terrestre del Difensore e controlla il territorio!");
            }
            else
            {
                if (finalAttakerSoldiersPct > finalDefenderSoldiersPct)
                {
                    Console.WriteLine($"VITTORIA DELL'ATTACCANTE ({Attaker.Name})! L'invasione ha avuto successo con il {finalAttakerSoldiersPct:F2}% di truppe rimaste (vs {finalDefenderSoldiersPct:F2}% del difensore)!");
                }
                else
                {
                    Console.WriteLine($"VITTORIA DEL DIFENSORE ({Defender.Name})! L'invasione è stata respinta con successo! ({finalDefenderSoldiersPct:F2}% truppe rimaste vs {finalAttakerSoldiersPct:F2}% dell'attaccante).");
                }
            }
            Console.WriteLine("=================================================================");
            Console.ResetColor();
        }
    }
}
