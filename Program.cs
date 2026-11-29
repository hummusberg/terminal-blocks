using System.Drawing;
using System.Text.Json;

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
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
	blocks = JsonSerializer.Deserialize<IsoBlock[]>(json);
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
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
    Color newColor = Color.FromArgb(color.R / 2, color.G / 2,color.B / 2);
    return newColor;
}

void addColor(int x, int y, Color color) {
    if (x < 0 || x >= Console.BufferWidth || y < 0 || y >= Console.BufferHeight) {
	return;
    }
    canvas[x, y] = $"{(char)0x1b}[48;2;{color.R};{color.G};{color.B}m" + " " + $"{(char)0x1b}[0m";
}

void render() {
    string print = "";
    
    for (int y = 0; y < Console.BufferHeight; y++) {
	for (int x = 0; x < Console.BufferWidth; x++) {
	    canvas[x, y] = " ";
	}
    }

#pragma warning disable CS8604 // Possible null reference argument.
    IsoBlock[] sorted = [.. blocks.OrderBy(block => block.posX * 3 - block.posZ * 3 - block.posY * 4)];
#pragma warning restore CS8604 // Possible null reference argument.
    for (int i = 0; i < sorted.Length; i++) {
	addBlock(sorted[i].posX, sorted[i].posY, sorted[i].posZ, sorted[i].shape, sorted[i].color);
    }
    
    addOutline(posX, posY, posZ); 
    
    for (int y = 0; y < Console.BufferHeight; y++) {
	for (int x = 0; x < Console.BufferWidth; x++) {
	    print += canvas[x, y];
	}
	print += "\n";
    }

    Console.Clear();
    Console.Write(print);
    if (!close) {
	Console.SetCursorPosition(0, Console.BufferHeight);
	Console.Write("Controls: Move - WASDQE, Shift - Arrow keys NM, Change Color - 1-9, Build - B, Remove - R, Clear - C, Go to start - O, Save - P, Load - L, Quit - Esc");
	Console.SetCursorPosition(0, 0);
    }
}

void newCube(int x, int y, int z, Color color) {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
    blocks = [.. blocks, new IsoBlock(x, y, z, cube, ColorTranslator.ToHtml(color))];
#pragma warning restore CS8602 // Dereference of a possibly null reference.
}

void removeCube() {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
    for (int i = 0; i < blocks.Length; i++) {
	if (blocks[i].posX == posX && blocks[i].posY == posY && blocks[i].posZ == posZ) {
	    blocks = [.. blocks.Where((item1, item2) => item2 != i)];
	}
    }
#pragma warning restore CS8602 // Dereference of a possibly null reference.
}
void goToOrigin() {
    posX = startPosX;
    posY = startPosY;
    posZ = startPosZ;
}

void addOutline(int x, int y, int z) {
    if (close) {
	return;
    }
    addBlock(x, y, z, outline, ColorTranslator.ToHtml(currentColor));
}

void save() {
    Console.Clear();
    Console.Write("Enter save name: ");
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
    string name = Console.ReadLine();
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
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
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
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
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
    if (success) {
	Console.Write("Loading " + Directory.GetCurrentDirectory() + "/saves/" + name + ".json\n");
    }
    Console.WriteLine("Press any key to continue");
    Console.ReadKey();
}

void shift(Direction direction) {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
    for (int i = 0; i < blocks.Length; i++) {
	switch (direction) {
	    case Direction.Up:
		blocks[i].posY--;
		break;
	    case Direction.Down:
		blocks[i].posY++;
		break;
	    case Direction.Left:
		blocks[i].posZ--;
		break;
	    case Direction.Right:
		blocks[i].posZ++;
		break;
	    case Direction.Forward:
		blocks[i].posX--;
		break;
	    case Direction.Backward:
		blocks[i].posX++;
		break;
	    default:
		break;
	}
    }
#pragma warning restore CS8602 // Dereference of a possibly null reference.
}


while (true) {
    switch (Console.ReadKey().Key) {
	case ConsoleKey.W:
	    posX--;
	    render();
	    break;	
	case ConsoleKey.A:
	    posZ--;
	    render();
	    break;
	case ConsoleKey.S:
	    posX++;
	    render();
	    break;
	case ConsoleKey.D:
	    posZ++;
	    render();
	    break;
	case ConsoleKey.Q:
	    posY--;
	    render();
	    break;
	case ConsoleKey.E:
	    posY++;
	    render();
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
