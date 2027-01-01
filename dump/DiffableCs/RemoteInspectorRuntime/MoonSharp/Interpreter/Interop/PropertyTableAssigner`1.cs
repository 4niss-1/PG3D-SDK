namespace MoonSharp.Interpreter.Interop;

internal class PropertyTableAssigner`1 : IPropertyTableAssigner
{
	private PropertyTableAssigner m_InternalAssigner; //Field offset: 0x0

	public PropertyTableAssigner`1(string[] expectedMissingProperties) { }

	public void AddExpectedMissingProperty(string name) { }

	public void AssignObject(T obj, Table data) { }

	public PropertyTableAssigner GetTypeUnsafeAssigner() { }

	private void MoonSharp.Interpreter.Interop.IPropertyTableAssigner.AssignObjectUnchecked(object o, Table data) { }

	public void SetSubassigner(PropertyTableAssigner<SubassignerType> assigner) { }

	public void SetSubassignerForType(Type propertyType, IPropertyTableAssigner assigner) { }

}
