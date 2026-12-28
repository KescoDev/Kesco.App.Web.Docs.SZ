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
	public partial class AllSZList : V3.Page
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


		protected V3.List CurrencyIn;

		void SetBinder()
		{
			#region Flags

			ZvkBuyFlag.Binder		= new V3.Binder(f, "_ZvkBuyFlag");
			Sign0Flag.Binder		= new V3.Binder(f, "_Sign0Flag");
			SignMeFlag.Binder		= new V3.Binder(f, "_SignMeFlag");
			SignEmlFlag.Binder		= new V3.Binder(f, "_SignEmlFlag");
			SignNoEmlFlag.Binder	= new V3.Binder(f, "_SignNoEmlFlag");
			Sign1Flag.Binder		= new V3.Binder(f, "_Sign1Flag");
			SumFlag.Binder			= new V3.Binder(f, "_SumFlag");
			CurrencyFlag.Binder		= new V3.Binder(f, "_CurrencyFlag");
			GPFlag.Binder			= new V3.Binder(f, "_GPFlag");

			SZTypeFlag.Binder		= new V3.Binder(f, "_SZTypeFlag");

			ProdavetsFlag.Binder	= new V3.Binder(f, "_ProdavetsFlag");
			GPWeselFlag.Binder		= new V3.Binder(f, "_GPWeselFlag");
			SenderPlaceFlag.Binder	= new V3.Binder(f, "_SenderPlaceFlag");
			BazisPostavkiFlag.Binder = new V3.Binder(f, "_BazisPostavkiFlag");
			PokupatelFlag.Binder	 = new V3.Binder(f, "_PokupatelFlag");

			ResourceFlag.Binder		= new V3.Binder(f, "_ResourceFlag");
			KolFlag.Binder			= new V3.Binder(f, "_KolFlag");
			SkladToFlag.Binder		= new V3.Binder(f, "_SkladToFlag");
			DogovorFlag.Binder		= new V3.Binder(f, "_DogovorFlag");
			PrilFlag.Binder			= new V3.Binder(f, "_PrilFlag");
			PasportFlag.Binder		= new V3.Binder(f, "_ZvkPasportFlag");
			NumberFlag.Binder		= new V3.Binder(f, "_NumberFlag");
			PredoplataFlag.Binder	= new V3.Binder(f, "_PredoplataFlag");
			SchetNaPredoplatuFlag.Binder = new V3.Binder(f, "_SchetNaPredoplatuFlag");
			TTNFlag.Binder			= new V3.Binder(f, "_TTNFlag");
			ZVKFlag.Binder			= new V3.Binder(f, "_ZVKFlag");

			#endregion

			#region IN
			GPIn.Binder				= new V3.Binder(f, "_GPIn");
			ProdavetsIn.Binder		= new V3.Binder(f, "_ProdavetsIn");
			PokupatelIn.Binder		= new V3.Binder(f, "_PokupatelIn");
			SenderPlaceIn.Binder	= new V3.Binder(f, "_SenderPlaceIn");
			BazisPostavkiIn.Binder	= new V3.Binder(f, "_BazisPostavkiIn");
			GPWeselIn.Binder		= new V3.Binder(f, "_GPWeselIn");
			ZvkBuyIn.Binder			= new V3.Binder(f, "_ZvkBuyIn");
			ResourceIn.Binder		= new V3.Binder(f, "_ResourceIn");
			SkladToIn.Binder		= new V3.Binder(f, "_SkladToIn");
			DogovorIn.Binder=new V3.Binder(f, "_DogovorIn");
			PrilIn.Binder=new V3.Binder(f, "_PrilIn");
			PasportIn.Binder=new V3.Binder(f, "_ZvkPasportIn");
			SchetNaPredoplatuIn.Binder = new V3.Binder(f, "_SchetNaPredoplatuIn");
			TTNIn.Binder			= new V3.Binder(f, "_TTNIn");
			ZVKIn.Binder			= new V3.Binder(f, "_ZVKIn");
			#endregion

			SignMe.Binder				= new V3.Binder(f, "_SignMe");
			Sign1.Binder				= new V3.Binder(f, "_Sign1");
			Sign0.Binder				= new V3.Binder(f, "_Sign0");
			SignEml.Binder				= new V3.Binder(f, "_SignEml");
			SignNoEml.Binder			= new V3.Binder(f, "_SignNoEml");
			SumFrom.Binder				= new V3.Binder(f, "_SumFrom");
			SumTo.Binder				= new V3.Binder(f, "_SumTo");

			KolFrom.Binder				= new V3.Binder(f, "_KolFrom");
			KolTo.Binder				= new V3.Binder(f, "_KolTo");
			periodObj.DateFrom.Binder	= new V3.Binder(f, "_DateFrom");
			periodObj.DateTo.Binder		= new V3.Binder(f, "_DateTo");
			periodObj.PeriodType.Binder	= new V3.Binder(f, "_PeriodType");
			HowSearch.Binder			= new V3.Binder(f, "_HowSearch");
			Number.Binder				= new V3.Binder(f, "_Number");
			Predoplata.Binder			= new V3.Binder(f, "_Predoplata");
		}

		void SetDataSource()
		{
			if (!postRequest)
			{

				HowSearch.Items.Add("1", "начинается с");
				HowSearch.Items.Add("2", "содержит");

				#region In
				GPIn.Items.Add("1", "=");
				GPIn.Items.Add("2", "<>");

				ProdavetsIn.Items.Add("1", "=");
				ProdavetsIn.Items.Add("2", "<>");

				ResourceIn.Items.Add("1", "=");
				ResourceIn.Items.Add("2", "<>");

				SkladToIn.Items.Add("1", "=");
				SkladToIn.Items.Add("2", "<>");

				PokupatelIn.Items.Add("1", "=");
				PokupatelIn.Items.Add("2", "<>");

				DogovorIn.Items.Add("1", "=");
				DogovorIn.Items.Add("2", "<>");

				PrilIn.Items.Add("1", "=");
				PrilIn.Items.Add("2", "<>");

				ZvkBuyIn.Items.Add("1", "=");
				ZvkBuyIn.Items.Add("2", "<>");

				PasportIn.Items.Add("1", "=");
				PasportIn.Items.Add("2", "<>");

				SenderPlaceIn.Items.Add("1", "=");
				SenderPlaceIn.Items.Add("2", "<>");

				GPWeselIn.Items.Add("1", "=");
				GPWeselIn.Items.Add("2", "<>");

				BazisPostavkiIn.Items.Add("1", "=");
				BazisPostavkiIn.Items.Add("2", "<>");

				SchetNaPredoplatuIn.Items.Add("1", "=");
				SchetNaPredoplatuIn.Items.Add("2", "<>");

				ZVKIn.Items.Add("1", "=");
				ZVKIn.Items.Add("2", "<>");

				TTNIn.Items.Add("1", "=");
				TTNIn.Items.Add("2", "<>");
				#endregion
			}
			V3.Dso4Select.TRWesel dsoGPWesel;
			GPWesel.DataSource = dsoGPWesel = new V3.Dso4Select.TRWesel();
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

			ZvkBuy.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			ZvkBuy.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._ZVKBuy));
			ZvkBuy.DataSource.Type.Fixed=ZvkBuy.DataSource.Type.Enabled=true;

			SkladTo.DataSource.Type.Add( V2.Persons.SkladType._Sklad );
			SkladTo.DataSource.Type.Add( V2.Persons.SkladType._SkladMaterials );
			SkladTo.DataSource.Type.Add( V2.Persons.SkladType._SkladProduced );
			SkladTo.DataSource.Type.Add( V2.Persons.SkladType._Virt );
			SkladTo.DataSource.Type.Fixed = SkladTo.DataSource.Type.Enabled = true;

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

			SchetNaPredoplatu.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			SchetNaPredoplatu.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata));
			SchetNaPredoplatu.DataSource.Type.Fixed=SchetNaPredoplatu.DataSource.Type.Enabled=true;

			ZVK.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			ZVK.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._ZVKShipment));
			ZVK.DataSource.Type.Fixed=ZVK.DataSource.Type.Enabled=true;

			TTN.DataSource.Type.ItemFlagsDefault=FOptItemFlags.Equals|FOptItemFlags.SameAs|FOptItemFlags.ChildOf;
			TTN.DataSource.Type.Add(int.Parse(Kesco.Lib.Web.DocTypes.DocType._TTN));
			TTN.DataSource.Type.Fixed=TTN.DataSource.Type.Enabled=true;
		}
		void SetHandlers()
		{

			#region BeforeSearch
			Dogovor.V3EV_BeforeSearch+=new EventHandler(Dogovor_V3EV_BeforeSearch);
			Pril.V3EV_BeforeSearch+=new EventHandler(Pril_V3EV_BeforeSearch);
			#endregion

			#region Changed

			GP.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_GP"),new D1(V3CS_RefreshGPData)).D);
			SenderPlace.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_SenderPlace"),new D1(V3CS_RefreshSenderPlaceData)).D);
			GPWesel.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_GPWesel"),new D1(V3CS_RefreshGPWeselData)).D);

			ZvkBuy.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_ZvkBuy"),new D1(V3CS_RefreshZvkBuyData)).D);
			Currency.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Currency"),new D1(V3CS_RefreshCurrencyData)).D);
			Pasport.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_ZvkPasport"),new D1(V3CS_RefreshPasportData)).D);

			Prodavets.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Prodavets"),new D1(V3CS_RefreshProdavetsData)).D);
			Pokupatel.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Pokupatel"),new D1(V3CS_RefreshPokupatelData)).D);

			Resource.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Resource"),new D1(V3CS_RefreshResourceData)).D);
			SkladTo.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_SkladTo"),new D1(V3CS_RefreshSkladToData)).D);

			Dogovor.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Dogovor"),new D1(V3CS_RefreshDogovorData)).D);;
			Pril.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_Pril"),new D1(V3CS_RefreshPrilData)).D);
			SumFlag.V3EV_Changed+=new V3.ChangedEventHandler(SumFlag_V3EV_Changed);

			SchetNaPredoplatu.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_SchetNaPredoplatu"),new D1(V3CS_RefreshSchetNaPredoplatuData)).D);
			ZVK.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_ZVK"),new D1(V3CS_RefreshZVKData)).D);
			TTN.V3EV_Changed+=new V3.ChangedEventHandler(new X(new V3.Binder(f,"_TTN"),new D1(V3CS_RefreshTTNData)).D);

			#endregion

			#region Flag
			GPFlag.V3EV_Changed+=new V3.ChangedEventHandler(GPFlag_V3EV_Changed);
			PredoplataFlag.V3EV_Changed+=new V3.ChangedEventHandler(PredoplataFlag_V3EV_Changed);
			SenderPlaceFlag.V3EV_Changed+=new V3.ChangedEventHandler(SenderPlaceFlag_V3EV_Changed);
			GPWeselFlag.V3EV_Changed+=new V3.ChangedEventHandler(GPWeselFlag_V3EV_Changed);
			BazisPostavkiFlag.V3EV_Changed+=new V3.ChangedEventHandler(BazisPostavkiFlag_V3EV_Changed);
			ProdavetsFlag.V3EV_Changed+=new V3.ChangedEventHandler(ProdavetsFlag_V3EV_Changed);
			PokupatelFlag.V3EV_Changed+=new V3.ChangedEventHandler(PokupatelFlag_V3EV_Changed);
			DogovorFlag.V3EV_Changed+=new V3.ChangedEventHandler(DogovorFlag_V3EV_Changed);
			ResourceFlag.V3EV_Changed+=new V3.ChangedEventHandler(ResourceFlag_V3EV_Changed);
			ZvkBuyFlag.V3EV_Changed+=new V3.ChangedEventHandler(ZvkBuyFlag_V3EV_Changed);
			SkladToFlag.V3EV_Changed+=new V3.ChangedEventHandler(SkladToFlag_V3EV_Changed);
			PrilFlag.V3EV_Changed+=new V3.ChangedEventHandler(PrilFlag_V3EV_Changed);
			CurrencyFlag.V3EV_Changed+=new V3.ChangedEventHandler(CurrencyFlag_V3EV_Changed);
			PasportFlag.V3EV_Changed+=new V3.ChangedEventHandler(PasportFlag_V3EV_Changed);
			NumberFlag.V3EV_Changed+=new V3.ChangedEventHandler(NumberFlag_V3EV_Changed);
			Sign0Flag.V3EV_Changed+=new V3.ChangedEventHandler(Sign0Flag_V3EV_Changed);
			Sign1Flag.V3EV_Changed+=new V3.ChangedEventHandler(Sign1Flag_V3EV_Changed);
			SignMeFlag.V3EV_Changed+=new V3.ChangedEventHandler(SignMeFlag_V3EV_Changed);
			SignEmlFlag.V3EV_Changed+=new V3.ChangedEventHandler(SignEmlFlag_V3EV_Changed);
			SignNoEmlFlag.V3EV_Changed+=new V3.ChangedEventHandler(SignNoEmlFlag_V3EV_Changed);
			KolFlag.V3EV_Changed+=new V3.ChangedEventHandler(KolFlag_V3EV_Changed);
			SchetNaPredoplatuFlag.V3EV_Changed+=new V3.ChangedEventHandler(SchetNaPredoplatuFlag_V3EV_Changed);
			ZVKFlag.V3EV_Changed+=new V3.ChangedEventHandler(ZVKFlag_V3EV_Changed);
			TTNFlag.V3EV_Changed+=new V3.ChangedEventHandler(TTNFlag_V3EV_Changed);
			SZTypeFlag.V3EV_Changed+=new V3.ChangedEventHandler(SZTypeFlag_V3EV_Changed);
			#endregion
		}

		void SetReadOnly()
		{
			GP.ReadOnly=GPIn.ReadOnly=f._GPFlag.Equals("0");
			Prodavets.ReadOnly=ProdavetsIn.ReadOnly=f._ProdavetsFlag.Equals("0");
			Pokupatel.ReadOnly=PokupatelIn.ReadOnly=f._PokupatelFlag.Equals("0");

			ZvkBuy.ReadOnly=ZvkBuyIn.ReadOnly=f._ZvkBuyFlag.Equals("0");
			SenderPlace.ReadOnly=SenderPlaceIn.ReadOnly=f._SenderPlaceFlag.Equals("0");
			GPWesel.ReadOnly=GPWeselIn.ReadOnly=f._GPWeselFlag.Equals("0");
			Pasport.ReadOnly=PasportIn.ReadOnly=f._ZvkPasportFlag.Equals("0");
			Currency.ReadOnly=f._CurrencyFlag.Equals("0");
			Dogovor.ReadOnly=DogovorIn.ReadOnly=f._DogovorFlag.Equals("0");
			Pril.ReadOnly=PrilIn.ReadOnly=f._PrilFlag.Equals("0");
			Number.ReadOnly=HowSearch.ReadOnly=f._NumberFlag.Equals("0");

			Resource.ReadOnly=ResourceIn.ReadOnly=f._ResourceFlag.Equals("0");
			SkladTo.ReadOnly=SkladToIn.ReadOnly=f._SkladToFlag.Equals("0");
			Sign0.ReadOnly=f._Sign0Flag.Equals("0");
			SignMe.ReadOnly=f._SignMeFlag.Equals("0");
			SignEml.ReadOnly=f._SignEmlFlag.Equals("0");
			BazisPostavki.ReadOnly=BazisPostavkiIn.ReadOnly=f._BazisPostavkiFlag.Equals("0");
			SignNoEml.ReadOnly=f._SignNoEmlFlag.Equals("0");
			Sign1.ReadOnly=f._Sign1Flag.Equals("0");
			KolFrom.ReadOnly=KolTo.ReadOnly=f._KolFlag.Equals("0");
			SumFrom.ReadOnly=SumTo.ReadOnly=f._SumFlag.Equals("0");
			//SchetNaPredoplatu.ReadOnly=SchetNaPredoplatuIn.ReadOnly=f._SchetNaPredoplatuFlag.Equals("0");
			//TTN.ReadOnly=TTNIn.ReadOnly=f._TTNFlag.Equals("0");
			//Shipment.ReadOnly=ShipmentIn.ReadOnly=f._ShipmentFlag.Equals("0");
			ZVK.ReadOnly=ZVKIn.ReadOnly=f._ZVKFlag.Equals("0");

			Predoplata.ReadOnly=f._PredoplataFlag.Equals("0");
			SZType.ReadOnly=f._SZTypeFlag.Equals("0");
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
				//if (f._SchetNaPredoplatuIn.Length==0) f._SchetNaPredoplatuIn="1";
				if (f._ZVKIn.Length==0) f._ZVKIn="1";
				//if (f._ShipmentIn.Length==0) f._ShipmentIn="1";
				//if (f._TTNIn.Length==0) f._TTNIn="1";
			}
		}

		protected override void V3_LoadState()
		{
			base.V3_LoadState ();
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
			objHash.Add("2296", typeof(OTG));
			objHash.Add("2329", typeof(SZ5_));
			objHash.Add("2328", typeof(SZ4_));
			objHash.Add("2295", typeof(SZ3_));


			SetColumnList();

			ItemsPerPage.V3EV_Changed+=new V3.ChangedEventHandler(ItemsPerPage_V3EV_Changed);
			PageNum.V3EV_Changed+=new V3.ChangedEventHandler(PageNum_V3EV_Changed);

			//Место хранения отправителя
			V3.Dso4Select.Simple dsoSP=new V3.Dso4Select.Simple();
			dsoSP.IDColumn="КодМестаХранения";
			dsoSP.NameColumn="МестоХранения";
			dsoSP.ConnectionString=Kesco.Lib.Web.DataObjectModel.Env.Persons.ConnectionString;
			dsoSP.SqlQuery="SELECT МестоХранения,КодМестаХранения FROM МестаХранения";
			Currency.DataSource.Root.Add(1);
			SenderPlace.DataSource=dsoSP;

			if(!postRequest)
			{
				//номер листа
				PageNum.Value="1";
				ItemsPerPage.Value="20";

				//Базис поставки
				V2.BazisPostavki.FillItems(BazisPostavki.Items);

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
			allColumns.Add("CodeDoc",new string[]{"Код","1","0"});
			allColumns.Add("NumDoc",new string[]{"Номер с/з","1","0"});
			allColumns.Add("DateDoc",new string[]{"Дата с/з","1","0"});
			allColumns.Add("TypeSZ",new string[]{"Тип с/з","1","0"});
			allColumns.Add("Firm",new string[]{"Продавец","1","0"});
			allColumns.Add("Buyer",new string[]{"Покупатель","1","0"});
			allColumns.Add("SupplyAgreement",new string[]{"Договор поставки","0","0"});

			if ((SZTypeFlag.Value.Equals("1") && SZType.Value.Equals("2296")) || SZTypeFlag.Value.Equals("0"))
			{
				allColumns.Add("Resource",new string[]{"Ресурс","1","0"});
				allColumns.Add("Amount",new string[]{"Количество","1","1"});
				allColumns.Add("Pril",new string[]{"Приложение к договору","0","0"});
				allColumns.Add("ZayavkaNaPokupku",new string[]{"Заявка на покупку","0","0"});
				allColumns.Add("OtgruzkaPoPredoplate",new string[]{"Отгрузка по предоплате","1","0"});
				allColumns.Add("ReserveDate",new string[]{"Дата резерва","1","0"});
				allColumns.Add("SenderPlace",new string[]{"Место хранения отправителя","1","0"});
				allColumns.Add("SkladTo",new string[]{"Склад получателя","1","0"});
				allColumns.Add("BazisPostavki",new string[]{"Базис поставки","1","0"});
				allColumns.Add("GPWesel",new string[]{"Пункт назначения","1","0"});
				allColumns.Add("GPPerson",new string[]{"Грузополучатель","1","0"});
				allColumns.Add("Predoplata",new string[]{"Счета на предоплату","0","0"});
			}
			if ((SZTypeFlag.Value.Equals("1") && !SZType.Value.Equals("2296")) || SZTypeFlag.Value.Equals("0"))
			{
				allColumns.Add("SZCurrency",new string[]{"Валюта платежа","1","0"});
				allColumns.Add("BaseDocs",new string[]{"Документы основания","2","0"});
				allColumns.Add("Pasport",new string[]{"Паспорт","0","0"});
				allColumns.Add("SZSum",new string[]{"Сумма платежа","0","0"});
			}
		}

		private void InitSZTypes()
		{
			DataTable dt = new DataTable();
			string query = "SELECT dt1.КодТипаДокумента, dt1.ТипДокумента FROM ТипыДокументов dt2, ТипыДокументов dt1 "
				+ "WHERE dt1.L > dt2.L AND dt1.R < dt2.R AND dt2.КодТипаДокумента = 2218"
				+ " AND (dt1.КодТипаДокумента = 2294 OR dt1.КодТипаДокумента = 2296 OR dt1.КодТипаДокумента = 2327 OR dt1.КодТипаДокумента = 2295 OR dt1.КодТипаДокумента = 2328 OR dt1.КодТипаДокумента = 2329) "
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
				case "NavFirst":
					HoldPageIndex();
					NavFirst();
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
				case "ShowOtgruzheno":
					ShowOtgruzheno(ElCmd.GetAttribute("arg0"));
					break;

				default:
					base.V3_ProcessClientCommand (name);
					break;
			}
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

				case "Currency":
					f._Currency = RemoveFromCollection(f._Currency, _id);
					V3CS_RefreshCurrencyData();
					break;

				case "ZvkBuy":
					f._ZvkBuy = RemoveFromCollection(f._ZvkBuy, _id);
					V3CS_RefreshZvkBuyData();
					break;

				case "Pasport":
					f._ZvkPasport = RemoveFromCollection(f._ZvkPasport, _id);
					V3CS_RefreshPasportData();
					break;

				case "SenderPlace":
					f._SenderPlace = RemoveFromCollection(f._SenderPlace, _id);
					V3CS_RefreshSenderPlaceData();
					break;

				case "SchetNaPredoplatu":
					//f._SchetNaPredoplatu=RemoveFromCollection(f._SchetNaPredoplatu, _id);
					V3CS_RefreshSchetNaPredoplatuData();
					break;

				case "ZVK":
					f._ZVK = RemoveFromCollection(f._ZVK, _id);
					V3CS_RefreshZVKData();
					break;

				case "Shipment":
					//f._Shipment = RemoveFromCollection(f._Shipment, _id);
					V3CS_RefreshShipmentData();
					break;

				case "TTN":
					//f._TTN = RemoveFromCollection(f._TTN, _id);
					V3CS_RefreshTTNData();
					break;

				case "GPWesel":
					f._GPWesel = RemoveFromCollection(f._GPWesel, _id);
					V3CS_RefreshGPWeselData();
					break;

				case "SkladTo":
					f._SkladTo = RemoveFromCollection(f._SkladTo, _id);
					V3CS_RefreshSkladToData();
					break;

				case "Resource":
					f._Resource = RemoveFromCollection(f._Resource, _id);
					V3CS_RefreshResourceData();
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

		private void BazisPostavkiFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			BazisPostavki.ReadOnly=BazisPostavkiIn.ReadOnly=f._BazisPostavkiFlag.Equals("0"); BazisPostavki.RefreshRequired=true; BazisPostavkiIn.RefreshRequired=true;// V3CS_RefreshSkladToData();
		}

		private void SenderPlaceFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SenderPlace.ReadOnly=SenderPlaceIn.ReadOnly=f._SenderPlaceFlag.Equals("0"); SenderPlace.RefreshRequired=true; SenderPlaceIn.RefreshRequired=true; V3CS_RefreshSenderPlaceData();
		}

		private void PredoplataFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Predoplata.ReadOnly=f._PredoplataFlag.Equals("0"); Predoplata.RefreshRequired=true;
		}

		private void GPWeselFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			GPWesel.ReadOnly=GPWeselIn.ReadOnly=f._GPWeselFlag.Equals("0"); GPWesel.RefreshRequired=true; GPWeselIn.RefreshRequired=true; V3CS_RefreshGPWeselData();
		}

		private void DogovorFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Dogovor.ReadOnly=DogovorIn.ReadOnly=f._DogovorFlag.Equals("0"); Dogovor.RefreshRequired=true; DogovorIn.RefreshRequired=true; V3CS_RefreshDogovorData();
		}

		private void ZvkBuyFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			ZvkBuy.ReadOnly=ZvkBuyIn.ReadOnly=f._ZvkBuyFlag.Equals("0"); ZvkBuy.RefreshRequired=true; ZvkBuyIn.RefreshRequired=true; V3CS_RefreshZvkBuyData();
		}

		private void GPFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			GP.ReadOnly=GPIn.ReadOnly=f._GPFlag.Equals("0"); GP.RefreshRequired=true; GPIn.RefreshRequired=true; V3CS_RefreshGPData();
		}

		private void ResourceFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Resource.ReadOnly=ResourceIn.ReadOnly=f._ResourceFlag.Equals("0"); Resource.RefreshRequired=true; ResourceIn.RefreshRequired=true; V3CS_RefreshResourceData();
		}

		private void SkladToFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SkladTo.ReadOnly=SkladToIn.ReadOnly=f._SkladToFlag.Equals("0"); SkladTo.RefreshRequired=true; SkladToIn.RefreshRequired=true; V3CS_RefreshSkladToData();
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
			Currency.ReadOnly=f._CurrencyFlag.Equals("0");
			Currency.RefreshRequired=true;  V3CS_RefreshCurrencyData();
		}

		private void KolFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			KolFrom.ReadOnly=KolTo.ReadOnly=f._KolFlag.Equals("0"); KolFrom.RefreshRequired=true; KolTo.RefreshRequired=true;
		}

		private void SchetNaPredoplatuFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//SchetNaPredoplatu.ReadOnly=SchetNaPredoplatuIn.ReadOnly=f._SchetNaPredoplatuFlag.Equals("0"); SchetNaPredoplatu.RefreshRequired=true; SchetNaPredoplatuIn.RefreshRequired=true; V3CS_RefreshSchetNaPredoplatuData();
		}

		private void TTNFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//TTN.ReadOnly=TTNIn.ReadOnly=f._TTNFlag.Equals("0"); TTN.RefreshRequired=true;TTNIn.RefreshRequired=true; V3CS_RefreshTTNData();
		}

		private void ZVKFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			ZVK.ReadOnly=ZVKIn.ReadOnly=f._ZVKFlag.Equals("0"); ZVK.RefreshRequired=true; ZVKIn.RefreshRequired=true; V3CS_RefreshZVKData();
		}

		private void NumberFlag_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Number.ReadOnly=HowSearch.ReadOnly=f._NumberFlag.Equals("0"); Number.RefreshRequired=true; HowSearch.RefreshRequired=true;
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

		#endregion


		#endregion


		#region Render

		protected void V3CS_RefreshSenderPlaceData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderSenderPlaceData(w);
			JS.Write("document.getElementById('SenderPlaceData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderSenderPlaceData(System.IO.TextWriter w)
		{
			RenderPlaceHTML(w,f._SenderPlace,"SenderPlace",SenderPlace.ReadOnly);
		}

		protected void V3CS_RefreshGPData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderGPData(w);
			JS.Write("document.getElementById('GPData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderGPData(System.IO.TextWriter w)
		{
			RenderPersonHTML(w, f._GP, "GP", GP.ReadOnly);
		}


		protected void V3CS_RefreshZvkBuyData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderZvkBuyData(w);
			JS.Write("document.getElementById('ZvkBuyData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderZvkBuyData(System.IO.TextWriter w)
		{
			RenderDocHTML(w,f._ZvkBuy,"ZvkBuy",ZvkBuy.ReadOnly);
		}

		protected void V3CS_RefreshZVKData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderZVKData(w);
			JS.Write("document.getElementById('ZVKData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderZVKData(System.IO.TextWriter w)
		{
			RenderDocHTML(w,f._ZVK,"ZVK",ZVK.ReadOnly);
		}

		protected void V3CS_RefreshTTNData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderTTNData(w);
			JS.Write("document.getElementById('TTNData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		protected void RenderTTNData(System.IO.TextWriter w)
		{
			//RenderDocHTML(w,f._TTN,"TTN",TTN.ReadOnly);
		}

		protected void V3CS_RefreshShipmentData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderShipmentData(w);
			JS.Write("document.getElementById('ShipmentData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderShipmentData(System.IO.TextWriter w)
		{
		//	RenderDocHTML(w,f._Shipment,"Shipment",Shipment.ReadOnly);
		}


		protected void V3CS_RefreshSchetNaPredoplatuData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			//RenderSchetNaPredoplatuData(w);
			JS.Write("document.getElementById('SchetNaPredoplatuData').innerHTML={0};",AddJSArg(w.ToString()));

		}
		//protected void RenderSchetNaPredoplatuData(System.IO.TextWriter w){RenderDocHTML(w,f._SchetNaPredoplatu,"SchetNaPredoplatu",SchetNaPredoplatu.ReadOnly);}


		protected void V3CS_RefreshGPWeselData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderGPWeselData(w);
			JS.Write("document.getElementById('GPWeselData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderGPWeselData(System.IO.TextWriter w)
		{
			RenderWeselHTML(w,f._GPWesel,"GPWesel",GPWesel.ReadOnly);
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

			/////////////////////////////////////////////////////////////

			//отгрузка по предоплате
			if(PredoplataFlag.Value.Equals("1"))
				sql.Write(" AND (СЗ.Flag2 {0})",Predoplata.Value.Equals("1")?"=1":" is null");

			/////////////////////////////////////////////////////////////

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
			if(ProdavetsFlag.Value.Equals("1"))
			{
				if(f._Pokupatel.Length == 0)
				{
					if(sz._Poluchatel.Length == 0)
						return false;
				}
				else if(f._Pokupatel.Length > 0)
				{
					checkResult = CheckEntry(f._Pokupatel.Split(','),
						sz._Poluchatel.Split(','),
						PokupatelIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//покупатель
			if(PokupatelFlag.Value.Equals("1"))
			{
				if(f._Prodavets.Length == 0)
				{
					if (sz._Platelschik.Length == 0)
						return false;
				}
				else if(f._Prodavets.Length > 0)
				{
					checkResult = CheckEntry(f._Prodavets.Split(','),
						sz._Platelschik.Split(','),
						ProdavetsIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//договор поставки
			if(DogovorFlag.Value.Equals("1"))
			{
				if(f._Dogovor.Length == 0)
				{
					if(sz._Dogovor.Length == 0) //проверка на наличие договора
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
			if(PrilFlag.Value.Equals("1"))
			{
				if (f._Pril.Length == 0)
				{
					if (sz._DokumentyOsnovaniya.Length == 0) //проверка на наличие документов основания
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


			if(PasportFlag.Value.Equals("1"))
			{
				if(f._ZvkPasport.Length == 0)
				{
					if(sz._PasportSdelki.Length == 0) //проверка на наличие документов основания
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

			if(CurrencyFlag.Value.Equals("1"))
			{
				if(f._Currency.Length == 0)
				{
					if (sz._Valyuta.Length == 0) //проверка на наличие документов основания
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Currency.Split(','),
						sz._Valyuta.Split(','),
						true);

					if (!checkResult)
						return false;
				}
			}

			if(SumFlag.Value.Equals("1"))
			{
				double sumFrom	= double.Parse(SumFrom.Value.Replace('.', ','));
				double sumTo	= double.Parse(SumTo.Value.Replace('.', ','));
				double summa	= double.Parse(sz._Summa.Replace('.', ','));

				if (sz._Summa.Length == 0 || sumFrom >= summa || sumTo <= summa)
					return false;
			}

			return checkResult;
		}

		private bool CheckOTGDoc(OTG doc)
		{
			bool checkResult = true;
			//Продавец
			if(ProdavetsFlag.Value.Equals("1"))
			{
				if(f._Pokupatel.Length == 0)
				{
					if(doc._Firm.Length == 0)
						return false;
				}
				else if(f._Pokupatel.Length > 0)
				{
					checkResult = CheckEntry(f._Pokupatel.Split(','),
						doc._Firm.Split(','),
						PokupatelIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}


			//покупатель
			if(PokupatelFlag.Value.Equals("1"))
			{
				if(f._Prodavets.Length == 0)
				{
					if (doc._Buyer.Length == 0)
						return false;
				}
				else if(f._Prodavets.Length > 0)
				{
					checkResult = CheckEntry(f._Prodavets.Split(','),
						doc._Buyer.Split(','),
						ProdavetsIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//Грузополучатель
			if(GPFlag.Value.Equals("1"))
			{
				if(f._GP.Length == 0)
				{
					if (doc._GPPerson.Length == 0)
						return false;
				}
				else if(f._GP.Length > 0)
				{
					checkResult = CheckEntry(f._GP.Split(','),
						doc._GPPerson.Split(','),
						GPIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//договор поставки
			if(DogovorFlag.Value.Equals("1"))
			{
				if(f._Dogovor.Length == 0)
				{
					if(doc._SupplyAgreement.Length == 0) //проверка на наличие договора
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Dogovor.Split(','),
						doc._SupplyAgreement.Split(','),
						DogovorIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//документы основания
			if(PrilFlag.Value.Equals("1"))
			{
				if (f._Pril.Length == 0)
				{
					if (doc._AgreementAppendix.Length == 0) //проверка на наличие документов основания
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Pril.Split(','),
						doc._AgreementAppendix.Split(','),
						PrilIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//Заявка на покупку
			if(ZvkBuyFlag.Value.Equals("1"))
			{
				if (f._ZvkBuy.Length == 0)
				{
					if (doc._PosZvkBuy.Length == 0)
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._ZvkBuy.Split(','),
						doc._PosZvkBuy.Split(','),
						ZvkBuyIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//Склад получателя
			if(SkladToFlag.Value.Equals("1"))
			{
				if (f._SkladTo.Length == 0)
				{
					if (doc._RecipientSklad.Length == 0)
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._SkladTo.Split(','),
						doc._RecipientSklad.Split(','),
						SkladTo.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//Ресурс
			if(ResourceFlag.Value.Equals("1"))
			{
				if (f._Resource.Length == 0)
				{
					if (doc._Resource.Length == 0)
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._Resource.Split(','),
						doc._Resource.Split(','),
						ResourceIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//Количество
			if(KolFlag.Value.Equals("1"))
			{
				double kolFrom	= double.Parse(KolFrom.Value.Replace('.', ','));
				double kolTo	= double.Parse(KolTo.Value.Replace('.', ','));
				double kol		= double.Parse(doc._Amount.Replace('.', ','));

				if (doc._Amount.Length == 0 || kolFrom >= kol || kolTo <= kol)
					return false;
			}

			//Отгрузка по предоплате
			if(PredoplataFlag.Value.Equals("1"))
			{
				if (doc.OtgruzkaPoPredoplate != Predoplata.Checked)
					return false;
			}

			//Место хранения отправителя
			if(SenderPlaceFlag.Value.Equals("1"))
			{
				if (f._SenderPlace.Length == 0)
				{
					if (doc._SenderPlace.Length == 0)
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._SenderPlace.Split(','),
						doc._SenderPlace.Split(','),
						SenderPlaceIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//Базис поставки
			if(BazisPostavkiFlag.Value.Equals("1"))
			{
				if (f._BazisPostavki.Length == 0)
				{
					if (doc._BazisPostavki.Length == 0)
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._BazisPostavki.Split(','),
						doc._BazisPostavki.Split(','),
						BazisPostavkiIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			//Пункт назначения
			if(GPWeselFlag.Value.Equals("1"))
			{
				if (f._GPWesel.Length == 0)
				{
					if (doc._GPPersonWesel.Length == 0)
						return false;
				}
				else
				{
					checkResult = CheckEntry(f._GPWesel.Split(','),
						doc._GPPersonWesel.Split(','),
						GPWeselIn.Value.Equals("1"));

					if (!checkResult)
						return false;
				}
			}

			return checkResult;
		}

		private bool FilterAllowSZ(Doc doc)
		{
			if (doc is SZ_)
				return CheckSZ_BaseDoc(doc as SZ_);

			if (doc is OTG)
				return CheckOTGDoc(doc as OTG);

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
				w.Write("<table width='100%' class='szList' cellpadding=0 cellspacing=0>");
				w.Write("<tr>");
				w.Write("<td><input type='image' src='/styles/new.gif'>");
				if ((SZTypeFlag.Value.Equals("1") && !SZType.Value.Equals("2296")) || SZTypeFlag.Value.Equals("0"))
					w.Write("<td>Фин.операции");

				foreach(string col in f.Columns)
				{
					if(!allColumns.Contains(col))
						continue;

					if(((string[])allColumns[col])[1].Equals("1"))
						w.Write("<td align='center'><a href='#' onclick=\"doSrvCmd('Sort','{0}')\">{1}</a></td>",col,((string[])allColumns[col])[0]);
					else if(((string[])allColumns[col])[1].Equals("2"))
						w.Write("<td align='center' width='350px' >{0}</td>",((string[])allColumns[col])[0]);
					else
						w.Write("<td align='center'>{0}</td>",((string[])allColumns[col])[0]);
				}
				w.Write("</tr>");
				#endregion
				int _firstRow=0,_lastRow=0;
				_firstRow=(this.PageNum.ValueInt-1)*this.ItemsPerPage.ValueInt;	//первая строка на странице
				_lastRow=_firstRow+this.ItemsPerPage.ValueInt;			//последняя строка на странице

				Doc doc;

				while (reader.Read())
				{
					doc = GetSZByType(reader["КодТипаДокумента"].ToString(), reader["КодСлужебнойЗаписки"].ToString());

					if (!FilterAllowSZ(doc))
						continue;

					CountRows++;
					if(CountRows<=_firstRow) continue;
					if(CountRows>_lastRow) continue;//break

					w.Write("<tr>");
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

		protected void V3CS_RefreshSkladToData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderSkladToData(w);
			JS.Write("document.getElementById('SkladToData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderSkladToData(System.IO.TextWriter w)
		{
			RenderSkladHTML(w,f._SkladTo,"SkladTo",SkladTo.ReadOnly);
		}

		protected void V3CS_RefreshResourceData()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderResourceData(w);
			JS.Write("document.getElementById('ResourceData').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderResourceData(System.IO.TextWriter w){RenderResourceHTML(w,f._Resource,"Resource",Resource.ReadOnly);}


		private void RenderPayment(System.IO.StringWriter w, Doc doc, string docType)
		{
			if (SZTypeFlag.Value.Equals("0") && docType.Equals("2296"))
			{
				w.Write("&nbsp;");
				return;
			}

			if (!docType.Equals("2296"))
			{
				Doc[] docs = doc.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie);
				if (docs.Length == 0)
				{
					Kesco.Lib.Web.DocTypes.DocType type = new Kesco.Lib.Web.DocTypes.DocType("2066");
					w.Write("<a href=\"");
					w.Write(type._Url + "?docid=" + doc._ID);
					w.Write("\" target=\"_blank\">Создать платежное поручение</a> ");
				}
				else
				{
					foreach(Doc curDoc in docs)
					{
						if(!curDoc.Unavailable)
						{

							RenderLinkDoc(w, curDoc._ID);
							w.Write(curDoc.FullName);
							RenderLinkEnd(w);
						}
						else
							w.Write("#" + curDoc._ID);
						w.Write("<BR>");
					}
				}
			}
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

				case "Currency":
					if(sz._Valyuta.Length==0)
						w.Write("&nbsp;");
					else
					{
						RenderLinkResource(w,sz._Valyuta);
						w.Write(sz.Valyuta._Name);
						RenderLinkEnd(w);
					}
					break;

				case "TypeSZ":
					if(SZType.V3Value.ToString().Length > 0)
						w.Write(SZType.Items[docType].ToString());
					else
						w.Write("&nbsp;");
					break;

					//Приложение к договору
				case "Pril":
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

		private void OTGValueToGrid(string col,TextWriter w, OTG doc, SqlDataReader reader, string docType)
		{
			switch(col)
			{
				case "CodeDoc":
					w.Write(doc._ID);
					break;

					//Покупатель
				case "Buyer":
					if(doc._Buyer.Length==0)
						w.Write("&nbsp;");
					else
					{
						if(!doc.Buyer.Unavailable)
						{
							RenderLinkPerson(w,doc._Buyer);
							w.Write(doc.Buyer._Name);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+doc._Buyer);
					}
					break;

					//Грузополучатель
				case "GPPerson":
					if(doc._GPPerson.Length==0)
						w.Write("&nbsp;");
					else
					{
						if(!doc.GPPerson.Unavailable)
						{
							RenderLinkPerson(w,doc._GPPerson);
							w.Write(doc.GPPerson._Name);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+doc._GPPerson);
					}
					break;

					//Продавец
				case "Firm":
					if(doc._Firm.Length==0)
						w.Write("&nbsp;");
					else
					{
						if(!doc.Firm.Unavailable)
						{
							RenderLinkPerson(w, doc._Firm);
							w.Write(doc.Firm._Name);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+doc._Firm);
					}
					break;

				case "NumDoc":
					w.Write(doc._Number.Length==0?"&nbsp;":doc._Number);
					break;

				case "DateDoc":
					if(doc._Date.Length==0)
						w.Write("&nbsp;");
					else
						w.Write(doc.Date.ToShortDateString());
					break;

				case "Resource":
					if(doc._Resource.Length==0)
						w.Write("&nbsp;");
					else
					{
						RenderLinkResource(w,doc._Resource);
						w.Write(doc.Resource._Name);
						RenderLinkEnd(w);
					}
					break;

				case "TypeSZ":
					if(SZType.V3Value.ToString().Length > 0)
						w.Write(SZType.Items[docType].ToString());
					else
						w.Write("&nbsp;");
					break;

					// Дата резерва
				case "ReserveDate":
					if (doc._ReserveDate.Length > 0)
						w.Write(doc._ReserveDate.ToString());
					else
						w.Write("&nbsp;");
					break;

					//Приложение к договору
				case "Pril":
					if(doc._AgreementAppendix.Length>0)
					{
						if(!doc.AgreementAppendix.Unavailable)
						{
							RenderLinkDoc(w,doc.AgreementAppendix._ID);
							w.Write(doc.AgreementAppendix.FullName);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+doc.AgreementAppendix._ID);
						w.Write("<BR>");
					}
					else
						w.Write("&nbsp;");
					break;

				case "ZayavkaNaPokupku":
					if(doc.PosZvkBuy != null)
					{
						if(!doc.PosZvkBuy.Unavailable)
						{
							RenderLinkDoc(w, doc.PosZvkBuy.ZVKBuy._ID);
							w.Write(doc.PosZvkBuy.ZVKBuy.FullName);
					   			RenderLinkEnd(w);
						}
						else
							w.Write("#"+doc.PosZvkBuy.ZVKBuy._ID);
						w.Write("<BR>");
					}
					else
						w.Write("&nbsp;");
					break;

				case "OtgruzkaPoPredoplate":
					if (doc._OtgruzkaPoPredoplate.Length > 0)
						w.Write("<img align='center' border=0 src='/styles/OK.gif'>");
					else
						w.Write("<img align='center' border=0 src='/styles/delete.gif'>");
					break;
					// Количество
				case "Amount":
					if(doc._Amount.Length>0)
						w.Write(doc._Amount);
					else
						w.Write("&nbsp;");
					break;

					//Договор поставки
				case "SupplyAgreement":
					if(doc._SupplyAgreement.Length>0)
					{
						if(!doc.SupplyAgreement.Unavailable)
						{
							RenderLinkDoc(w,doc.SupplyAgreement._ID);
							w.Write(doc.SupplyAgreement.FullName);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+doc._SupplyAgreement);
					}
					else
						w.Write("&nbsp;");
					break;

					//Склад получателя
				case "SkladTo":
					if(doc._RecipientSklad.Length>0)
					{
						if(!doc.RecipientSklad.Unavailable)
						{
							RenderLinkDoc(w, doc.RecipientSklad._ID);
							w.Write(doc.RecipientSklad.Name);
							RenderLinkEnd(w);
						}
						else
							w.Write("#"+doc._RecipientSklad);
					}
					else
						w.Write("&nbsp;");
					break;

					//Пункт назначения
				case "GPWesel":
					if(doc._GPPersonWesel.Length>0)
						w.Write(doc.GPPersonWesel._Name);
					else
						w.Write("&nbsp;");
					break;

					//Место хранения отправителя
				case "SenderPlace":
					if(doc._SenderPlace.Length>0)
						w.Write(doc.SenderPlace._Name);
					else
						w.Write("&nbsp;");
					break;

					//Базис поставки
				case "BazisPostavki":
					if(doc._BazisPostavki.Length>0)
						w.Write(doc.BazisPostavki._Name);
					else
						w.Write("&nbsp;");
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

			if (doc is OTG)
				OTGValueToGrid(col, w, doc as OTG, reader, docType);
		}

		#endregion
		private void ShowOtgruzheno(string _id)
		{
			V2.Docs.SZ.OTG sz=new V2.Docs.SZ.OTG(_id);

			System.IO.StringWriter w = new System.IO.StringWriter();
			w.Write("<table class='grid8' width='100%' height='100%' cellpadding=0 cellspacing=0>");
			w.Write("<tr style='height=5px' class='gridHeader'>");
			w.Write("<td align='right'>");
			w.Write("<img src='/styles/cancel.gif' onclick=\"CloseDetails({0},'dvOtg');\" border=0>",_id);
			w.Write("</td>");
			w.Write("</tr>");

			w.Write("<tr class='gridHeader'>");
			w.Write("<td colspan=8 align='left'>");

			if(sz.Unavailable)
				w.Write("#"+sz._ID);
			else
			{
				this.RenderLinkDoc(w,sz._ID);
				w.Write(sz.FullName);
				this.RenderLinkEnd(w);
			}
			w.Write("<td");
			w.Write("</tr>");

			w.Write("<tr>");
			w.Write("<table width=100%>");
			w.Write("<tr class='gridHeader'>");
			w.Write("<td><span style='width:150px'>Услуга</span></td>");
			w.Write("<td noWrap>Кол-во</td>");
			w.Write("<td noWrap>Ед.изм.</td>");
			w.Write("<td noWrap>Цена без НДС</td>");
			w.Write("<td noWrap>%</td>");
			w.Write("<td noWrap>Сумма без НДС</td>");
			w.Write("<td noWrap>Сумма НДС</td>");
			w.Write("<td noWrap>Всего</td>");
			w.Write("</tr>");
			//Details

			w.Write("</table>");
			w.Write("</tr>");

			w.Write("</table>");
			JS.Write("document.getElementById('dvOtg{0}').innerHTML={1};",_id,AddJSArg(w.ToString()));
		}

	}
}
