namespace System.Collections.Specialized;

[DefaultMember("Item")]
internal class CaseSensitiveStringDictionary : StringDictionary
{

	public override string Item
	{
		 get { } //Length: 170
		 set { } //Length: 129
	}

	public CaseSensitiveStringDictionary() { }

	public override void Add(string key, string value) { }

	public override bool ContainsKey(string key) { }

	public override string get_Item(string key) { }

	public override void Remove(string key) { }

	public override void set_Item(string key, string value) { }

}
