using System;
using System.IO;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
namespace SZ
{
	/// <summary>
	/// Summary description for nlg.
	/// </summary>
	public partial class NlgPage : V3.Page
	{
		
		protected override void V3_Init()
		{
		
		}
		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "Edit": V3CS_Alert(ElCmd.GetAttribute("arg0")); break;
				default: base.V3_ProcessClientCommand (name); break;
			}
			
		}
		

	}
}
