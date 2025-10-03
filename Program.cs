const string Filepath = "..\\..\\..\\resources\\titanic.txt";

List<PassengerCategory> categories = [];

//1. feladat:
using StreamReader sr = new(Filepath);
while (!sr.EndOfStream) categories.Add(new(sr.ReadLine()!));

// 2. feladat:
Console.WriteLine($"2) count of passenger categories: {categories.Count}");


//3. feladat:
int tnoPassengers = categories.Sum(c => c.Missing + c.Surviving);
Console.WriteLine($"3) total number of passenger: {tnoPassengers} ppl");

//4. feladat:
Console.Write("4) keyword: ");
string keyword = Console.ReadLine()!;
bool isThereAnyKwCategory = categories.Any(c => c.Name.Contains(keyword));
Console.WriteLine(isThereAnyKwCategory ? "\tthere is a result" : "\tno results");

//5. feladat:
if (isThereAnyKwCategory)
{
    Console.WriteLine($"5) categories with keyword '{keyword}':");
    var filteredCategories = categories.Where(c => c.Name.Contains(keyword));
    foreach (var category in filteredCategories) Console.WriteLine($"\t{category}");
}

//6. feladat:
var manyMissingPpl = categories
    .Where(c => c.Missing > (c.Missing + c.Surviving) * .6)
    .Select(C => C.Name).Order().ToList();
Console.WriteLine("6) it these categories the rate of missing persons exceeds 60%:");
foreach (var categoryName in manyMissingPpl) Console.WriteLine($"\t{categoryName}");

//7. feladat
var mostSurvivorsCategory = categories.MaxBy(c => c.Surviving);
Console.WriteLine($"7) most survivors were in '{mostSurvivorsCategory!.Name}' category");