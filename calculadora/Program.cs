using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace calculadora
{
    public class Button
    {
        public string Text;
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public ButtonState PrevState;
        public ButtonState State;


        public float uiScale = 0.0f; // additive scale for the button, used for animation
        public float uiX;
        public float uiY;
        public const float AnimationSpeed = 0.1f;
        public Texture2D Texture;

        private float SecondsToDelta(float seconds, float deltaTime)
        {
            return MathF.Min(MathF.Max(deltaTime / seconds, 0.0f), 1.0f);
        }

        public Button(string text, int x, int y, int width, int height)
        {
            Text = text;
            X = x;
            Y = y;
            uiX = x;
            uiY = y;
            Width = width;
            Height = height;
            State = ButtonState.Normal;
            PrevState = ButtonState.Normal;

            Image whiteImage = GenImageColor(1, 1, Color.White);

            Texture = LoadTextureFromImage(whiteImage);

            UnloadImage(whiteImage);
        }

        public bool Update(int mouseX, int mouseY, bool isMousePressed)
        {
            Vector2 center = new Vector2(X + Width / 2, Y + Height / 2);
            PrevState = State;
            if (mouseX >= uiX + (uiX - center.X) * uiScale * 2 && mouseX <= uiX + Width + Width * uiScale * 2 &&
                mouseY >= uiY + (uiY - center.Y) * uiScale * 2 && mouseY <= uiY + Height + Height * uiScale * 2)
            {
                State = isMousePressed ? ButtonState.Pressed : ButtonState.Hovered;

                switch (State)
                {
                    case ButtonState.Pressed:
                        {
                            uiX += (X + (mouseX - (X + Width / 2)) * 0.125f - uiX) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiY += (Y + (mouseY - (Y + Height / 2)) * 0.125f - uiY) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiScale += (-0.06f - uiScale) * SecondsToDelta(AnimationSpeed * 2, GetFrameTime());
                            break;
                        }
                    case ButtonState.Hovered:
                        {
                            uiX += (X + (mouseX - (X + Width / 2)) * 0.125f - uiX) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiY += (Y + (mouseY - (Y + Height / 2)) * 0.125f - uiY) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiScale += (0.04f - uiScale) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            break;
                        }
                }

                return PrevState == ButtonState.Pressed && State == ButtonState.Hovered;
            }
            else
            {
                State = ButtonState.Normal;
                uiX += (X - uiX) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                uiY += (Y - uiY) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                uiScale += (0.0f - uiScale) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                return false;
            }
        }

        public void DrawFirst()
        {

            Vector2 pos =
                new Vector2(uiX, uiY) +
                (new Vector2(uiX, uiY) - new Vector2(X + Width / 2, Y + Height / 2))
                * uiScale * 2;

            Vector2 size =
                new Vector2(Width, Height) +
                new Vector2(Width, Height) * uiScale * 2;



            DrawTexturePro(
                Texture,
                new Rectangle(0, 0, 1, 1), // source
                new Rectangle(pos.X, pos.Y, size.X, size.Y), // destination
                Vector2.Zero,
                0f,
                Color.Orange
            );
        }

        public void DrawSecond()
        {
            Vector2 center = new Vector2(uiX + Width / 2, uiY + Height / 2);
            DrawText(Text, (int)center.X - 8, (int)center.Y - 16, 32, Color.White);
        }

        public void Dispose()
        {
            UnloadTexture(Texture);
        }
    }

    public enum ButtonState
    {
        Normal,
        Hovered,
        Pressed
    }
    class Program
    {
        static void Main(string[] args)
        {
            InitWindow(800, 600, "Calculadora");
            List<Button> buttons = new List<Button>();

            string[,] layout =
            {
                { "7", "8", "9", "/" },
                { "4", "5", "6", "*" },
                { "1", "2", "3", "-" },
                { "0", ".", "=", "+" }
            };

            int startX = 50;
            int startY = 100;

            int buttonWidth = 64;
            int buttonHeight = 64;
            int spacing = 75;

            for (int row = 0; row < layout.GetLength(0); row++)
            {
                for (int col = 0; col < layout.GetLength(1); col++)
                {
                    string text = layout[row, col];

                    buttons.Add(new Button(
                        text,
                        startX + col * spacing,
                        startY + row * spacing,
                        buttonWidth,
                        buttonHeight
                    ));
                }
            }

            Shader diffuse = LoadShader(null, "shaders/diffuse.fs");
            Shader normal = LoadShader(null, "shaders/normal.fs");
            Shader post = LoadShader(null, "shaders/post.fs");

            RenderTexture2D diffuseBuffer = LoadRenderTexture(800, 600);
            RenderTexture2D normalBuffer = LoadRenderTexture(800, 600);

            while (!WindowShouldClose())
            {
                int mouseX = GetMouseX();
                int mouseY = GetMouseY();
                bool mouseDown = IsMouseButtonDown(MouseButton.Left);
                for (int i = 0; i < buttons.Count; i++)
                {
                    if (buttons[i].Update(mouseX, mouseY, mouseDown))
                    {
                        Console.WriteLine($"Button {i + 1} has been clicked");
                    }
                }

                BeginDrawing();
                ClearBackground(Color.White);

                DrawText("Calculadora", 350, 20, 20, Color.Black);

                BeginTextureMode(diffuseBuffer);
                ClearBackground(Color.Blank);

                BeginShaderMode(diffuse);


                for (int i = 0; i < buttons.Count; i++)
                {
                    buttons[i].DrawFirst();
                }

                EndShaderMode();

                for (int i = 0; i < buttons.Count; i++)
                {
                    buttons[i].DrawSecond();
                }
                EndTextureMode();

                BeginTextureMode(normalBuffer);

                ClearBackground(Color.Black);

                BeginShaderMode(normal);

                for (int i = 0; i < buttons.Count; i++)
                {
                    buttons[i].DrawFirst();
                }

                EndShaderMode();

                EndTextureMode();

                int diffuseLoc = GetShaderLocation(post, "texture0");
                int normalLoc = GetShaderLocation(post, "texture1");
                int lightPosLoc = GetShaderLocation(post, "lightPos");

                BeginShaderMode(post);

                SetShaderValueTexture(post, diffuseLoc, diffuseBuffer.Texture);
                SetShaderValueTexture(post, normalLoc, normalBuffer.Texture);
                SetShaderValue(post, lightPosLoc, new Vector2(GetMouseX(), diffuseBuffer.Texture.Height - GetMouseY()) / new Vector2(diffuseBuffer.Texture.Width, diffuseBuffer.Texture.Height), ShaderUniformDataType.Vec2);

                DrawTextureRec(
                    diffuseBuffer.Texture,
                    new Rectangle(
                        0,
                        0,
                        diffuseBuffer.Texture.Width,
                        -diffuseBuffer.Texture.Height
                    ),
                    Vector2.Zero,
                    Color.White
                );

                EndShaderMode();

                EndDrawing();
            }

            UnloadShader(diffuse);
            UnloadShader(normal);
            UnloadShader(post);

            UnloadRenderTexture(diffuseBuffer);
            UnloadRenderTexture(normalBuffer);

            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i].Dispose();
            }

            CloseWindow();
        }
    }
}
