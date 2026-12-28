using System;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace sz.Controls
{
	public class DistributionListSelectedEventArgs : EventArgs
	{
		public int SelectedID;

		public DistributionListSelectedEventArgs() : base() 
		{
		}

		public DistributionListSelectedEventArgs(int selectedID) : base() 
		{
			this.SelectedID = selectedID;
		}
	}

	public delegate void DistributionListSelectedEventHandler (Object sender, DistributionListSelectedEventArgs e);

	/// <summary>
	/// Summary description for DistributionListButton.
	/// </summary>
	public class DistributionListButton : V3.Button
	{

		private System.Resources.ResourceManager resx = new System.Resources.ResourceManager(
			"sz.Controls.Resources.Container", 
			System.Reflection.Assembly.GetExecutingAssembly()
			);

		public event DistributionListSelectedEventHandler Selected;

		protected virtual void OnDistributionListSelected( DistributionListSelectedEventArgs e )
		{
			if (Selected != null) Selected(this, e);
		}


		protected DataTable dt;
		protected IDistributionListDSO dataSource;

		public IDistributionListDSO DataSource
		{
			get { return dataSource; }
		}

		protected virtual void CreateDataSource() 
		{
			dataSource = new DistributionListDSO();
		}

		public DistributionListButton() : base()
		{
			//
			// TODO: Add constructor logic here
			//
			CreateDataSource();
		}

		protected virtual void FillDataTable(bool clear)
		{
			if( clear ) dt = null;


			if( dt == null ) dt = dataSource.GetData();
			else
			{
				DataTable dt0;
				dt0 = dataSource.GetData();
				if( dt0.Rows.Count > 0 ) dt.Rows.Add(dt0.Rows[0].ItemArray);
			}
		}

		public override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "click": 
					SearchInternal(); 
					break;
				case "Selected":
					string sid = Page.ElCmd.GetAttribute( "arg2" );
					if( Regex.IsMatch( sid, "^\\d+$" ) )
					{
						OnDistributionListSelected( new DistributionListSelectedEventArgs(Int32.Parse(sid)) );
					}
					break;
				default:
					base.V3_ProcessClientCommand (name); break;
			}
			
		}

		public override void RenderContent(System.IO.TextWriter w)
		{
			w.Write(@"
					<input type='button' value='{1}' 
						title='{2}'
						style='text-align: left;
							BACKGROUND: url(/Styles/ScrollDownEnabled.gif) no-repeat center right;
							width: 140px; height: 17px; font-size: 10px;
						' 
						onclick=""if(document.activeElement==this) doSrvCmd('V3EV_Control','{0}', 'click');""  
						/>
					", 
					ID,
					resx.GetString("DistributionListButton_FromDistributionList"),
					resx.GetString("DistributionListButton_AddFromDistributionList")
				);
		}

		protected virtual void SearchInternal()
		{
			FillDataTable(true);

			StringWriter w = new StringWriter();
			int h = 0; //высота списка в пикселах
			RenderDropDownList( w, ref h );
			h = Math.Min( h, 100 );
			string s = String.Format("<div id=\"mainDiv\"  style=\"font-size: 8px; font-family: Verdana; width:100%;height: {1}px; overflow:auto;\" >{0}</div>", w, h);
			V3CS_ShowPopup( ID, s, ID, 440, h );

		}

		protected void V3CS_ShowPopup( string name, string content, string bindControlName, int width, int height )
		{
			Page.JS.Write(@"
						var cnt = document.getElementById('{0}');
						document.popup_init({1});
						document.popup.show(cnt.offsetWidth - {2}-5, cnt.offsetHeight, Math.max(cnt.offsetWidth, {2}), Math.min({3}, 440),cnt);
						event.returnValue=false;
					"
					, bindControlName 
					, Page.AddJSArg(content)
					, width, height
				);
		}

		protected virtual void RenderDropDownList( TextWriter w, ref int h )
		{
			h += 6; //на div и table
			w.Write( "<Table width='100%' cellspacing='0' cellpadding='2' style='font-family:Arial;font-size:9pt'>" );
			if (dt.Rows.Count > 0) 
			{
				for( int i = 0; i < dt.Rows.Count; i++ )
				{
					RenderDropDownItem( w, dt.Rows[ i ], ref h );
				}
			} 
			else 
			{
				w.Write("<tr><td>- {0} -</td></tr>", resx.GetString("DistributionListButton_NoDistributionList"));
				w.Write("<tr><td align='right'><small>{0}</small></td></tr>", resx.GetString("DistributionListButton_Hint"));
			}
			w.Write( "</Table>" );
			h += 100;
		}

		protected virtual void RenderDropDownItem( TextWriter w, DataRow row, ref int h )
		{
			h += 18;

			w.Write( @"<tr popup_cmd=""
						el=getControlElement('{0}');
						document.popup.hide();
						doSrvCmd('V3EV_Control','{0}','Selected','{1}');
					"">",
					ID, 
					dataSource.GetID( row ) 
				);

			dataSource.RenderCurrentItem( w, row, ref h );

			w.Write( "</tr>" );
		}




	}
}
