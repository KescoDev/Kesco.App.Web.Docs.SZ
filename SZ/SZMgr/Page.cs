using System;

namespace SZ.SZMgr
{
	/// <summary>
	/// Summary description for Page.
	/// </summary>
	public class Page:Mgr.Page
	{
		public override void CreateState(ref SZ.Mgr.State state)
		{
			state = new State();
		}

		
		public Page()
		{
			title="Служебные записки на оплату";
			filter = new Filter();
			
			
			
			
			//LeftMenuItems.Add(new LeftMenuItem("Фильтр",680,500));
			//LeftMenuItems.Add(new LeftMenuItem("Колонки",400,300));
			
			
		}
	}
}
