using System;
using System.IO;
namespace SZ.Mgr
{
	/// <summary>
	/// Summary description for OptionFactory.
	/// </summary>
	public class OptionFactory
	{
		string name="";
		public string Name{get{return name;}set{name=value;}}
		

		public virtual void RenderDescription(TextWriter w, Option option)
		{
		}
		public virtual void RenderInputArea(TextWriter w, Option option)		
		{
		
		}


		public OptionFactory()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
