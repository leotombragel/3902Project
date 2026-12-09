using CSE3902Project.Game.Audio;
using CSE3902Project.Game.Graphics;
using CSE3902Project.Game.Menu;
using CSE3902Project.Game.State;
using CSE3902Project.Game.Tiles;
using Gum;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CSE3902Project;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private StateManager _stateManager;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        //_graphics.PreferredBackBufferWidth = 1000;   change window size here
        //_graphics.PreferredBackBufferHeight = 750;
    }

    protected override void Initialize()
    {
        GumService.Default.Initialize(this);
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        SpriteFactory.Instance.LoadAllAssets(Content);
        TileSpriteFactory.Instance.LoadAllAssets(Content);
        ItemSpriteFactory.Instance.LoadAllAssets(Content);
        BackgroundSpriteFactory.Instance.LoadAllAssets(Content);
        HudSpriteFactory.Instance.LoadAllAssets(Content, GraphicsDevice);
        TextCreator.Initialize(Content);
        MusicFactory.Instance.LoadAllMusic(Content);
        SoundEffectFactory.Instance.LoadAllContent(Content);

        _stateManager = new StateManager();
        var gameplayState = new GameplayState(GraphicsDevice, _stateManager, this, StageInfo.Stage11);
        _stateManager.Push(gameplayState);
        gameplayState.ShowTitleScreen();
    }

    protected override void Update(GameTime gameTime)
    {
        MenuInput.Update();
        _stateManager.Update(gameTime);
        GumService.Default.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Gray);

        _stateManager.Draw(gameTime, _spriteBatch);
        GumService.Default.Draw();

        base.Draw(gameTime);
    }
}
