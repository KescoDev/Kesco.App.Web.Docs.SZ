using System;
using System.Data;
using System.Text.RegularExpressions;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace docs.SZ
{
	public partial class master : Kesco.Lib.Web.DataObjectModel.Web.V3.Page
	{
		bool isInDocView = false;                       //страница открыта в DocView

		bool forward = true;
		string div;

		int nalogType = 0;
		int type = 0;
		int szType = 0;


		protected void Page_Load(object sender, System.EventArgs e)
		{
			// Put user code to initialize the page here
		}

		protected override void V3_Init()
		{
			base.V3_Init();

			if (!postRequest)
			{

				isInDocView = "yes".Equals(Request.QueryString["docview"]);

				int currentperson = 0;
				GetQueryStringParameter("currentperson", ref currentperson);
				if (currentperson > 0)
				{
					Platelschik.Value = currentperson.ToString();
					Platelschik.SetFocus();
				}

				SetDivPlatelshik();
			}
			else
			{
				isInDocView = bool.Parse(El.GetAttribute("isInDocView"));

				div = El.GetAttribute("div");
				type = int.Parse(El.GetAttribute("type"));
				nalogType = int.Parse(El.GetAttribute("nalogType"));
				szType = int.Parse(El.GetAttribute("szType"));
			}

			Platelschik.NextControl = "btNext";
			Platelschik.DataSource.ValidAt.Value = DateTime.Today;
			Platelschik.DataSource.ValidAt.Enabled = true;
			Platelschik.DataSource.ValidAt.Fixed = true;
			//Platelschik.DataSource.AllBProject.Enabled=true;
			//Platelschik.DataSource.AllBProject.Fixed=true;

			Poluchatel.NextControl = "btNext";
			Poluchatel.DataSource.ValidAt.Value = DateTime.Today;
			Poluchatel.DataSource.ValidAt.Enabled = true;
			Poluchatel.DataSource.ValidAt.Fixed = true;

			Valyuta.NextControl = "DefaultAction";

			PoluchatelBank.NextControl = "DefaultAction";

			PoluchatelRS.NextControl = "DefaultAction";

			Poluchatel.V3EV_Changed += new V3.ChangedEventHandler(Poluchatel_V3EV_Changed2);
			Valyuta.V3EV_KeyPressed_Enter += new EventHandler(Valyuta_V3EV_KeyPressed_Enter);
			PoluchatelBank.V3EV_KeyPressed_Enter += new EventHandler(Valyuta_V3EV_KeyPressed_Enter);
			PoluchatelRS.V3EV_KeyPressed_Enter += new EventHandler(Valyuta_V3EV_KeyPressed_Enter);
		}




		protected override void V3_SaveState()
		{
			El.SetAttribute("isInDocView", isInDocView.ToString());

			El.SetAttribute("div", div);
			El.SetAttribute("type", type.ToString());
			El.SetAttribute("nalogType", nalogType.ToString());
			El.SetAttribute("szType", szType.ToString());

			El.SetAttribute("btPrev", div.Equals("divPlatelshik") ? "none" : "inline");
			El.SetAttribute("btNext", div.Equals("divFinal") ? "none" : "inline");
			El.SetAttribute("btDone", div.Equals("divFinal") ? "inline" : "none");

			El.SetAttribute("Platelshik", PlatelshikText);
			El.SetAttribute("Poluchatel", PoluchatelText);
			//El.SetAttribute("PoluchatelRS",PoluchatelRSText);
			El.SetAttribute("PoluchatelBank", PoluchatelBankText);

			base.V3_SaveState();

			JS0.Write("refresh();");
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "NewRS":



					if (Poluchatel.Value.Length == 0) break;

					//проверяем права пользователя
					V2.Person pol = new V2.Person(Poluchatel.Value);
					if (pol.Unavailable) return;

					if (!Regex.IsMatch(pol._AccItems, "(^|,)(19|20)(,|$)"))
					{
						if (pol.Checked) V3CS_Alert("Лицо проверено. Для добавления счета\nнеобходимо обратиться к администратору лиц.");
						else V3CS_Alert("Лицо не проверено. Для добавления счета\nнеобходимо обратиться к ответственным сотрудникам или секретарям.");
						return;
					}


					V2.Persons.DsoSklad f = new Kesco.Lib.Web.DataObjectModel.Business.V2.Persons.DsoSklad();
					if (f.Rasporyaditel.Enabled = Poluchatel.Value.Length > 0)
					{
						f.Rasporyaditel.Add(int.Parse(Poluchatel.Value));
						f.Rasporyaditel.Fixed = true;
					}
					if (f.Hranitel.Enabled = PoluchatelBank.Value.Length > 0)
						f.Hranitel.Add(int.Parse(PoluchatelBank.Value));
					if (f.Resource.Enabled = Valyuta.Value.Length > 0)
						f.Resource.Add(int.Parse(Valyuta.Value));


					string url = Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters["store_form"] + "?id=0&return=1";
					if (Valyuta.Value.Length > 0)
						if (Valyuta.Value.Equals("183")) url += "&_storeType=1";
						else url += "&_storeType=2";

					f.SaveToUrl(ref url);

					string par = "center:yes;status:no;help:no;resizable:yes;";

					JS.Write("doSrvCmd('NewRSComplete',Kesco.windowShowModalDialog({0},null,{1}));", AddJSArg(url), AddJSArg(par));
					break;
				case "NewRSComplete":

					DialogReturn ret = GetDialogReturn(ElCmd.GetAttribute("arg0"));
					if (ret.Success)
					{

						V2.Persons.DsoSklad dso = new V2.Persons.DsoSklad();
						dso.IDs.Add(ret.Code);
						dso.IDs.Enabled = true;
						DataTable dt = dso.GetData();
						if (dt.Rows.Count == 1)
						{


							DataRow row = dt.Rows[0];

							Poluchatel.Value = dso.GetRasporyaditel(row);
							PoluchatelBank.Value = dso.GetHranitel(row);
							PoluchatelRS.Value = ret.Code.ToString();
							Valyuta.Value = dso.GetResource(row);
							RefreshPoluchatelRS();

							if (div.Length > 0) JS0.Write("document.getElementById('{0}').style.display='none';", div);
							SetDivPoluchatelRS();
							if (div.Length > 0) JS0.Write("document.getElementById('{0}').style.display='block';", div);
						}
					}

					break;
				case "Next": GoNext(); break;
				case "Prev": forward = false; GoNext(); break;
				case "Done": Done(); break;
				default: base.V3_ProcessClientCommand(name); break;
			}
		}


		protected override void OnDefaultAction()
		{
			GoNext();
		}

		void GoNext()
		{
			if (div.Length > 0) JS0.Write("document.getElementById('{0}').style.display='none';", div);
			switch (div)
			{
				case "divPlatelshik":
					if (forward)
						if (Platelschik.ValueIsUndefined) V3CS_Alert("Необходимо указать плательщика.");
						else SetDivType();
					break;


				case "divType":
					if (forward)
						switch (type)
						{
							case 1: SetDivPoluchatel(); break;
							case 2: nalogType = 1; SetDivFinal(); break;
							default:
								V3CS_Alert("Необходимо указать вид платежа");
								V3CS_SetFocus("typeC");
								break;
						}
					else
						SetDivPlatelshik();
					break;



				case "divPoluchatel":
					if (forward)
						if (Poluchatel.ValueIsUndefined)
						{
							V3CS_Alert("Необходимо указать получателя.");
							Poluchatel.SetFocus();
						}
						else SetDivValyuta();
					else SetDivType();
					break;

				case "divValyuta":
					if (forward)
						if (Valyuta.ValueIsUndefined)
						{
							V3CS_Alert("Необходимо указать валюту платежа.");
							Valyuta.SetFocus();
						}
						else SetDivPoluchatelBank();
					else SetDivPoluchatel();
					break;

				case "divPoluchatelBank":
					if (forward)
						if (PoluchatelBank.ValueIsUndefined)
						{
							V3CS_Alert("Необходим банк получателя.");
							PoluchatelBank.SetFocus();
						}
						else SetDivPoluchatelRS();
					else SetDivValyuta();
					break;


				case "divPoluchatelRS":
					if (forward)
						if (PoluchatelRS.ValueIsUndefined) V3CS_Alert("Необходим счет получателя.");
						else SetDivFinal();
					else SetDivPoluchatelBank();
					break;


				case "divNalogType":
					if (forward)
						if (nalogType == 0)
						{
							V3CS_Alert("Необходимо выбрать вид налогового платежа.");
							V3CS_SetFocus("nalogOther");
						}
						else SetDivFinal();
					else SetDivType();
					break;

				case "divFinal":
					if (!forward)
						switch (type)
						{
							case 1: SetDivPoluchatelRS(); break;
							case 2: SetDivType(); break;
							default: V3CS_Alert("Необходимо указать вид платежа"); break;
						}
					break;
			}
			if (div.Length > 0) JS0.Write("document.getElementById('{0}').style.display='block';", div);
		}

		void SetDivPlatelshik()
		{
			div = "divPlatelshik";
			if (!forward || Platelschik.ValueIsUndefined) Platelschik.SetFocus();
		}
		void SetDivType()
		{
			div = "divType";
			V3CS_SetFocus("typeC");
		}
		void SetDivPoluchatel()
		{
			div = "divPoluchatel";
			Poluchatel.SetFocus();
		}
		void SetDivValyuta()
		{
			div = "divValyuta";
			if (forward)
			{
				Valyuta.Items.Clear();
				DataTable dt = Kesco.Lib.Web.DataObjectModel.Env.Resources.GetCurrencyList();
				foreach (DataRow row in dt.Rows)
				{
					Valyuta.Items.Add(row["ID"].ToString(), (string)row["Name"]);
					Valyuta.RefreshItems();
				}
			}
			Valyuta.SetFocus();
		}



		void SetDivPoluchatelBank()
		{
			div = "divPoluchatelBank";
			//if(forward)
			{

				string sql = @"
SELECT T0.КодЛица, T0.Кличка FROM vwЛица T0
JOIN [Справочники].[dbo].vwКарточкиЮрЛиц T2 on T2.[КодЛица]= T0.[КодЛица] AND T2.От <= getdate() AND T2.До > getdate()
WHERE EXISTS(
		SELECT * FROM vwСклады TI
		WHERE TI.КодХранителя = T0.КодЛица AND КодРаспорядителя = " + Poluchatel.ValueInt + " AND КодРесурса = " + Valyuta.ValueInt + @" AND КодТипаСклада < 11
			AND ISNULL(TI.От,'19800101')<=GETDATE() AND ISNULL(TI.До,'20500101') > GETDATE() AND NOT (TI.Склад = '_____________________' AND TI.IBAN = '_____________________')
	) 
ORDER BY Кличка";

				//				V2.Persons.SkladFilter filter = new V2.Persons.SkladFilter();
				//				filter.Rasporyaditel.Set(Poluchatel.ValueInt);
				//				filter.Rasporyaditel.Enabled=true;
				//				filter.Resource.Add(Valyuta.ValueInt);

				//				V2.Persons.PersonFilter filter = new V2.Persons.PersonFilter();
				//				filter.BankOf.Set(Poluchatel.ValueInt);
				//				filter.BankOf.Enabled=true;	

				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(sql, dt);
				//V2.Persons.RefPerson p;
				PoluchatelBank.Items.Clear();
				foreach (DataRow row in dt.Rows)
				{
					//p=row;
					PoluchatelBank.Items.Add(row["КодЛица"].ToString(), row["Кличка"].ToString());
				}

				if (PoluchatelBank.Items.Count == 0) PoluchatelBank.Value = ""; //сбрасываем
				if (PoluchatelBank.Items.Count == 1) PoluchatelBank.Value = PoluchatelBank.Items.GetKey(0);
				PoluchatelBank.RefreshItems();

			}

			PoluchatelBank.SetFocus();
		}
		void SetDivPoluchatelRS()
		{
			div = "divPoluchatelRS";

			if (forward)
			{
				RefreshPoluchatelRS();

			}
			PoluchatelRS.SetFocus();
		}
		void SetDivNalogType()
		{
			div = "divNalogType";
			if (nalogType == 2) V3CS_SetFocus("nalogESN");
			else V3CS_SetFocus("nalogOther");
		}
		void SetDivFinal()
		{
			div = "divFinal";
			V3CS_SetFocus("btDone");
			JS.Write("document.getElementById('divFinal').innerHTML={0};", AddJSArg(GetFinalDescription()));
		}
		string GetFinalDescription()
		{
			V2.Persons.Sklad2 poluchatelRS = null;
			if (!PoluchatelRS.ValueIsUndefined) poluchatelRS = new V2.Persons.Sklad2(PoluchatelRS.Value);



			if (type == 2)
				if (nalogType == 1) szType = 2328;      //Налоги
				else szType = 2329;                             //Налоги ЕСН
			else
				if (poluchatelRS.Resource.ID == Kesco.Lib.Web.DataObjectModel.Env.RusCurrencyID) //счет рублевый?
				if (Kesco.Lib.Web.DataObjectModel.Env.RusAreaID.ToString().Equals(poluchatelRS.Hranitel._Area)) szType = 2294;  //Банк резидент (рублевая)
				else szType = 2327;                                                                                                             //Рублевая нерезиденту
			else szType = 2295;                             //Валютная





			System.IO.StringWriter w = new System.IO.StringWriter();
			w.Write("Создается документ:<br><br>");
			w.Write("<b>");
			Kesco.Lib.Web.DocTypes.DocType t = new Kesco.Lib.Web.DocTypes.DocType(szType.ToString());
			w.Write(t.Name);
			w.Write("</b>");


			w.Write("<br><br>плательщик: " + PlatelshikText);

			if (type == 1)
			{
				w.Write("<br><br>получатель: " + PoluchatelText);
				w.Write("<br>банк: " + PoluchatelBankText);
				w.Write("<br>счет: " + PoluchatelRSText);
			}


			return w.ToString();

		}
		void Done()
		{
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			V2.Docs.Doc doc = new V2.Docs.Doc("");
			doc._Type = szType.ToString();
			doc._Date = DateTime.Today.ToString("yyyyMMdd");
			doc.GenerateNumber = true;
			//doc._Editor=doc._DataEditor=p._CurrentEmployee;
			//doc._Edited=doc._DataEdited=DateTime.Now.ToString("yyyyMMddHHmmss");

			doc._Person1 = Platelschik.Value;

			if (type == 1)
			{
				doc._Person2 = Poluchatel.Value;
				doc._Sklad1 = PoluchatelRS.Value;
			}

			switch (szType)
			{
				case 2294:
				case 2295:
				case 2327:
					doc._Person1 = "";
					doc._Person2 = "";
					doc._Person3 = Platelschik.Value;
					doc._Person4 = Poluchatel.Value;
					break;

			}
			if (szType == 2295)
			{
				doc._Resource1 = doc._Resource2 = doc.Sklad1._Resource;
			}
			else
			{
				doc._Resource1 = Kesco.Lib.Web.DataObjectModel.Env.RusCurrencyID.ToString();
			}



			string q = "?" + doc.Serialize();
			if (isInDocView) q += "&docview=yes";
			switch (szType)
			{
				case 2294: V3CS_Navigate("sz1.aspx" + q); break;
				case 2327: V3CS_Navigate("sz2.aspx" + q); break;
				case 2295: V3CS_Navigate("sz3.aspx" + q); break;
				case 2328: V3CS_Navigate("sz4.aspx" + q); break;
				case 2329: V3CS_Navigate("sz5.aspx" + q); break;
			}

		}



		public string PlatelshikText
		{
			get
			{
				if (Platelschik.ValueIsUndefined) return "";
				return (new V2.Person(Platelschik.Value))._Name;
			}
		}
		public string PoluchatelText
		{
			get
			{
				if (Poluchatel.ValueIsUndefined) return "";
				return (new V2.Person(Poluchatel.Value))._Name;

			}
		}
		public string PoluchatelBankText
		{
			get
			{
				if (PoluchatelBank.ValueIsUndefined) return "";
				return (new V2.Person(PoluchatelBank.Value))._Name;
			}
		}
		public string PoluchatelRSText
		{
			get
			{
				if (PoluchatelRS.Value.Length == 0) return "";
				V2.Persons.Sklad2 rs = new V2.Persons.Sklad2(PoluchatelRS.Value);
				try
				{
					return rs.Name + " " + rs.Resource.Unit._SymbolRus;
				}
				catch (Exception)
				{
					return "#" + rs._ID;
				}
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


		private void Poluchatel_V3EV_Changed2(V3.KescoControl sender, V3.ChangedEventArgs e)
		{


			if (Poluchatel.Value.Length == 0) return;

			V2.Person pol = new V2.Person(Poluchatel.Value);
			if (pol.Unavailable) return;
			if (!pol.Checked) V3CS_Alert("Выбранное лицо (" + pol._Name + ") не проверено!");
		}

		private void Poluchatel_V3EV_Changed(object sender, EventArgs e)
		{
			PoluchatelBank.RefreshItems();
			PoluchatelRS.RefreshItems();
			PoluchatelBank.ValueSetUndefined(); PoluchatelBank.Items.Clear();
			PoluchatelRS.ValueSetUndefined(); PoluchatelRS.Items.Clear();

			if (Poluchatel.Value.Length == 0) return;

			V2.Person pol = new V2.Person(Poluchatel.Value);
			if (pol.Unavailable) return;
			if (!pol.Checked) V3CS_Alert("Выбранное лицо (" + pol._Name + ") не проверено!");




			V2.Persons.DsoPerson dso = new V2.Persons.DsoPerson();
			dso.BankOf.Set(Poluchatel.ValueInt);
			dso.BankOf.Enabled = true;


			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(dso.GetSqlCommand().CommandText, dt);
			V2.Person p;
			foreach (DataRow row in dt.Rows)
			{
				p = new V2.Person(row["КодЛица"].ToString());
				p.Populate(row, V2.Person.DefaultMapping);
				PoluchatelBank.Items.Add(p._ID, p._Name);
			}

		}

		private void PoluchatelBank_V3EV_Changed(object sender, EventArgs e)
		{
			PoluchatelRS.RefreshItems();
			PoluchatelRS.ValueSetUndefined(); PoluchatelRS.Items.Clear();

			if (PoluchatelBank.ValueIsUndefined) return;

			V2.Persons.DsoSklad filter = new V2.Persons.DsoSklad();
			filter.Rasporyaditel.Set(Poluchatel.ValueInt);
			filter.Rasporyaditel.Enabled = true;
			filter.Hranitel.Set(PoluchatelBank.ValueInt);
			filter.Hranitel.Enabled = true;

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(filter, dt);
			V2.Persons.Sklad2 sk;

			foreach (DataRow row in dt.Rows)
			{
				sk = new V2.Persons.Sklad2(row["КодСклада"].ToString());
				sk.Populate(row, V2.Persons.Sklad2.DefaultMapping);
				PoluchatelRS.Items.Add(sk._ID, sk._Name + " " + sk.Resource.Unit._SymbolRus);
			}

		}

		private void Platelschik_V3EV_Changed(object sender, EventArgs e)
		{
			if (Platelschik.ValueIsUndefined) Platelschik.SetFocus();
			else V3CS_SetFocus("btNext");
		}

		private void Valyuta_V3EV_KeyPressed_Enter(object sender, EventArgs e)
		{
			if (!((Kesco.Lib.Web.DataObjectModel.Web.V3.List)sender).ValueIsUndefined) GoNext();
		}


		void RefreshPoluchatelRS()
		{
			V2.Persons.DsoSklad filter = new V2.Persons.DsoSklad();
			filter.StoreActual.Value = (DateTime.Today);
			filter.StoreActual.Enabled = filter.StoreActual.Fixed = true;

			filter.NoName.Enabled = filter.NoName.Inverse = filter.NoName.Fixed = true;
			if (filter.Rasporyaditel.Enabled = Poluchatel.Value.Length > 0)
				filter.Rasporyaditel.Set(int.Parse(Poluchatel.Value));
			if (filter.Hranitel.Enabled = PoluchatelBank.Value.Length > 0)
				filter.Hranitel.Set(int.Parse(PoluchatelBank.Value));
			if (filter.Resource.Enabled = Valyuta.Value.Length > 0)
				filter.Resource.Set(int.Parse(Valyuta.Value));

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(filter, dt);


			V2.Persons.Sklad2 sk;
			PoluchatelRS.Items.Clear();
			foreach (DataRow row in dt.Rows)
			{
				sk = new V2.Persons.Sklad2(row["КодСклада"].ToString());
				PoluchatelRS.Items.Add(sk._ID, sk.Name + " " + sk.Resource.Unit._SymbolRus);
			}
			if (PoluchatelRS.Items.Count == 1) PoluchatelRS.Value = PoluchatelRS.Items.GetKey(0);
			PoluchatelRS.RefreshItems();

		}
	}
}
