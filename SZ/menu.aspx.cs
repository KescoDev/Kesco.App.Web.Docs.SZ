using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Xml;

namespace docs.SZ
{
	/// <summary>
	/// Summary description for menu.
	/// </summary>
	public partial class menu : Kesco.Lib.Web.DataObjectModel.Web.V3.Page
	{
		public int maxRecords;
		public int startRecord;
		public int[] ids;
		protected void Page_Load(object sender, System.EventArgs e)
		{
			Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc d = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc("270709");
			d.Load();
			d.LoadData();
			Response.Write(d.FullName);
			
			Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DsoDoc filter = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DsoDoc();
			filter.Type.Add(2294);
			filter.Type.Add(2295);
			filter.Type.Add(2327);
			filter.Type.Add(2328);
			filter.Type.Add(2329);
			filter.Type.Enabled=true;
			

			
			startRecord =0;
			maxRecords= 100;
			ids = new int[maxRecords];
			//Kesco.Lib.Web.DataObjectModel.Env.Docs.FindДокументы(filter,ids,ref startRecord,ref maxRecords,MyContext.Docs.Документы);
		}
		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "Verify": 
					
					
					ElCmd.SetAttribute("popupContent","Hello World!");

					string s=@"
					
					document.popup_init();
					document.popup.show(0, 0, 200, 200, document.body);
					";
					
					ElCmd.SetAttribute("script",s);
					break;
				default:base.V3_ProcessClientCommand (name); break;
			
			}
			
		}



		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    
		}
		#endregion
	}
}
