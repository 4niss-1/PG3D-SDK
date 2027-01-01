//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AmazonJavaWrapper : IDisposable
{

	public AmazonJavaWrapper() { }

	public void Call(string method, object[] args) { }

	public ReturnType Call(string method, object[] args) { }

	public void CallStatic(string method, object[] args) { }

	public ReturnType CallStatic(string method, object[] args) { }

	public void Dispose() { }

	public FieldType Get(string fieldName) { }

	public object getJavaObject() { }

	public nint GetRawClass() { }

	public nint GetRawObject() { }

	public FieldType GetStatic(string fieldName) { }

	public void Set(string fieldName, FieldType type) { }

	public void SetStatic(string fieldName, FieldType type) { }

}
