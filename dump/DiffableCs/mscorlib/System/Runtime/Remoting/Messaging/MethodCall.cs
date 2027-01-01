namespace System.Runtime.Remoting.Messaging;

[CLSCompliant(False)]
[ComVisible(True)]
public class MethodCall : IMethodCallMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage
{
	private string _uri; //Field offset: 0x10
	private string _typeName; //Field offset: 0x18
	private string _methodName; //Field offset: 0x20
	private object[] _args; //Field offset: 0x28
	private Type[] _methodSignature; //Field offset: 0x30
	private MethodBase _methodBase; //Field offset: 0x38
	private LogicalCallContext _callContext; //Field offset: 0x40
	private Identity _targetIdentity; //Field offset: 0x48
	private Type[] _genericArguments; //Field offset: 0x50
	protected IDictionary ExternalProperties; //Field offset: 0x58
	protected IDictionary InternalProperties; //Field offset: 0x60

	public int ArgCount
	{
		 get { } //Length: 26
	}

	public object[] Args
	{
		 get { } //Length: 5
	}

	private Type[] GenericArguments
	{
		 get { } //Length: 104
	}

	public LogicalCallContext LogicalCallContext
	{
		 get { } //Length: 105
	}

	public MethodBase MethodBase
	{
		 get { } //Length: 47
	}

	public string MethodName
	{
		 get { } //Length: 75
	}

	public object MethodSignature
	{
		 get { } //Length: 363
	}

	public virtual IDictionary Properties
	{
		 get { } //Length: 55
	}

	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	private string System.Runtime.Remoting.Messaging.IInternalMessage.Uri
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public string TypeName
	{
		 get { } //Length: 103
	}

	public string Uri
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	internal MethodCall(SerializationInfo info, StreamingContext context) { }

	internal MethodCall(CADMethodCallMessage msg) { }

	internal MethodCall() { }

	private Type CastTo(string clientType, Type serverType) { }

	internal void CopyFrom(IMethodMessage call) { }

	public int get_ArgCount() { }

	public object[] get_Args() { }

	private Type[] get_GenericArguments() { }

	public LogicalCallContext get_LogicalCallContext() { }

	public MethodBase get_MethodBase() { }

	public string get_MethodName() { }

	public object get_MethodSignature() { }

	public virtual IDictionary get_Properties() { }

	public string get_TypeName() { }

	public string get_Uri() { }

	public object GetArg(int argNum) { }

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	private static string GetTypeNameFromAssemblyQualifiedName(string aqname) { }

	public virtual void Init() { }

	internal virtual void InitDictionary() { }

	internal virtual void InitMethodProperty(string key, object value) { }

	public void ResolveMethod() { }

	public void set_Uri(string value) { }

	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

}
