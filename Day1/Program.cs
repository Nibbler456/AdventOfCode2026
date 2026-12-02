
// var inputTestData = new List<int> {57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76};

var inputData = new List<int>();

var filePath = @"C:\Users\nbitt\Repos\AdventOfCode2026\Day1\inputData.txt";

foreach (var line in File.ReadAllLines(filePath))
{
    inputData.Add(Convert.ToInt32(line));
}

var countOfIds = inputData.GroupBy(id => id)
    .Select(g => new {Item = g.Key, Count = g.Count()})
    .ToDictionary(id => id.Item, id => id.Count)
    .OrderByDescending(id => id.Value)
    .Take(3);


var keyValuePairs = countOfIds.ToList();

foreach (var id in keyValuePairs)
{
    Console.WriteLine($"{id.Key}, {id.Value}");
    
}


var result = keyValuePairs[0].Key * keyValuePairs[1].Key * keyValuePairs[2].Key;

Console.WriteLine(result);