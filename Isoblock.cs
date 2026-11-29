using System.Text.Json.Serialization;

class IsoBlock(int posX, int posY, int posZ, string[] shape, string color) {
    [JsonInclude] public int posX = posX;
    [JsonInclude] public int posY = posY;
    [JsonInclude] public int posZ = posZ;
    [JsonInclude] public string[] shape = shape;
    [JsonInclude] public string color = color;
}
