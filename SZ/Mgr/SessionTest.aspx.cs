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
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
namespace SZ.Mgr
{
	/// <summary>
	/// Summary description for SessionTest.
	/// </summary>
	public partial class SessionTest : V3.Page
	{
		//здесь должны быть элементы управления связанные с данными

		
		
		
		public class MyState
		{
			public int id;
			public DateTime lastRequest;
			public Guid sid = Guid.NewGuid();
		}
		public MyState st;
		protected void Page_Load(object sender, System.EventArgs e)
		{
			string sid=Request.QueryString["sid"]; //id в HashТаблице
			
			st=(MyState)Session[sid];
			
			if(st==null)
			{	
				st = new MyState();
				st.id = int.Parse(Request.QueryString["id"]);
				st.lastRequest=DateTime.Now;
				Session[st.sid.ToString()]=st;
				Response.Redirect("SessionTest.aspx?sid="+st.sid.ToString(), false);
			}
			st.lastRequest=DateTime.Now;
			SessionRenewInterval=120000;

			

			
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

