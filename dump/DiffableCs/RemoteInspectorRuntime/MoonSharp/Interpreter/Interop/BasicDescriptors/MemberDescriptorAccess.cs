namespace MoonSharp.Interpreter.Interop.BasicDescriptors;

[Flags]
internal enum MemberDescriptorAccess
{
	CanRead = 1,
	CanWrite = 2,
	CanExecute = 4,
}
