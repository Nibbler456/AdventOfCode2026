using Day2;

// var inputTestData = "vvvvvv";
// var charsInputTestData = inputTestData.ToCharArray();
var inputData =
    "vgrgbgrrbgrobgbrvrgrbrooggrggggoggrorrgvvgrrovgvgbgbrgvbrgoroggrrrrorrrogbrogogrggbrrrovggbrrvrogvrgbboogrbbvvoorvggrbbooorbbovroobrorrgogbgggggorbogbbrbrooogbrvgvoogovvobborgvgvgovrgbvobgogrvroorbgrbgrroogorvggrogvrrvoogooggobobrrgborgvrogbgbvvrvgvoobrborrbgrbrbgvvgogoovbooororovgrrgrgbbgggroovoorrrrorvbrbrrobrggrrrbgogogggvvgrvbbrooggbbbobrroggggorovbbrgrovggogogogrbgvgbgobvrbbobgogvorvbbogorobvvovrorvororgbogorggvgborrrrrvoggoogogrvogorrggrrgbvbobgovrrbrrrbrgorbrvogovvgrgvbrbvbbbbrvoobogrbrogbgroborbrrobrgoorbrovorvobgbggbbgoborggorgorovrbobgbggogoogrborrorvrggbggobbbrbgrrggbggrrggvrbvrroovvgrrbbrrororgbbgobvogoorogvgogvgrorrogrgbrgroggovborgbrobbgogvvvbrgrrgbbrvrorrvvbrvorgbbbooroobbbooorvrgvgbggogggorgrrgrbgbbooobgbrrgrbrbbobvbobrgvroooovorvgggbgobbbbbbgorrrvvrrggvbggobroggoggrrogvoogorrgrgrbggbbggbrrobbrrbrggogorvgggvrgoggbrooggovorggoorvrgooovbggorvggrbrorbbrvoovogobgobgvbgbggrrgorrrorvogbrobogggrrgorgbrooorgrvrgrggobggrgrrbggobrrvrgbrbobbvorrbboobbrgvoogrrrrgoorgbobvbvgbrvggvoorvggvorgggvrrbgbroborgrgggoooobborggorvbgvrrvbgobogbogogrrgoggvbogrbvgvg";
var charsInputData = inputData.ToCharArray();

var currentCharacter = Colors.r;
var nextCharacter = new Colors();
var travelDistance = 0;


foreach (var c in charsInputData)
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

