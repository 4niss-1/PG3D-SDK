//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AGSSyncableStringSet : AGSSyncable
{

	public AGSSyncableStringSet(AmazonJavaWrapper javaObject) { }

	public void Add(string val) { }

	public void Add(string val, Dictionary<string, string> metadata) { }

	public bool Contains(string val) { }

	public AGSSyncableStringElement Get(string val) { }

	public HashSet<AGSSyncableStringElement> GetValues() { }

	public bool IsSet() { }

}
