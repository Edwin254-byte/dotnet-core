using GameStore.Api.Models;

namespace GameStore.Api.Dtos;

public record GameDetailsDto(
    int Id,
    string Name,
    int GenreId,
    decimal Price,
    DateOnly ReleaseDate
);

// utility method to convert a game instance to a dto
static public class DtoUtils
{
    static public GameDetailsDto GameToDto(Game game)
    {
        return new GameDetailsDto(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
        );
    }
}