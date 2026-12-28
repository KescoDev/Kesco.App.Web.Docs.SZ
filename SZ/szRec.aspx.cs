using System;
using System.Collections;
using System.Web;
using System.Web.UI;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3= Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace SZ
{
	public partial class szRec : V3.DocPage
	{
		protected V2.Docs.SZ.SZRec sz ;

		public string XmlData
		{
			get { return HttpUtility.HtmlAttributeEncode(sz.XmlData); }
		}


		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc=sz=new V2.Docs.SZ.SZRec(EntityID.ToString());
			if(doc.New) sz._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);
			foreach(V2.Docs.SZ.SZRec.Position pos in sz.Positions) pos.LongLiver=true;
             
		}

		protected override void Render(HtmlTextWriter w)
		{
			DataBind();
			base.Render (w);
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "Record" : sz.Record(); break;
				default: base.V3_ProcessClientCommand (name); break;
			}
		}

		protected override void V3_Init()
		{
			base.V3_Init();

			if(postRequest)
			{
				if(El.GetAttribute("xmlData").Length>0)
					sz.XmlData=El.GetAttribute("xmlData");
			}
			V3.Dso4Select.Simple dso = new V3.Dso4Select.Simple();
			dso.SqlQuery="SELECT * FROM "+V2.Docs.SZ.SZRec.RecordingDevice.tableName;
			dso.IDColumn=V2.Docs.SZ.SZRec.RecordingDevice.keyName;
			dso.NameColumn="УстройствоЗаписи";
			dso.ConnectionString = Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString;
			Device.DataSource = dso;
			
			Purpose.Binder = new V3.Binder(sz,"_Purpose");
			Device.Binder = new V3.Binder(sz,"_Device");

			Purpose.ReadOnly =
			Device.ReadOnly = sz.Signed;
		}


		protected override void CheckBeforeSave(Hashtable ht)
		{
			base.CheckBeforeSave(ht);

			//проверка заполненности обязательных полей
			if(sz._Positions.Length==0) ht["X51"]=new V3.OnCheckNotification("Небходимо указать файлы для записи.",true);
			//if (!CheckNecessaryFields()) return;
		}

	}
}