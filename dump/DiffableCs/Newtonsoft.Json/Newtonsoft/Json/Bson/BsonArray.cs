namespace Newtonsoft.Json.Bson;

internal class BsonArray : BsonToken
{
	private readonly List<BsonToken> _children; //Field offset: 0x18

	public override BsonType Type
	{
		 get { } //Length: 3
	}

	public void Add(BsonToken token) { }

	public override BsonType get_Type() { }

}
