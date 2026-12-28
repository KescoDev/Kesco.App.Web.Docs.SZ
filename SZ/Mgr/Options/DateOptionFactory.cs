using System;
using System.IO;
namespace SZ.Mgr
{
	/// <summary>
	/// Summary description for DateFactory.
	/// </summary>
	public class DateOptionFactory:OptionFactory
	{
		
		
		public override void RenderDescription(TextWriter w, Option option)
		{
			RenderDescription (w, (DateOption)option);
		}
		void RenderDescription(TextWriter w, DateOption option)
		{
			w.Write(Name);
		}

		
		public DateOptionFactory()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
