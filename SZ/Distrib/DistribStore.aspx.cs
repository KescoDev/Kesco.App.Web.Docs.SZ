using System.Collections;
using System.Data;
using System.IO;
using System.Xml;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Distrib
{
	public partial class DistribStore : V3.Page
	{

		int Scale=0;
		protected override void V3_Init()
		{
			base.V3_Init ();

			if(Request["MesHr"]==null) throw new Kesco.Lib.Log.DetailedException("Не указано место хранения", null, false);

			//Место хранения отправителя
			V3.Dso4Select.Simple dsoSP=new V3.Dso4Select.Simple();
			dsoSP.IDColumn="КодМестаХранения";
			dsoSP.NameColumn="МестоХранения";
			dsoSP.ConnectionString=Kesco.Lib.Web.DataObjectModel.Env.Persons.ConnectionString;
			dsoSP.SqlQuery="SELECT МестоХранения,КодМестаХранения FROM МестаХранения";
			StoragePlace.DataSource=dsoSP;


			if(!postRequest)
			{
				if(Request["Res"]==null) throw new Kesco.Lib.Log.DetailedException( "Не указан ресурс", null, false );
				if(Request["ResOwn"]==null) throw new Kesco.Lib.Log.DetailedException( "Не указан владелец ресурса", null, false );

				StoragePlace.Value=Request["MesHr"];
				Resource.Value=Request["Res"];
				ResourceOwner.Value=Request["ResOwn"];

				V2.Resources.Resource res=new V2.Resources.Resource(Request["Res"].ToString());
				Unit.Value=Request["Unit"];
				Scale=res.GetScale4Unit(Request["Unit"],0);
				El.SetAttribute("Scale",Scale.ToString());

				Available.Value=(Request["Available"]!=null)?Request["Available"]:"0";
				Available.MaxScale=Available.MinScale=Scale;
			}
			else
				Scale=int.Parse(El.GetAttribute("Scale"));

		}


		public void RenderOstatki(TextWriter w)
		{
			int IdPlace=int.Parse(Request["MesHr"]);
			int IdRes =int.Parse(Request["Res"]);
			int IdResOwn=int.Parse(Request["ResOwn"]);
			int IdUnit =int.Parse(Request["Unit"]);

			DataTable ost=V2.Docs.MRIS.MRIS.GetOstatkiSklad(IdResOwn,IdPlace,IdRes,IdUnit);
			V3.Sklad sklad=new V3.Sklad();
			sklad.ID="sklad";
			sklad.Page = this;
			sklad.ReadOnly=true;
			v3Controls.Add(sklad.ID,sklad);

			string stores="";
			foreach (DataRow r in ost.Rows)
			{
				//склад
				w.Write("<tr><td>");
				sklad.Value=r["КодСклада"].ToString();
				sklad.RenderContent(w);
				w.Write("</td>");
				stores+=(stores.Length==0?"":",")+sklad.Value;

				//Расчетный остаток
				w.Write("<td nowrap align='right'>");
				RenderNumber(w,Kesco.Lib.Web.ConvertExtention.Convert.Double2Str((double)r["Количество"], Scale), Scale);
				w.Write("</td>");

				//Количество набранное
				w.Write("<td><table width='100%' cellpadding=0 cellspacing=0 class='v3ctrl'><tr>");
				w.Write("<td nowrap width='100%' style='BORDER-RIGHT: gray 1px solid; BORDER-TOP: gray 1px solid; BORDER-LEFT: gray 1px solid; BORDER-BOTTOM: gray 1px solid' align='right'><span id='kol{0}' ></span>&nbsp;</td>",sklad.Value);
				w.Write("<td><input type='button' value='...' style='font-family:Verdana;font-size:8pt;width:20px;height:17px;' onclick='openDetail({0})'></td>",sklad.Value);
				w.Write("</tr></table></td>");

				w.Write("</tr>");
			}
			El.SetAttribute("StoresID",stores);
		}

		protected override  void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "GetDetail": GetDetail(ElCmd.GetAttribute("arg0")); break;
				default: base.V3_ProcessClientCommand(name); break;
			}
		}

		//Формат <root><r id=КодДвиженияНаСкладе tran=КодТипаТранзакции sklad=КодСклада kol=Количество/></root>
		void GetDetail(string XmlDetail)
		{
			if(XmlDetail.Length==0) return;
			XmlDocument doc=new XmlDocument();
			doc.LoadXml(XmlDetail);

			//Просуммируем количество по складам
			SortedList listStores=new SortedList();
			foreach (string idStore in El.GetAttribute("StoresID").Split(','))
				listStores[idStore]=0d;

			double kol=0;
			foreach (XmlNode n in doc.SelectNodes("root/r"))
			{
				if(listStores.Contains(n.Attributes["sklad"].InnerText))
				{
					kol=(double)listStores[n.Attributes["sklad"].InnerText];
					listStores[n.Attributes["sklad"].InnerText]=kol+double.Parse(n.Attributes["kol"].InnerText);
				}
			}

			//вывод на экран
			for(int i=0;i<listStores.Count;i++)
			{
				//Выводим в ячейку
				StringWriter w = new StringWriter();
				RenderNumber(w,Kesco.Lib.Web.ConvertExtention.Convert.Double2Str((double)listStores.GetByIndex(i), Scale), Scale);
				JS.Write("document.getElementById('kol"+listStores.GetKey(i)+"').innerText='"+w.ToString()+"';");
			}

			El.SetAttribute("XmlDetail",XmlDetail);
		}

	}
}
