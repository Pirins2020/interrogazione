using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interrogazione
{
    public class War
    {
        public State Attaker = new State("Attaker");
        public DefenderState Defender = new DefenderState("Defender");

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

            // ==================================================================
            // SCENARIO 1: BOMBARDAMENTO (3 Round)
            // ==================================================================
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n==================================================================");
            Console.WriteLine("             SCENARIO 1: LA FASE DI BOMBARDAMENTO                 ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();
            Console.WriteLine("L'Attaccante apre le ostilità bombardando con aerei e artiglieria.");
            Console.WriteLine("Le navi sono immuni in questa fase. Gli aerei nemici possono essere");
            Console.WriteLine("abbattuti solo se la nazione bersaglio possiede difese antiaeree (SPAA).");

            for (int r = 1; r <= 3; r++)
            {
                if (Attaker.Army.NumberOfSoldiers <= 0 || Defender.Army.NumberOfSoldiers <= 0) break;

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"\n--- BOMBARDAMENTO ROUND {r}/3 ---");
                Console.ResetColor();

                // Attaccante bombarda il Difensore
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n[Attaccante {Attaker.Name}] lancia un bombardamento devastante a terra!");
                Console.ResetColor();
                // Difensore subisce perdite terrestri da bombardamento
                Defender.Army.SoldierCasualities();
                Defender.Army.CamionCasualities();
                if (Random.Shared.Next(0, 100) < 40) Defender.Army.TankCasualities();
                if (Random.Shared.Next(0, 100) < 20) Defender.Army.ArtilleryLosses();
                if (Random.Shared.Next(0, 100) < 15) Defender.Army.SPAALosses();

                // Difensore risponde con la SPAA contro gli aerei attaccanti
                if (Defender.Army.NumberOfSPAA > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[Difensore {Defender.Name}] risponde con le difese antiaeree (SPAA)!");
                    Console.ResetColor();
                    Attaker.AirForce.FighterCasualities();
                    if (Random.Shared.Next(0, 100) < 30) Attaker.AirForce.BomberCasualities();
                    if (Random.Shared.Next(0, 100) < 40) Attaker.AirForce.HelicopterCasualities();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"[Difensore {Defender.Name}] non ha SPAA operative: impossibile colpire i caccia dell'Attaccante.");
                    Console.ResetColor();
                }

                // Difensore risponde al bombardamento
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[Difensore {Defender.Name}] risponde al fuoco di artiglieria a terra!");
                Console.ResetColor();
                Attaker.Army.SoldierCasualities();
                Attaker.Army.CamionCasualities();
                if (Random.Shared.Next(0, 100) < 30) Attaker.Army.TankCasualities();
                if (Random.Shared.Next(0, 100) < 20) Attaker.Army.ArtilleryLosses();
                if (Random.Shared.Next(0, 100) < 15) Attaker.Army.SPAALosses();

                // Attaccante risponde con la SPAA contro gli aerei difensori
                if (Attaker.Army.NumberOfSPAA > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"[Attaccante {Attaker.Name}] risponde con le difese antiaeree (SPAA)!");
                    Console.ResetColor();
                    Defender.AirForce.FighterCasualities();
                    if (Random.Shared.Next(0, 100) < 45) Defender.AirForce.HelicopterCasualities();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"[Attaccante {Attaker.Name}] non ha SPAA operative: impossibile colpire i caccia del Difensore.");
                    Console.ResetColor();
                }

                System.Threading.Thread.Sleep(600);
            }

            // ==================================================================
            // SCENARIO 2: GUERRA NAVALE (3 Round)
            // ==================================================================
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n==================================================================");
            Console.WriteLine("               SCENARIO 2: LA GRANDE BATTAGLIA NAVALE              ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();
            Console.WriteLine("Le flotte si scontrano in mare aperto supportate dalle aviazioni.");
            Console.WriteLine("Nessuna risorsa di terra o mezzo da sbarco può essere perso qui.");
            Console.WriteLine("Affondare sottomarini o portaerei è estremamente improbabile.");

            for (int r = 1; r <= 3; r++)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"\n--- SCONTRO AERONAVALE ROUND {r}/3 ---");
                Console.ResetColor();

                // Scontro Cacciatorpediniere e Aerei
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[Attaccante {Attaker.Name}] apre il fuoco con le navi e lancia attacchi aerei navali!");
                Console.ResetColor();
                Defender.Fleet.DestroyerCasualities();
                Defender.AirForce.FighterCasualities();
                if (Random.Shared.Next(0, 100) < 40) Defender.AirForce.HelicopterCasualities();

                // Sottomarini e Portaerei del difensore colpiti con bassissima probabilità
                if (Random.Shared.Next(0, 100) < 3) // 3% di probabilità per sottomarino
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("COLPO CRITICO! Un sottomarino del Difensore è stato individuato.");
                    Console.ResetColor();
                    Defender.Fleet.SubmarineCasualities();
                }
                if (Random.Shared.Next(0, 100) < 1) // 1% di probabilità per portaerei
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("COLPO CATASTROFICO! La portaerei del Difensore è sotto attacco pesante.");
                    Console.ResetColor();
                    Defender.Fleet.AircraftCarrierCasualities();
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Difensore {Defender.Name}] risponde con siluri, batterie costiere e caccia navali!");
                Console.ResetColor();
                Attaker.Fleet.DestroyerCasualities();
                Attaker.AirForce.FighterCasualities();
                if (Random.Shared.Next(0, 100) < 30) Attaker.AirForce.BomberCasualities();
                if (Random.Shared.Next(0, 100) < 40) Attaker.AirForce.HelicopterCasualities();

                // Sottomarini e Portaerei dell'attaccante colpiti con bassissima probabilità
                if (Random.Shared.Next(0, 100) < 3) // 3%
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("COLPO CRITICO! Un sottomarino dell'Attaccante è stato silurato.");
                    Console.ResetColor();
                    Attaker.Fleet.SubmarineCasualities();
                }
                if (Random.Shared.Next(0, 100) < 1) // 1%
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("COLPO CATASTROFICO! Una portaerei dell'Attaccante è in fiamme.");
                    Console.ResetColor();
                    Attaker.Fleet.AircraftCarrierCasualities();
                }

                System.Threading.Thread.Sleep(600);
            }

            // Calcolo potenza navale residua per decretare il vincitore dello Scenario 2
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
                // Difensore vince la guerra navale: Attaccante deve ritirarsi!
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

            // Attaccante vince Scenario 2: via allo Scenario 3!
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[VITTORIA NAVALE ATTACCANTE] L'Attaccante ({Attaker.Name}) ha conquistato il controllo del mare!");
            Console.WriteLine("La flotta d'invasione si avvicina alle coste. Viene dato il via allo Sbarco!");
            Console.ResetColor();

            System.Threading.Thread.Sleep(1000);

            // ==================================================================
            // SCENARIO 3: LO SBARCO E INVASIONE TERRESTRE (4 Round)
            // ==================================================================
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n==================================================================");
            Console.WriteLine("             SCENARIO 3: LO SBARCO ANFIBIO E INVASIONE            ");
            Console.WriteLine("==================================================================");
            Console.ResetColor();
            Console.WriteLine("Le forze terrestri dell'Attaccante sbarcano affrontando il Difensore.");
            Console.WriteLine("In questo scenario totale, tutti i tipi di risorse possono subire perdite.");
            while(Attaker.accordoDiPace == false && Defender.accordoDiPace == false || Attaker.resa == false || Defender.capitolazione == false)
            {
                if (Attaker.Army.NumberOfSoldiers <= 0 || Defender.Army.NumberOfSoldiers <= 0) break;

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"\n--- SCONTRO TERRESTRE DI SBARCO ROUND /4 ---");
                Console.ResetColor();

                // Perdite di Sbarco per entrambi gli schieramenti
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[Attaccante {Attaker.Name} combatte per stabilire una testa di ponte]:");
                Console.ResetColor();
                Attaker.Army.SoldierCasualities();
                Attaker.Army.SoldierCasualities();
                int k = Random.Shared.Next(0, 3);
                switch (k)
                {
                    case 0:
                        Attaker.Army.SoldierCasualities();
                        Attaker.Army.SoldierCasualities();
                        break;
                    case 1:
                        Attaker.Army.SoldierCasualities();
                        Attaker.Army.SoldierCasualities();
                        Attaker.Army.SoldierCasualities();
                        break;
                    case 2:
                        Attaker.Army.SoldierCasualities();
                        break;
                }
                Attaker.Army.CamionCasualities();
                Attaker.Fleet.LandingCraftCasualities();
                if (Random.Shared.Next(0, 100) < 60) Attaker.Army.TankCasualities();
                if (Random.Shared.Next(0, 100) < 30) Attaker.Army.ArtilleryLosses();
                if (Random.Shared.Next(0, 100) < 30) Attaker.AirForce.FighterCasualities();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Difensore {Defender.Name} contrattacca furiosamente sulle spiagge]:");
                Console.ResetColor();
                Defender.Army.SoldierCasualities();
                Defender.Army.CamionCasualities();
                
                if (Random.Shared.Next(0, 100) < 50) Defender.Army.TankCasualities();
                if (Random.Shared.Next(0, 100) < 30) Defender.Army.ArtilleryLosses();
                if (Random.Shared.Next(0, 100) < 20) Defender.AirForce.FighterCasualities();

                // Evento di Rifornimenti/Supporto Casuale (20% di probabilità)
                if (Random.Shared.Next(0, 100) < 20)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n--- EVENTO TATTICO DI RINFORZI ---");
                    Console.ResetColor();
                    if (Random.Shared.Next(0, 2) == 0)
                    {
                        Console.WriteLine($"[{Attaker.Name}] riceve rinforzi freschi sulla spiaggia!");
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
                int probabilityOfNegotation = Random.Shared.Next(0, 30000);
                if (AttakerSoldiersPct > 50.00 && AttakerSoldiersPct <= 60.00 || DefenderSoldiersPct <= 60.00 && probabilityOfNegotation == 67 )
                {
                    Attaker.accordoDiPace = true;
                    Defender.accordoDiPace = true;
                    break;
                }
                else if (AttakerSoldiersPct > 35.00 && AttakerSoldiersPct <= 50.00 && probabilityOfNegotation < 5 )
                { 
                    Attaker.resa = true;
                    break;
                }
                else if (DefenderSoldiersPct > 35.00 && DefenderSoldiersPct <= 50.00 && probabilityOfNegotation < 5)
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

                System.Threading.Thread.Sleep(600);
            }

            // Calcolo finale delle percentuali di soldati rimasti per determinare il verdetto dello sbarco
            double finalAttakerSoldiersPct = (double)Attaker.Army.NumberOfSoldiers / 450000.0 * 100.0;
            double finalDefenderSoldiersPct = (double)Defender.Army.NumberOfSoldiers / 130000.0 * 100.0;

            bool defenderWinsGround = finalDefenderSoldiersPct > finalAttakerSoldiersPct || Attaker.Army.NumberOfSoldiers <= 0;

            if (defenderWinsGround)
            {
                // Se vince il difensore terrestre, l'attaccante batte in ritirata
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
                // Vince l'attaccante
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

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- STATO FINALE ATTACCANTE ({Attaker.Name}) ---");
            Console.ResetColor();
            Attaker.Army.PrintInfo();
            Attaker.AirForce.PrintInfo();
            Attaker.Fleet.PrintInfo();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n--- STATO FINALE DIFENSORE ({Defender.Name}) ---");
            Console.ResetColor();
            Defender.Army.PrintInfo();
            Defender.AirForce.PrintInfo();
            Defender.Fleet.PrintInfo();

            double finalAttakerSoldiersPct = (double)Attaker.Army.NumberOfSoldiers / 450000.0 * 100.0;
            double finalDefenderSoldiersPct = (double)Defender.Army.NumberOfSoldiers / 130000.0 * 100.0;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=================== VERDETTO FINALE CAMPAGNA ===================");
            if (Attaker.accordoDiPace == true && Defender.accordoDiPace == true)
            {
                Console.WriteLine("Le due nazioni hanno scelto di negoziare un accordo di pace prima che la situazione degenerasse ulteriormente. La guerra si conclude con un compromesso diplomatico.");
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
