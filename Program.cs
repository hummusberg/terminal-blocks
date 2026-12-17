using System.Drawing;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.CursorVisible = false;


        bool close = false;

        int startPosX = 18;
        int startPosY = -4;
        int startPosZ = 0;

        int posX = startPosX;
        int posY = startPosY;
        int posZ = startPosZ;

        Color color1 = ColorTranslator.FromHtml("#99C1F1");
        Color color2 = ColorTranslator.FromHtml("#8FF0A4");
        Color color3 = ColorTranslator.FromHtml("#F9F06B");
        Color color4 = ColorTranslator.FromHtml("#FFBE6F");
        Color color5 = ColorTranslator.FromHtml("#F66151");
        Color color6 = ColorTranslator.FromHtml("#DC8ADD");
        Color color7 = ColorTranslator.FromHtml("#CDAB8F");
        Color color8 = ColorTranslator.FromHtml("#FFFFFF");
        Color color9 = ColorTranslator.FromHtml("#77767B");

        Color currentColor = color1;

        string[] cube = [
            "    ■■■■■■    ",
            "  ■■------■■  ",
            "■■----------■■",
            "■■■■------■■■■",
            "■■**■■■■■■--■■",
            "■■****■■----■■",
            "■■****■■----■■",
            "  ■■**■■--■■  ",
            "    ■■■■■■    ",
        ];
        string[] outline = [
            "    @@@@@@    ",
            "  @@      @@  ",
            "@@          @@",
            "@@@@      @@@@",
            "@@  @@@@@@  @@",
            "@@    @@    @@",
            "@@    @@    @@",
            "  @@  @@  @@  ",
            "    @@@@@@    ",
        ];

        string[,] canvas = new string[Console.BufferWidth, Console.BufferHeight];
        string print = "";

        for (int x = 0; x < Console.BufferWidth; x++) {
            for (int y = 0; y < Console.BufferHeight; y++) {
                canvas[x, y] = " ";
            }
        }

        IsoBlock[] blocks = [];

        if (args.Length > 0) {
            bool success = true;
            try {
                string json = File.ReadAllText("saves/" + args[0] + ".json");
#pragma warning disable CS8600
                blocks = JsonSerializer.Deserialize<IsoBlock[]>(json);
#pragma warning restore CS8600
            }
            catch (FileNotFoundException exception) {
                success = false;
                Console.WriteLine("Save file " + exception.FileName + " not found");
                Console.ReadKey();
            }
            if (success) {
                close = true;
                render();
                Environment.Exit(0);
            }
        }
        render();

        void addBlock(int posX, int posY, int posZ, string[] shape, string blockColor) {
            Color color = ColorTranslator.FromHtml(blockColor);
            for (int y = 0; y <= shape.Length - 1; y++) {
                for (int x = 0; x <= shape[0].Length - 1; x++) {
                    if (shape[y][x] == '■') {
                        addColor(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, Color.Black);
                    } else if (shape[y][x] == '*') {
                        addColor(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, darken(color));
                    } else if (shape[y][x] == '-') {
                        addColor(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, color);
                    } else if (shape[y][x] == '@') {
                        addColor(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, color);
                    }
                }
            }
        }

        Color darken(Color color) {
            Color newColor = Color.FromArgb(color.R / 2, color.G / 2, color.B / 2);
            return newColor;
        }

        void addColor(int x, int y, Color color) {
            if (x < 0 || x >= Console.BufferWidth || y < 0 || y >= Console.BufferHeight) {
                return;
            }
            canvas[x, y] = $"{(char)0x1b}[48;2;{color.R};{color.G};{color.B}m" + " " + $"{(char)0x1b}[0m";
        }

        void addColorScren(int x, int y, Color color) {
            if (x < 0 || x >= Console.BufferWidth || y < 0 || y >= Console.BufferHeight) {
                return;
            }
            Console.SetCursorPosition(x, y - 1);
            Console.Write($"{(char)0x1b}[48;2;{color.R};{color.G};{color.B}m" + " " + $"{(char)0x1b}[0m");
        }

        void render() {
	    print = "";
            for (int y = 0; y < Console.BufferHeight; y++) {
                for (int x = 0; x < Console.BufferWidth; x++) {
                    canvas[x, y] = " ";
                }
            }

            blocks = [.. blocks.OrderBy(block => block.depth)];
            for (int i = 0; i < blocks.Length; i++) {
                addBlock(blocks[i].posX, blocks[i].posY, blocks[i].posZ, blocks[i].shape, blocks[i].color);
            }

            for (int y = 0; y < Console.BufferHeight; y++) {
                for (int x = 0; x < Console.BufferWidth; x++) {
                    print += canvas[x, y];
                }
                print += "\n";
            }

            Console.Clear();
            Console.Write(print);
            addOutline(posX, posY, posZ);
            if (!close) {
                Console.SetCursorPosition(0, Console.BufferHeight);
                Console.Write("Controls: Move - WASDQE, Shift - Arrow keys NM, Change Color - 1-9, Build - B, Remove - R, Clear - C, Go to start - O, Save - P, Load - L, Quit - Esc");
                Console.SetCursorPosition(0, 0);
            }
        }

        void renderCursorOnly() {
            Console.Clear();
            Console.Write(print);
            addOutline(posX, posY, posZ);
	    Console.SetCursorPosition(0, Console.BufferHeight);
	    Console.Write("Controls: Move - WASDQE, Shift - Arrow keys NM, Change Color - 1-9, Build - B, Remove - R, Clear - C, Go to start - O, Save - P, Load - L, Quit - Esc");
	    Console.SetCursorPosition(0, 0);
        }

        void newCube(int x, int y, int z, Color color) {
#pragma warning disable CS8602
            blocks = [.. blocks, new IsoBlock(x, y, z, cube, ColorTranslator.ToHtml(color))];
#pragma warning restore CS8602
        }

        void removeCube() {
#pragma warning disable CS8602
            for (int i = 0; i < blocks.Length; i++) {
                if (blocks[i].posX == posX && blocks[i].posY == posY && blocks[i].posZ == posZ) {
                    blocks = [.. blocks.Where((item1, item2) => item2 != i)];
                }
            }
#pragma warning restore CS8602
        }
        void goToOrigin() {
            posX = startPosX;
            posY = startPosY;
            posZ = startPosZ;
        }
        void addOutline(int posX, int posY, int posZ) {
            if (close) {
                return;
            }
            Color color = currentColor;
            for (int y = 0; y <= outline.Length - 1; y++) {
                for (int x = 0; x <= outline[0].Length - 1; x++) {
                    if (outline[y][x] == '■') {
                        addColorScren(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, Color.Black);
                    } else if (outline[y][x] == '*') {
                        addColorScren(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, darken(color));
                    } else if (outline[y][x] == '-') {
                        addColorScren(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, color);
                    } else if (outline[y][x] == '@') {
                        addColorScren(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, color);
                    }
                }
            }
        }

        void save() {
            Console.Clear();
            Console.Write("Enter save name: ");
#pragma warning disable CS8600
            string name = Console.ReadLine();
#pragma warning restore CS8600
            string json = JsonSerializer.Serialize(blocks);
            if (!Directory.Exists(Directory.GetCurrentDirectory() + "/saves")) {
                Directory.CreateDirectory(Directory.GetCurrentDirectory() + "/saves");
            }
            File.WriteAllText(Directory.GetCurrentDirectory() + "/saves/" + name + ".json", json);
            Console.Write("Saved in " + Directory.GetCurrentDirectory() + "/saves/" + name + ".json\n");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        void load() {
            Console.Clear();
            Console.Write("Enter save name: ");
#pragma warning disable CS8600
            string name = Console.ReadLine();
#pragma warning restore CS8600
            bool success = true;
            try {
                string json = File.ReadAllText("saves/" + name + ".json");
                blocks = JsonSerializer.Deserialize<IsoBlock[]>(json);
            }
            catch (FileNotFoundException exception) {
                success = false;
                Console.WriteLine("Save file " + exception.FileName + " not found");
            }
            if (success) {
                Console.Write("Loading " + Directory.GetCurrentDirectory() + "/saves/" + name + ".json\n");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        void shift(Direction direction) {
#pragma warning disable CS8602
                switch (direction) {
                    case Direction.Up:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posY--;
			}
                        break;
                    case Direction.Down:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posY++;
			}
                        break;
                    case Direction.Left:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posZ--;
			}
                        break;
                    case Direction.Right:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posZ++;
			}
                        break;
                    case Direction.Forward:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posX--;
			}
                        break;
                    case Direction.Backward:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posX++;
			}
                        break;
                    default:
                        break;
            }
#pragma warning restore CS8602
        }


        while (true) {
            switch (Console.ReadKey().Key) {
                case ConsoleKey.W:
                    posX--;
                    renderCursorOnly();
                    break;
                case ConsoleKey.A:
                    posZ--;
                    renderCursorOnly();
                    break;
                case ConsoleKey.S:
                    posX++;
                    renderCursorOnly();
                    break;
                case ConsoleKey.D:
                    posZ++;
                    renderCursorOnly();
                    break;
                case ConsoleKey.Q:
                    posY--;
                    renderCursorOnly();
                    break;
                case ConsoleKey.E:
                    posY++;
                    renderCursorOnly();
                    break;
                case ConsoleKey.B:
                    newCube(posX, posY, posZ, currentColor);
                    render();
                    break;
                case ConsoleKey.R:
                    removeCube();
                    render();
                    break;
                case ConsoleKey.O:
                    goToOrigin();
                    render();
                    break;
                case ConsoleKey.C:
                    blocks = [];
                    goToOrigin();
                    render();
                    break;
                case ConsoleKey.P:
                    save();
                    break;
                case ConsoleKey.L:
                    load();
                    break;
                case ConsoleKey.D1:
                    currentColor = color1;
                    render();
                    break;
                case ConsoleKey.D2:
                    currentColor = color2;
                    render();
                    break;
                case ConsoleKey.D3:
                    currentColor = color3;
                    render();
                    break;
                case ConsoleKey.D4:
                    currentColor = color4;
                    render();
                    break;
                case ConsoleKey.D5:
                    currentColor = color5;
                    render();
                    break;
                case ConsoleKey.D6:
                    currentColor = color6;
                    render();
                    break;
                case ConsoleKey.D7:
                    currentColor = color7;
                    render();
                    break;
                case ConsoleKey.D8:
                    currentColor = color8;
                    render();
                    break;
                case ConsoleKey.D9:
                    currentColor = color9;
                    render();
                    break;
                case ConsoleKey.UpArrow:
                    shift(Direction.Forward);
                    posX--;
                    render();
                    break;
                case ConsoleKey.DownArrow:
                    shift(Direction.Backward);
                    posX++;
                    render();
                    break;
                case ConsoleKey.LeftArrow:
                    shift(Direction.Left);
                    posZ--;
                    render();
                    break;
                case ConsoleKey.RightArrow:
                    shift(Direction.Right);
                    posZ++;
                    render();
                    break;
                case ConsoleKey.N:
                    shift(Direction.Up);
                    posY--;
                    render();
                    break;
                case ConsoleKey.M:
                    shift(Direction.Down);
                    posY++;
                    render();
                    break;
                case ConsoleKey.Escape:
                    Environment.Exit(0);
                    break;
                default:
                    render();
                    break;
            }
        }
    }
}   
