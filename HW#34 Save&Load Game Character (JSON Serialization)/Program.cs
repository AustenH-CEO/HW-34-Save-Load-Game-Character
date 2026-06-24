// This program will demostrate how to save characters to a file and retrieve that file.
// Austen Hernandez
// 6.23.26
using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
public class Program
{
    public static void Main()
    {
        List<GameCharacter> list = new List<GameCharacter>();
        GameCharacter character1 = new GameCharacter("Greg", "Mage", 3, 50, 150);
        GameCharacter character2 = new GameCharacter("Joe", "Warrior", 5, 70, 50);
        GameCharacter character3 = new GameCharacter("Jorge", "Paladin", 7, 100, 250);
        list.Add(character1);
        list.Add(character2);
        list.Add(character3);

        //Create json file and serialize the object
        string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine("Saving...");

        //Create a place to store the path to the save folder and write to that folder
        string path = @"C:\Users\MRHOM\source\repos\HW#34 Save&Load Game Character (JSON Serialization)\HW#34 Save&Load Game Character (JSON Serialization)\SaveFile.json";
        /*File.WriteAllText(path, json);*/

        // Create a place to store the info read from the file and create an object to DeSerialize the data into
        string jsonText = File.ReadAllText(path);
        List<GameCharacter> loadCharacters = JsonSerializer.Deserialize<List<GameCharacter>>(jsonText);

        //Output DeSerialized list
        Console.WriteLine("Loading Character...");
        foreach(var character in loadCharacters)
        {
            character.DisplayCharacter();
        }

    }
}
public class GameCharacter
{
    public string Name { get; set; }
    public string ClassType { get; set; }
    public int Level { get; set; }
    public int Health { get; set; }
    public int Mana { get; set; }
    public GameCharacter(string name, string classType, int level, int health, int mana)
    {
        this.Name = name;
        this.ClassType = classType;
        this.Level = level;
        this.Health = health;
        this.Mana = mana;
    }

    public void DisplayCharacter()
    {
        Console.WriteLine("Name: " + this.Name);
        Console.WriteLine("Class: " + this.ClassType);
        Console.WriteLine("Level: " + this.Level);
        Console.WriteLine("Health: " + this.Health);
        Console.WriteLine("Mana: " + this.Mana);
        Console.WriteLine("-----------");
    }
}