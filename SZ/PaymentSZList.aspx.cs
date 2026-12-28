using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;
using Kesco.Lib.Web.DBManager;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace SZ
{
	public partial class PaymentSZList : V3.Page
	{
		public delegate void D1 ();
		public class X
		{
			V3.Binder binder;
			D1 refreshDelegate;

			public void D(V3.KescoControl sender, V3.ChangedEventArgs e)
			{
				binder.Value=CollectionSelectChanged(sender,e,binder.Value);
				refreshDelegate();
			}

			string CollectionSelectChanged(V3.KescoControl sender,V3.ChangedEventArgs e, string _ids)
			{
				V3.Select kesSel=(V3.Select)sender;
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ids);
				if(!col.Contains(e.NewValue)) col.Add(e.NewValue);
				kesSel.Value="";
				kesSel.ValueText="";
				kesSel.RefreshRequired=true;
				return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}

			public X(V3.Binder binder, D1 refreshDelegate)
			{
				this.binder=binder;
				this.refreshDelegate=refreshDelegate;
			}
		}

		//protected V3.List periodType;
		protected System.Web.UI.HtmlControls.HtmlInputButton datePrev;
		protected System.Web.UI.HtmlControls.HtmlInputButton dateNext;
		public V2.Docs.Filter.FilterAllSZList f;
		protected V3.Person GPPerson;
		protected V3.Select GPPersonWesel;
		protected V3.Person Firm;
		protected V3.Date DateRezerv;
		protected V3.String numsz;

		void SetBinder()
		{
			#region Flags
			Sign0Flag.Binder				= new V3.Binder(f, "_Sign0Flag");
			SZPaymentFlag.Binder			= new V3.Binder(f, "_SZPaymentFlag");
			SignMeFlag.Binder				= new V3.Binder(f, "_SignMeFlag");
			SignEmlFlag.Binder				= new V3.Binder(f, "_SignEmlFlag");
			SignNoEmlFlag.Binder			= new V3.Binder(f, "_SignNoEmlFlag");
			Sign1Flag.Binder				= new V3.Binder(f, "_Sign1Flag");
			SumFlag.Binder					= new V3.Binder(f, "_SumFlag");
			CurrencyFlag.Binder				= new V3.Binder(f, "_CurrencyFlag");

			SZTypeFlag.Binder				= new V3.Binder(f, "_SZTypeFlag");

			ProdavetsFlag.Binder			= new V3.Binder(f, "_ProdavetsFlag");
			PokupatelFlag.Binder			= new V3.Binder(f, "_PokupatelFlag");

			DogovorFlag.Binder				= new V3.Binder(f, "_DogovorFlag");
			PrilFlag.Binder					= new V3.Binder(f, "_PrilFlag");
			PasportFlag.Binder				= new V3.Binder(f, "_ZvkPasportFlag");
			NumberFlag.Binder				= new V3.Binder(f, "_NumberFlag");
			BudgetLineFlag.Binder			= new V3.Binder(f, "_BudgetLineFlag");
			PurposeFlag.Binder				= new V3.Binder(f, "_PurposeFlag");
			PaymentListFlag.Binder			= new V3.Binder(f, "_PaymentListFlag");
			SwiftFlag.Binder				= new V3.Binder(f, "_SwiftFlag");
			StoreFlag.Binder				= new V3.Binder(f, "_StoreFlag");
			BankFlag.Binder					= new V3.Binder(f, "_BankFlag");
			#endregion

			#region IN
			ProdavetsIn.Binder			= new V3.Binder(f, "_ProdavetsIn");
			PokupatelIn.Binder			= new V3.Binder(f, "_PokupatelIn");
			BudgetLineIn.Binder			= new V3.Binder(f, "_BudgetLineIn");
			DogovorIn.Binder			= new V3.Binder(f, "_DogovorIn");
			PrilIn.Binder				= new V3.Binder(f, "_PrilIn");
			PasportIn.Binder			= new V3.Binder(f, "_ZvkPasportIn");
			PaymentListIn.Binder		= new V3.Binder(f, "_PaymentListIn");
			SwiftIn.Binder				= new V3.Binder(f, "_SwiftIn");
			CurrencyIn.Binder			= new V3.Binder(f, "_CurrencyIn");
			StoreIn.Binder				= new V3.Binder(f, "_StoreIn");
			BankIn.Binder				= new V3.Binder(f, "_BankIn");
			#endregion

			SignMe.Binder				= new V3.Binder(f, "_SignMe");
			Sign1.Binder				= new V3.Binder(f, "_Sign1");
			Sign0.Binder				= new V3.Binder(f, "_Sign0");
			SignEml.Binder				= new V3.Binder(f, "_SignEml");
			SignNoEml.Binder			= new V3.Binder(f, "_SignNoEml");
			SumFrom.Binder				= new V3.Binder(f, "_SumFrom");
			SumTo.Binder				= new V3.Binder(f, "_SumTo");

			periodObj.DateFrom.Binder	= new V3.Binder(f, "_DateFrom");
			periodObj.DateTo.Binder		= new V3.Binder(f, "_DateTo");
			periodObj.PeriodType.Binder	= new V3.Binder(f, "_PeriodType");
			HowSearch.Binder			= new V3.Binder(f, "_HowSearch");
			Number.Binder				= new V3.Binder(f, "_Number");
			Purpose.Binder				= new V3.Binder(f, "_Purpose");
		}

		void SetDataSource()
		{
			if (!postRequest)
			{
				/*
				periodType.Items.Add("1", "за день");
				periodType.Items.Add("2", "за неделю");
				periodType.Items.Add("3", "за месяц");
				periodType.Items.Add("4", "за квартал");
				periodType.Items.Add("5", "за год");
				periodType.Items.Add("6", "произвольно");
				*/

				HowSearch.Items.Add("1", "начинается с");
				HowSearch.Items.Add("2", "содержит");


				#region In

				ProdavetsIn.Items.Add("1", "=");
				ProdavetsIn.Items.Add("2", "<>");

				PokupatelIn.Items.Add("1", "=");
				PokupatelIn.Items.Add("2", "<>");

				DogovorIn.Items.Add("1", "=");
				DogovorIn.Items.Add("2", "<>");

				BudgetLineIn.Items.Add("1", "=");
				BudgetLineIn.Items.Add("2", "<>");

				PrilIn.Items.Add("1", "=");
				PrilIn.Items.Add("2", "<>");

				PasportIn.Items.Add("1", "=");
				PasportIn.Items.Add("2", "<>");


				CurrencyIn.Items.Add("1", "=");
				CurrencyIn.Items.Add("2", "<>");

				PaymentListIn.Items.Add("1", "=");
				PaymentListIn.Items.Add("2", "<>");

				SwiftIn.Items.Add("1", "=");
				SwiftIn.Items.Add("2", "<>");

				BankIn.Items.Add("1", "=");
				BankIn.Items.Add("2", "<>");

				StoreIn.Items.Add("1", "=");
				StoreIn.Items.Add("2", "<>");
				#endregion
			}
		}
		void SetConstFilter()
		{
			Dogovor.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorPostavka));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorKontrakt));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorAgent));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorHraneniya));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorKupliProdagi));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorPererabotka));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorTransportirovki));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorUslug));
			Dogovor.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._DogovorZaim));
			Dogovor.DataSource.Type.Fixed=Dogovor.DataSource.Type.Enabled=true;

			Pril.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			
			Pril.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._SchetFaktura));
			Pril.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata));
			Pril.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._TTN));
			Pril.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._ActUSL));
			Pril.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._Prilozhenie));
			Pril.DataSource.Type.Fixed=Pril.DataSource.Type.Enabled=true;

			Pasport.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			Pasport.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._PasportSdelki));
			Pasport.DataSource.Type.Fixed=Pasport.DataSource.Type.Enabled=true;

			PaymentList.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			PaymentList.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie));
			PaymentList.DataSource.Type.Fixed=PaymentList.DataSource.Type.Enabled=true;

			Swift.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			Swift.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._Swift));
			Swift.DataSource.Type.Fixed=Swift.DataSource.Type.Enabled=true;

			//Bank.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			//Bank.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._RWNakladnaya));
			//Bank.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._PipeOut));
			//Bank.DataSource.Type.Fixed=Bank.DataSource.Type.Enabled=true;

			//Store.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			//Store.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._ra));
			//Store.DataSource.Type.Fixed=Store.DataSource.Type.Enabled=true;
		}
		void SetHandlers()
		{

			#region BeforeSearch
			Dogovor.V3EV_BeforeSearch+=new EventHandler(Dogovor_V3EV_BeforeSearch);
			Pril.V3EV_BeforeSearch+=new EventHandler(Pril_V3EV_BeforeSearch);
			#endregion

			#region Changed

			Currency.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Currency"),new D1(V3CS_RefreshCurrencyData)).D);
			Pasport.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_ZvkPasport"),new D1(V3CS_RefreshPasportData)).D);

			Prodavets.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Prodavets"),new D1(V3CS_RefreshProdavetsData)).D);
			BudgetLine.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_BudgetLine"),new D1(V3CS_RefreshBudgetLineData)).D);
			Pokupatel.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Pokupatel"),new D1(V3CS_RefreshPokupatelData)).D);

			Dogovor.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Dogovor"),new D1(V3CS_RefreshDogovorData)).D);;
			Pril.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Pril"),new D1(V3CS_RefreshPrilData)).D);
			SumFlag.V3EV_Changed+=new V3.ChangedEventHandler(SumFlag_V3EV_Changed);

			PaymentList.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_PaymentList"),new D1(V3CS_RefreshPaymentListData)).D);
			Swift.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Swift"),new D1(V3CS_RefreshSwiftData)).D);
			Bank.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Bank"),new D1(V3CS_RefreshBankData)).D);
			Store.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Store"),new D1(V3CS_RefreshStoreData)).D);

			#endregion

			#region Flag
			ProdavetsFlag.V3EV_Changed+=new V3.ChangedEventHandler(ProdavetsFlag_V3EV_Changed);
			PokupatelFlag.V3EV_Changed+=new V3.ChangedEventHandler(PokupatelFlag_V3EV_Changed);
			DogovorFlag.V3EV_Changed+=new V3.ChangedEventHandler(DogovorFlag_V3EV_Changed);
			BudgetLineFlag.V3EV_Changed+=new V3.ChangedEventHandler(BudgetLineFlag_V3EV_Changed);
			PrilFlag.V3EV_Changed+=new V3.ChangedEventHandler(PrilFlag_V3EV_Changed);
			PasportFlag.V3EV_Changed+=new V3.ChangedEventHandler(PasportFlag_V3EV_Changed);
			NumberFlag.V3EV_Changed+=new V3.ChangedEventHandler(NumberFlag_V3EV_Changed);
			PurposeFlag.V3EV_Changed+=new V3.ChangedEventHandler(PurposeFlag_V3EV_Changed);
			Sign0Flag.V3EV_Changed+=new V3.ChangedEventHandler(Sign0Flag_V3EV_Changed);
			Sign1Flag.V3EV_Changed+=new V3.ChangedEventHandler(Sign1Flag_V3EV_Changed);
			SignMeFlag.V3EV_Changed+=new V3.ChangedEventHandler(SignMeFlag_V3EV_Changed);
			SignEmlFlag.V3EV_Changed+=new V3.ChangedEventHandler(SignEmlFlag_V3EV_Changed);
			SignNoEmlFlag.V3EV_Changed+=new V3.ChangedEventHandler(SignNoEmlFlag_V3EV_Changed);
			PaymentListFlag.V3EV_Changed+=new V3.ChangedEventHandler(PaymentListFlag_V3EV_Changed);
			SwiftFlag.V3EV_Changed+=new V3.ChangedEventHandler(SwiftFlag_V3EV_Changed);
			CurrencyFlag.V3EV_Changed+=new V3.ChangedEventHandler(CurrencyFlag_V3EV_Changed);
			BankFlag.V3EV_Changed+=new V3.ChangedEventHandler(BankFlag_V3EV_Changed);
			StoreFlag.V3EV_Changed+=new V3.ChangedEventHandler(StoreFlag_V3EV_Changed);
			SZTypeFlag.V3EV_Changed+=new V3.ChangedEventHandler(SZTypeFlag_V3EV_Changed);
			#endregion
		}

		void SetReadOnly()
		{
			Prodavets.ReadOnly = ProdavetsIn.ReadOnly = f._ProdavetsFlag.Equals("0");
			Pokupatel.ReadOnly = PokupatelIn.ReadOnly = f._PokupatelFlag.Equals("0");

			Pasport.ReadOnly = PasportIn.ReadOnly = f._ZvkPasportFlag.Equals("0");
			Currency.ReadOnly = f._CurrencyFlag.Equals("0");
			Dogovor.ReadOnly = DogovorIn.ReadOnly = f._DogovorFlag.Equals("0");
			Pril.ReadOnly = PrilIn.ReadOnly = f._PrilFlag.Equals("0");
			Number.ReadOnly = HowSearch.ReadOnly = f._NumberFlag.Equals("0");
			Purpose.ReadOnly = f._PurposeFlag.Equals("0");
			Sign0.ReadOnly = f._Sign0Flag.Equals("0");
			SignMe.ReadOnly = f._SignMeFlag.Equals("0");
			SignEml.ReadOnly = f._SignEmlFlag.Equals("0");
			SignNoEml.ReadOnly = f._SignNoEmlFlag.Equals("0");
			Sign1.ReadOnly = f._Sign1Flag.Equals("0");
			SumFrom.ReadOnly = SumTo.ReadOnly = f._SumFlag.Equals("0");
			Currency.ReadOnly = CurrencyIn.ReadOnly = f._CurrencyFlag.Equals("0");
			PaymentList.ReadOnly = PaymentListIn.ReadOnly = f._PaymentListFlag.Equals("0");
			Swift.ReadOnly = SwiftIn.ReadOnly = f._SwiftFlag.Equals("0");
			Store.ReadOnly = StoreIn.ReadOnly = f._StoreFlag.Equals("0");
			Bank.ReadOnly = BankIn.ReadOnly = f._BankFlag.Equals("0");
			SZType.ReadOnly = f._SZTypeFlag.Equals("0");
			BudgetLine.ReadOnly = BudgetLineIn.ReadOnly = f._BudgetLineFlag.Equals("0");
		}

		void SetInitValue()
		{
			periodObj.SetPeriodTypeItems();
			if (!postRequest)
			{
				periodObj.SelectedPeriodType = Kesco.Lib.Web.DataObjectModel.Web.V4.PeriodsEnum.Year;

				if (f._GPIn.Length==0) f._GPIn="1";
				if (f._PeriodType.Length==0) periodObj.PeriodType.Value = "6";
				if (f._HowSearch.Length==0)  HowSearch.Value = "1";
				if (f._ZvkPasportIn.Length==0) f._ZvkPasportIn="1";
				if (f._ZvkBuyIn.Length==0) f._ZvkBuyIn="1";
				if (f._CurrencyIn.Length==0) f._CurrencyIn="1";
				if (f._ProdavetsIn.Length==0) f._ProdavetsIn="1";
				if (f._PokupatelIn.Length==0) f._PokupatelIn="1";
				if (f._DogovorIn.Length==0) f._DogovorIn="1";
				if (f._PrilIn.Length==0) f._PrilIn="1";
				if (f._CurrencyIn.Length==0) f._CurrencyIn="1";
				if (f._PaymentListIn.Length==0) f._PaymentListIn="1";
				if (f._SwiftIn.Length==0) f._SwiftIn="1";
				if (f._ZVKIn.Length==0) f._ZVKIn="1";
				if (f._BankIn.Length==0) f._BankIn="1";
				if (f._StoreIn.Length==0) f._StoreIn="1";
				if (f._BudgetLineIn.Length==0) f._BudgetLineIn="1";
			}
		}

		protected override void V3_LoadState()
		{
			base.V3_LoadState();
		}

		private Hashtable objHash;

		protected void RenderLabelText(System.IO.TextWriter w, string stringType, string fieldName)
		{
			string labelText = V3.ResourceAccessor.GetResourceString(stringType, fieldName, Request.Url.AbsolutePath);
			if (labelText != null)
				w.WriteLine(labelText);
		}

		protected override void V3_Init()
		{
			base.V3_Init ();

			f = new V2.Docs.Filter.FilterAllSZList();
			f.LongLiver=true;


			SetBinder();
			SetDataSource();
			SetConstFilter();
			SetHandlers();
			SetReadOnly();
			SetInitValue();
			//------------------

			objHash = new Hashtable();
			objHash.Add("2327", typeof(SZ2_));
			objHash.Add("2294", typeof(SZ1_));
			objHash.Add("2329", typeof(SZ5_));
			objHash.Add("2328", typeof(SZ4_));
			objHash.Add("2295", typeof(SZ3_));

			Currency.DataSource.Root.Add(1);

			SetColumnList();

			ItemsPerPage.V3EV_Changed+=new V3.ChangedEventHandler(ItemsPerPage_V3EV_Changed);
			PageNum.V3EV_Changed+=new V3.ChangedEventHandler(PageNum_V3EV_Changed);

			if(!postRequest)
			{
				//номер листа
				PageNum.Value="1";
				ItemsPerPage.Value="20";

				// тип служебной записки
				InitSZTypes();

				//Здесь нужно взять из БД колонку сортировки и направление
				El.SetAttribute("SZSortColumn","NumDoc");
				El.SetAttribute("SZSortDirect","0");

				//Здесь нужно взять отображаемых список колонок
				if(f._ColOrder.Length==0)
					f._ColOrder="NumDoc,DateDoc,TypeSZ,Buyer,Currency,Amount,SenderPlace";
				El.SetAttribute("ListDisplayColumns",f._ColOrder);

			}
		}

		private void SetColumnList()
		{
			allColumns = new Hashtable();
			//Полный список колонок
			//Заголовок,сортировка 1-есть 0-нет,выравнивание 0-лево,1-право
			allColumns.Add("CodeDoc", new string[]{"Код", "1", "0"});
			allColumns.Add("NumDoc", new string[]{"Номер с/з", "1", "0"});
			allColumns.Add("DateDoc", new string[]{"Дата с/з", "1", "0"});
			allColumns.Add("TypeSZ", new string[]{"Тип с/з", "1", "0"});
			allColumns.Add("PurposeSZ", new string[]{"Назначение", "1", "0"});
			allColumns.Add("Firm", new string[]{"Плательщик", "1", "0"});
			allColumns.Add("BudgetLine", new string[]{"Статьи бюджета", "1", "0"});
			allColumns.Add("Store", new string[]{"Счет получателя", "1", "0"});
			allColumns.Add("Bank", new string[]{"Банк получателя", "1", "0"});
			allColumns.Add("Buyer", new string[]{"Получатель", "1", "0"});
			allColumns.Add("SupplyAgreement", new string[]{"Договор поставки", "0", "0"});

			if ((SZTypeFlag.Value.Equals("1") && !SZType.Value.Equals("2296")) || SZTypeFlag.Value.Equals("0"))
			{
				allColumns.Add("SZCurrency", new string[]{"Валюта платежа", "1", "0"});
				allColumns.Add("BaseDocs", new string[]{"Документы основания", "2", "0"});
				allColumns.Add("Pasport", new string[]{"Паспорт сделки", "0", "0"});
				allColumns.Add("SZSum", new string[]{"Сумма платежа", "0", "0"});
			}
		}

		private void InitSZTypes()
		{
			DataTable dt = new DataTable();
			string query = "SELECT dt1.КодТипаДокумента, dt1.ТипДокумента FROM ТипыДокументов dt2, ТипыДокументов dt1 "
				+ "WHERE dt1.L > dt2.L AND dt1.R < dt2.R AND dt2.КодТипаДокумента = 2218"
				+ " AND (dt1.КодТипаДокумента = 2294 OR dt1.КодТипаДокумента = 2327 OR dt1.КодТипаДокумента = 2295 OR dt1.КодТипаДокумента = 2328 OR dt1.КодТипаДокумента = 2329) "
				+ " ORDER BY dt1.ТипДокумента";

			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(query, dt);

			SZType.Items.Clear();
			foreach(DataRow row in dt.Rows)
				SZType.Items.Add(row["КодТипаДокумента"].ToString(), row["ТипДокумента"].ToString());

			if(SZType.Items.Count > 0)
				SZType.V3Value =  dt.Rows[0][0].ToString();
		}

		public void SearchWithWait()
		{
			JS.Write("var g=document.getElementById('{0}');","divSearch");
			StringWriter w = new StringWriter();

			w.Write("<div style=\"background-color:white;position:absolute;top:250px;left:190px;width:300px\" >");

			w.Write("<table><tr><td>");
			w.Write("<img src=\"?_rc=icon&src=Loading.gif\" n=\"0\" onload=\"if(n==0){n++;");
			w.Write("doSrvCmdAsync('SearchWithoutWait'); ");
			w.Write("}\"></td>");

			w.Write("<td>");
			w.Write("Подождите, идет обработка данных...");
			w.Write("</td></tr></table>");
			w.Write("</div>");

			JS.Write("g.innerHTML='<div style=\"width:'+g.offsetWidth+'px;height:'+g.offsetHeight+'px;backgroundcolor:block;\">'+{0}+'</div>';",AddJSArg(w.ToString()));
		}

		protected void HoldPageIndex()
		{
			Session["PageIndex"] = PageNum.Value;
		}

		protected override void V3_ProcessClientCommand(string name)
		{

			switch(name)
			{
				case "next" :
					doDateNext();
					break;
				case "prev" :
					doDatePrev();
					break;
				case "FilterApply" :
					FilterApply();
					break;
				case "FilterClear" :
					FilterClear();
					break;
				case "Print":
					PrintSZ();
					break;
				case "NavFirst":
					HoldPageIndex();
					NavFirst();
					break;
				case "Select":
					StringCollection selectedID = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(El.GetAttribute("SelectedID"));
					if (ElCmd.GetAttribute("arg0") == "ALL")
						El.SetAttribute("SelectedID", El.GetAttribute("ALLID"));
					else
					{
						if (!selectedID.Contains(ElCmd.GetAttribute("arg0")))
							selectedID.Add(ElCmd.GetAttribute("arg0"));
						else
							selectedID.Remove(ElCmd.GetAttribute("arg0"));
						El.SetAttribute("SelectedID", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(selectedID));
					}

					JS.Write(string.Format("alert({0});", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(selectedID)));
					break;
				case "NavPrev":
					HoldPageIndex();
					NavPrev();
					break;
				case "NavNext":
					HoldPageIndex();
					NavNext();
					break;
				case "NavLast":
					HoldPageIndex();
					NavLast();
					break;
				case "RemovePlace":
				case "RemoveSklad":
				case "RemovePerson":
				case "RemoveCurrency":
				case "RemoveDoc":
				case "RemoveListItem":
					RemoveItemCollection(ElCmd.GetAttribute("arg1"), ElCmd.GetAttribute("arg0"));
					break;
				case "Search":
					SearchWithWait();
					break;
				case "SearchWithoutWait":
					try
					{
						SetColumnList();
						Search();
					}
					finally
					{
						//киляем див поиска
						System.IO.StringWriter w = new System.IO.StringWriter();
						JS.Write("document.getElementById('divSearch').innerHTML={0};", AddJSArg(w.ToString()));
					}
					break;
				case "Sort":
					Sort(ElCmd.GetAttribute("arg0"));
					break;

				default:
					base.V3_ProcessClientCommand (name);
					break;
			}
		}

		private void PrintSZ()
		{
			StringCollection selectedDocs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(El.GetAttribute("ListSelectedColumns"));
			StringCollection printDocs = new StringCollection();
			StringCollection printedType = new StringCollection();

			foreach(string key in objHash.Keys)
			{
				string typeState = El.GetAttribute(string.Format("printType{0}", key));
				if (typeState == "-1")
					printedType.Add(key);
			}

			foreach(string id in selectedDocs)
			{
				Doc doc = new Doc(id);
				foreach(string type in printedType)
				{
					if (doc.Type._ID == type)
					{
						printDocs.Add(id);
						break;
					}
				}
			}
			//PrintDocs(Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(printDocs));
		}


		void FilterApply()
		{
			f._ColOrder=El.GetAttribute("ListDisplayColumns");
			f.Save();
			SetColumnList();
			JS.Write("doCmd('Search');");
		}

		void RemoveItemCollection(string _id, string _name)
		{
			switch(_name)
			{
				case "Prodavets":
					f._Prodavets = RemoveFromCollection(f._Prodavets, _id);
					V3CS_RefreshProdavetsData();
					break;

				case "Pokupatel":
					f._Pokupatel = RemoveFromCollection(f._Pokupatel, _id);
					V3CS_RefreshPokupatelData();
					break;

				case "PaymentList":
					f._PaymentList = RemoveFromCollection(f._PaymentList, _id);
					V3CS_RefreshPaymentListData();
					break;

				case "Swift":
					f._Swift = RemoveFromCollection(f._Swift, _id);
					V3CS_RefreshSwiftData();
					break;

				case "Currency":
					f._Currency = RemoveFromCollection(f._Currency, _id);
					V3CS_RefreshCurrencyData();
					break;

				case "Pasport":
					f._ZvkPasport = RemoveFromCollection(f._ZvkPasport, _id);
					V3CS_RefreshPasportData();
					break;


				case "BudgetLine":
					f._BudgetLine = RemoveFromCollection(f._BudgetLine, _id);
					V3CS_RefreshBudgetLineData();
					break;

				case "Bank":
					f._Bank = RemoveFromCollection(f._Bank, _id);
					V3CS_RefreshBankData();
					break;

				case "Store":
					f._Store = RemoveFromCollection(f._Store, _id);
					V3CS_RefreshStoreData();
					break;

				case "Dogovor":
					f._Dogovor = RemoveFromCollection(f._Dogovor, _id);
					V3CS_RefreshDogovorData();
					break;

				case "Pril":
					f._Pril = RemoveFromCollection(f._Pril, _id);
					V3CS_RefreshPrilData();
					break;
			}
		}

		string RemoveFromCollection(string _ids, string _id)
		{
			StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ids);
			col.Remove(_id);
			return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		#region Постраничный переход
		void NavFirst()
		{
			PageNum.ValueInt=1;
			PageNum.RefreshRequired=true;
			JS.Write("doSrvCmd('FilterApply');");

		}
		void NavPrev()
		{
			PageNum.ValueInt=PageNum.ValueInt-1;
			PageNum.RefreshRequired=true;
			JS.Write("doSrvCmd('FilterApply');");

		}
		void NavNext()
		{
			PageNum.ValueInt=PageNum.ValueInt+1;
			PageNum.RefreshRequired=true;
			JS.Write("doSrvCmd('FilterApply');");
		}
		void NavLast()
		{
			PageNum.ValueInt=PageCount.ValueInt;
			PageNum.RefreshRequired=true;
			JS.Write("doSrvCmd('FilterApply');");
		}

		#endregion

		#region Сортировка колонок в Гриде

		void Sort(string Column)
		{
			if(f._ColSort.Length==0)
				f._ColSort=Column;
			else
			{
				if(f._ColSort.Split(' ')[0].Equals(Column))
				{
					if(f._ColSort.Equals(Column))
						f._ColSort=f._ColSort.Split(' ')[0]+" DESC";
					else
						f._ColSort=Column;
				}
				else
					f._ColSort=Column;
			}

			f.Save();
			JS.Write("doCmd('Search');");
		}
		#endregion

		void FilterClear()
		{
			foreach(object t in this.Controls)
				if(t!=null && (t is V3.KescoControl) && !((V3.KescoControl)t).ID.EndsWith("Flag"))
					if(!((V3.KescoControl)t).ReadOnly && !(t.Equals(PageNum) || t.Equals(ItemsPerPage)))
						((V3.KescoControl)t).ReadOnly=((V3.KescoControl)t).RefreshRequired=true;

			f.ClearFilter();
			f.Save();
			SetColumnList();
		}


		#region Период


		public string GetDocDateBlockStyleDisplay()
		{
			return periodObj.PeriodType.Value == "1"?"none":"block";
		}

		public string GetDocDateBlockBattonsDisabled()
		{
			return periodObj.PeriodType.Value == "6"?"true":"false";
		}


		private void doDateNext()
		{
			switch (periodObj.PeriodType.Value)
			{
				case "1": //за день
					periodObj.DateTo.ValueDateTime = periodObj.DateTo.ValueDateTime.AddDays(1);
					periodObj.DateFrom.ValueDateTime = periodObj.DateTo.ValueDateTime;
					break;
				case "2":
					periodObj.DateFrom.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddDays(7);
					periodObj.DateTo.ValueDateTime = periodObj.DateTo.ValueDateTime.AddDays(7);
					break;
				case "3":
					periodObj.DateFrom.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddMonths(1);
					periodObj.DateTo.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
					break;
				case "4":
					periodObj.DateFrom.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddMonths(3);
					periodObj.DateTo.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
					break;
				case "5":
					periodObj.DateFrom.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddYears(1);
					periodObj.DateTo.ValueDateTime = periodObj.DateTo.ValueDateTime.AddYears(1);
					break;


			}
		}

		private void doDatePrev()
		{
			switch (periodObj.PeriodType.Value)
			{
				case "1": //за день
					periodObj.DateTo.ValueDateTime = periodObj.DateTo.ValueDateTime.AddDays(-1);
					break;
				case "2":
					periodObj.DateFrom.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddDays(-7);
					periodObj.DateTo.ValueDateTime = periodObj.DateTo.ValueDateTime.AddDays(-7);
					break;
				case "3":
					periodObj.DateFrom.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddMonths(-1);
					periodObj.DateTo.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
					break;
				case "4":
					periodObj.DateFrom.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddMonths(-3);
					periodObj.DateTo.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
					break;
				case "5":
					periodObj.DateFrom.ValueDateTime = periodObj.DateFrom.ValueDateTime.AddYears(-1);
					periodObj.DateTo.ValueDateTime = periodObj.DateTo.ValueDateTime.AddYears(-1);
					break;
			}
		}

		#endregion


		#region Handlers


		#region BeforeSearch

		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Dogovor.DataSource.LinkedDoc.Clear();
			if (f._Pril.Length>0)
			{
				StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._Pril);
				for(int i=0; i<col.Count; i++)
					Dogovor.DataSource.LinkedDoc.Add(int.Parse(col[i]));
			}

			Dogovor.DataSource.LinkedDoc.Fixed=Dogovor.DataSource.LinkedDoc.Enabled=(Dogovor.DataSource.LinkedDoc.Count>0);
		}

		private void Pril_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Pril.DataSource.LinkedDoc.Clear();
			if (f._Dogovor.Length>0)
			{
				StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(f._Dogovor);
				for(int i=0; i<col.Count; i++)
					Pril.DataSource.LinkedDoc.Add(int.Parse(col[i]));
			}

			Pril.DataSource.LinkedDoc.Fixed=Pril.DataSource.LinkedDoc.Enabled=(Pril.DataSource.LinkedDoc.Count>0);
		}


		#endregion

		#region Changed
		#region Переход по страницам
		private void ItemsPerPage_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			HoldPageIndex();
			JS.Write("doSrvCmd('FilterApply');");
		}

		private void PageNum_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			HoldPageIndex();
			JS.Write("doSrvCmd('FilterApply');");
		}


		#endregion

		string CollectionSelectChanged(V3.KescoControl sender,V3.ChangedEventArgs e, string _ids)
		{
			V3.Select kesSel = (V3.Select)sender;
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ids);
			if(!col.Contains(e.NewValue)) col.Add(e.NewValue);
			kesSel.Value = "";
			kesSel.ValueText = "";
			return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

		#endregion

		#region Flag
		private void ProdavetsFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Prodavets.ReadOnly=ProdavetsIn.ReadOnly=f._ProdavetsFlag.Equals("0"); Prodavets.RefreshRequired=true;ProdavetsIn.RefreshRequired=true; V3CS_RefreshProdavetsData();
		}

		private void PokupatelFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Pokupatel.ReadOnly=PokupatelIn.ReadOnly=f._PokupatelFlag.Equals("0"); Pokupatel.RefreshRequired=true;PokupatelIn.RefreshRequired=true; V3CS_RefreshPokupatelData();
		}

		private void DogovorFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Dogovor.ReadOnly=DogovorIn.ReadOnly=f._DogovorFlag.Equals("0"); Dogovor.RefreshRequired=true; DogovorIn.RefreshRequired=true; V3CS_RefreshDogovorData();
		}

		private void PasportFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Pasport.ReadOnly=PasportIn.ReadOnly=f._ZvkPasportFlag.Equals("0"); Pasport.RefreshRequired=true; PasportIn.RefreshRequired=true; V3CS_RefreshPasportData();
		}

		private void PrilFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Pril.ReadOnly=PrilIn.ReadOnly=f._PrilFlag.Equals("0"); Pril.RefreshRequired=true; PrilIn.RefreshRequired=true; V3CS_RefreshPrilData();
		}

		private void CurrencyFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Currency.ReadOnly=CurrencyIn.ReadOnly=f._CurrencyFlag.Equals("0"); Currency.RefreshRequired=true; CurrencyIn.RefreshRequired=true; V3CS_RefreshCurrencyData();
		}
		private void PaymentListFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			PaymentList.ReadOnly=PaymentListIn.ReadOnly=f._PaymentListFlag.Equals("0"); PaymentList.RefreshRequired=true; PaymentListIn.RefreshRequired=true; V3CS_RefreshPaymentListData();
		}
		private void SwiftFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Swift.ReadOnly=SwiftIn.ReadOnly=f._SwiftFlag.Equals("0"); Swift.RefreshRequired=true; SwiftIn.RefreshRequired=true; V3CS_RefreshSwiftData();
		}

		private void StoreFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Store.ReadOnly=StoreIn.ReadOnly=f._StoreFlag.Equals("0"); Store.RefreshRequired=true;StoreIn.RefreshRequired=true; V3CS_RefreshStoreData();
		}

		private void BankFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Bank.ReadOnly=BankIn.ReadOnly=f._BankFlag.Equals("0"); Bank.RefreshRequired=true; BankIn.RefreshRequired=true; V3CS_RefreshBankData();
		}

		private void NumberFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Number.ReadOnly=HowSearch.ReadOnly=f._NumberFlag.Equals("0"); Number.RefreshRequired=true; HowSearch.RefreshRequired=true;
		}

		private void PurposeFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Purpose.ReadOnly = f._PurposeFlag.Equals("0");
			Purpose.RefreshRequired = true;
		}

		private void Sign0Flag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Sign0.ReadOnly=f._Sign0Flag.Equals("0"); Sign0.RefreshRequired=true;
		}

		private void Sign1Flag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Sign1.ReadOnly=f._Sign1Flag.Equals("0"); Sign1.RefreshRequired=true;
		}

		private void SignMeFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SignMe.ReadOnly=f._SignMeFlag.Equals("0"); SignMe.RefreshRequired=true;
		}

		private void SignEmlFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SignEml.ReadOnly=f._SignEmlFlag.Equals("0"); SignEml.RefreshRequired=true;
		}

		private void SignNoEmlFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SignNoEml.ReadOnly=f._SignNoEmlFlag.Equals("0"); SignNoEml.RefreshRequired=true;
		}

		private void SZTypeFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SZType.ReadOnly = f._SZTypeFlag.Equals("0");
			SZType.RefreshRequired = true;
			SZType.Value = SZType.Value.Length == 0 ? "0" : SZType.Value;
		}

		private void BudgetLineFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			BudgetLine.ReadOnly = BudgetLineIn.ReadOnly = f._BudgetLineFlag.Equals("0");
			BudgetLine.RefreshRequired = true;
			BudgetLineIn.RefreshRequired = true;
			V3CS_RefreshBudgetLineData();
		}

		#endregion


		#endregion


		#region Render
		protected void V3CS_RefreshBudgetLineData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderBudgetLineData(w);
			//BudgetLine.V3Value = "";
			//BudgetLine.RefreshRequired = true;
			JS.Write("document.getElementById('BudgetLineData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderBudgetLineData(System.IO.TextWriter w)
		{
			RenderBudgetHTML(w, f._BudgetLine, "BudgetLine", BudgetLine.ReadOnly);
		}

		protected void V3CS_RefreshStoreData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderStoreData(w);
			JS.Write("document.getElementById('StoreData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderStoreData(System.IO.TextWriter w)
		{
			RenderSkladHTML(w,f._Store,"Store",Store.ReadOnly);
		}

		protected void V3CS_RefreshBankData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderBankData(w);
			JS.Write("document.getElementById('BankData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderBankData(System.IO.TextWriter w)
		{
			RenderPersonHTML(w,f._Bank,"Bank",Bank.ReadOnly);
		}


		protected void V3CS_RefreshPaymentListData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPaymentListData(w);
			JS.Write("document.getElementById('PaymentListData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderPaymentListData(System.IO.TextWriter w){RenderDocHTML(w,f._PaymentList,"PaymentList",PaymentList.ReadOnly);}

		protected void V3CS_RefreshSwiftData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderSwiftData(w);
			JS.Write("document.getElementById('SwiftData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderSwiftData(System.IO.TextWriter w)
		{
			RenderDocHTML(w, f._Swift, "Swift", Swift.ReadOnly);
		}

		protected void V3CS_RefreshProdavetsData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderProdavetsData(w);
			JS.Write("document.getElementById('ProdavetsData').innerHTML={0};",AddJSArg(w.ToString()));

		}

		protected void V3CS_RefreshPasportData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPasportData(w);
			JS.Write("document.getElementById('PasportData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderPasportData(System.IO.TextWriter w){RenderDocHTML(w,f._ZvkPasport,"Pasport",Pasport.ReadOnly);}


		protected void RenderProdavetsData(System.IO.TextWriter w)
		{
			RenderPersonHTML(w,f._Prodavets,"Prodavets", Prodavets.ReadOnly);}


		protected void V3CS_RefreshPokupatelData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPokupatelData(w);
			JS.Write("document.getElementById('PokupatelData').innerHTML={0};",AddJSArg(w.ToString()));

		}

		protected void RenderPokupatelData(System.IO.TextWriter w){RenderPersonHTML(w,f._Pokupatel,"Pokupatel",Pokupatel.ReadOnly);}


		protected void V3CS_RefreshDogovorData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDogovorData(w);
			JS.Write("document.getElementById('DogovorData').innerHTML={0};",AddJSArg(w.ToString()));

		}

		private void SumFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SumFrom.ReadOnly = SumTo.ReadOnly = f._SumFlag.Equals("0");
			SumFrom.RefreshRequired = true;
			SumTo.RefreshRequired = true;
		}
		protected void RenderDogovorData(System.IO.TextWriter w){RenderDocHTML(w,f._Dogovor,"Dogovor",Dogovor.ReadOnly);}


		protected void V3CS_RefreshPrilData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderPrilData(w);
			JS.Write("document.getElementById('PrilData').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderPrilData(System.IO.TextWriter w){RenderDocHTML(w,f._Pril,"Pril",Pril.ReadOnly);}


		protected void V3CS_RefreshCurrencyData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderCurrencyData(w);
			JS.Write("document.getElementById('CurrencyData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderCurrencyData(System.IO.TextWriter w){RenderResourceHTML(w,f._Currency,"Currency",Currency.ReadOnly);}


		private void RenderRowColumns(TextWriter w,string col,string Checked, string SZSortColumn,string SZSortDirect)
		{
			if(!allColumns.Contains(col))
				return;
			w.Write("<tr col='{0}'>",col);
			w.Write("<td>");
			w.Write("</td>");

			w.Write("<td><input type='checkbox' {0} onclick='MakeLC()'></td>",Checked);
			w.Write(@"<td nowrap onmousedown='tblMouseDown()'
									onmouseover='event.srcElement.style.textDecorationUnderline=true;this.style.cursor=""hand"";';
									onmouseout='event.srcElement.style.textDecorationNone=true;this.style.cursor=""default"";'>
									{0}</td>",((string[])allColumns[col])[0]);
			w.Write("<td></td>");
			w.Write("</tr>");
		}

		public void RenderCreateLinks(TextWriter w)
		{
			w.Write("<table cellspacing=\"0\" cellpadding=\"0\"><tbody>");

			foreach(string key in objHash.Keys)
			{
				Kesco.Lib.Web.DocTypes.DocType type = new Kesco.Lib.Web.DocTypes.DocType(key);
				w.Write("<tr><td>");
				w.Write("<a href='#' onclick=\"Kesco.windowOpen('{0}', 'name');\"><img border=\"0\" src=\"/styles/new.gif\">{1}</a>", type._Url, type._Name);
				w.Write("</td></tr>");
			}

			w.Write("</tbody></table>");
		}

		public void RenderPrintLinks(TextWriter w)
		{
			w.Write("<table cellspacing=\"0\" cellpadding=\"0\"><tbody>");

			foreach(string key in objHash.Keys)
			{
				Kesco.Lib.Web.DocTypes.DocType type = new Kesco.Lib.Web.DocTypes.DocType(key);
				w.Write("<tr><td>");
				w.Write("<input type='checkbox' id='printType{0}' onclick=\"ChangeXmlValue('printType{0}')\">", key);
				w.Write("</td><td>");
				w.Write(type._Name);
				w.Write("</td></tr>");
			}
			w.Write("<tr><td align='right' colspan='2'>");
			w.Write("<a href='#' onclick=\"MakeLCT('clearAll');CloseTab('vkl3');\"><img border=\"0\" src=\"/styles/delete.gif\">Очистить очередь печати</a>");
			w.Write("<a href='#' onclick=\"doSrvCmd('Print');\"><img border=\"0\" src=\"/styles/print.gif\">Печать</a>");
			w.Write("</td></tr>");
			w.Write("</tbody></table>");
		}

		public void RenderListColums(TextWriter w)
		{
			string SZSortColumn=f._ColSort;
			string SZSortDirect=" ASC";

			w.Write("<table width='100%' cellSpacing=0 cellPadding=0 id='listColumns' ondrop='fnGetInfo()' ondragstart='fnSetInfo()' ondragover='fnCancelDefault()' >");

			ArrayList arcol=null;
			if(f._ColOrder.Length>0)
			{
				arcol=new ArrayList(f.Columns);
				foreach(string col in arcol)
					RenderRowColumns(w,col,"checked",SZSortColumn,SZSortDirect);
			}

			foreach(string col in allColumns.Keys)
			{
				if(arcol!=null && arcol.Contains(col))
					continue;
				RenderRowColumns(w,col,"",SZSortColumn,SZSortDirect);
			}


			w.Write("</table>");
		}


		#endregion


		//-------------------------------------------------------------------------------

		#region Victor
		Hashtable allColumns;


		string MakeOrderCondition(ref string sql)
		{
			if(f._ColSort.Length==0)
				return "";

			string col = f._ColSort.Split(' ')[0];
			string rez = " ORDER BY ";
			switch (col)
			{
				case "CodeDoc":
					rez+="СЗ.КодДокумента";
					break;

				case "DateDoc":
					rez+="СЗ.ДатаДокумента";
					break;

				case "NumDoc":
					rez+="СЗ.НомерДокумента";
					break;

				case "Amount":
					rez+="СЗ.Float1";
					break;

				case "TypeSZ":
				case "ReserveDate":
					rez+="СЗ.Дата2";
					break;

				case "OtgruzkaPoPredoplate":
					rez+="СЗ.Flag2";
					break;

				case "ZayavkaNaPokupku":
					sql+=" LEFT JOIN vwДокументы zp ON zp.КодДокумента=СЗ.КодДокумента";
					rez+="zp.ДатаДокумента";
					break;

				case "Firm":
					sql+=" LEFT JOIN Справочники.dbo.vwЛица F ON F.КодЛица=СЗ.КодЛица1";
					rez+="F.Кличка";
					break;

				case "Buyer":
					sql+=" LEFT JOIN Справочники.dbo.vwЛица F ON F.КодЛица=СЗ.КодЛица2";
					rez+="F.Кличка";
					break;

				case "GPPerson":
					sql+=" LEFT JOIN Справочники.dbo.vwЛица F ON F.КодЛица=СЗ.КодЛица4";
					rez+="F.Кличка";
					break;

				case "Currency":
					sql+=" INNER JOIN Справочники.dbo.Ресурсы Res ON Res.КодРесурса=СЗ.КодРесурса1";
					rez+="Res.РесурсРус";
					break;

				case "SenderPlace":
					sql+=" LEFT JOIN Справочники.dbo.МестаХранения Mh ON Mh.КодМестаХранения=СЗ.КодМестаХранения";
					rez+="Mh.МестоХранения";
					break;

				case "SkladTo":
					sql+=" LEFT JOIN Справочники.dbo.vwСклады sklTo ON sklTo.КодСклада=СЗ.КодСклада2";
					rez+="sklTo.Склад";
					break;

				case "BazisPostavki":
					sql+=" LEFT JOIN Справочники.dbo.БазисыПоставок baz ON baz.КодБазисаПоставки=СЗ.КодБазисаПоставки";
					rez+="baz.Название";
					break;

				case "GPWesel":
					sql+=" LEFT JOIN Справочники.dbo.ТранспортныеУзлы tu ON tu.КодТранспортногоУзла=СЗ.КодТУзла2";
					rez+="tu.Название";
					break;

				default:
					return "";
			}

			if(f._ColSort.Split(' ').Length>1)
				rez+=" "+f._ColSort.Split(' ')[1];

			return rez;
		}

		void AddFilterSelect(TextWriter sql,string sqlField,V3.List Sign,string Value)
		{
			if(Value.Length==0)
				sql.Write(" AND (СЗ.{0} is {1}null)",sqlField,Sign.Value.Equals("1")?"":"NOT ");
			else
			{
				if(Value.IndexOf(',')==0)
					sql.Write(" AND (СЗ.{0}{1}={2})",sqlField,Sign.Value.Equals("1")?"":"!",Value);
				else
					sql.Write(" AND (СЗ.{0} {1}IN({2}){3})",sqlField,Sign.Value.Equals("1")?"":"NOT ",Value,Sign.Value.Equals("1")?"":(" OR СЗ."+sqlField+" IS NULL "));
			}

		}
		string MakeWhereCondition(SqlCommand cm)
		{
			StringWriter sql = new StringWriter();

			//КодДокумента
			if(CodeDoc.Value.Length>0)
				sql.Write(" AND (СЗ.КодДокумента ={0})",CodeDoc.Value);

			//номер служебной записки
			if(NumberFlag.Value.Equals("1"))
			{
				string numberwords = HowSearch.Value.Equals("1")?"":"%";
				numberwords = numberwords+FOptText.SqlEscape(FOptText.GetWords(Number.Value,"[^ ]+")).Replace(" ","%") +"%";
				sql.Write(" AND (СЗ.НомерДокумента LIKE +'{0}')",numberwords);
			}

			//назначение платежа
			if(PurposeFlag.Value.Equals("1"))
			{
				sql.Write("AND (СЗ.Text300_1 LIKE '%{0}%')", Purpose.Value);
			}

			//дата служебной записки
			if((periodObj.DateTo.Value.Length !=0) || (periodObj.DateFrom.Value.Length != 0))
			{
				if(periodObj.DateTo.Value.Length==0)
				{
					sql.Write(" AND (СЗ.ДатаДокумента>=@ДатаС)");
					cm.Parameters.Add("@ДатаС",periodObj.DateFrom.ValueDateTime);
				}
				else if(periodObj.DateFrom.Value.Length==0)
				{
					sql.Write(" AND (СЗ.ДатаДокумента<@ДатаПо)");
					cm.Parameters.Add("@ДатаПо",periodObj.DateTo.ValueDateTime.AddDays(1d));
				}
				else
				{
					sql.Write(" AND (СЗ.ДатаДокумента>=@ДатаС AND СЗ.ДатаДокумента<@ДатаПо)");
					cm.Parameters.Add("@ДатаС",periodObj.DateFrom.ValueDateTime);
					cm.Parameters.Add("@ДатаПо",periodObj.DateTo.ValueDateTime.AddDays(1d));
				}
			}

			//тип служебной записки
			if(SZTypeFlag.Value.Equals("1"))
				sql.Write(" AND (СЗ.КодТипаДокумента = {0} )",SZType.V3Value.ToString());

			//Есть подписи по документу
			if(Sign0Flag.Value.Equals("1"))
				sql.Write(" AND ({0}EXISTS (SELECT * FROM ПодписиДокументов WHERE ПодписиДокументов.КодДокумента=СЗ.КодДокумента))",Sign0.Value.Equals("0")?"":"NOT ");

			//Документ подписан моей подписью
			if(SignMeFlag.Value.Equals("1"))
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
				sql.Write(" AND ({0}EXISTS (SELECT * FROM ПодписиДокументов WHERE ПодписиДокументов.КодДокумента=СЗ.КодДокумента AND КодСотрудника={1}))",SignMe.Value.Equals("0")?"":"NOT ",p._CurrentEmployee);
			}
			//Документ подписан сотрудником
			if(SignEmlFlag.Value.Equals("1") && SignEml.Value.Length>0)
				sql.Write(" AND (EXISTS (SELECT * FROM ПодписиДокументов WHERE ПодписиДокументов.КодДокумента=СЗ.КодДокумента AND КодСотрудника={0}))",SignEml.Value);

			//Документ не подписан сотрудником
			if(SignNoEmlFlag.Value.Equals("1") && SignNoEml.Value.Length>0)
				sql.Write(" AND (NOT EXISTS (SELECT * FROM ПодписиДокументов WHERE ПодписиДокументов.КодДокумента=СЗ.КодДокумента AND КодСотрудника={0}))",SignNoEml.Value);

			//Выполнен
			if(Sign1Flag.Value.Equals("1"))
				sql.Write(" AND ({0}EXISTS (SELECT * FROM ПодписиДокументов WHERE ПодписиДокументов.КодДокумента=СЗ.КодДокумента AND ТипПодписи=1))",Sign1.Value.Equals("0")?"":"NOT ");

			return sql.ToString();
		}

		private bool CheckEntry(string[] origList, string[] entList, bool checkCriterion)
		{
			bool checkResult = false;

			foreach(string oId in origList)
			{
				foreach(string sID in entList)
				{
					if ((oId == sID && checkCriterion)
						|| (oId != sID && !checkCriterion))
						checkResult = true;
				}
			}

			return checkResult;
		}

		private bool CheckSZ_BaseDoc(SZ_ sz)
		{
			bool checkResult = true;
			//Продавец
			if(ProdavetsFlag.Value == "1")
			{
				if(f._Prodavets.Length == 0 )
				{
					if(sz._Poluchatel.Length != 0 && ProdavetsIn.Value == "1")
						return false;

					if(sz._Poluchatel.Length == 0 && ProdavetsIn.Value != "1")
						return false;
				}
				else if(f._Prodavets.Length > 0)
				{
					checkResult = CheckEntry(f._Prodavets.Split(','),
						sz._Poluchatel.Split(','),
						ProdavetsIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//покупатель
			if(PokupatelFlag.Value == "1")
			{
				if(f._Pokupatel.Length == 0)
				{
					if (sz._Platelschik.Length != 0 && PokupatelIn.Value == "1")
						return false;

					if(sz._Platelschik.Length == 0 && PokupatelIn.Value != "1")
						return false;
				}
				else if(f._Prodavets.Length > 0)
				{
					checkResult = CheckEntry(f._Pokupatel.Split(','),
						sz._Platelschik.Split(','),
						PokupatelIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//статьи бюджета
			if(BudgetLineFlag.Value == "1")
			{
				StringCollection szBudget = new StringCollection();
				foreach(V2.Docs.SZ.BudgetPosition pos in sz.BudgetPositions)
				{
					if (!szBudget.Contains(pos._Budget))
						szBudget.Add(pos._Budget);
				}
				string szBudgetStr = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(szBudget);

				if(f._BudgetLine.Length == 0)
				{
					if (szBudgetStr.Length != 0 && BudgetLineIn.Value == "1")
						return false;

					if(szBudgetStr.Length == 0 && BudgetLineIn.Value != "1")
						return false;
				}
				else if(f._BudgetLine.Length > 0)
				{
					checkResult = CheckEntry(f._BudgetLine.Split(','),
						szBudgetStr.Split(','),
						BudgetLineIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//банк получателя
			if(BankFlag.Value == "1")
			{
				if(f._Bank.Length == 0)
				{
					if (sz._PoluchatelBank.Length != 0 && BankIn.Value == "1")
						return false;

					if(sz._PoluchatelBank.Length == 0 && BankIn.Value != "1")
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Bank.Split(','),
						sz._PoluchatelBank.Split(','),
						BankIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//р/с получателя
			if(StoreFlag.Value == "1")
			{
				if(f._Store.Length == 0)
				{
					if (sz._PoluchatelRS.Length != 0 && StoreIn.Value == "1")
						return false;

					if(sz._PoluchatelRS.Length == 0 && StoreIn.Value != "1")
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Store.Split(','),
						sz._PoluchatelRS.Split(','),
						StoreIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//договор поставки
			if(DogovorFlag.Value == "1")
			{
				if(f._Dogovor.Length == 0)
				{
					if (sz._Dogovor.Length != 0 && DogovorIn.Value == "1")
						return false;

					if(sz._Dogovor.Length == 0 && DogovorIn.Value != "1")
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Dogovor.Split(','),
						sz._Dogovor.Split(','),
						DogovorIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//документы основания
			if(PrilFlag.Value == "1")
			{
				if(f._Pril.Length == 0)
				{
					if (sz._DokumentyOsnovaniya.Length != 0 && PrilIn.Value == "1")
						return false;

					if(sz._DokumentyOsnovaniya.Length == 0 && PrilIn.Value != "1")
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Pril.Split(','),
						sz._DokumentyOsnovaniya.Split(','),
						PrilIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}


			if(PasportFlag.Value == "1")
			{
				if(f._ZvkPasport.Length == 0)
				{
					if (sz._PasportSdelki.Length != 0 && PasportIn.Value == "1")
						return false;

					if(sz._PasportSdelki.Length == 0 && PasportIn.Value != "1")
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._ZvkPasport.Split(','),
						sz._PasportSdelki.Split(','),
						PasportIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			if(SZPaymentFlag.Value == "1")
			{
				Doc[] docs = sz.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie);
				if (docs.Length != 0)
				{
					decimal totalPaymentSum = 0;
					foreach(Doc pp in docs)
						if(!pp.Unavailable)
							totalPaymentSum += (pp._Money1.Length == 0) ? 0 : decimal.Parse(pp._Money1.Replace(".", ","));

					if (totalPaymentSum >= ((sz._Money1.Length == 0) ? 0 : decimal.Parse(sz._Money1.Replace(".", ","))))
						return false;
				}
			}

			if(CurrencyFlag.Value == "1")
			{
				if(f._Currency.Length == 0)
				{
					if (sz._Valyuta.Length != 0 && CurrencyIn.Value == "1")
						return false;

					if(sz._Valyuta.Length == 0 && CurrencyIn.Value != "1")
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Currency.Split(','),
						sz._Valyuta.Split(','),
						CurrencyIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			if(SwiftFlag.Value == "1")
			{
				string szPaymentList = GetLinkedDocsByType(sz, Kesco.Lib.Web.DocTypes.DocType._Swift);
				if(f._Swift.Length == 0)
				{
					if (szPaymentList.Length != 0 && SwiftIn.Value == "1")
						return false;

					if(szPaymentList.Length == 0 && SwiftIn.Value != "1")
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Swift.Split(','),
						szPaymentList.Split(','),
						SwiftIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			if(PaymentListFlag.Value == "1")
			{
				string szPaymentList = GetLinkedDocsByType(sz, Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie);
				if(f._PaymentList.Length == 0)
				{
					if (szPaymentList.Length != 0 && PaymentListIn.Value == "1")
						return false;

					if(szPaymentList.Length == 0 && PaymentListIn.Value != "1")
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._PaymentList.Split(','),
						szPaymentList.Split(','),
						PaymentListIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			if(SumFlag.Value == "1")
			{
				double sumFrom	= SumFrom.ValueDouble;
				double sumTo	= SumTo.ValueDouble;
				double summa	= double.Parse(sz._Summa.Replace('.', ','));

				if (sz._Summa.Length == 0 || sumFrom >= summa || sumTo <= summa)
					return false;
			}

			return checkResult;
		}

		private string GetLinkedDocsByType(SZ_ sz, string type)
		{
			StringCollection paymentArr = new StringCollection();
			foreach(Doc doc in sz.GetLinkedDocs(type))
			{
				if (!paymentArr.Contains(doc._ID))
					paymentArr.Add(doc._ID);
			}

			return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(paymentArr);
		}

		private bool FilterAllowSZ(Doc doc)
		{
			if (doc is SZ_)
				return CheckSZ_BaseDoc(doc as SZ_);

			return true;
		}

		private Doc GetSZByType(string typeID, string szID)
		{
			Type szType = objHash[typeID] as Type;
			object[] paramList = {szID};

			return Activator.CreateInstance(szType, paramList) as Doc;
		}

		private string MakeDocTypeCondition()
		{
			System.Text.StringBuilder query = new System.Text.StringBuilder(" AND (");

			for(int i = 0; i < SZType.Items.Count; i++)
			{
				if (i != 0)
					query.Append(" OR ");
				query.Append(string.Format("КодТипаДокумента = {0}",  SZType.Items.Keys[i]));
			}
			query.Append(") ");

			return query.ToString();
		}

		void Search()
		{
			SqlConnection cn=new SqlConnection(Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
			SqlCommand cm=new SqlCommand("",cn);
			System.IO.StringWriter w = new System.IO.StringWriter();

			if (Session["PageIndex"] == null)
			{
				PageNum.Value = "1";
				PageNum.RefreshRequired = true;
			}
			string SQL=@"SELECT КодДокумента as КодСлужебнойЗаписки, КодТипаДокумента FROM vwДокументыДокументыДанные СЗ ";
			string where=" WHERE КодДокумента IS NOT NULL " + MakeDocTypeCondition() + MakeWhereCondition(cm);
			string order=MakeOrderCondition(ref	SQL);
			SQL = SQL + where + order;

			//---------------------------------------
			//сформируем строки таблицы
			cm.CommandText=SQL;
			SqlDataReader reader=null;
			try
			{
				cn.Open();
				reader=cm.ExecuteReader(CommandBehavior.CloseConnection);
			}
			catch(Exception ex)
			{
				cn.Close();
				throw ex;
			}

			int CountRows=0;
			if (reader.HasRows)
			{
				//шапка таблицы
				#region шапка таблицы
				w.Write("<table width='100%' border='1' id='szRows' cellpadding=0 cellspacing=0>");
				w.Write("<tr class='GridHeader'>");
				w.Write("<td><input type='checkbox' id='selectall' onclick=\"MakeLCT('all')\"></td>");
				//w.Write(string.Format("<td><input type='checkbox' id=\"selectAll\" onclick=\"doSrvCmd('Select','all', '')\"></td>", ));
				w.Write("<td>");
				if ((SZTypeFlag.Value.Equals("1") && !SZType.Value.Equals("2296")) || SZTypeFlag.Value.Equals("0"))
					w.Write("<td><nobr>Плат. операции</nobr>");

				foreach(string col in f.Columns)
				{
					if(!allColumns.Contains(col))
						continue;

					if(((string[])allColumns[col])[1].Equals("1"))
						w.Write("<td align='center'><nobr><a href='#' onclick=\"doSrvCmd('Sort','{0}')\">{1}</a></nobr></td>",col,((string[])allColumns[col])[0]);
					else if(((string[])allColumns[col])[1].Equals("2"))
						w.Write("<td align='center' width='350px' ><nobr>{0}</nobr></td>",((string[])allColumns[col])[0]);
					else
						w.Write("<td align='center'><nobr>{0}</nobr></td>",((string[])allColumns[col])[0]);
				}
				w.Write("</tr>");
				#endregion
				int _firstRow=0,_lastRow=0;
				_firstRow=(this.PageNum.ValueInt-1)*this.ItemsPerPage.ValueInt;	//первая строка на странице
				_lastRow=_firstRow+this.ItemsPerPage.ValueInt;			//последняя строка на странице

				Doc doc;
				int i = 0;
				while (reader.Read())
				{
					doc = GetSZByType(reader["КодТипаДокумента"].ToString(), reader["КодСлужебнойЗаписки"].ToString());

					if (!FilterAllowSZ(doc))
						continue;

					CountRows++;
					if(CountRows<=_firstRow) continue;
					if(CountRows>_lastRow) continue;//break

					w.Write(string.Format("<tr class='{0}'>", (i % 2 == 0) ? "GridItem" : "GridItemA"));
					w.Write("<td><input type='checkbox' onclick=\"MakeLCT('')\"></td>");
					//карандашик
					w.Write("<td>");
					RenderLinkDoc(w, doc._ID);
					w.Write("<img border=0 src='/styles/edit.gif'>");
					RenderLinkEnd(w);
					w.Write("</td>");

					w.Write("<td>");

					RenderPayment(w, doc, reader["КодТипаДокумента"].ToString());
					w.Write("</td>");

					string []par;
					foreach(string col in f.Columns)
					{
						if(!allColumns.Contains(col)) continue;
						par=(string [])allColumns[col];
						w.Write("<td{0}>",par[2].Equals("1")?" align='right'":"");
						ValueToGrid(col, w, doc, reader, reader["КодТипаДокумента"].ToString());
						w.Write("</td>");
					}
					w.Write("</tr>");
					i++;

				}
				//---------------------------------------
				w.Write("</table>");
			}
			else
				this.V3CS_Alert("Записей не найдено");

			this.PageCount.ValueInt = CountRows / this.ItemsPerPage.ValueInt + (CountRows % this.ItemsPerPage.ValueInt > 0 ? 1 : 0);
			this.PageCount.RefreshRequired = true;
			Session["PageIndex"] = null;


			JS.Write("window.status = 'Найдено [{0}] записей';", CountRows);
			JS.Write("document.getElementById('grid').innerHTML={0};", AddJSArg(w.ToString()));
			JS.Write("SetStyleNavButton();");
		}

		private void CreatePaymentLink(System.IO.StringWriter w, Doc doc, Kesco.Lib.Web.DocTypes.DocType type)
		{
			w.Write("<a href=\"");
			w.Write(type._Url + "?docid=" + doc._ID);
			w.Write("\" target=\"_blank\">Создать платежное поручение</a> ");
		}

		private void RenderPayment(System.IO.StringWriter w, Doc doc, string docType)
		{
			Kesco.Lib.Web.DocTypes.DocType type = null;
			Doc[] docs = null;
			if(docType == "2295")
			{
				type = new Kesco.Lib.Web.DocTypes.DocType( Kesco.Lib.Web.DocTypes.DocType._Swift );
				docs = doc.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._Swift);
			}
			else
			{
				type = new Kesco.Lib.Web.DocTypes.DocType( Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie );
				docs = doc.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie);
			}
			if (docs == null || docs.Length == 0)
				CreatePaymentLink(w, doc, type);
			else
			{
				decimal totalPaymentSum = 0;
				foreach(Doc pp in docs)
				{
					if(!pp.Unavailable)
					{
						totalPaymentSum += (pp._Money1.Length == 0) ? 0 : decimal.Parse(pp._Money1.Replace(".", ","));
						RenderLinkDoc(w, pp._ID);
						w.Write(pp.FullName);
						RenderLinkEnd(w);
					}
					else
						w.Write("#" + pp._ID);
					w.Write("<BR>");
				}
				if (totalPaymentSum < ((doc._Money1.Length == 0) ? 0 : decimal.Parse(doc._Money1.Replace(".", ","))))
					CreatePaymentLink(w, doc, type);
			}
		}

		void RenderKolichestvo(TextWriter w,V2.Docs.SZ.OTG sz,string kol,string unit,string unitid)
		{
			w.Write("<nobr>");
			if(sz._Currency.Length>0)
				RenderNumber(w,kol,sz.Currency.GetScale4Unit(unitid,0));
			else
				RenderNumber(w,kol,0);
			if(sz._Unit.Length>0)
				w.Write(sz.Unit._SymbolRus);
			w.Write("</nobr>");
		}

		private void SZValueToGrid(string col,TextWriter w, SZ_ sz, SqlDataReader reader, string docType)
		{
			switch(col)
			{

				case "CodeDoc":
					w.Write(sz._ID);
					break;

					//Покупатель
				case "Buyer":
					if(sz._Platelschik.Length==0)
						w.Write("&nbsp;");
					else
					{
						if(!sz.Platelschik.Unavailable)
						{
							RenderLinkPerson(w,sz._Platelschik);
							w.Write(sz.Platelschik._Name);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+sz._Platelschik);
					}
					break;

				case "NumDoc":
					w.Write(sz._Number.Length==0?"&nbsp;":sz._Number);
					break;

				case "BudgetLine":
					if(sz._BudgetPositions.Length==0)
						w.Write("&nbsp;");
					else
					{
						foreach(V2.Docs.SZ.BudgetPosition pos in sz.BudgetPositions)
						{
							if(!pos.Budget.Unavailable)
							{
								RenderLinkPerson(w, pos.Budget._ID);
								w.Write(pos.Budget._Name);
								RenderLinkEnd(w);
								w.Write("<br>");
							}
							else
								w.Write("#" + pos.Budget._ID);
						}
					}
					break;


					//р/с получателя
					case "Store":
						if(sz._PoluchatelRS.Length==0)
							w.Write("&nbsp;");
						else
						{
							if(!sz.PoluchatelRS.Unavailable)
							{
								RenderLinkPerson(w,sz._PoluchatelRS);
								w.Write(sz.PoluchatelRS._Name);
								RenderLinkEnd(w);
							}
							else
								w.Write("#"+sz._PoluchatelRS);
						}
					break;

				//банк получателя
				case "Bank":
					if(sz._PoluchatelBank.Length==0)
						w.Write("&nbsp;");
					else
					{
						if(!sz.PoluchatelBank.Unavailable)
						{
							RenderLinkPerson(w,sz._PoluchatelBank);
							w.Write(sz.PoluchatelBank._Name);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+sz._PoluchatelBank);
					}
					break;

				case "DateDoc":
					if(sz._Date.Length==0)
						w.Write("&nbsp;");
					else
						w.Write(sz.Date.ToShortDateString());
					break;

					//Продавец
				case "Firm":
					if(sz._Poluchatel.Length==0)
						w.Write("&nbsp;");
					else
					{
						if(!sz.Poluchatel.Unavailable)
						{
							RenderLinkPerson(w,sz._Poluchatel);
							w.Write(sz.Poluchatel._Name);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+sz._Poluchatel);
					}
					break;

				case "SZSum":
					if(sz._Summa.Length>0)
						w.Write(sz._Summa);
					else
						w.Write("&nbsp;");
					break;

				case "SZCurrency":
					if(sz._Valyuta.Length==0)
						w.Write("&nbsp;");
					else
					{
						RenderLinkResource(w,sz._Valyuta);
						w.Write(sz.Valyuta._Name);
						RenderLinkEnd(w);
					}
					break;

				case "PurposeSZ":
					if(sz._NaznacheniePlatezha.Length > 0)
						w.Write(sz._NaznacheniePlatezha);
					else
						w.Write("&nbsp;");
					break;

				case "TypeSZ":
					if(SZType.V3Value.ToString().Length > 0)
						w.Write(SZType.Items[docType].ToString());
					else
						w.Write("&nbsp;");
					break;

					//Приложение к договору
				case "BaseDocs":
					if(sz._DokumentyOsnovaniya.Length>0)
					{
						foreach(Doc curDoc in sz.DokumentyOsnovaniya)
						{
							if(!curDoc.Unavailable)
							{

								RenderLinkDoc(w,curDoc._ID);
								w.Write(curDoc.FullName);
								RenderLinkEnd(w);
							}
							else
								w.Write("#"+curDoc._ID);
							w.Write("<BR>");
						}
					}
					else
						w.Write("&nbsp;");
					break;

					//Договор поставки
				case "SupplyAgreement":
					if(sz._Dogovor.Length>0)
					{
						if(!sz.Dogovor.Unavailable)
						{
							RenderLinkDoc(w,sz.Dogovor._ID);
							w.Write(sz.Dogovor.FullName);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+sz._Dogovor);
					}
					else
						w.Write("&nbsp;");
					break;

				case "Pasport":
					if(sz._PasportSdelki.Length==0)
						w.Write("&nbsp;");
					else
						w.Write(sz.PasportSdelki.FullName);
					break;

				default:
					w.Write("&nbsp;");
					break;
			}
		}

		void ValueToGrid(string col,TextWriter w, Doc doc, SqlDataReader reader, string docType)
		{
			if(doc.Unavailable || doc.DataUnavailable)
				return;

			if (doc is SZ_)
				SZValueToGrid(col, w, doc as SZ_, reader, docType);
		}

		#endregion

	}
}