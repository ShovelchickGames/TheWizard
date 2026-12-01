using ShovelchickGames.Startup;
using TheWizard.Data;
using Xunit;

namespace TheWizard.Tests;

/// <summary>Checks that the shipped AppData files load.</summary>
public class GameDataTests
{
    private static readonly string Root = Path.Combine(AppContext.BaseDirectory, "AppData");

    /// <summary>Every settings file loads, and the images and sounds they name are there.</summary>
    [Fact]
    public void ShippedFilesLoadAndTheirAssetsExist()
    {
        using var data = new GameData(Root);

        data.Load<GameSettings>("Game.json");
        data.Load<InputSettings>("Input.json");
        StudioIntroSettings intro = data.Load<StudioIntroSettings>("SGIntro/SGIntro.json");
        TitleSettings title = data.Load<TitleSettings>("TitleScreen/TitleScreen.json");
        BoardSettings board = data.Load<BoardSettings>("GameBoard/GameBoard.json");
        FontFile font = data.Load<FontFile>(board.Font);
        MatchSettings match = data.Load<MatchSettings>("Match.json");

        string[] assets =
        [
            intro.Ident.WordmarkImage,
            title.TopWordImage,
            title.MainWordImage,
            Assert.IsType<string>(title.AppearanceSound),
            title.PlayButton.Image,
            match.Player.Portrait,
            .. match.Opponents.Select(opponent => opponent.Portrait),
            .. font.Atlases.Select(atlas => atlas.Image),
            .. data.Load<FontFile>(board.CardFont).Atlases.Select(atlas => atlas.Image),
            .. board.Style.Sleep.Pieces.Select(piece => piece.Image),
        ];
        Assert.All(assets, asset => Assert.True(File.Exists(Path.Combine(Root, asset)), asset));
    }
}
