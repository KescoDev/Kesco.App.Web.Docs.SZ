using System.Collections;
using System.Data;
using System.IO;
using System.Xml;
using Kesco.Lib.Log;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace Distrib
{
	public partial class DistribPlace : V3.Page
	{

		int Scale=0;
		protected override void V3_Init()
		{
			base.V3_Init ();

			if(!postRequest)
			{
				if(Request["ResOwn"]==null) throw new DetailedException("Не указан владелец ресурса", null, false);
				if(Request["Res"]==null) throw new DetailedException("Не указан ресурс", null, false);
				if(Request["Unit"]==null) throw new DetailedException("Не указана единица измерения", null, false);

				Resource.Value=Request["Res"];
				ResourceOwner.Value=Request["ResOwn"];
				Unit.Value=Request["Unit"];

				V2.Resources.Resource res=new V2.Resources.Resource(Request["Res"].ToString());
				Scale=res.GetScale4Unit(Request["Unit"],0);
				El.SetAttribute("Scale",Scale.ToString());
			}
			else
				Scale=int.Parse(El.GetAttribute("Scale"));
		}

		public void RenderOstatki(TextWriter w)
		{
			int IdRes =int.Parse(Request["Res"]);
			int IdResOwn=int.Parse(Request["ResOwn"]);
			int IdUnit =int.Parse(Request["Unit"]);

			DataTable ost=V2.Docs.MRIS.MRIS.GetOstatkiPlace(IdResOwn,IdRes,IdUnit);

			string places="";
			double itogo=0d;
			foreach (DataRow r in ost.Rows)
			{
				//место хранения
				w.Write("<tr><td>{0}</td>",r["МестоХранения"].ToString());
				places+=(places.Length==0?"":",")+r["КодМестаХранения"].ToString();

				//Свободно
				w.Write("<td nowrap align='right'>");
				RenderNumber(w,Kesco.Lib.Web.ConvertExtention.Convert.Double2Str((double)r["Свободно"], Scale), Scale);
				w.Write("</td>");
				itogo+=(double)r["Свободно"];

				//Количество набранное
				w.Write("<td><table width='100%' cellpadding=0 cellspacing=0 class='v3ctrl'><tr>");
				w.Write("<td nowrap width='100%' style='BORDER-RIGHT: gray 1px solid; BORDER-TOP: gray 1px solid; BORDER-LEFT: gray 1px solid; BORDER-BOTTOM: gray 1px solid' align='right'><span id='kol{0}' ></span>&nbsp;</td>",r["КодМестаХранения"]);
				w.Write("<td><input type='button' value='...' style='font-family:Verdana;font-size:8pt;width:20px;height:17px;' onclick='openDetail({0},{1})'></td>",r["КодМестаХранения"],Kesco.Lib.Web.ConvertExtention.Convert.Double2Str((double)r["Свободно"], 0));
				w.Write("</tr></table></td>");

				w.Write("</tr>");
			}
			w.Write("<tr><td><b>Итого</b></td><td align='right'><b>");
			RenderNumber(w,Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(itogo, Scale), Scale);
			w.Write("</b></td><td align='right'><b id='kolItogo'>&nbsp;</b></td>");
			El.SetAttribute("PlacesID",places);
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "GetDetail":		GetDetail(ElCmd.GetAttribute("arg0")); break;
				default: base.V3_ProcessClientCommand(name); break;
			}
		}

		/*
		  <root><r
		  sklad=13
		  ttr=12 -  тип транзакции
		  res - код ресурса
		  /></root>
		 */
		void GetDetail(string XmlDetail)
		{
			if(XmlDetail.Length==0) return;
			El.SetAttribute("XmlDetail",XmlDetail);

			XmlDocument doc=new XmlDocument();
			doc.LoadXml(XmlDetail);

			//Просуммируем количество по местам хранения
			SortedList listPlaces=new SortedList();
			foreach (string idPlace in El.GetAttribute("PlacesID").Split(','))
				listPlaces[idPlace]=0d;


			V2.Persons.Sklad2 sklad;
			foreach (XmlNode n in doc.SelectNodes("root/r"))
			{
				sklad=new V2.Persons.Sklad2(n.Attributes["sklad"].InnerText);

				if(listPlaces.Contains(sklad._Place))
					listPlaces[sklad._Place]=(double)listPlaces[sklad._Place]+double.Parse(n.Attributes["kol"].InnerText);
			}

			double itogo=0d;
			//вывод на экран
			StringWriter w;
			for(int i=0;i<listPlaces.Count;i++)
			{
				itogo+=(double)listPlaces.GetByIndex(i);
				//Выводим в ячейку
				w = new StringWriter();
				RenderNumber(w,Kesco.Lib.Web.ConvertExtention.Convert.Double2Str((double)listPlaces.GetByIndex(i), Scale), Scale);
				JS.Write("document.getElementById('kol"+listPlaces.GetKey(i)+"').innerText='"+w.ToString()+"';");
			}
			//Итого
			w = new StringWriter();
			RenderNumber(w,Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(itogo, Scale), Scale);
			JS.Write("document.getElementById('kolItogo').innerText='"+w.ToString()+"';");
		}
	}
}
