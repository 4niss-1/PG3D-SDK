namespace com.amazon.mas.cpt.ads;

public abstract class Jsonable
{

	protected Jsonable() { }

	public static void CheckForErrors(Dictionary<string, object> jsonMap) { }

	public abstract Dictionary<string, object> GetObjectDictionary() { }

	public static List<object> unrollObjectIntoList(List<T> obj) { }

	public static Dictionary<string, object> unrollObjectIntoMap(Dictionary<string, T> obj) { }

}
