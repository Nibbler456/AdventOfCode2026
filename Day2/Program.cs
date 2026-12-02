using Day2;

// var inputTestData = "roygbvroygbvroygbv".ToCharArray();

var inputData =
    "vgrgbgrrbgrobgbrvrgrbrooggrggggoggrorrgvvgrrovgvgbgbrgvbrgoroggrrrrorrrogbrogogrggbrrrovggbrrvrogvrgbboogrbbvvoorvggrbbooorbbovroobrorrgogbgggggorbogbbrbrooogbrvgvoogovvobborgvgvgovrgbvobgogrvroorbgrbgrroogorvggrogvrrvoogooggobobrrgborgvrogbgbvvrvgvoobrborrbgrbrbgvvgogoovbooororovgrrgrgbbgggroovoorrrrorvbrbrrobrggrrrbgogogggvvgrvbbrooggbbbobrroggggorovbbrgrovggogogogrbgvgbgobvrbbobgogvorvbbogorobvvovrorvororgbogorggvgborrrrrvoggoogogrvogorrggrrgbvbobgovrrbrrrbrgorbrvogovvgrgvbrbvbbbbrvoobogrbrogbgroborbrrobrgoorbrovorvobgbggbbgoborggorgorovrbobgbggogoogrborrorvrggbggobbbrbgrrggbggrrggvrbvrroovvgrrbbrrororgbbgobvogoorogvgogvgrorrogrgbrgroggovborgbrobbgogvvvbrgrrgbbrvrorrvvbrvorgbbbooroobbbooorvrgvgbggogggorgrrgrbgbbooobgbrrgrbrbbobvbobrgvroooovorvgggbgobbbbbbgorrrvvrrggvbggobroggoggrrogvoogorrgrgrbggbbggbrrobbrrbrggogorvgggvrgoggbrooggovorggoorvrgooovbggorvggrbrorbbrvoovogobgobgvbgbggrrgorrrorvogbrobogggrrgorgbrooorgrvrgrggobggrgrrbggobrrvrgbrbobbvorrbboobbrgvoogrrrrgoorgbobvbvgbrvggvoorvggvorgggvrrbgbroborgrgggoooobborggorvbgvrrvbgobogbogogrrgoggvbogrbvgvg"
        .ToCharArray();

var orderedChars = inputData
    .OrderByDescending(c => c == 'r')
    .ThenByDescending(c => c == 'v')
    .ThenByDescending(c => c == 'b')
    .ThenByDescending(c => c == 'g')
    .ThenByDescending(c => c == 'y')
    .ThenByDescending(c => c == 'o')
    .ToList();

var currentCharacter = Colors.r;
var nextCharacter = new Colors();
var travelDistance = 0;

foreach (var c in orderedChars)
{

    switch (c)
    {
        case 'r':
            nextCharacter = Colors.r;
            break;
        case 'o':
            nextCharacter = Colors.o;
            break;
        case 'y':
            nextCharacter = Colors.y;
            break;
        case 'g':
            nextCharacter = Colors.g;
            break;
        case 'b':
            nextCharacter = Colors.b;
            break;
        case 'v':
            nextCharacter = Colors.v;
            break;
    }

    if (currentCharacter == nextCharacter)
    {
        travelDistance += 6;
    }
    else if (nextCharacter > currentCharacter)
    {
        travelDistance += nextCharacter - currentCharacter;
        currentCharacter = nextCharacter;
    }
    else
    {
        travelDistance += nextCharacter - currentCharacter + 6;
        currentCharacter = nextCharacter;
    }
}

Console.WriteLine($"Total travel distance: {travelDistance}");
