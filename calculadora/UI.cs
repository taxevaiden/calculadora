using System.Data;
using System.Linq.Expressions;
using System.Numerics;
using calculadora.Solver;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace calculadora.UI
{
    public class App : IDisposable
    {
        public const int StartX = 32;
        public const int StartY = 32;
        public const int ButtonWidth = 64;
        public const int ButtonHeight = 64;
        public const int Spacing = 75;

        public const int CalcLabelWidth = Spacing * 4 - (Spacing - ButtonWidth);

        public static readonly string[,] ButtonLabels = new string[,]
        {
            { "X", "C", "(", ")" },
            { "7", "8", "9", "/" },
            { "4", "5", "6", "*" },
             { "1", "2", "3", "-" },
             { "0", ".", "=", "+" }
         };

        public List<Button> Buttons { get; private set; }
        public Input CalculatorInput { get; private set; }

        public Font Font { get; private set; }
        public Texture2D DefaultTexture { get; private set; } // White 1x1 texture, used for drawing ui elements (for some reason DrawRectangle() doesn't do UVs properly idk why)

        private Shader DiffuseShader; // Renders diffuse texture
        private Shader NormalShader; // Renders normal texture
        private Shader PostProcessShader; // Combines the diffuse and normal textures, applies lighting

        private RenderTexture2D DiffuseTarget;
        private RenderTexture2D NormalTarget;
        private RenderTexture2D BackgroundTarget;

        private string CurrentInput = "";
        public App(int windowWidth, int windowHeight)
        {
            CalculatorInput = new Input(StartX, StartY, CalcLabelWidth, ButtonHeight)
            {
                DisplayDir = InputDisplayDir.Right
            };
            Buttons = new List<Button>();

            for (int row = 0; row < ButtonLabels.GetLength(0); row++)
            {
                for (int col = 0; col < ButtonLabels.GetLength(1); col++)
                {
                    string text = ButtonLabels[row, col];
                    Buttons.Add(new Button(
                        text,
                        StartX + col * Spacing,
                        StartY + (row + 1) * Spacing,
                        ButtonWidth,
                        ButtonHeight
                    ));
                }
            }

            SetConfigFlags(ConfigFlags.Msaa4xHint);
            InitWindow(windowWidth, windowHeight, "Calculadora");

            Font = LoadFont("assets/fonts/inter.ttf");
            SetTextureFilter(Font.Texture, TextureFilter.Trilinear);

            Image whitePixel = GenImageColor(1, 1, Color.White);
            DefaultTexture = LoadTextureFromImage(whitePixel);
            UnloadImage(whitePixel);

            DiffuseShader = LoadShader(null, "assets/shaders/diffuse.fs");
            NormalShader = LoadShader(null, "assets/shaders/normal.fs");
            PostProcessShader = LoadShader(null, "assets/shaders/post.fs");

            DiffuseTarget = LoadRenderTexture(windowWidth, windowHeight);
            SetTextureFilter(DiffuseTarget.Texture, TextureFilter.Trilinear);
            NormalTarget = LoadRenderTexture(windowWidth, windowHeight);
            SetTextureFilter(NormalTarget.Texture, TextureFilter.Trilinear);
            BackgroundTarget = LoadRenderTexture(windowWidth, windowHeight);
            SetTextureFilter(BackgroundTarget.Texture, TextureFilter.Trilinear);
        }

        public void DrawCalculatorText()
        {
            CalculatorInput.DrawSecond(Font);

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].DrawSecond(Font);
            }
        }

        public void DrawCalculator(Shader shader)
        {
            CalculatorInput.DrawFirst(new Color(255, 255, 255, 50), DefaultTexture, shader);

            for (int i = 0; i < Buttons.Count; i++)
            {
                // draw orange for operators
                if (Buttons[i].Text == "/" || Buttons[i].Text == "*" || Buttons[i].Text == "-" || Buttons[i].Text == "+" || Buttons[i].Text == "=")
                {
                    Buttons[i].DrawFirst(new Color(252, 140, 3), DefaultTexture, shader);
                }
                else if (Buttons[i].Text == "C" || Buttons[i].Text == "X" || Buttons[i].Text == "%" || Buttons[i].Text == "(" || Buttons[i].Text == ")")
                {
                    Buttons[i].DrawFirst(new Color(255, 255, 255, 100), DefaultTexture, shader);
                }
                else
                {
                    Buttons[i].DrawFirst(new Color(255, 255, 255, 50), DefaultTexture, shader);
                }
            }


        }
        private void Backspace()
        {
            if (CurrentInput.Length > 0)
            {
                CurrentInput =
                    CurrentInput.Substring(0, CurrentInput.Length - 1);
            }
        }

        private void EvaluateInput()
        {
            try
            {
                Lexer lexer = new Lexer(CurrentInput);

                List<Token> tokens = lexer.Tokenize();

                Expr expr = new Parser(tokens).Parse();

                double result = ExprSolver.Eval(expr);

                CurrentInput = result.ToString();
            }
            catch (Exception ex)
            {
                CurrentInput = "Error";
                Console.WriteLine(ex);
            }
        }

        private bool IsOperator(char c)
        {
            return c == '+' ||
                   c == '-' ||
                   c == '*' ||
                   c == '/';
        }

        private void AppendText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            char newChar = text[0];

            if (CurrentInput.Length > 0)
            {
                char lastChar = CurrentInput[^1];

                if (IsOperator(lastChar) &&
                    IsOperator(newChar))
                {
                    return;
                }
            }

            CurrentInput += text;
        }

        private void HandleButton(string text)
        {
            switch (text)
            {
                case "X":
                    Backspace();
                    break;

                case "C":
                    CurrentInput = "";
                    break;

                case "=":
                    EvaluateInput();
                    break;

                default:
                    AppendText(text);
                    break;
            }
        }

        public void Loop()
        {
            while (!WindowShouldClose())
            {
                int mouseX = GetMouseX();
                int mouseY = GetMouseY();
                bool mouseDown = IsMouseButtonDown(MouseButton.Left);

                CalculatorInput.SetInput(CurrentInput);
                CalculatorInput.Update(mouseX, mouseY, mouseDown);
                for (int i = 0; i < Buttons.Count; i++)
                {
                    if (Buttons[i].Update(mouseX, mouseY, mouseDown))
                    {
                        HandleButton(Buttons[i].Text);
                    }
                }

                BeginDrawing();
                ClearBackground(Color.White);

                BeginTextureMode(BackgroundTarget);
                ClearBackground(Color.Black);

                DrawCalculatorText();

                EndTextureMode();


                BeginTextureMode(DiffuseTarget);
                ClearBackground(Color.Blank);

                BeginShaderMode(DiffuseShader);

                DrawCalculator(DiffuseShader);

                EndTextureMode();

                BeginTextureMode(NormalTarget);
                ClearBackground(Color.Black);

                BeginShaderMode(NormalShader);

                DrawCalculator(NormalShader);

                EndTextureMode();

                ClearBackground(Color.White);

                int diffuseLoc = GetShaderLocation(PostProcessShader, "texture0");
                int normalLoc = GetShaderLocation(PostProcessShader, "texture1");
                int labelLoc = GetShaderLocation(PostProcessShader, "texture2");
                int lightPosLoc = GetShaderLocation(PostProcessShader, "lightPos");

                BeginShaderMode(PostProcessShader);

                SetShaderValueTexture(PostProcessShader, diffuseLoc, DiffuseTarget.Texture);
                SetShaderValueTexture(PostProcessShader, normalLoc, NormalTarget.Texture);
                SetShaderValueTexture(PostProcessShader, labelLoc, BackgroundTarget.Texture);
                SetShaderValue(PostProcessShader, lightPosLoc, new Vector2(GetMouseX(), DiffuseTarget.Texture.Height - GetMouseY()) / new Vector2(DiffuseTarget.Texture.Width, DiffuseTarget.Texture.Height), ShaderUniformDataType.Vec2);

                DrawTextureRec(
                    DiffuseTarget.Texture,
                    new Rectangle(
                        0,
                        0,
                        DiffuseTarget.Texture.Width,
                        -DiffuseTarget.Texture.Height
                    ),
                    Vector2.Zero,
                    Color.White
                );

                EndShaderMode();

                EndDrawing();
            }
        }

        public void Dispose()
        {
            UnloadFont(Font);
            UnloadTexture(DefaultTexture);

            UnloadShader(DiffuseShader);
            UnloadShader(NormalShader);
            UnloadShader(PostProcessShader);

            UnloadRenderTexture(DiffuseTarget);
            UnloadRenderTexture(NormalTarget);
            UnloadRenderTexture(BackgroundTarget);

            CloseWindow();
        }
    }
}