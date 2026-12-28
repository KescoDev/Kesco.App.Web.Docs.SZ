using System;
using System.Collections;
using System.IO;
using System.Web.UI;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
namespace SZ.Mgr
{
	/// <summary>
	/// Summary description for ListPage.
	/// </summary>
	public class Page:V3.Page
	{
		protected Filter filter;
		protected State state;
		
		protected string title="";

		public virtual void CreateState(ref State state)
		{
			state=new State();
		}

		
		protected override void V3_Init()
		{
			base.V3_Init ();
			
			if(!postRequest)

				if(postRequest)
					state = (State)Session["state"];
				else
				{
					CreateState(ref state);
					Session["state"]=state;
				}
		}

		
		ArrayList leftMenuItems = new ArrayList();
		
		public ArrayList LeftMenuItems {get{return leftMenuItems;}}
		
		public override void RenderTitle(TextWriter w){w.Write(title);} 
		
		protected override void Render(HtmlTextWriter w){this.Render2(w);} 
		
		public override void RenderBody(TextWriter w)
		{
			w.Write("\n<table style=\"BORDER-RIGHT-STYLE: none\" width=\"100%\" border=\"0\">");
			
			//header
			w.Write("\n<tr class=\"gridHeader\">");
			w.Write("<td colSpan=\"2\"><b>");
			w.Write(title);
			w.Write(state.PageSize);
			
			w.Write("<input type=\"text\" id=\"page\" onchanged=\"doSrvCmd('SetPageSize',this.value);\">");
			
			
			w.Write("</b></td>");
			w.Write("</tr>");
				

			
			//<tr>
			//	 </tr>
			
			w.Write("\n<tr>");
			w.Write("<td style=\"WIDTH: 1%\" rowSpan=\"2\">");
			w.Write("<div class=\"HMnu0\">");
			RenderLeftMenu(w);
			w.Write("\n</div></td></tr>");
			


				 
			w.Write("</table>");

			filter.Render(w);
		}

		
		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "OpenLeftMenuDialog": OpenLeftMenuDialog(int.Parse(ElCmd.GetAttribute("arg0"))); break;
				default: base.V3_ProcessClientCommand (name); break;
				case "Search": Search(); break;
				case "SetPageSize": 
					state.PageSize=int.Parse(El.GetAttribute("arg0")); 
					
					break;

			}
			
		}

		protected virtual void Search()
		{
			
					
		}
		void OpenLeftMenuDialog(int index)
		{
			StringWriter w = new StringWriter();
			LeftMenuItem item =(LeftMenuItem)leftMenuItems[index];
			item.Render(w);
			JS.Write("document.getElementById('leftTD').innerHTML={0};",AddJSArg(w.ToString()));
		}
		
		protected void RenderLeftMenu(TextWriter w)
		{
			w.Write("<table id=\"tabs\" style=\"MARGIN: 0px\">");
			
			LeftMenuItem item;
			for(int i=0; i<leftMenuItems.Count;i++)
			{ 
				item=(LeftMenuItem)leftMenuItems[i];
			
				w.Write("<tr id=\"tr{0}\">",i);
				w.Write("<td id=\"td{0}_1\" noWrap>",i);
				w.Write("<a class=\"Item\" style=\"WIDTH: 100px\""); 
				w.Write(" id=\"vkl{0}\" onclick=\"doSrvCmd('OpenLeftMenuDialog','{0}');\"",i);
				//w.Write(" onmouseover=\"this.style.cursor='hand';ShowTab({0});\"",i);
				w.Write(">&nbsp;");
		
				w.Write(item.Name);
				
				w.Write("</a>");
				w.Write("</td>");
			
				if(i==0)
					w.Write("<td id=\"leftTD\" rowspan=\"{0}\" vAlign=\"top\"></td>",leftMenuItems.Count);
			}
			
			w.Write("</table>");
		}
	}

	public class LeftMenuItem
	{
		int width;
		int height;
		string name;

		public string Name{get{return name;}}

		public int Width{get{return width;}}
		public int Height{get{return height;}}

		public virtual void Render(TextWriter w)
		{
			w.Write("<div id=\"leftDiv\" style=\"position:absolute;width:{0}px;height:{1}px\">",width,height);
			w.Write(width);
			w.Write("</div>");
		}

		public LeftMenuItem(string name, int width, int height)
		{
			this.name=name;
			this.width=width;
			this.height=height;
		}
	}

	public class ListPageState
	{
		
	}
}
