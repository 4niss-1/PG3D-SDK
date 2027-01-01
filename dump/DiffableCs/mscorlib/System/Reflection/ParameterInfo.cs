namespace System.Reflection;

public class ParameterInfo : ICustomAttributeProvider, IObjectReference, _ParameterInfo
{
	private const int MetadataToken_ParamDef; //Field offset: 0x0
	protected ParameterAttributes AttrsImpl; //Field offset: 0x10
	protected Type ClassImpl; //Field offset: 0x18
	protected object DefaultValueImpl; //Field offset: 0x20
	protected MemberInfo MemberImpl; //Field offset: 0x28
	protected string NameImpl; //Field offset: 0x30
	protected int PositionImpl; //Field offset: 0x38

	public virtual ParameterAttributes Attributes
	{
		 get { } //Length: 4
	}

	public virtual object DefaultValue
	{
		 get { } //Length: 39
	}

	public virtual bool HasDefaultValue
	{
		 get { } //Length: 39
	}

	public bool IsIn
	{
		 get { } //Length: 30
	}

	public bool IsOptional
	{
		 get { } //Length: 33
	}

	public bool IsOut
	{
		 get { } //Length: 33
	}

	public virtual MemberInfo Member
	{
		 get { } //Length: 5
	}

	public virtual string Name
	{
		 get { } //Length: 5
	}

	public virtual Type ParameterType
	{
		 get { } //Length: 5
	}

	public virtual int Position
	{
		 get { } //Length: 4
	}

	protected ParameterInfo() { }

	public virtual ParameterAttributes get_Attributes() { }

	public virtual object get_DefaultValue() { }

	public virtual bool get_HasDefaultValue() { }

	public bool get_IsIn() { }

	public bool get_IsOptional() { }

	public bool get_IsOut() { }

	public virtual MemberInfo get_Member() { }

	public virtual string get_Name() { }

	public virtual Type get_ParameterType() { }

	public virtual int get_Position() { }

	public virtual object[] GetCustomAttributes(bool inherit) { }

	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	public object GetRealObject(StreamingContext context) { }

	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	public override string ToString() { }

}
