#nullable enable

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using RTS;
using RTS.Game.Frontend.Registries;

public class GameScene(ContentManager content, TextureManager textureManager) : Scene(content)
{
    ClientLevel clientLevel = new();
    ServerLevel serverLevel = new("test");

    private Player player;

    public Camera Camera = new(null);
    public float CameraSpeed = 5f;
    public float CameraOffset = 10;

    private readonly TextureManager _textureManager = textureManager;

    //UI
    protected readonly UIRenderer renderer = new(textureManager);
    protected List<UIElement> Elements = [];
    private UIRouter? uiRouter;

    public const int SIDEBAR_X = 10;
    public const int SIDEBAR_WIDTH = 128;
    public SideBar SideBar = new()
    {
        CornerTexture = Identifier.fromDefaultNamespace("textures/global/ui/stretchable element/corner.png"),
        SideTexture = Identifier.fromDefaultNamespace("textures/global/ui/stretchable element/side.png"),
        CenterTexture = Identifier.fromDefaultNamespace("textures/blank.png"),
        BorderSize = 32,

        Layout = new AnchorLayout(
            new Vector2(0f, 0.1f),
            new Vector2(0f, 0.9f),
            new Vector2(SIDEBAR_X, 0),
            new Vector2(SIDEBAR_X + SIDEBAR_WIDTH, 0)
        ),
        BorderColor = Color.Blue,
        BackgroundColor = Color.Blue,
    };

    public override void Initialize(ContentManager content)
    {
        SideBar.AddTool(new StretchableElement()
        {
            CornerTexture = Identifier.fromDefaultNamespace("textures/global/ui/stretchable element/corner.png"),
            SideTexture = Identifier.fromDefaultNamespace("textures/global/ui/stretchable element/side.png"),
            CenterTexture = Identifier.fromDefaultNamespace("textures/blank.png"),
            BorderSize = 32,

            BorderColor = Color.LightBlue,
            BackgroundColor = Color.LightBlue
        });

        Elements.Add(SideBar);
        uiRouter = new UIRouter(Elements);
        player = EntityTypes.PLAYER.Create(serverLevel);
    }

    public override void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        Vector2 movementDirection = new();

        if (InputManager.Instance.MoveForward.IsDown)
            movementDirection.Y -= 1f;
        if (InputManager.Instance.MoveBackward.IsDown)
            movementDirection.Y += 1f;
        if (InputManager.Instance.MoveLeft.IsDown)
            movementDirection.X -= 1f;
        if (InputManager.Instance.MoveRight.IsDown)
            movementDirection.X += 1f;

        player.HasMovementInput = movementDirection != Vector2.Zero;
        if (movementDirection != Vector2.Zero)
        {
            movementDirection.Normalize();
            player.SetVelocity(movementDirection * CameraSpeed);
        }

        Vector2 playerCenter =
            (player.Position + player.Dimensions / 2f) * IChunk.TileSize;
        Camera.Update(gameTime, playerCenter, Main.Dimensions);

        float chunkWorldSize = IChunk.TileSize * IChunk.ChunkSize;
        float halfViewWidth = Main.Dimensions.Width / (2f * Camera.Scale);
        float halfViewHeight = Main.Dimensions.Height / (2f * Camera.Scale);
        const int chunkBuffer = 1;
        int minChunkX = (int)Math.Floor((Camera.Position.X - halfViewWidth) / chunkWorldSize) - chunkBuffer;
        int maxChunkX = (int)Math.Floor((Camera.Position.X + halfViewWidth) / chunkWorldSize) + chunkBuffer;
        int minChunkY = (int)Math.Floor((Camera.Position.Y - halfViewHeight) / chunkWorldSize) - chunkBuffer;
        int maxChunkY = (int)Math.Floor((Camera.Position.Y + halfViewHeight) / chunkWorldSize) + chunkBuffer;

        List<Point> loadPoints = [];
        for (int x = minChunkX; x <= maxChunkX; x++)
        for (int y = minChunkY; y <= maxChunkY; y++)
            loadPoints.Add(new Point(x, y));

        var serverChunks = serverLevel.GetChunks();
        var clientChunks = clientLevel.GetChunks();

        foreach (var point in new List<Point>(serverChunks.Keys))
        if (!loadPoints.Contains(point))
        {
            serverLevel.UnloadChunk(point);
            clientLevel.RemoveChunk(point);
        }
        foreach (Point point in loadPoints)
        if (!serverLevel.IsLoaded(point))
        {
            serverLevel.LoadChunk(point);
            clientLevel.SetChunk(point, serverLevel.GetChunk(point).GenerateSnapshot());
        }

        serverLevel.Tick(deltaTime);

        while (serverLevel.UpdatedEntities.Count > 0)
            clientLevel.UpdateEntityFromSnapshot(serverLevel.UpdatedEntities.Dequeue().GenerateSnapshot());

        Elements.ForEach(e => e.Arrange(Main.Dimensions.Bounds));
        Elements.ForEach(e => e.Update(gameTime));
        if (uiRouter is null)
            throw new InvalidOperationException("Initialize the game scene before updating it.");
        uiRouter.Route();
    }

    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
    {
        spriteBatch.GraphicsDevice.Clear(Color.White);

        clientLevel.BuildCache(spriteBatch, _textureManager);
        spriteBatch.Begin(SpriteSortMode.BackToFront, samplerState: SamplerState.PointClamp, transformMatrix: Camera.ScaleMatrix * Camera.TranslationMatrix);

            clientLevel.Draw(spriteBatch, _textureManager);
        spriteBatch.End();

        spriteBatch.Begin();
            Elements.ForEach(e => e.Draw(spriteBatch, renderer));
        spriteBatch.End();
    }
}