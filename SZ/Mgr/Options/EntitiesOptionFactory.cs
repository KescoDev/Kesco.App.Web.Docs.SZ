using System;
using System.IO;
namespace SZ.Mgr
{
	/// <summary>
	/// Summary description for EntitiesOptionsFactory.
	/// </summary>
	public class EntitiesOptionFactory:OptionFactory
	{
		public Kesco.Lib.Web.DataObjectModel.Web.V3.EntityRenderer renderer;

		public override void RenderDescription(System.IO.TextWriter w, Option option)
		{
			RenderDescription (w, (EntitiesOption)option);
		}
		void RenderDescription(TextWriter w, EntitiesOption option)
		{
			w.Write(Name);

			w.Write(" ");
			int n=0;
			foreach(int id in option.List)
			{
				if(n>0) w.Write(", ");
			
				renderer.Render(w,id.ToString());
				
				//w.Write(id);
				n++;
			}
		}



		public EntitiesOptionFactory()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
