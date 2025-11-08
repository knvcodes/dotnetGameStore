using GameStoreApi.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string GetGameRoute = "GetGameRoute";

List<GameDto> games =
[
    new(1, "Street Fighter", "Fighting", 19.99M, new DateOnly(1992, 7, 15)),
    new(2, "Street Fighter 2", "Arcade", 29.99M, new DateOnly(1994, 8, 22)),
];

// send all gamesss
app.MapGet("games", () => games);

// send specific game
app.MapGet("games/{id}", (int id) => games.Find(game => game.Id == id)).WithName(GetGameRoute);

// create new game
app.MapPost(
    "games",
    (CreateGameDto newGame) =>
    {
        GameDto game = new(
            games.Count + 1,
            newGame.Name,
            newGame.Genre,
            newGame.Price,
            newGame.ReleaseDate
        );
        games.Add(game);

        // standard http format
        return Results.CreatedAtRoute(GetGameRoute, new { id = game.Id }, game);
    }
);

app.MapGet("/", () => "Hello World something!");

app.Run();


// notes
// dotnet run to start
// dotnet watch run to run with hot reload
// properties/launchsettings for run settings
// dtos are data transfer object which define schema for api layer
