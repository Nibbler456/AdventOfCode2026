using System.Runtime.InteropServices.JavaScript;

var inputTestData = new List<int> {57,
    57,
    55,
    57,
    76,
    78,
    57,
    45,
    43,
    78,
    43,
    76,
    43,
    78,
    57,
    45,
    57,
    76,
    43,
    43,
    76};

var orderedInput = inputTestData.Order().ToArray();

var distinctIds = orderedInput.Distinct().ToArray();
var countOfIds = new List<List<int>>();

countOfIds.Add(new List<int>());
countOfIds.Add(new List<int>());

foreach (var distinct in distinctIds)
{
    countOfIds[0].Add(distinct);
}

for (var i = 0; i < distinctIds.Length; i++)
{
    var countOfId = orderedInput.Count(id => id == distinctIds[i]);
    countOfIds[1].Add(countOfId);
}

var orderedCountOfIds = countOfIds[1].OrderDescending().ToList();

for (var i = 0; i < countOfIds[0].Count; i++)
{
    Console.WriteLine($"{orderedCountOfIds[0][i]}, {countOfIds[1][i]}");
}