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

namespace SZ
{
	/// <summary>
	/// Summary description for M2.
	/// </summary>
	public partial class M2 : Kesco.Lib.Web.DataObjectModel.Web.V3.Page
	{
		protected override void Render(HtmlTextWriter w)
		{
			DataBind();
			base.Render (w);
		}
		public ArrayList x = new ArrayList();
		
		public ArrayList X {get{return x;}}
	

		protected void Page_Load(object sender, System.EventArgs e)
		{
					
		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			x.Add("123");
			x.Add("456");
			x.Add("746");
			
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
