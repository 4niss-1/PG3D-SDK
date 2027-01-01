namespace UnityEngine.Rendering;

[AttributeUsage(20, AllowMultiple = True)]
[Conditional("UNITY_EDITOR")]
public class PipelineHelpURLAttribute : HelpURLAttribute
{
	[CompilerGenerated]
	private readonly string <pipelineName>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <pageName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <pageHash>k__BackingField; //Field offset: 0x38

	private string pageHash
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private string pageName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private string pipelineName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override string URL
	{
		 get { } //Length: 18
	}

	public PipelineHelpURLAttribute(string pipelineName, string pageName, string pageHash = "") { }

	[CompilerGenerated]
	private string get_pageHash() { }

	[CompilerGenerated]
	private string get_pageName() { }

	[CompilerGenerated]
	private string get_pipelineName() { }

	public override string get_URL() { }

}
