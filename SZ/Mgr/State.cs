using System;

namespace SZ.Mgr
{
	/// <summary>
	/// Summary description for State.
	/// </summary>
	public class State
	{
		int pageSize;
		int pageIndex;

		public int PageSize
		{
			get{return pageSize;}
			set{pageSize=value;}
		}
		public int PageIndex
		{
			get{return pageIndex;}
			set{pageIndex=value;}
		} 
		
		
		public State()
		{
			pageSize=30;
			pageIndex=0;
		}
	}
}
