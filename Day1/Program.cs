
// var inputTestData = new List<int> {57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76};

var inputData = new List<int>();

var filePath = @"C:\Users\nbitt\Repos\AdventOfCode2026\Day1\inputData.txt";

foreach (var line in File.ReadAllLines(filePath))
{
    inputData.Add(Convert.ToInt32(line));
}

var countOfIds = inputData.GroupBy(id => id)
    .Select(g => new {Item = g.Key, Count = g.Count()})
    .OrderBy(id => id.Count)
    .Take(3)
    .ToList();

foreach (var id in countOfIds)
{
    Console.WriteLine($"ID: {id.Item}, Count: {id.Count}");
}

var result = countOfIds[0].Item * countOfIds[1].Item * countOfIds[2].Item;

Console.WriteLine($"Multiplication of the three least occuring IDs: {result}");