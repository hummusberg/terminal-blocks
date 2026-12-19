using System.Drawing;
using System.Text;
using System.Text.Json;
using static FastNoiseLite;

#pragma warning disable CS8604
#pragma warning disable CS8602
#pragma warning disable CS8600

class Program {
    static void Main(string[] args) {
        Console.Clear();
        Console.CursorVisible = false;

        bool close = false;

        int startPosX = 4;
        int startPosY = -2;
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
	StringBuilder stringBuilder = new();

	int seed = 0;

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
		blocks = JsonSerializer.Deserialize<IsoBlock[]>(json);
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

	TimeSpan keyCooldown = TimeSpan.FromMilliseconds(1);
	DateTime lastKeyTime = DateTime.MinValue;
	
	ConsoleKey key;

        while (true) {
	    key = Console.ReadKey().Key;
            switch (key) {
                case ConsoleKey.W:
                    posX--;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.A:
                    posZ--;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.S:
                    posX++;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D:
                    posZ++;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.Q:
                    posY--;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.E:
                    posY++;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.B:
                    newCube(posX, posY, posZ, currentColor);
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.R:
                    removeCube(posX, posY, posZ);
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.O:
                    goToOrigin();
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.C:
                    blocks = [];
                    goToOrigin();
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.P:
                    save();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.L:
                    load();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D1:
                    currentColor = color1;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D2:
                    currentColor = color2;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D3:
                    currentColor = color3;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D4:
                    currentColor = color4;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D5:
                    currentColor = color5;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D6:
                    currentColor = color6;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D7:
                    currentColor = color7;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D8:
                    currentColor = color8;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.D9:
                    currentColor = color9;
                    renderCursorOnly();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.Escape:
                    Environment.Exit(0);
                    lastKeyTime = DateTime.Now;
		    break;
		case ConsoleKey.G:
		    generateTerrain();
		    lastKeyTime = DateTime.Now;
		    break;
            }
	    if (DateTime.Now - lastKeyTime < keyCooldown) {
		continue;
	    }
	    switch(key) {
                case ConsoleKey.UpArrow:
                    shift(Direction.Forward);
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.DownArrow:
                    shift(Direction.Backward);
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.LeftArrow:
                    shift(Direction.Left);
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.RightArrow:
                    shift(Direction.Right);
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.N:
                    shift(Direction.Up);
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                case ConsoleKey.M:
                    shift(Direction.Down);
                    render();
                    lastKeyTime = DateTime.Now;
		    break;
                default:
		    renderCursorOnly();
		    break;
	    }
        }
	void generateTerrain() {
	    Console.Clear();
	    string generatingMessage = "Generating Terrain...";
	    Console.SetCursorPosition((Console.BufferWidth - generatingMessage.Length / 2 - 1) / 2, Console.BufferHeight / 2);
	    Console.Write(generatingMessage);
	    seed = new Random().Next();
	    
	    Random random = new(seed);

	    FastNoiseLite noise = new();
	    
	    noise.SetSeed(seed); 

	    noise.SetNoiseType(NoiseType.OpenSimplex2);
	    
	    noise.SetFractalType(FractalType.Ridged);

	    int[,] noiseData = new int[128, 128];
	    
	    int height = 0;
	    float noiseHeight = 0;

	    Color color = color1;
	    
	    blocks = [];

	    for (int x = -64; x < 128; x++) {
		for (int z = -64; z < 128; z++) {
		    noiseHeight = noise.GetNoise(x, z);
		    if (noiseHeight >= 0.2) {
			color = color2;
			height = -1;
			if (random.Next(0, 200) == 1) {
			    addTree(x, height - 1, z);
			}
			if (random.Next(0, 500) == 1) {
			    addRock(x, height - 1, z);
			}
		    } else if (noiseHeight >= -0.2) {
			color = color3;
			height = -1;
		    } else {
			color = color1;
			height = 0;
		    }
		    newCube(x, height, z, color); 
		}
	    }
	    render();
	}
	
	void addTree(int posX, int posY, int posZ) {
	    for (int i = 0; i <= 3; i++) {
		newCube(posX, posY - i, posZ, color7);
	    }
	    for (int i = -2; i <= 2; i++) {
		newCube(posX - i, posY - 4, posZ, color2);
		newCube(posX, posY - 4, posZ - i, color2);
	    }
	    newCube(posX, posY - 3, posZ + 3, color2);
	    newCube(posX, posY - 3, posZ - 3, color2);
	    newCube(posX + 3, posY - 3, posZ, color2);
	    newCube(posX - 3, posY - 3, posZ, color2);
	}

	void addRock(int posX, int posY, int posZ) {
	    for (int i = -1; i <= 1; i++) {
		newCube(posX + i, posY, posZ, color9);
		newCube(posX, posY, posZ + i, color9);
	    }
	}

        void addBlock(int posX, int posY, int posZ, string[] shape, string blockColor) {
            Color color = ColorTranslator.FromHtml(blockColor);
            for (int y = 0; y <= shape.Length - 1; y++) {
                for (int x = 0; x <= shape[0].Length - 1; x++) {
                    if (shape[y][x] == '■') {
                        addColor(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, darken(color, 90));
                    } else if (shape[y][x] == '*') {
                        addColor(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, darken(color, 50));
                    } else if (shape[y][x] == '-') {
                        addColor(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, color);
                    } else if (shape[y][x] == '@') {
                        addColor(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, color);
                    }
                }
            }
        }

        Color darken(Color color, float percentTint) {
	    float divider = (100 - percentTint) / 100;
            Color newColor = Color.FromArgb((int)(color.R * divider), (int)(color.G * divider), (int)(color.B * divider));
            return newColor;
        }

        void addColor(int x, int y, Color color) {
            if (x < 0 || x >= Console.BufferWidth || y < 0 || y >= Console.BufferHeight) {
		return;
	    }
            canvas[x, y] = $"{(char)0x1b}[48;2;{color.R};{color.G};{color.B}m" + " " + $"{(char)0x1b}[0m";
        }

        void addColorScren(int x, int y, Color color) {
            if (x < 0 || x >= Console.BufferWidth || y <= 0 || y >= Console.BufferHeight) {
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
                    stringBuilder.Append(canvas[x, y]);
                }
                stringBuilder.Append('\n');
            }
	    print = stringBuilder.ToString();
	    stringBuilder.Clear();
	    renderCursorOnly();
        }

        void renderCursorOnly() {
            Console.Clear();
            Console.Out.Write(print);
	    addOutline(posX, posY, posZ);
	    if (!close) {
		Console.SetCursorPosition(0, Console.BufferHeight);
		Console.Write("Controls: Move - WASDQE, Shift - Arrow keys NM, Change Color - 1-9, Build - B, Remove - R, Clear - C, Go to start - O, Save - P, Load - L, Generate Terrain - G, Quit - Esc || Seed: " + seed);
	    }
	    Console.SetCursorPosition(0, 0);
        }

        void newCube(int x, int y, int z, Color color) {
            removeCube(x, y ,z);
	    blocks = [.. blocks, new IsoBlock(x, y, z, cube, ColorTranslator.ToHtml(color))];
        }

        void removeCube(int posX, int posY, int posZ) {
            for (int i = 0; i < blocks.Length; i++) {
                if (blocks[i].posX == posX && blocks[i].posY == posY && blocks[i].posZ == posZ) {
                    blocks = [.. blocks.Where((item1, item2) => item2 != i)];
                }
            }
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
                        addColorScren(x + posX * 6 + posZ * 6, y + posY * 4 + posX * 3 - posZ * 3, darken(color, 50));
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
            string name = Console.ReadLine();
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
            string name = Console.ReadLine();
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
	    render();
        }

        void shift(Direction direction) {
                switch (direction) {
                    case Direction.Up:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posY++;
			    blocks[i].depth = blocks[i].posX * 3 - blocks[i].posZ * 3 - blocks[i].posY * 4;
			}
                        break;
                    case Direction.Down:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posY--;
			    blocks[i].depth = blocks[i].posX * 3 - blocks[i].posZ * 3 - blocks[i].posY * 4;
			}
                        break;
                    case Direction.Left:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posZ--;
			    blocks[i].depth = blocks[i].posX * 3 - blocks[i].posZ * 3 - blocks[i].posY * 4;
			}
                        break;
                    case Direction.Right:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posZ++;
			    blocks[i].depth = blocks[i].posX * 3 - blocks[i].posZ * 3 - blocks[i].posY * 4;
			}
                        break;
                    case Direction.Forward:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posX--;
			    blocks[i].depth = blocks[i].posX * 3 - blocks[i].posZ * 3 - blocks[i].posY * 4;
			}
                        break;
                    case Direction.Backward:
			for (int i = 0; i < blocks.Length; i++) {
			    blocks[i].posX++;
			    blocks[i].depth = blocks[i].posX * 3 - blocks[i].posZ * 3 - blocks[i].posY * 4;
			}
                        break;
                    default:
                        break;
            }
        }
    }
}   
