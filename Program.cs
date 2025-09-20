    using System;
    namespace ZooApp;


    class Program
    {

        static void Main()
        {
            Console.WriteLine("Добро Пожаловать в Ваш новый Зоопарк!");
            Dictionary<string, int> reptiles = new Dictionary<string, int>();
            reptiles.Add("Frog", 400);
            reptiles.Add("Lizard", 2000);
            reptiles.Add("Iguana", 4000);
            reptiles.Add("Turtle", 6500);
            reptiles.Add("Monitor lizard", 15000);
            
            Dictionary<string, int> cattle = new Dictionary<string, int>();
            cattle.Add("Rabbit", 400);
            cattle.Add("Goat", 2000);
            cattle.Add("Cow", 4000);
            cattle.Add("Mule", 6500);
            cattle.Add("Horse", 15000);
            
            Dictionary<string, int> africaAnimals = new Dictionary<string, int>();
            africaAnimals.Add("Jerboa", 400);
            africaAnimals.Add("Vulture", 2000);
            africaAnimals.Add("Zebra", 4000);
            africaAnimals.Add("Lion", 6500);
            africaAnimals.Add("Elephant", 15000);
            
            Dictionary<string, int> monkeys = new Dictionary<string, int>();
            monkeys.Add("Lemur", 400);
            monkeys.Add("Macaque", 2000);
            monkeys.Add("Chimpanzee", 4000);
            monkeys.Add("Gorilla", 6500);
            monkeys.Add("Orangutan", 15000);
            
            Dictionary<string, int> arctAnimals = new Dictionary<string, int>();
            arctAnimals.Add("Penguin", 400);
            arctAnimals.Add("White fox", 2000);
            arctAnimals.Add("Seal", 4000);
            arctAnimals.Add("Polar bear", 6500);
            arctAnimals.Add("Orca", 15000);

            int wallet = 50000;
            List<KeyValuePair<string, int>> animalInventory = new List<KeyValuePair<string, int>>();




            bool buying = false;
            bool observing = false;
            bool isRunning = true;
            bool openZoo = false;
            bool menu = false;

            while (isRunning)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. купить животное");
                Console.WriteLine("2. Осмотр Зоопарка");
                Console.WriteLine("3. Открыть Зоопарк");
                Console.WriteLine("4. Просмотреть возможные затраты");
                Console.WriteLine("5. Закрыть Зоопарк");
                Console.Write("Ваш выбор: ");
                string option = Convert.ToString(Console.ReadLine())!;

                switch (option)
                {
                    case "1":
                        Console.WriteLine("Покупка нового животного");
                        buying = true;
                        openZoo = false;
                        break;
                    case "2":
                        Console.WriteLine("Включаем камеры");
                        buying = false;
                        openZoo = false;
                        observing = true;
                        break;
                    case "3":
                        Console.WriteLine("Открываем Зоопарк...");
                        buying = false;
                        observing = false;
                        openZoo = true;
                        menu = false;
                        break;
                    case "4":
                        Console.WriteLine("Меню затрат");
                        observing = false;
                        buying = false;
                        menu = true;
                        openZoo = false;
                        break;
                    case "5":
                        Console.WriteLine("Закрываем Зоопарк...");
                        isRunning = false;
                        buying = false;
                        observing = false;
                        openZoo = false;
                        menu = false;
                        break;
                    default:
                        Console.WriteLine("Неверный ввод. Попробуйте снова.");
                        break;
                }

                
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                
                    
                    while (buying)
                    {
                        Console.Clear();
                        Console.WriteLine("Выберите класс животных:");
                        Console.WriteLine("1. Рептилии");
                        Console.WriteLine("2. Скот");
                        Console.WriteLine("3. Африканские животные");
                        Console.WriteLine("4. Обезьяны");
                        Console.WriteLine("5. Арктические животные");
                        Console.Write("Ваш выбор: ");

                        int animalsClass;
                        if (!int.TryParse(Console.ReadLine(), out animalsClass))
                        {
                            Console.WriteLine("Введите корректное число.");
                            continue;
                        }

                        var animalList = new List<KeyValuePair<string, int>>();

                        switch (animalsClass)
                        {
                            case 1:
                                animalList = reptiles.ToList();
                                break;
                            case 2:
                                animalList = cattle.ToList();
                                break;
                            case 3:
                                animalList = africaAnimals.ToList();
                                break;
                            case 4:
                                animalList = monkeys.ToList();
                                break;
                            case 5:
                                animalList = arctAnimals.ToList();
                                break;
                            default:
                                Console.WriteLine("Неверный выбор.");
                                continue;
                        }
                    
                            while (true)
                        {
                            Console.WriteLine("\nДоступные животные:");
                            for (int i = 0; i < animalList.Count; i++)
                            {
                                if (animalList[i].Value > wallet)
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine($"{i + 1}. {animalList[i].Key} — {animalList[i].Value}$");
                                    Console.ResetColor();
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine($"{i + 1}. {animalList[i].Key} — {animalList[i].Value}$");
                                    Console.ResetColor();
                                }
                            }

                            Console.Write("Выберите номер животного (или 0 для выхода): ");
                            if (int.TryParse(Console.ReadLine(), out int choice))
                            {
                                if (choice == 0)
                                    break;

                                if (choice >= 1 && choice <= animalList.Count)
                                {
                                    var selected = animalList[choice - 1];
                                    if (wallet > selected.Value)
                                    {
                                        animalInventory.Add(selected); // добавляю выбранное животное в список
                                        wallet -= selected.Value;
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        Console.WriteLine($"Вы добавили {selected.Key} в инвентарь.");
                                        Console.ResetColor();
                                        Console.WriteLine($"Баланс: - {selected.Value}$");
                                    }
                                    else
                                    {
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("Денег нет но вы держитесь");
                                        Console.ResetColor();
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Неверный выбор.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Введите число.");
                            }

                            break;
                        }

                        Console.Write("Нажмите любую клавишу для выхода в Меню");
                        Console.ReadKey();
                        buying = false;
                        break;
                    }
                
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                
                while (observing)
                {
                    Console.WriteLine("Текущие животные:");

                    foreach (var item in animalInventory)
                    {
                        Console.WriteLine($"Животное: {item.Key}");
                    }
                    
                    Console.WriteLine();

                    Console.WriteLine($"Доступные средства: {wallet}$");
                    Console.Write("Нажмите любую клавишу для продолжения");
                    Console.ReadKey();
                    break;
                }

                
                Console.Clear();
                Console.SetCursorPosition(0, 0);

                while (openZoo)
                {
                    Console.Write("Нажмите любую клавишу для открытия зоопарка");
                    Console.ReadKey();
                    Console.Clear();
                    WorkDay newDay = new WorkDay();
                    wallet = newDay.WorkDayProcess(wallet); // процесс запущен

                    Console.WriteLine($"Затраты: {newDay.ZooNeeds}");
                    Console.WriteLine($"Посетителей сегодня: {newDay.PeopleInZoo}, Прибыль: {newDay.Income}");
                    
                    WorkDay calculateSumFromAnimal = new WorkDay();
                    newDay.Summary = calculateSumFromAnimal.SummaryFromAnimalsInInventory(animalInventory);
                    Console.WriteLine($"Прибыль от животных сегодня: {newDay.Summary}");
                    
                    int summary = newDay.Income + newDay.Summary - newDay.ZooNeeds;
                    Console.WriteLine($"Итого: {summary}");

                    Console.WriteLine();
                    Console.Write("Нажмите любую клавишу для продолжения");
                    Console.ReadKey();
                    break;
                }
                
                Console.Clear();
                Console.SetCursorPosition(0, 0);

                while (menu)
                {
                    WorkDay newDayInfo = new WorkDay();
                    newDayInfo.ShowInfoAboutWorkDay();
                    Console.Write("Нажмите любую клавишу для выхода в меню");
                    Console.ReadKey();
                    break;
                }
                
                Console.Clear();
                Console.SetCursorPosition(0, 0);
            }
        }
    }

    class WorkDay
    {
        public int ZooNeeds { get; set; } = 2000; // деньги которые зоопарк будет тратить каждый день
        public int Income { get; set; } = 20; // деньги которые зоопарк получает от посетителей
        public int Summary { get; set; } // деньги которые зоопарк получает за животных
        public int PeopleInZoo { get; set; } // людишек в зоопарке

        public void ShowInfoAboutWorkDay()
        {
            Console.WriteLine($"Технические затраты: {ZooNeeds}");
            Console.WriteLine($"Доход от посетителей: {Income}");
            Console.WriteLine("Прибыль за животных: ");
            Console.WriteLine("1 уровень животного - 65");
            Console.WriteLine("2 уровень животного - 135");
            Console.WriteLine("3 уровень животного - 200");
            Console.WriteLine("4 уровень животного - 350");
            Console.WriteLine("5 уровень животного - 750");
        }

        public int WorkDayProcess(int wallet)
        {
            var random = new Random();
            int numberOfPeople = random.Next(0, 101);
            
            PeopleInZoo = numberOfPeople;
            Income = numberOfPeople * 20;
            
            

            wallet += Income; // добавляем доход
            wallet += Summary; // добавляем прибыль от животных
            wallet -= ZooNeeds; // вычитаем расходы

            return wallet; 
        }
        
        public int SummaryFromAnimalsInInventory(List<KeyValuePair<string, int>> animalInventory)
        {
            int sum = 0;
    
            foreach (var actualAnimal in animalInventory)
            {
                if (actualAnimal.Key is "Frog" or "Rabbit" or "Jerboa" or "Lemur" or "Penguin")
                {
                    sum += 65;
                }
                else if (actualAnimal.Key is "Lizard" or "Goat" or "Vulture" or "Macaque" or "White fox")
                {
                    sum += 135;
                }
                else if (actualAnimal.Key is "Iguana" or "Cow" or "Zebra" or "Chimpanzee" or "Seal")
                {
                    sum += 200;
                }
                else if (actualAnimal.Key is "Turtle" or "Mule" or "Lion" or "Gorilla" or "Polar bear")
                {
                    sum += 350;
                }
                else if (actualAnimal.Key is "Monitor lizard" or "Horse" or "Elephant" or "Orangutan" or "Orca")
                {
                    sum += 750;
                }
            }

            Summary = sum;
            return Summary;
        }
    }
    

    