namespace Rilisoft;

public class GameEventChestPriceContainer
{
	[JsonIgnore]
	public string Currency; //Field offset: 0x10
	[JsonIgnore]
	public int Price; //Field offset: 0x18

	public GameEventChestPriceContainer() { }

	public virtual string ToString() { }

	internal static GameEventChestPriceContainer 东上丛专东丛丗丐丙(string 丂丙丞丄丗丌丗丆业) { }

}
