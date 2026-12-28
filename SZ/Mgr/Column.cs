using System;
using System.IO;
namespace SZ.Mgr
{
	/// <summary>
	/// Summary description for Column.
	/// </summary>
	public class Column
	{
		string name;
		public string Name
		{
			get{return name;}
			set{name=value;}
		}
		public void RenderCell(TextWriter w)
		{
			w.Write("<td>");
			RenderCellInnerHtml(w);
			w.Write("</td>");
		}
		
		public virtual void RenderCellInnerHtml(TextWriter w)
		{
			
		}
		
		public Column()
		{
			//
			// TODO: Add constructor logic here
			//
		}
	}
}
