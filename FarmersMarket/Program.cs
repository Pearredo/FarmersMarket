using System;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace FarmersMarket
{
    class FarmersMarket
    {

        // Main method


        //Creates Produce for the market
        public static Produce createProduce()
        {
            Console.WriteLine("What is the name of your produce? ");
            string inputName = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("Enter 'v' if this is a vegetable and 'f' if it is a fruit.");
                string inputType = Console.ReadLine();

                if (inputType == "v" || inputType=="f")
                {
                    Produce produce = new Produce(inputType, inputName);
                    Console.WriteLine("You created the " + produce.type.ToString() + " " + produce.name);
                    return produce;
                }
                else { continue; }
            }
        }

        //Creates a Farmer for the market
        public static Farmer createFarmer()
        {
            Console.WriteLine("What is the name of the farmer who will own a new stall?");

            string inputName = Console.ReadLine();

            Farmer farmer = new Farmer(inputName);

            Console.WriteLine("You created the farmer named "+farmer.name);

            return farmer;
        }

        //Creates a Stall for the market
        public static Stall createStall(Farmer f)
        {
            Stall stall = new Stall(f);
            return stall;
        }

        //Adds stock to a stall's produce
        public static void addStock(Stall stall, Produce p)
        {
            // Check if the produce list is null and initialize it if it is
            if (stall.ProduceList == null)
            {
                stall.ProduceList = new List<Produce>();
            }

            //Adds the produce to the stall's produce list if it doesn't already exist
            stall.ProduceList.Add(p);

            //Runs the update stock menu
            while (true)
            {
                Console.Clear();
                Console.WriteLine("How many would you like to add?");
                string s = Console.ReadLine();
                int i;
                try
                {
                    i = Int32.Parse(s);
                    p.updateStock(i);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Please input a number.");
                    continue;
                }
                break;
            }
            
        }

        //Initializes the files for the market
        public static void startupFiles()
        {
            //Checks if the Produce.json and Stalls.json files exist, if not, creates them
            if (!File.Exists("Produce.json"))
            {
                //creates a list of produce to get the market started
                List<Produce> produceList = new List<Produce>
                {
                    new Produce("v", "Carrot"),
                    new Produce("f", "Apple"),
                    new Produce("v", "Cabbage"),
                    new Produce("f", "Cherry"),
                    new Produce("v", "Turnip")

                };
                
                string produceJsonString = JsonSerializer.Serialize<List<Produce>>(produceList, new JsonSerializerOptions { WriteIndented=true});
                Console.WriteLine(produceJsonString);
                File.WriteAllText("Produce.json", produceJsonString);
            }
            else
            {
                Console.WriteLine("Produce.json exists");
            }

            //Checks if the Stalls.json file exists, if not, creates it
            if (!File.Exists("Stalls.json"))
            {
                
                List<Stall> stallList = new List<Stall>{
                    new Stall(new Farmer("James")),
                    new Stall(new Farmer("Jenny")),
                    new Stall(new Farmer("Jack")),
                    new Stall(new Farmer("Josephine")),
                    new Stall(new Farmer("John"))
                };
               

                string stallJsonString = JsonSerializer.Serialize<List<Stall>>(stallList, new JsonSerializerOptions { WriteIndented=true});
                File.WriteAllText("Stalls.json", stallJsonString);
            }
            else
            {
                Console.WriteLine("Stalls.json exists");
            }
        }

        //Displays the produce menu and allows the user to create new produce
        static void produceMenu()
        {
            //Variable declaration
            int i;
            bool exitBool = false;
            string fileName = "Produce.json";
            string jsonString = File.ReadAllText(fileName);

            List<Produce>? produceList = JsonSerializer.Deserialize<List<Produce>>(jsonString);

            //Menu loop
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Here is the list of produce.");

                //Sorts the produce by produce type and displays them
                produceList.Sort((x, y) => x.type.CompareTo(y.type));
                foreach (Produce p in produceList) {
                    Console.WriteLine("Produce Type:\t"+p.type+"\tName:\t"+p.name);
                }


                //Displays options
                Console.WriteLine("\n1. Create Produce\n2. Return");
                string s = Console.ReadLine();

                try
                {
                    i = Int32.Parse(s);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Please input a number.");
                    continue;
                }

                switch (i)
                {
                    case 1:
                        //Creates a new produce
                        Produce newProduce = createProduce();
                        produceList.Add(newProduce);
                        string tempJsonString = JsonSerializer.Serialize(produceList);
                        File.WriteAllText (fileName, tempJsonString);
                        break;
                    case 2:
                        //Returns to the main menu
                        exitBool = true;
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("Please input a valid number.\n");
                        break;
                }
                if (exitBool) { break; }
            }
        }

        //Adds produce to a stall
        static void addProduceToStall()
        {
            //Variable declaration
            string stallFileName = "Stalls.json";
            string produceFileName = "Produce.json";
            string stallJsonString = File.ReadAllText(stallFileName);
            string produceJsonString = File.ReadAllText(produceFileName);

            //Deserializes the JSON strings into lists of stalls and produce
            List<Stall>? stallList = JsonSerializer.Deserialize<List<Stall>>(stallJsonString);
            List<Produce>? produceList = JsonSerializer.Deserialize<List<Produce>>(produceJsonString);

            int i;
            bool exitBool = false;

            //runs the add produce to stall menu
            while (true)
            {
                if (exitBool)
                {
                    break;
                }

                Console.Clear();
                Console.WriteLine("Here is the list of Farmers:");

                //displays the list of farmers and their stalls
                foreach (Stall s in stallList)
                {
                    Console.WriteLine(stallList.IndexOf(s) + ". \t" + s.Farmer.name);
                }
                Console.WriteLine(stallList.Count + ". \tExit");
                
                Console.WriteLine("\nWhich farmer's stall would you like to add produce to? (Input the number next to their name)");
                string o = Console.ReadLine();
                try
                {
                    i = Int32.Parse(o);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Please input a number.");
                    continue;
                }

                //Checks if input is valid or exit
                if (!stallList[i].StallStatus)
                {
                    Console.WriteLine("Please put the number of a farmer who qualifies.");
                    continue;
                }
                else if (i < 0 || i > stallList.Count)
                {
                    Console.WriteLine("Please input a valid number.");
                    continue;
                }
                else if (i == stallList.Count)
                {
                    exitBool = true;
                    Console.Clear();
                    continue;
                }

                Stall selectedStall = stallList[i];

                //Displays the produce in the selected stall
                foreach (Produce p in produceList)
                {
                    Console.WriteLine(produceList.IndexOf(p) + ". \t" + p.type + "\t" + p.name);
                }
                Console.WriteLine(produceList.Count + ". \tExit");

                Console.WriteLine("\nWhich produce would you like to add to " + selectedStall.Farmer.name + "'s stall? (Input the number next to the produce name)");

                string a = Console.ReadLine();

                int j;
                
                try
                {
                    j = Int32.Parse(a);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Please input a number.");
                    continue;
                }

                //Checks if input is valid or exit
                if (j < 0 || j > produceList.Count)
                {
                    Console.WriteLine("Please input a valid number.");
                    continue;
                }
                else if(j == produceList.Count)
                {
                    exitBool = true;
                    Console.Clear();
                    continue;
                }

                //Selects the produce and adds it to the stall
                Produce selectedProduce = produceList[j];
                addStock(selectedStall, selectedProduce);
                selectedStall.updateStallStatus();

                //Serializes the stall list and writes it to the file
                string tempStallJsonString = JsonSerializer.Serialize(stallList, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(stallFileName, tempStallJsonString);                
            }
        }

        static void stallsMenu()
        {
            //Variable declaration
            int i;
            bool exitBool = false;
            string fileName = "Stalls.json";
            string jsonString = File.ReadAllText(fileName);
            Console.WriteLine(jsonString);
            List<Stall>? stallList = JsonSerializer.Deserialize<List<Stall>>(jsonString);

            //Menu loop
            while (true)
            {
                //display stalls
                Console.Clear();
                Console.WriteLine("Here is the list of stalls. (Complete Stalls have 5 or more items to sell)");
                foreach (Stall s in stallList)
                {
                    Console.Write("Name:\t"+s.Farmer.name +"\tStall Status:\t");
                    if (s.StallStatus)
                    {
                        Console.Write("Complete\n");
                    }
                    else
                    {
                        Console.Write("Incomplete\n");
                    }
                }

                //Display options
                Console.WriteLine("\n1. Create Stall\n2. Add Produce to Stalls\n3. Update Stock\n4. Return");
                string o = Console.ReadLine();

                try 
                {                     
                    i = Int32.Parse(o);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Please input a number.");
                    continue;
                }

                switch (i)
                {
                    case 1:
                        //Creates a new stall
                        Farmer f = createFarmer();
                        Stall newStall = createStall(f);
                        stallList.Add(newStall);
                        string tempJsonString = JsonSerializer.Serialize(stallList);
                        File.WriteAllText(fileName, tempJsonString);
                        break;
                    case 2:
                        //Adds a produce to a stall
                        addProduceToStall();
                        break;
                    case 3:
                        //Updates the stock of a produce in a stall
                        Console.Clear();
                        Console.WriteLine("Here is the list of stalls. (You can only update the stock of completed stalls [which must contain 5 or more items they can sell])");

                        //Sorts the stall by their status
                        stallList.Sort((x, y) => x.StallStatus.CompareTo(y.StallStatus));

                        foreach (Stall s in stallList)
                        {
                            s.updateStallStatus();
                            if (s.StallStatus)
                            {
                                Console.WriteLine(stallList.IndexOf(s)+".\t" + s.Farmer.name);
                            }
                            else
                            {
                                continue;
                            }
                        }

                        //Displays exit option
                        Console.WriteLine(stallList.Count + ".\tExit");

                        Console.WriteLine("\nWhich stall would you like to update the stock of? (Input the number next to their name)");

                        string o2 = Console.ReadLine();
                        int j;

                        try
                        {
                            j = Int32.Parse(o2);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Console.WriteLine("Please input a number.");
                            continue;
                        }   

                        //Checks if input is valid or exit
                        if (j < 0 || j > stallList.Count)
                        {
                            Console.Write("Please input a valid number.");

                            continue;
                        }
                        else if (!stallList[j].StallStatus)
                        {
                            Console.WriteLine("Please put the number of a farmer who qualifies.");
                            continue;
                        }
                        else if (j == stallList.Count)
                        {
                            exitBool = true;
                            Console.Clear();
                            continue;
                        }

                        //Selects the stall and displays the produce
                        Stall selectedStall = stallList[j];
                        Console.Clear();
                        Console.WriteLine("Here is the list of produce in " + selectedStall.Farmer.name + "'s stall.");
                        foreach (Produce p in selectedStall.ProduceList)
                        {
                            Console.WriteLine(selectedStall.ProduceList.IndexOf(p)+".\tProduce Type:\t" + p.type + "\tName:\t" + p.name + "\tStock:\t" + p.stock);
                        }
                        Console.WriteLine(selectedStall.ProduceList.Count + ".\tExit");


                        Console.WriteLine("\nWhich produce would you like to update the stock of? (Input the number next to the produce name)");
                        string u = Console.ReadLine();
                        int k;
                        try
                        {
                            k = Int32.Parse(u);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Console.WriteLine("Please input a number.");
                            continue;
                        }

                        //Checks if input is valid or exit
                        if (k < 0 || k > selectedStall.ProduceList.Count)
                        {
                            Console.WriteLine("Please input a valid number.");
                            continue;
                        }
                        else if(k == selectedStall.ProduceList.Count)
                        {
                            exitBool = true;
                            continue;
                        }

                        //Selects the produce and updates the stock
                        Produce selectedProduce = selectedStall.ProduceList[k];
                        Console.Clear();
                        Console.WriteLine("How many would you like to add to the stock of " + selectedProduce.name + "?");
                        string s2 = Console.ReadLine();
                        int l;
                        try
                        {
                            l = Int32.Parse(s2);
                            selectedProduce.updateStock(l);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Console.WriteLine("Please input a number.");
                            continue;
                        }
                        selectedStall.updateStallStatus();
                        string tempStallJsonString = JsonSerializer.Serialize(stallList, new JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(fileName, tempStallJsonString);
                        break;
                    case 4:
                        //Returns to the main menu
                        exitBool = true;
                        break;
                    default:
                        //Handles invalid input
                        Console.Clear();
                        Console.WriteLine("Please input a valid number.\n");
                        break;
                }

                if (exitBool)
                {
                    //exits loop
                    break;
                }
            }
        }

        static void sellMenu()
        {
            Console.WriteLine("Welcome to the Farmer's Market!");
            bool exitBool = false;
            int i;

            string stallFileName = "Stalls.json";
            string produceFileName = "Produce.json";
            

            while (true)
            {
                Console.WriteLine("1. Purchase item by Farmer\n2. Purchase item by Produce Type\n3. Exit");

                if(exitBool)
                {
                    //returns to main menu
                    break;
                }

                string s = Console.ReadLine();
                try
                {
                    i = Int32.Parse(s);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Please input a number.");
                    continue;
                }

                switch (i)
                {
                    case 1:
                        //Purchases item by Farmer
                        //Display the list of farmers
                        Console.Clear();
                        string stallJsonString = File.ReadAllText(stallFileName);
                        List<Stall>? stallList = JsonSerializer.Deserialize<List<Stall>>(stallJsonString);
                        Console.WriteLine("Here is the list of valid Farmers:");

                        stallList.Sort((x, y) => x.StallStatus.CompareTo(y.StallStatus));
                        foreach (Stall ss in stallList)
                        {
                            if(ss.StallStatus)
                            {
                                Console.WriteLine(stallList.IndexOf(ss) + ". \t" + ss.Farmer.name);
                            }
                        }

                        //adds exit option
                        Console.WriteLine(stallList.Count + ". \tExit");


                        Console.WriteLine("\nWhich farmer's produce would you like to purchase? (Input the number next to their name)");
                        string o = Console.ReadLine();
                        int j;
                        try
                        {
                            j = Int32.Parse(o);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Console.WriteLine("Please input a number.");
                            continue;
                        }

                        //checks if input is valid or exit
                        if(!stallList[j].StallStatus)
                        {
                            Console.WriteLine("Please put the number of a farmer who qualifies.");
                            continue;
                        }
                        else if (j < 0 || j > stallList.Count)
                        {
                            Console.WriteLine("Please input a valid number.");
                            continue;
                        }
                        else if (j == stallList.Count)
                        {
                            exitBool = true;
                            continue;
                        }

                        //Selects the stall and displays the produce
                        Stall selectedStall = stallList[j];
                        Console.Clear();
                        Console.WriteLine("Here is the list of produce in " + selectedStall.Farmer.name + "'s stall.");
                        foreach (Produce p in selectedStall.ProduceList)
                        {
                            Console.WriteLine(selectedStall.ProduceList.IndexOf(p) + ". \tProduce Type:\t" + p.type + "\tName:\t" + p.name + "\tStock:\t" + p.stock);
                        }

                        Console.WriteLine(selectedStall.ProduceList.Count + ". \tExit");
                        Console.WriteLine("\nWhich produce would you like to purchase? (Input the number next to the produce name)");

                        string o2 = Console.ReadLine();
                        int k;
                        
                        try
                        {
                            k = Int32.Parse(o2);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Console.WriteLine("Please input a number.");
                            continue;
                        }

                        //Checks if input is valid or exit
                        if (k < 0 || k > selectedStall.ProduceList.Count)
                        {
                            Console.WriteLine("Please input a valid number.");
                            continue;
                        }
                        else if (k == selectedStall.ProduceList.Count)
                        {
                            exitBool = true;
                            continue;
                        }

                        //Selects the produce and updates the stock
                        Produce selectedProduce = selectedStall.ProduceList[k];
                        Console.Clear();
                        Console.WriteLine("How many would you like to purchase of " + selectedProduce.name + "? (Current stock: " + selectedProduce.stock + ")");
                        string s2 = Console.ReadLine();
                        int l;
                        try
                        {
                            l = Int32.Parse(s2);
                            if (l > selectedProduce.stock)
                            {
                                Console.WriteLine("You cannot purchase more than the current stock.");
                                continue;
                            }
                            selectedProduce.updateStock(-l);
                            Console.WriteLine("You purchased " + l + " of " + selectedProduce.name + ".");
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Console.WriteLine("Please input a number.");
                            continue;
                        }

                        //Update the stall status and save the changes
                        selectedStall.updateStallStatus();
                        string tempStallJsonString = JsonSerializer.Serialize(stallList, new JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(stallFileName, tempStallJsonString);
                        break;

                    case 2:
                        //Purchases item by Produce Type

                        //Display the list of produce
                        Console.Clear();
                        string produceJsonString = File.ReadAllText(produceFileName);
                        List<Produce>? produceList = JsonSerializer.Deserialize<List<Produce>>(produceJsonString);
                        Console.WriteLine("Here is the list of produce:");
                        foreach (Produce p in produceList)
                        {
                            Console.WriteLine(produceList.IndexOf(p) + ". \tProduce Type:\t" + p.type + "\tName:\t" + p.name);
                        }
                        

                        //adds exit option
                        Console.WriteLine(produceList.Count + ". \tExit");

                        Console.WriteLine("\nWhich produce would you like to purchase? (Input the number next to the produce name)");
                        string o3 = Console.ReadLine();
                        int m;
                        try
                        {
                            m = Int32.Parse(o3);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Console.WriteLine("Please input a number.");
                            continue;
                        }

                        //Checks if input is valid or exit
                        if(m < 0 || m > produceList.Count)
                        {
                            Console.WriteLine("Please input a valid number.");
                            continue;
                        }
                        else if (m == produceList.Count)
                        {
                            exitBool = true;
                            continue;
                        }

                        //Checks which valid farmer has the produce
                        Produce selectedProduce2 = produceList[m];
                        Console.Clear();
                        Console.WriteLine("Here is the list of valid farmers who have " + selectedProduce2.name + ":");
                        
                        string stallJsonString2 = File.ReadAllText(stallFileName);
                        List<Stall>? stallList2 = JsonSerializer.Deserialize<List<Stall>>(stallJsonString2);
                        Dictionary<Stall, int> hasDesiredProduce = new Dictionary<Stall, int>();

                        foreach (Stall s3 in stallList2)
                        {
                            if (s3.ProduceList != null&&s3.StallStatus)
                            {
                                foreach (Produce p2 in s3.ProduceList)
                                {
                                    if (p2.name == selectedProduce2.name && p2.type == selectedProduce2.type)
                                    {
                                        Console.WriteLine(stallList2.IndexOf(s3) + ". \t" + s3.Farmer.name);
                                        hasDesiredProduce.Add(s3, stallList2.IndexOf(s3));
                                        break;
                                    }
                                }
                            }
                        }

                        //adds exit option
                        Console.WriteLine(stallList2.Count + ". \tExit");

                        Console.WriteLine("\nWhich farmer would you like to purchase? (Input the number next to their name)");
                        string o4 = Console.ReadLine();
                        int n;
                        
                        try
                        {
                            n = Int32.Parse(o4);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Console.WriteLine("Please input a number.");
                            continue;
                        }

                        //Checks if input is valid or exit
                        if (!stallList2[n].StallStatus)
                        {
                            Console.WriteLine("Please put the number of a farmer who qualifies.");
                            continue;
                        }
                        else if (n < 0 || n > stallList2.Count)
                        {
                            
                            Console.WriteLine("Please input a valid number.");
                            continue;
                        }
                        else if (n == stallList2.Count)
                        {
                            exitBool = true;
                            continue;
                        }

                        //Selects the stall and purchase the selected produce
                        Stall selectedStall2 = stallList2[n];
                        Console.Clear();
                        Console.WriteLine("How many would you like to purchase of " + selectedStall2.ProduceList[hasDesiredProduce[selectedStall2]].name + "? (Current stock: " + selectedStall2.ProduceList[hasDesiredProduce[selectedStall2]].stock + ")");
                        string s4 = Console.ReadLine();
                        int o5;
                        try
                        {
                            o5 = Int32.Parse(s4);
                            if (o5 > selectedStall2.ProduceList[hasDesiredProduce[selectedStall2]].stock)
                            {
                                Console.WriteLine("You cannot purchase more than the current stock.");
                                continue;
                            }
                            selectedStall2.ProduceList[hasDesiredProduce[selectedStall2]].updateStock(-o5);
                            Console.WriteLine("You purchased " + o5 + " of " + selectedStall2.ProduceList[hasDesiredProduce[selectedStall2]].name + ".");
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e.Message);
                            Console.WriteLine("Please input a number.");
                            continue;
                        }

                        //Update the stall status and save the changes
                        selectedStall2.updateStallStatus();
                        string tempStallJsonString2 = JsonSerializer.Serialize(stallList2, new JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(stallFileName, tempStallJsonString2);
                        
                        Console.Clear();
                        break;

                    case 3:
                        //Exits the sell menu
                        exitBool = true;
                        Console.Clear();
                        break;
                    default:
                        //Handles invalid input
                        Console.Clear();
                        Console.WriteLine("Please input a valid number.\n");
                        break;
                }
            }
        }

        //runs the main menu of the program
        public static void mainMenu()
        {
            //Displays the welcome message and options
            Console.WriteLine("Welcome to the Farmer's Market. What would you like to do?");
            bool exitBool = false;
            int i;
            while (true)
            {
                
                Console.WriteLine("1. Purchase items.\n2. Create/Edit Stalls\n3. Create/Edit Produce.\n4. Exit\n");
                string s = Console.ReadLine();
                try
                {
                    i = Int32.Parse(s);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Please input a number.");
                    continue;
                }

                switch (i)
                {
                    case 1:
                        sellMenu();
                        Console.Clear();
                        break;
                    case 2:
                        stallsMenu();
                        Console.Clear();
                        break;
                    case 3:
                        produceMenu();
                        Console.Clear();
                        break;
                    case 4:
                        exitBool = true;
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("Please input a valid number.\n");
                        break;
                }

                if (exitBool)
                {
                    break;
                }
            }
        }

        //Initializes the program and checks if the necessary files exist
        public static void Main(string[] args)
        {
            startupFiles();
            Console.Clear();
            mainMenu();
        }
    }
}