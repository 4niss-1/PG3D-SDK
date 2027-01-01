namespace System.Reflection;

[ComVisible(True)]
public class MethodBody
{
	private ExceptionHandlingClause[] clauses; //Field offset: 0x10
	private LocalVariableInfo[] locals; //Field offset: 0x18
	private byte[] il; //Field offset: 0x20
	private bool init_locals; //Field offset: 0x28
	private int sig_token; //Field offset: 0x2C
	private int max_stack; //Field offset: 0x30

	public virtual IList<LocalVariableInfo> LocalVariables
	{
		 get { } //Length: 58
	}

	protected MethodBody() { }

	internal MethodBody(ExceptionHandlingClause[] clauses, LocalVariableInfo[] locals, byte[] il, bool init_locals, int sig_token, int max_stack) { }

	public virtual IList<LocalVariableInfo> get_LocalVariables() { }

	public virtual byte[] GetILAsByteArray() { }

}
