using System;

namespace GrogiAdventure 
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Welcome to Grogi's Manor!");
            Console.WriteLine("You have been kidnapped by the mad scientist, Grogi.");
            Console.WriteLine("If you want to stay alive, you must escape this nightmare!");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine($"\nNice to meet you, {name}.");
            Console.WriteLine("Here is a map for you. I hope you can find your way out. Good luck!");

            
            Console.WriteLine(@"
     ---------   -------
     |   o   |   |     |
     |  \|/  |---|  ?  |           -----------
        / \           |           |        |
     |       |---|   ---           |        |
     |-------|   |   |             |        |
                 |   ----------------   ?    |
                 --------------------        |
                       .            |        |
                      / \           |        |
                     / ? \          |        ----------
                     |   |          ------------------  |
                 ----    ----                   |  |
                 |          |     ------------------|  |
                 |          |     |        ?           |
                 |     ?    |     |  -------------------                    
                 |          |     |  |
                 |          |------  |
                 |                   | 
                 ---------------------    ");

            
            int health = name.Length + 11;
            if (health > 21)
            {
                health = 15;
            }

            PressEnterToContinue();

            Console.WriteLine(@"
    ~
    o
   \|/
   / \");

            // Chapter 1
            Console.WriteLine("\n------------\n|  ROOM 1  |\n------------");
            Console.WriteLine($"You wake up with a splitting headache. Your health is: {health}");

            if (health < 15)
            {
                Console.WriteLine("Warning: Your health is critically low. Be very careful with your choices.");
            }

            

            Console.WriteLine("You scan the room, but it is pitch black.");
            Console.WriteLine("You try to walk forward... but you trip over something.");
            Console.WriteLine("What is that smell?!");
            Console.WriteLine("--------------------------\n|  Is that a DEAD BODY?  |\n--------------------------\n");

            Console.WriteLine("Search the body? (1: Yes / 0: No)");
            int deadBody = GetInput(); 

            bool hasKey = false;
            bool roomOnePassed = false;
            bool isDead = false;

            if (deadBody == 1)
            {
                Console.WriteLine("You found a flashlight and a rusty key.");
                hasKey = true;
                roomOnePassed = true;
            }
            else
            {
                roomOnePassed = true;
            }

            

            bool chapterTwoStarted = false;

            if (roomOnePassed && hasKey)
            {
                Console.WriteLine("You navigate with the flashlight and spot a door.");
                Console.WriteLine("You try the handle, but it's locked.");
                Console.WriteLine("Suddenly, a voice echoes through the halls:");
                Console.WriteLine("------------------\n|  I FOUND YOU!  |\n------------------");
                Console.WriteLine("OPEN THE DOOR! NOW!");
                

                Console.WriteLine("You remember the rusty key. With shaking hands, you unlock the door and rush into the second room.");
                Console.WriteLine("You lock it from the inside, but it won't hold Grogi for long. You must be quick!");

                Console.WriteLine($"\nCurrent Health: {health}");
                Console.WriteLine("Press Enter to start Chapter 2...");
                chapterTwoStarted = true;
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("You continue to stumble in the dark and find a door.");
                Console.WriteLine("It's locked.");
                Console.WriteLine("Suddenly, a voice echoes:");
                Console.WriteLine("------------------\n|  I FOUND YOU!  |\n------------------");
                

                Console.WriteLine("You struggle with the door, but without a key, it's hopeless.");
                Console.WriteLine("You feel a warm, disgusting air on your neck...");
                Console.WriteLine("--------------------\n|  GROGI'S BREATH  |\n--------------------");
                PressEnterToContinue();

                Console.WriteLine("-----------------\n|  YOU ARE DEAD |\n-----------------");
                Console.WriteLine($"Goodbye, {name}.");
                isDead = true;
            }

            if (isDead) return; // Game over

            // Chapter 2
            if (chapterTwoStarted)
            {
                Console.WriteLine("----------------------\n     * CHAPTER 2 *\n----------------------");
                PressEnterToContinue();

                Console.WriteLine("You are safe for now. You check the map and see a narrow tunnel.");
                Console.WriteLine("It seems to be the only way to the third room.");
                Console.WriteLine("However, your claustrophobia kicks in. This will drain your health.");
                

                Console.WriteLine("At the tunnel entrance, you find a small, strange box.");
                Console.WriteLine("There is a note on it: 'EAT ME'.");
                Console.WriteLine("Open the box? (1: Yes / 0: No)");

                int openBox = GetInput();
                bool chapterThreeStarted = false;

                if (openBox == 0)
                {
                    Console.WriteLine("\nYou ignored the box and entered the tunnel.");
                    Console.WriteLine("As you crawl through the tight space...");
                    Console.WriteLine("Your HEARTBEAT accelerates uncontrollably.");
                    Console.WriteLine("Thirty seconds later, the stress is too much...");
                    Console.WriteLine("-------------------\n|  HEART ATTACK!  |\n-------------------\n");
                    Console.WriteLine($"Fate was cruel today. Goodbye, {name}.");
                    return;
                }
                else 
                {
                    Console.WriteLine("Inside the box, you find... a dead mouse.");
                    Console.WriteLine("It looks revolting.");
                    Console.WriteLine("Eat the mouse? (1: Yes / 0: No)");

                    int eatMouse = GetInput();

                    if (eatMouse == 0)
                    {
                        Console.WriteLine("\nYou refused to eat it. You enter the tunnel.");
                        Console.WriteLine("Panic sets in immediately.");
                        Console.WriteLine("-------------------\n|  HEART ATTACK!  |\n-------------------\n");
                        Console.WriteLine("You couldn't handle the stress. Goodbye.");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("\nYou force yourself to eat the mouse. It tastes awful, but suddenly...");
                        
                        Console.WriteLine("-------------\n|  AMAZING  |\n-------------");
                        health += 25;
                        Console.WriteLine($"You feel a surge of energy! Your claustrophobia vanishes. Health: {health}");

                        

                        Console.WriteLine("You move quickly through the tunnel, but you hear footsteps.");
                        Console.WriteLine("Grogi must be close. The stress takes a toll.");
                        health -= 5;
                        Console.WriteLine($"Health: {health}");
                        PressEnterToContinue();

                        Console.WriteLine("Further ahead, you encounter another mouse. But this one...");
                        Console.WriteLine("-----------------\n|  IT'S ALIVE!  |\n-----------------\n");
                        Console.WriteLine("It blocks your path. Kill it? (1: Yes / 0: No)");

                        int killMouse = GetInput();

                        if (killMouse == 0)
                        {
                           
                            Console.WriteLine("You try to spare the mouse, but it bites you! It was poisonous.");
                            Console.WriteLine("-----------------\n|  YOU DIED  |\n-----------------");
                            return;
                        }
                        else
                        {
                            Console.WriteLine("You kill the mouse and find a small key inside its stomach.");
                            

                            Console.WriteLine("Suddenly, you hear a screeching noise behind you.");
                            Console.WriteLine("An army of mice is rushing towards you!");
                            Console.WriteLine("You can't fight them all. You must...");
                            Console.WriteLine("----------\n|  RUN!  |\n----------");
                            PressEnterToContinue();

                            Console.WriteLine("You sprint towards the exit. The stress is overwhelming.");
                            health -= 4;
                            Console.WriteLine($"Health: {health}");
                            

                            Console.WriteLine("You reach the end, but there's a padlock.");
                            Console.WriteLine("You fumble with the bloody key you found.");
                            Console.WriteLine("Click! It opens. You dive into the next room and slam the grate shut.");
                            Console.WriteLine("The mice can't reach you.");

                            Console.WriteLine($"\nChapter 2 Complete. Health: {health}");
                            chapterThreeStarted = true;
                        }
                    }
                }

                // Chapter 3
                if (chapterThreeStarted)
                {
                    Console.WriteLine("\n-----------------------\n     * CHAPTER 3 *\n-----------------------");
                    PressEnterToContinue();

                    Console.WriteLine("\nYou are now here:");
                    
                    Console.WriteLine("[Map Display Placeholder]");
                    Console.WriteLine("\n------------\n|  ROOM 3  |\n------------\n");
                    

                    Console.WriteLine("You scan the third room with your flashlight.");
                    Console.WriteLine("You spot a corridor and head towards it.");
                    Console.WriteLine("Suddenly, you almost fall into a hidden pit!");
                    Console.WriteLine("Your heart races. Health decreased.");
                    health -= 10;
                    Console.WriteLine($"Health: {health}");
                    

                    Console.WriteLine("You carefully enter the corridor and see writing on the wall:");
                    Console.WriteLine("-----------------\n|  NO WAY OUT!  |\n-----------------\n");
                    Console.WriteLine("Fear grips you.");
                    Console.WriteLine("'If only I hadn't gone out to buy chips that night,' you think.");
                    Console.WriteLine("'Stupid chips...'");
                    PressEnterToContinue();

                    Console.WriteLine("After walking for minutes, a foul stench stops you.");
                    Console.WriteLine("Then...");
                    Console.WriteLine("The flashlight flickers and DIES.");
                    Console.WriteLine("Footsteps approach. Something hits you hard on the head.");
                    Console.WriteLine("Blackout.");
                    health -= 5;

                    Console.WriteLine("----------------------\n|  End Of Chapter 3  |\n----------------------\n");
                    Console.WriteLine($"Health: {health}");
                    PressEnterToContinue();

                    // Chapter 4
                    Console.WriteLine("\n-----------------------\n     * CHAPTER 4 *\n-----------------------");

                   
                    Console.WriteLine("\n------------\n|  ROOM 4  |\n------------\n");

                    Console.WriteLine("'Wake up! We have no time! Grogi is coming...'");
                    Console.WriteLine("You wake up to a stranger's voice.");
                    Console.WriteLine("'Who are you?' you ask.");
                    Console.WriteLine("'I am the cleaner. I'm sick of these experiments. Take this.'");
                    Console.WriteLine("The stranger hands you a key and a note.");
                    Console.WriteLine("'Go! Now!'");
                    

                    Console.WriteLine("You run until you find another door. The key fits.");
                    Console.WriteLine("----------------------\n|  END OF CHAPTER 4  |\n----------------------");
                    Console.WriteLine($"Health: {health}");
                    PressEnterToContinue();

                    // Chapter 5
                    Console.WriteLine("\n-----------------------\n     * CHAPTER 5 *\n-----------------------");
                    Console.WriteLine("------------\n|  ROOM 5  |\n------------\n");

                    Console.WriteLine("This room is different. Everything is blindingly white.");
                    Console.WriteLine("You read the note the stranger gave you:");
                    Console.WriteLine("----------------------\n|  GO TO THE CENTER! |\n----------------------");
                    

                    Console.WriteLine("You step into the center of the room.");
                    Console.WriteLine("Instantly, the lights cut out. Total darkness.");
                    Console.WriteLine("Two minutes later, the lights return.");
                    Console.WriteLine("But... You are not in the same room anymore.");

                    Console.WriteLine("\n---------------------\n|  END OF CHAPTER 5 |\n---------------------\n");
                    PressEnterToContinue();

                    // Final Chapter
                    Console.WriteLine("\n-----------------------\n   * FINAL CHAPTER *\n-----------------------");
                    Console.WriteLine("             YOU'RE HERE");
                    Console.WriteLine("                -----");
                    Console.WriteLine("                | ? |");
                    Console.WriteLine("                -----");
                    Console.WriteLine("\nThis is where your destiny will be decided...");
                    Console.WriteLine("(To be continued...)"); 

                    Console.ReadLine();
                }
            }
        }

        
        static void PressEnterToContinue()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
            Console.WriteLine("");
        }

        static int GetInput()
        {
            while (true) 
            {
                Console.Write("> ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result) && (result == 0 || result == 1))
                {
                    return result;
                }
                Console.WriteLine("Invalid input. Please enter 0 or 1.");
            }
        }
    }
}