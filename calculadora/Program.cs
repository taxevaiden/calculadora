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
            return deltaTime / seconds;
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
            if (mouseX >= uiX - (uiX - center.X) * uiScale * 2 && mouseX <= uiX + Width + Width * uiScale * 2 &&
                mouseY >= uiY + (uiY - center.Y) * uiScale * 2 && mouseY <= uiY + Height + Height * uiScale * 2)
            {
                State = isMousePressed ? ButtonState.Pressed : ButtonState.Hovered;

                switch (State)
                {
                    case ButtonState.Pressed:
                        {
                            uiX += (X + (mouseX - (X + Width / 2)) * 0.125f - uiX) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiY += (Y + (mouseY - (Y + Height / 2)) * 0.125f - uiY) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiScale += (-0.04f - uiScale) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            break;
                        }
                    case ButtonState.Hovered:
                        {
                            uiX += (X + (mouseX - (X + Width / 2)) * 0.125f - uiX) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiY += (Y + (mouseY - (Y + Height / 2)) * 0.125f - uiY) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiScale += (0.02f - uiScale) * SecondsToDelta(AnimationSpeed, GetFrameTime());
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
            Color buttonColor = State switch
            {
                ButtonState.Normal => Color.LightGray,
                ButtonState.Hovered => Color.Gray,
                ButtonState.Pressed => Color.DarkGray,
                _ => Color.LightGray
            };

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
                buttonColor
            );
        }

        public void DrawSecond()
        {
            Vector2 center = new Vector2(uiX + Width / 2, uiY + Height / 2);
            DrawText(Text, (int)center.X - 8, (int)center.Y - 16, 32, Color.White);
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
            Button[] buttons = new Button[10];

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i] = new Button(((i + 1) % 10).ToString(), 50 + (i % 3) * 75, 100 + (i / 3) * 75, 64, 64);
            }

            Shader shader = LoadShader(null, "shaders/squircle.fs");

            while (!WindowShouldClose())
            {
                int mouseX = GetMouseX();
                int mouseY = GetMouseY();
                bool mouseDown = IsMouseButtonDown(MouseButton.Left);
                for (int i = 0; i < buttons.Length; i++)
                {
                    if (buttons[i].Update(mouseX, mouseY, mouseDown))
                    {
                        Console.WriteLine($"Button {i + 1} has been clicked");
                    }
                }

                BeginDrawing();
                ClearBackground(Color.White);

                DrawText("Calculadora", 350, 20, 20, Color.Black);

                BeginShaderMode(shader);

                for (int i = 0; i < buttons.Length; i++)
                {
                    buttons[i].DrawFirst();
                }

                EndShaderMode();

                for (int i = 0; i < buttons.Length; i++)
                {
                    buttons[i].DrawSecond();
                }
                EndDrawing();
            }

            CloseWindow();
        }
    }
}

