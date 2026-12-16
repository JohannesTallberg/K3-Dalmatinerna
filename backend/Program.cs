namespace Resurskollen;

class Program
{
    static void Main(string[] args)
    {
        List<Equipment> equipment = new List<Equipment>
        {
            new Equipment(1, "Slalomskidor", category: "Skidor"),
            new Equipment(2, "Slalompjäxor", category: "Skidor"),
            new Equipment(3, "Slalomstavar", category: "Skidor"),
            new Equipment(4, "Slalomhjälm", category: "Skidor"),
            new Equipment(5, "Snowboard", category: "Snowboard"),
            new Equipment(6, "Snowboardboots", category: "Snowboard"),
            new Equipment(7, "Långfärdsskridskor", category: "Skridskor"),
            new Equipment(8, "Snöskor", category: "Vinterutrustning"),
            new Equipment(9, "Längdskidor", category: "Skidor"),
            new Equipment(10, "Längdskidstavar", category: "Skidor")
        };

        
        //foreach (Equipment item  in equipment)
        //{
            
        //    Console.WriteLine("---------------------------");
        //    Console.WriteLine($"Titel: {item.EquipmentName}\n" +
        //                      $"Kategori: {item.Category}\n" +
        //                      $"Storlek: {item.Size}\n" +
        //                      $"Kort beskrivning: {item.ShortDescription}\n" +
        //                      $"Lång beskrivning: {item.LongDescription}\n" +
        //                      $"Tillgänglig: {item.IsAvalible}");
        //}

        // LINQ - search equipment by category
        Console.WriteLine("\n--- Sök utrustning efter kategori ---");

        string searchCategory = "Skidor";

        var searchResults = equipment
        .Where(item => item.Category == searchCategory)
        .OrderBy(item => item.EquipmentName)
        .Select(item => $"---------------------------\n" +
                        $"Titel: {item.EquipmentName}\n" +
                        $"Kategori: {item.Category}\n" +
                        $"Kort beskrivning: {item.ShortDescription}\n")
        .ToList();

        if (searchResults.Count > 0)
        {
            foreach (string item in searchResults)
            {
                Console.WriteLine(item);
            }
        }
        else
        {
            Console.WriteLine("Ingen utrustning hittades");
        }

        // LINQ - Group equipment by category
        Console.WriteLine("\n--- Antal utrustningsföremål per kategori ---");

		var categorySummary = equipment
		   .GroupBy(item => item.Category)
		   .Select(group => new
		   {
			   Category = group.Key,
			   Count = group.Count()
		   });

		foreach (var category in categorySummary)
		{
			Console.WriteLine(
				$"{category.Category}: {category.Count} föremål");
		}


        // Dictonary - Search equipment via Id
        Dictionary<int, Equipment> equipmentById = new Dictionary<int, Equipment>();

        foreach (Equipment item in equipment)
        {
            equipmentById.Add(item.EquipmentId, item);
        }

        Console.WriteLine("\n--- Sök utrustning ---");

        int searchId = 5;

        if (equipmentById.TryGetValue(searchId, out Equipment? foundEquipment))
        {
            Console.WriteLine($"Hittade: {foundEquipment.EquipmentName}");
        }
        else
        {
            Console.WriteLine("Utrustningen kunde inte hittas");
        }

        // HashSet: Collect categories
        HashSet<string> categories = new HashSet<string>();

        foreach (Equipment item in equipment)
        {
            categories.Add(item.Category);
        }

        Console.WriteLine("\n--- Kategorier ---");

        foreach (string category in categories)
        {
            Console.WriteLine(category);
        }

        Console.WriteLine($"Antal kategorier: {categories.Count}");
      
    }
}
