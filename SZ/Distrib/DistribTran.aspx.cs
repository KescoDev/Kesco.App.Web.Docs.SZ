using System;
using System.Data;
using System.IO;
using System.Xml;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Distrib
{
	public partial class DistribTran : V3.Page
	{


		DataTable ost=null;
		int Scale=0;


		protected override void V3_Init()
		{
			base.V3_Init ();

			if(postRequest)
			{
				if(El.Attributes["maxInventory"]!=null)	inventory.MaxValue=El.GetAttribute("maxInventory").Replace(".",",");
				if(El.Attributes["maxProcess"]!=null)	process.MaxValue=El.GetAttribute("maxProcess").Replace(".",",");
				if(El.Attributes["maxBuy"]!=null)		buy.MaxValue=El.GetAttribute("maxBuy").Replace(".",",");
				if(El.Attributes["maxTransfer"]!=null)	transfer.MaxValue=El.GetAttribute("maxTransfer").Replace(".",",");
			}
			else
			{
				if(Request["Res"]==null) throw new Kesco.Lib.Log.DetailedException("Не указан ресурс", null, false);
				if(Request["Sklad"]==null) throw new Kesco.Lib.Log.DetailedException("Не указан склад", null, false);
				inventory.SetFocus();

				Resource.Value=Request["Res"];
				V2.Resources.Resource res=new V2.Resources.Resource(Request["Res"].ToString());

				Unit.Value=Request["Unit"];
				inventory.MaxScale=inventory.MinScale=
				buy.MaxScale=buy.MinScale=
				process.MaxScale=process.MinScale=
				transfer.MaxScale=transfer.MinScale=
				itogo.MaxScale=itogo.MinScale=
				itogoRaschet.MaxScale=itogoRaschet.MinScale=
				Available.MaxScale=Available.MinScale=Scale=res.UnitScale;

				Available.Value=(Request["Available"]!=null)?Request["Available"]:"0";
				Sklad.Value=Request["Sklad"];
				int IdResOwn=int.Parse(Request["ResOwn"]);

				ost=V2.Docs.MRIS.MRIS.GetOstatkiTypeTran(IdResOwn,Sklad.ValueInt,Resource.ValueInt,Unit.ValueInt);

				object sum = ost.Compute("sum(Количество)","");
				if(sum!=DBNull.Value)
					itogoRaschet.Value=Kesco.Lib.Web.ConvertExtention.Convert.Double2Str((double)sum, 0);
				else
					itogoRaschet.Value="0";
			}

			process.V3EV_Changed+=new V3.ChangedEventHandler(V3EV_Changed);
			buy.V3EV_Changed+=new V3.ChangedEventHandler(V3EV_Changed);
			inventory.V3EV_Changed+=new V3.ChangedEventHandler(V3EV_Changed);
			transfer.V3EV_Changed+=new V3.ChangedEventHandler(V3EV_Changed);


			//Надо перенести в !postRequest когда будет исправлена ошибка в ResourceOwner
			//Место хранения отправителя
			V3.Dso4Select.Simple dsoSP=new V3.Dso4Select.Simple();
			dsoSP.IDColumn="КодМестаХранения";
			dsoSP.NameColumn="МестоХранения";
			dsoSP.ConnectionString=Kesco.Lib.Web.DataObjectModel.Env.Persons.ConnectionString;
			dsoSP.SqlQuery="SELECT МестоХранения,КодМестаХранения FROM МестаХранения";

			StoragePlace.DataSource=dsoSP;
			V2.Persons.Sklad2 sklad=new V2.Persons.Sklad2(Request["Sklad"]);
			StoragePlace.Value=sklad._Place;
			ResourceOwner.Value=sklad._Rasporyaditel;
		}

		public void RenderClientCode(TextWriter w,int typeTran)
		{
			DataRow []rows=ost.Select("ТипТранзакции="+typeTran);
			if(rows.Length==0) w.Write("&nbsp;");
			else
			{
				if(rows.Length>1) throw new Exception("Неправильно получены остатки на складе.");
				RenderNumber(w,Kesco.Lib.Web.ConvertExtention.Convert.Double2Str((double)rows[0]["Количество"], Scale), Scale);
			}
		}

		protected override  void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "GetDetail":		GetDetail(ElCmd.GetAttribute("arg0")); break;
				default: base.V3_ProcessClientCommand(name); break;
			}
		}

		void GetDetail(string XmlDetail)
		{
			if(XmlDetail.Length==0) return;
			El.SetAttribute("XmlDetail",XmlDetail);

			XmlDocument doc=new XmlDocument();
			doc.LoadXml(XmlDetail);
			XmlNode node;

			node=doc.SelectSingleNode("root/r[@sklad="+Sklad.Value+" and @ttr=11]");
			if(node!=null)
			{
				process.Value=node.Attributes["kol"].InnerText;
				process.RefreshRequired=true;
			}

			node=doc.SelectSingleNode("root/r[@sklad="+Sklad.Value+" and @ttr=12]");
			if(node!=null)
			{
				buy.Value=node.Attributes["kol"].InnerText;
				buy.RefreshRequired=true;
			}

			node=doc.SelectSingleNode("root/r[@sklad="+Sklad.Value+" and @ttr=13]");
			if(node!=null)
			{
				transfer.Value=node.Attributes["kol"].InnerText;
				transfer.RefreshRequired=true;
			}

			node=doc.SelectSingleNode("root/r[@sklad="+Sklad.Value+" and @ttr=14]");
			if(node!=null)
			{
				inventory.Value=node.Attributes["kol"].InnerText;
				inventory.RefreshRequired=true;
			}
			CalcSum();
		}


		void SetValXML(XmlDocument doc,string ttr,string val)
		{
			if(val.Length>0)
			{
				XmlElement el=doc.CreateElement("r");
				el.SetAttribute("ttr",ttr);			//ТипТранзакции
				el.SetAttribute("kol",val);	//количество
				el.SetAttribute("sklad",Request["Sklad"].ToString()); // склад
				doc.DocumentElement.AppendChild(el);
			}

		}

		void CalcSum()
		{
			double sum=0d;
			if(inventory.Value.Length>0)	sum+=(double)inventory.ValueDouble_;
			if(buy.Value.Length>0)			sum+=(double)buy.ValueDouble_;
			if(transfer.Value.Length>0)		sum+=(double)transfer.ValueDouble_;
			if(process.Value.Length>0)		sum+=(double)process.ValueDouble_;
			itogo.Value=Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(sum, 0);


			string XmlDetail=El.GetAttribute("XmlDetail");
			XmlDocument doc=new XmlDocument();
			doc.LoadXml(XmlDetail);

			//Удалим старые значения по этому складу
			foreach(XmlNode n in doc.SelectNodes("root/r[@sklad="+Sklad.Value+"]"))
				doc.DocumentElement.RemoveChild(n);

			//запишем новые
			SetValXML(doc,"11",process.Value);
			SetValXML(doc,"12",buy.Value);
			SetValXML(doc,"13",transfer.Value);
			SetValXML(doc,"14",inventory.Value);

			El.SetAttribute("XmlDetail",doc.OuterXml);
		}

		private void V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			CalcSum();
		}
	}
}
