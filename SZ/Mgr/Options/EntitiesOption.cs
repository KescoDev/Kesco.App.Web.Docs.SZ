using System;
using System.Collections;

namespace SZ.Mgr
{
	/// <summary>
	/// Summary description for EntitiesOption.
	/// </summary>
	public class EntitiesOption:Option
	{
		
		ArrayList list;
		public ArrayList List
		{
			get{return list;}
		}
		
		public EntitiesOption()
		{
			list=new ArrayList();
		}
	}
}
