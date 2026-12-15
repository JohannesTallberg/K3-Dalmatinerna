namespace Resurskollen;

class Program
{
    static void Main(string[] args)
    {
        List<Equipment> equipment = new List<Equipment>
        {
            new Equipment(1, "Slalomskidor"),
            new Equipment(2, "Slalompjäxor"),
            new Equipment(3, "Slalomstavar"),
            new Equipment(4, "Slalomhjälm"),
            new Equipment(5, "Snowboard"),
            new Equipment(6, "Snowboardboots"),
            new Equipment(7, "Långfärdsskridskor"),
            new Equipment(8, "Snöskor"),
            new Equipment(9, "Längdskidor"),
            new Equipment(10, "Längdskidstavar")
        };

        
        foreach (Equipment item  in equipment)
        {
            
            Console.WriteLine("---------------------------");
            Console.WriteLine($"Titel: {item.EquipmentName}\n" +
                              $"Kategori: {item.Category}\n" +
                              $"Storlek: {item.Size}\n" +
                              $"Kort beskrivning: {item.ShortDescription}\n" +
                              $"Lång beskrivning: {item.LongDescription}\n" +
                              $"Tillgänglig: {item.IsAvalible}");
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
