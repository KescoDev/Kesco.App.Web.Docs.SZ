using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs;
using System.Web.UI.HtmlControls;
using Kesco.Lib.Web.Entities;
using docs.SZ;
using Kesco;
using Kesco.Lib.Log;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SCH.Invoice;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DocTypes;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using Doc = Kesco.Lib.Web.DataObjectModel.Web.V3.Doc;
using Number = Kesco.Lib.Web.DataObjectModel.Web.V3.Number;
using Person = Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select.Person;
using Sklad = Kesco.Lib.Web.DataObjectModel.Web.V3.Sklad;
using String = Kesco.Lib.Web.DataObjectModel.Web.V3.String;

namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class PersonInn : Person
	{
		protected override void RenderDropDownHeaderCells(TextWriter w, ref int h)
		{
			w.Write("<TD>ИНН</TD><TD>Краткое наименование</TD>");
			h += 17;
		}

		protected override void RenderDropDownItemCells(TextWriter w, DataRow row, ref int h)
		{
			w.Write("<TD>{0}</TD><TD>{1}</TD>", row["ИНН"], row["Кличка"]);
		}

		public PersonInn() : base()
		{
			DataSource.AdvSearch.Value = PersonAdvSeacrh.Inn;
			DataSource.AdvSearch.Enabled = DataSource.AdvSearch.Fixed = true;
			DataSource.WhereSearch.Value = PersonWhereSearch.Cards;
			DataSource.WhereSearch.Enabled = DataSource.WhereSearch.Fixed = true;
		}
	}

	public class PersonBik : Person
	{
		protected override void RenderDropDownHeaderCells(TextWriter w, ref int h)
		{
			w.Write("<TD>БИК</TD><TD>Краткое наименование</TD>");
			h += 17;
		}

		protected override void RenderDropDownItemCells(TextWriter w, DataRow row, ref int h)
		{
			Business.V2.Person p = new Business.V2.Person(row["КодЛица"].ToString());
			w.Write("<TD>{0}</TD><TD>{1}</TD>", p._Bik, p._Name);
		}

		public PersonBik() : base()
		{
			DataSource.AdvSearch.Value = PersonAdvSeacrh.Bik;
			DataSource.AdvSearch.Enabled = DataSource.AdvSearch.Fixed = true;
			DataSource.WhereSearch.Value = PersonWhereSearch.Cards;
			DataSource.WhereSearch.Enabled = DataSource.WhereSearch.Fixed = true;
		}
	}

	public class PersonKs : Person
	{
		protected override void RenderDropDownHeaderCells(TextWriter w, ref int h)
		{
			w.Write("<TD>Кор. счет</TD><TD>Краткое наименование</TD>");
			h += 17;
		}

		protected override void RenderDropDownItemCells(TextWriter w, DataRow row, ref int h)
		{
			Business.V2.Person p = new Business.V2.Person(row["КодЛица"].ToString());
			w.Write("<TD>{0}</TD><TD>{1}</TD>", p._Ks, p._Name);
		}

		public PersonKs() : base()
		{
			DataSource.AdvSearch.Value = PersonAdvSeacrh.Ks;
			DataSource.AdvSearch.Enabled = DataSource.AdvSearch.Fixed = true;
			DataSource.WhereSearch.Value = PersonWhereSearch.Cards;
			DataSource.WhereSearch.Enabled = DataSource.WhereSearch.Fixed = true;
		}
	}

	public class PersonSwift : Person
	{
		protected override void RenderDropDownHeaderCells(TextWriter w, ref int h)
		{
			w.Write("<TD>SWIFT</TD><TD>Краткое наименование</TD>");
			h += 17;
		}

		protected override void RenderDropDownItemCells(TextWriter w, DataRow row, ref int h)
		{
			Business.V2.Person p = new Business.V2.Person(row["КодЛица"].ToString());
			w.Write("<TD>{0}</TD><TD>{1}</TD>", p._Swift, p._Name);
		}

		public PersonSwift() : base()
		{
			DataSource.AdvSearch.Value = PersonAdvSeacrh.Swift;
			DataSource.AdvSearch.Enabled = DataSource.AdvSearch.Fixed = true;
			DataSource.WhereSearch.Value = PersonWhereSearch.Cards;
			DataSource.WhereSearch.Enabled = DataSource.WhereSearch.Fixed = true;
		}
	}


	/// <summary>
	/// контрол отвечающий за рендеринг документа-основания
	/// </summary>
	public class DokumentOsnovanieRenderer : DocRenderer
	{
		private Business.V2.Docs.Doc doc;
		private DocRenderer rndAkt;

		public void Render(TextWriter w, string _entity, ref Business.V2.Docs.Doc doc)
		{
			this.doc = doc = Business.V2.Docs.Doc.CreateConcrete(_entity);
			Render(w, _entity);
		}


		public override void RenderContent(TextWriter w, string _entity)
		{
			doc = Business.V2.Docs.Doc.CreateConcrete(_entity); //используем фабричный метод

			base.Entity = doc;
			base.RenderContent(w);


			Faktura factura;
			InvoiceDocument invoice;
			Nakladnaya ttn;
			AktUsl aktUsl;


			if ((factura = doc as Faktura) != null)
			{
				if (factura._Osnovanie.Length != 0)
				{
					w.Write(" (");

					rndAkt.SetLinkBanned(!IsLinkRendering());
					rndAkt.Entity = factura.Osnovanie;
					rndAkt.Render(w);
					w.Write(")");
				}
			}
			else if ((invoice = doc as InvoiceDocument) != null)
			{
				if (invoice._Osnovanie.Length != 0)
				{
					w.Write(" (");
					rndAkt.SetLinkBanned(!IsLinkRendering());
					rndAkt.Entity = invoice.Osnovanie;
					rndAkt.Render(w);
					w.Write(")");
				}
			}

			if ((ttn = doc as Nakladnaya) != null)
			{
				RenderFactura(w, ttn);
			}
			else if ((aktUsl = doc as AktUsl) != null)
			{
				RenderFactura(w, aktUsl);
			}
		}

		private void RenderFactura(TextWriter w, Business.V2.Docs.Doc r) //для документа реализации показываем С.Ф.
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(r._SequelDocsAll);
			Business.V2.Docs.Doc d = null;
			for (int i = 0; i < col.Count; i++)
			{
				d = Business.V2.Docs.Doc.CreateConcrete(col[i]) as Faktura;
				if (d != null)
					break;
			}

			if (d != null)
			{
				rndAkt.SetLinkBanned(!IsLinkRendering());
				w.Write(" (");
				rndAkt.SetLinkBanned(!IsLinkRendering());
				rndAkt.Entity = d;
				rndAkt.Render(w);
				w.Write(")");
			}
		}


		public DokumentOsnovanieRenderer()
		{
			rndAkt = new DocRenderer();
		}
	}

	public class DokumentOsnovanieWithNtfRenderer : EntityRenderer
	{
		private DokumentOsnovanieRenderer rnd;

		public SZ_ _sz;

		public SZPage SZPage
		{
			get { return (SZPage)Page; }
		}

		private ArrayList ntf = new ArrayList();

		public override void RenderContent(TextWriter w, string _entity)
		{
			Business.V2.Docs.Doc doc = null;


			rnd.Render(w, _entity, ref doc);


			ntf.Clear();

			if (doc.Unavailable)
				ntf.Add(sDocAvaible);
			else if (doc.DataUnavailable)
			{
				if (doc is Predoplata)
				{
					var osn = SZPage._sz.DokumentyOsnovaniya;
					var fl = osn.Where(t => t._ID != doc._ID).Any(t => !t.DataUnavailable);
					if (!fl)
						ntf.Add(sDocHasNoElectronicForm + " - невозможно проверить соответствие счета служебной записке");
				}
				else
					ntf.Add(sDocHasNoElectronicForm);
			}
			else
			{
				AddNtf4Prilozhenie(doc as Prilozhenie);
				AddNtf4Factura(doc as Faktura);
				AddNtf4Predoplata(doc as Predoplata);
				AddNtf4AktUsl(doc as AktUsl);
				AddNtf4AktNakladnaya(doc as Nakladnaya);
				//по счетам на предоплату ничего не даем
				//по инвойсам и инвойсам проформам пока ничего не делаем нада посмотреть.
				AddNtf4Invoice(doc as InvoiceDocument);
				AddNtf4InvoiceProforma(doc as InvoiceProformaDocument);
			}


			if (!doc.Unavailable && !doc.DataUnavailable) CheckKuratorSign(doc);
		}

		private void CheckKuratorSign(Business.V2.Docs.Doc doc)
		{
			bool isSigned = true;
			if (doc.Type._ID == Kesco.Lib.Web.DocTypes.DocType._Claim)
			{
				Claim clm = new Claim(doc._ID);

				if (clm._Dogovor.Length == 0 || clm.Dogovor.Unavailable || clm.Dogovor.DataUnavailable)
					return;

				if (!doc.SignedByUser(clm.Dogovor._Kurator))
					isSigned = false;
			}

			if (doc.Type._ID == Kesco.Lib.Web.DocTypes.DocType._TTN)
			{
				V2.Docs.SCH.Nakladnaya ttn = new V2.Docs.SCH.Nakladnaya(doc._ID);

				if (ttn._Dogovor.Length == 0 || ttn.Dogovor.Unavailable || ttn.Dogovor.DataUnavailable)
					return;

				if (!doc.SignedByUser(ttn.Dogovor._Kurator))
					isSigned = false;
			}

			if (doc.Type._ID == Kesco.Lib.Web.DocTypes.DocType._ActUSL)
			{
				V2.Docs.AKTS.AktUsl actUsl = new V2.Docs.AKTS.AktUsl(doc._ID);

				if (actUsl._Dogovor.Length == 0 || actUsl.Dogovor.Unavailable || actUsl.Dogovor.DataUnavailable)
					return;

				if (!doc.SignedByUser(actUsl.Dogovor._Kurator))
					isSigned = false;
			}
			if (doc.Type._ID == Kesco.Lib.Web.DocTypes.DocType._SchetFaktura)
			{
				V2.Docs.SCH.Faktura sch = new V2.Docs.SCH.Faktura(doc._ID);
				if (sch._Osnovanie.Length > 0 && !sch.Osnovanie.Unavailable && !sch.DataUnavailable)
					CheckKuratorSign(sch.Osnovanie);
			}

			if (doc.Type._ID == Kesco.Lib.Web.DocTypes.DocType._Invoice)
			{
				V2.Docs.SCH.Invoice.InvoiceDocument inv = new V2.Docs.SCH.Invoice.InvoiceDocument(doc._ID);
				if (inv._Osnovanie.Length > 0 && !inv.Osnovanie.Unavailable && !inv.DataUnavailable)
					CheckKuratorSign(inv.Osnovanie);
			}


			if (!isSigned && this.Page.IsRusLocal)
				ntf.Add("документ реализации не подписан куратором договора");
			else if (!isSigned && !this.Page.IsRusLocal)
				ntf.Add("document of realization is not signed by the curator of the contract");
		}

		private void AddNtf4Prilozhenie(Prilozhenie pril)
		{
			if (pril == null) return;

			if (pril.DataUnavailable)
				ntf.Add(sParametersNotAvaible);
			//			if (!pril.SignedByRole(V2.Corporate.Role._АдминистраторДоговоров))
			//				ntf.Add(sAttachemntNotSign);

			if (SZPage._sz._Dogovor.Length > 0 &&
			    !Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pril._BaseDocsAll).Contains(SZPage._sz._Dogovor))
				ntf.Add("не по договору");

			switch (pril.GetValidAtStatus(SZPage._sz.DataPlatezha))
			{
				case ValidAtStatuses.Undecidable:
					ntf.Add(sCantCheckOperatePeriod);
					break;
				case ValidAtStatuses.NotValidYet:
					ntf.Add(sContractOperateBegin + pril.ValidFrom.ToString("dd.MM.yyyy"));
					break;
				case ValidAtStatuses.NotValidAlready:
					ntf.Add(sContractOperateExpires + pril.ValidTill.ToString("dd.MM.yyyy"));
					break;
			}
		}

		private void AddNtf4Factura(Faktura factura)
		{
			if (factura == null) return;

			if (factura.DataUnavailable)
			{
				ntf.Add(sDontHaveForm);

				if (SZPage._sz._Dogovor.Length > 0 &&
					!Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(factura._BaseDocsAll).Contains(SZPage._sz._Dogovor))
					ntf.Add(sNotByDoc);
			}
			else
			{
				Business.V2.Docs.Doc real;
				if (factura._Dogovor.Length == 0)
					ntf.Add(sNotDiscribeDoc);
				else if (SZPage._sz._Dogovor.Length > 0 && !SZPage._sz._Dogovor.Equals(factura._Dogovor))
					ntf.Add(sNotByDoc);
				if (factura._Osnovanie.Length == 0)
					ntf.Add(sNotDiscribeRelizDoc); //unreal
				else
				{
					real = factura.Osnovanie;
					if (real.Unavailable)
						ntf.Add(sNoDocAccess);
					else if (real.DataUnavailable)
						ntf.Add(sRelizDocDontHaveForm);
					else if (!real.Finished)
						ntf.Add(sWorkWithRelizDocNotFinish);
				}

				if (factura.IsCorrected)
					ntf.Add(SZPage.MSG_HasCorrecting);
			}
		}

		private void AddNtf4Predoplata(Predoplata predoplata)
		{
			if (predoplata == null) return;

			if (SZPage._sz._Dogovor.Length > 0 &&
				!Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(predoplata._BaseDocsAll).Contains(SZPage._sz._Dogovor))
				ntf.Add("не по договору");
		}

		private void AddNtf4AktUsl(AktUsl aktusl)
		{
			if (aktusl == null) return;

			if (aktusl.Unavailable)
				ntf.Add(sNoDocAccess);
			else if (aktusl.DataUnavailable)
				ntf.Add(sRelizDocDontHaveForm);
			else
			{
				if (!aktusl.Finished)
					ntf.Add(sWorkWithRelizDocNotFinish);

				if (SZPage._sz._Dogovor.Length > 0 &&
					!Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(aktusl._BaseDocsAll).Contains(SZPage._sz._Dogovor))
					ntf.Add("не по договору");

				if (aktusl.IsCorrected)
					ntf.Add(SZPage.MSG_HasCorrecting);
			}
		}

		private void AddNtf4AktNakladnaya(Nakladnaya nakladnaya)
		{
			if (nakladnaya == null) return;

			if (nakladnaya.Unavailable)
				ntf.Add(sNoDocAccess);
			else
			{
				if (!nakladnaya.Finished)
					ntf.Add(sWorkWithRelizDocNotFinish);

				if (SZPage._sz._Dogovor.Length > 0 &&
					!Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(nakladnaya._BaseDocsAll).Contains(SZPage._sz._Dogovor))
					ntf.Add("не по договору");

				if (nakladnaya.IsCorrected)
					ntf.Add(SZPage.MSG_HasCorrecting);
			}
		}


		private void AddNtf4Invoice(InvoiceDocument inv)
		{
			if (inv == null) return;
			if (inv.DataUnavailable) return;

			if (SZPage._sz._Person3.Length > 0 && !SZPage._sz._Person3.Equals(inv._Person2))
				ntf.Add(sPlatelschikNotEqualsPokupatel);


			if (SZPage._sz._Person4.Length > 0 && !SZPage._sz._Person4.Equals(inv._Person1))
				ntf.Add(sPoluchatelNotEqualsProdavets);


		}

		private void AddNtf4InvoiceProforma(InvoiceProformaDocument inv)
		{
			if (inv == null) return;
			if (inv.DataUnavailable) return;

			if (SZPage._sz._Person3.Length > 0 && !SZPage._sz._Person3.Equals(inv._Person2))
				ntf.Add(sPlatelschikNotEqualsPokupatel);


			if (SZPage._sz._Person4.Length > 0 && !SZPage._sz._Person4.Equals(inv._Person1))
				ntf.Add(sPoluchatelNotEqualsProdavets);

		}


		public override void RenderLinkEnd(TextWriter w)
		{
			base.RenderLinkEnd(w);

			if (ntf.Count > 0) Page.RenderNtf(w, ntf);
		}

		private string sDocAvaible;
		private string sParametersNotAvaible;
		private string sAttachemntNotSign;
		private string sCantCheckOperatePeriod;
		private string sContractOperateBegin;
		private string sContractOperateExpires;
		private string sNoDocAccess;
		private string sNotDiscribeDoc;
		private string sNotDiscribeRelizDoc;
		private string sNotByDoc;
		private string sRelizDocDontHaveForm;
		private string sDocHasNoElectronicForm;
		private string sDontHaveForm;
		private string sWorkWithRelizDocNotFinish;
		private string sPlatelschikNotEqualsPokupatel;
		private string sPoluchatelNotEqualsProdavets;

		public DokumentOsnovanieWithNtfRenderer(SZ_ _sz, DokumentOsnovanieRenderer rnd)
		{
			this.rnd = rnd;
			this._sz = _sz;

			sDocAvaible = ResourceAccessor.GetResourceString("NTF", "DocIsNotAccessible", string.Empty);
			sParametersNotAvaible = ResourceAccessor.GetResourceString("NTF", "NoParametersByAttachment", string.Empty);
			sAttachemntNotSign = ResourceAccessor.GetResourceString("NTF", "IsNotSignedByContractManager", string.Empty);
			sCantCheckOperatePeriod = ResourceAccessor.GetResourceString("NTF", "ImpossibleCheckAttechment", string.Empty);
			sContractOperateBegin = ResourceAccessor.GetResourceString("NTF", "AttachmentStartOperate", string.Empty);
			sContractOperateExpires = ResourceAccessor.GetResourceString("NTF", "ValidityAtachmentExpires", string.Empty);
			sNoDocAccess = ResourceAccessor.GetResourceString("NTF", "NoAccessToDocumentRealization", string.Empty);
			sNotDiscribeDoc = ResourceAccessor.GetResourceString("NTF", "ContractNotSpecified", string.Empty);
			sNotDiscribeRelizDoc = ResourceAccessor.GetResourceString("NTF", "DocumentRealizationNotSpecified", string.Empty);
			sNotByDoc = ResourceAccessor.GetResourceString("NTF", "SmthIsNotMatchDogovor", string.Empty);
			sRelizDocDontHaveForm = ResourceAccessor.GetResourceString("NTF", "DocumentRealizationNoElectronicForm", string.Empty);
			sDontHaveForm = ResourceAccessor.GetResourceString("NTF", "NoElectronicForm", string.Empty);
			sWorkWithRelizDocNotFinish = ResourceAccessor.GetResourceString("NTF", "WorkWithRealizationDocCompleted", string.Empty);
			sPlatelschikNotEqualsPokupatel = ResourceAccessor.GetResourceString("NTF", "PlatelschikNotEqualsPokupatel", string.Empty);
			sPoluchatelNotEqualsProdavets = ResourceAccessor.GetResourceString("NTF", "PoluchatelNotEqualsProdavets", string.Empty);
			sDocHasNoElectronicForm = ResourceAccessor.GetResourceString("NTF", "DocHasNoElectronicForm", string.Empty);
		}
	}
}

namespace docs.SZ
{
	public abstract class SZPage : DocPage
	{

		public static string NameOfAccount(Sklad2 rs)
		{
			if (rs._Iban.Length > 0) return rs._Iban;
			else if (rs._Name.Length > 0) return rs._Name;
			else return "#" + rs._ID;
		}
		public SZ_ _sz;


		#region Declare 

		public const int YEAR_OKTMO = 2014;
		public const int BC_NAZNACHENIE_LENGTH = 210;
		public const string BC_NAZNACHENIE_LENGTH_DIV = "Количество символов в назначении платежа";

		protected Date _DataPlatezha = null;

		protected Date _KursFromDate = null;

		protected Number _Summa = null;

		protected List _Valyuta = null;
		protected List _ConvertType = null;
		protected Number _ConvertKurs = null;
		protected Label _SummaRUR = null;

		protected V3.Person _Platelschik = null;
		protected V3.Person _PoluchatelName = null;
		protected Select _PoluchatelINN = null;

		protected Sklad _PoluchatelRS = null;

		protected V3.Person _PoluchatelBankName = null;
		protected Select _PoluchatelBankKS = null;
		protected Select _PoluchatelBankBIK = null;

		protected Sklad _PoluchatelBankRS = null;


		protected Doc _Dogovor = null;
		protected Doc _NewDokumentOsnovanie = null;
		protected Doc _PasportSdelki = null;

		protected Select _OrderCode = null;

		protected List _StavkaNDS = null;
		protected String _NaznacheniePlatezha = null;
		protected String _Description = null;

		protected HtmlTableRow _ConvertDiv0 = null;
		protected HtmlTableCell _ConvertDiv2 = null;
		protected HtmlTableCell _ConvertDiv1 = null;
		protected Label _PoluchatelBankFilial = null;

		protected NalogPeriod _Period;
		NumberFormatInfo nfiDouble;

		protected string budgetStavka;
		protected string ndsStavka;

		#endregion

		#region Renderer
		/// <summary>
		/// служит для рендеринга отдельного документа - основания
		/// </summary>
		private DokumentOsnovanieRenderer rndDokumentOsnovanie;

		/// <summary>
		/// служит для рендеринга отдельного документа - основания с комментариями
		/// </summary>
		private DokumentOsnovanieWithNtfRenderer rndDokumentOsnovanieWithNtf;


		/// <summary>
		/// служит для рендеринга списка документов - оснований
		/// </summary>
		private EntityListRendererNds rndDokumentyOsnovaniya;
		#endregion


		#region Controls Anvanced Dso4Select

		public class ConvertTypeValidator : IValidator
		{
			private KescoControl valyuta;

			public bool Validate(KescoControl ctrl)
			{
				if (valyuta.Value.Equals("183")) return true;
				return ctrl.Value.Length > 0;
			}

			public ConvertTypeValidator(KescoControl valyuta)
			{
				this.valyuta = valyuta;
			}
		}

		public class ConvertKursValidator : IValidator
		{
			private KescoControl valyuta;
			private KescoControl convertType;

			public bool Validate(KescoControl ctrl)
			{
				if (valyuta.Value.Equals("183")) return true;
				if (!convertType.Value.Equals("2")) return true;
				return ctrl.Value.Length > 0;
			}

			public ConvertKursValidator(KescoControl valyuta, KescoControl convertType)
			{
				this.valyuta = valyuta;
				this.convertType = convertType;
			}
		}


		public class PersonINNDataSource : Person
		{
			public override string GetName(DataRow row)
			{
				if (row.IsNull("ИНН") || row["ИНН"].Equals("")) return "<ИНН не указан>";
				return (string)row["ИНН"];
			}

			public override DataTable GetData(string searchText, int maxRecords)
			{
				startRecord = 0;
				this.maxRecords = maxRecords;

				SearchText.Text = searchText;

				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(CmdText, dt);
				return dt;
			}

			public override void RenderCmdText()
			{
				w.Write("SELECT КодЛица,ИНН,Кличка FROM vwЛица WHERE ИНН like '%{0}%' ORDER BY ИНН",
					FOptText.SqlEscape(SearchText.Text));
			}

			public override void RenderHeader(TextWriter w, ref int h)
			{
				w.Write("<TR><TD>ИНН</TD><TD>Краткое наименование</TD></TR>");
				h += 17;
			}

			public override void RenderCurrentItem(TextWriter w, DataRow row, ref int h)
			{
				w.Write("<TD>{0}</TD><TD>{1}</TD>", row["ИНН"], row["Кличка"]);
			}
		}

		public class PersonBIKDataSource : Person
		{
			public override string GetName(DataRow row)
			{
				Kesco.Lib.Web.DataObjectModel.Business.V2.Person p = new Kesco.Lib.Web.DataObjectModel.Business.V2.Person(row["КодЛица"].ToString());
				if (p.Unavailable) return "#" + p.ID;
				if (p._Bik.Length == 0) return "<БИК не указан>";
				return p._Bik;
			}

			public override DataTable GetData(string searchText, int maxRecords)
			{
				startRecord = 0;
				this.maxRecords = maxRecords;

				SearchText.Text = searchText;

				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(CmdText, dt);
				return dt;
			}

			public override void RenderCmdText()
			{
				w.Write("SELECT КодЛица,БИК,Кличка FROM vwЛица WHERE БИК like '%{0}%' ORDER BY БИК",
					FOptText.SqlEscape(SearchText.Text));
			}

			public override void RenderHeader(TextWriter w, ref int h)
			{
				w.Write("<TR><TD>БИК</TD><TD>Краткое наименование</TD></TR>");
				h += 17;
			}

			public override void RenderCurrentItem(TextWriter w, DataRow row, ref int h)
			{
				w.Write("<TD>{0}</TD><TD>{1}</TD>", row["БИК"], row["Кличка"]);
			}
		}


		public class PersonKSDataSource : Person
		{
			public override string GetName(DataRow row)
			{
				Kesco.Lib.Web.DataObjectModel.Business.V2.Person p = new Kesco.Lib.Web.DataObjectModel.Business.V2.Person(row["КодЛица"].ToString());
				if (p.Unavailable) return "#" + p.ID;
				if (p._Ks.Length == 0) return "<кор.счет не указан>";
				return p._Ks;
			}

			public override DataTable GetData(string searchText, int maxRecords)
			{
				startRecord = 0;
				this.maxRecords = maxRecords;
				SearchText.Text = searchText;

				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(CmdText, dt);
				return dt;
			}

			public override void RenderCmdText()
			{
				w.Write("SELECT КодЛица,КорСчет,Кличка FROM vwЛица WHERE КорСчет like '%{0}%' ORDER BY КорСчет",
					FOptText.SqlEscape(SearchText.Text));
			}

			public override void RenderHeader(TextWriter w, ref int h)
			{
				w.Write("<TR><TD>Кор. счет</TD><TD>Краткое наименование</TD></TR>");
				h += 17;
			}

			public override void RenderCurrentItem(TextWriter w, DataRow row, ref int h)
			{
				w.Write("<TD>{0}</TD><TD>{1}</TD>", row["КорСчет"], row["Кличка"]);
			}
		}


		public class PersonSWIFTDataSource : Person
		{
			public override string GetName(DataRow row)
			{
				Kesco.Lib.Web.DataObjectModel.Business.V2.Person p = new Kesco.Lib.Web.DataObjectModel.Business.V2.Person(row["КодЛица"].ToString());
				if (p.Unavailable) return "#" + p.ID;
				if (p._Swift.Length == 0) return "<SWIFT не указан>";
				return p._Swift;
			}

			public override DataTable GetData(string searchText, int maxRecords)
			{
				startRecord = 0;
				this.maxRecords = maxRecords;

				SearchText.Text = searchText;

				DataTable dt = new DataTable();
				Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(CmdText, dt);
				return dt;
			}


			public override void RenderCmdText()
			{
				w.Write("SELECT КодЛица,SWIFT,Кличка FROM vwЛица WHERE SWIFT like '%{0}%' ORDER BY КорСчет",
					FOptText.SqlEscape(SearchText.Text));
			}


			public override void RenderHeader(TextWriter w, ref int h)
			{
				w.Write("<TR><TD>Кор. счет</TD><TD>Краткое наименование</TD></TR>");
				h += 17;
			}

			public override void RenderCurrentItem(TextWriter w, DataRow row, ref int h)
			{
				w.Write("<TD>{0}</TD><TD>{1}</TD>", row["КорСчет"], row["Кличка"]);
			}
		}


		public class PersonNameDataSource : Person
		{
			public override string GetName(DataRow row)
			{
				Kesco.Lib.Web.DataObjectModel.Business.V2.Person p = new Kesco.Lib.Web.DataObjectModel.Business.V2.Person(row["КодЛица"].ToString());

				if (p.Unavailable) return "#" + p.ID;

				Kesco.Lib.Web.DataObjectModel.Business.V2.Person.Card crd = p.GetCard(DateTime.Now);

				if (crd != null && crd.NameRus.Length > 0) return crd.NameRus;
				return p._Name;
			}

			public override void RenderCurrentItem(TextWriter w, DataRow row, ref int h)
			{
				w.Write("<TD>{0}</TD>", row["Кличка"]);
			}
		}

		public class PersonNameLatDataSource : Person
		{
			public override void RenderCurrentItem(TextWriter w, DataRow row, ref int h)
			{
				w.Write("<TD>{0}</TD>", row["Кличка"]);
			}

			public override string GetName(DataRow row)
			{
				Kesco.Lib.Web.DataObjectModel.Business.V2.Person p = new Kesco.Lib.Web.DataObjectModel.Business.V2.Person(row["КодЛица"].ToString());

				if (p.Unavailable) return "#" + p.ID;

				Kesco.Lib.Web.DataObjectModel.Business.V2.Person.Card crd = p.GetCard(DateTime.Now);

				if (crd != null && crd.NameLat.Length > 0) return crd.NameLat;
				if (crd != null && crd.NameRus.Length > 0) return crd.NameRus;
				return p._Name;
			}
		}

		#endregion


		#region Accessors

		public string BudgetStavka
		{
			get
			{
				return (budgetStavka == null) ? string.Empty : budgetStavka;
			}
			set
			{
				budgetStavka = value;
			}
		}

		public string NdsStavka
		{
			get
			{
				return (ndsStavka == null) ? string.Empty : ndsStavka;
			}
			set
			{
				ndsStavka = value;
			}
		}

		#endregion


		#region Override

		protected override bool CopyDataFrom(string _doc)
		{
			return false;
		}

		protected override void V3_Init()
		{
			base.V3_Init();

			if (!postRequest && _sz.New)
			{
				_sz._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);

				if (_sz._Platelschik.Length == 0 && currentperson > 0 && DocId == 0)
					_sz._Platelschik = currentperson.ToString();
			}

			nfiDouble = (System.Globalization.NumberFormatInfo)System.Globalization.NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 2;

			rndDokumentOsnovanie = new DokumentOsnovanieRenderer();
			rndDokumentOsnovanieWithNtf = new DokumentOsnovanieWithNtfRenderer(_sz, rndDokumentOsnovanie);
			rndDokumentyOsnovaniya = new EntityListRendererNds(rndDokumentOsnovanieWithNtf, "DokumentyOsnovaniya", !DocEditable);

			_DataPlatezha.Binder = new Binder(_sz, "_DataPlatezha");
			_DataPlatezha.V3EV_Changed += new ChangedEventHandler(DataPlatezha_V3EV_Changed);
			_DataPlatezha.PreRender += new EventHandler(DataPlatezha_PreRender);
			_DataPlatezha.Validator = new RequiredValidator();

			_Platelschik.Binder = new Binder(_sz, "_Platelschik");
			//_Platelschik.DataSource.AllBProject.Enabled = _Platelschik.DataSource.AllBProject.Fixed = true;
			_Platelschik.TextChanged += new ChangedEventHandler(Platelschik_TextChanged);
			_Platelschik.V3EV_BeforeSearch += new System.EventHandler(Person_V3EV_BeforeSearch);
			_Platelschik.V3EV_SetWeakStrongList += _Platelschik_V3EV_SetWeakStrongList;

			_PoluchatelName.Binder = new Binder(_sz, "_Poluchatel");
			_PoluchatelName.ID = "PoluchatelName";
			_PoluchatelName.CLID = 29;
			_PoluchatelName.Width = _PoluchatelRS.Width;
			_PoluchatelName.DataSource.WhereSearch.Enabled = true;
			_PoluchatelName.DataSource.WhereSearch._Value = "1";
			_PoluchatelName.DataSource.Type._Value = "0";
			_PoluchatelName.DataSource.Type.Enabled = true;
			_PoluchatelName.TextChanged += new ChangedEventHandler(PoluchatelName_TextChanged);
			_PoluchatelName.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			_PoluchatelName.V3EV_SetWeakStrongList += _PoluchatelName_V3EV_SetWeakStrongList;
			_PoluchatelName.Validator = new V3.RequiredValidator();

			_PoluchatelRS.Binder = new Binder(_sz, "_PoluchatelRS");

			//_OrderCode.Binder = new Binder(_sz, "_OrderCode");

			//_PoluchatelRS.DataSource.NoName.Enabled = _PoluchatelRS.DataSource.NoName.Fixed = true;
			//_PoluchatelRS.DataSource.NoName.Inverse = false;

			_PoluchatelRS.DataSource.KindType.Set(1);
			_PoluchatelRS.DataSource.KindType.Enabled = _PoluchatelRS.DataSource.KindType.Fixed = true;

			_PoluchatelRS.DataSource.Resource.Set(Kesco.Lib.Web.DataObjectModel.Env.RusCurrencyID);
			_PoluchatelRS.DataSource.Resource.Enabled = _PoluchatelRS.DataSource.Resource.Fixed = true;
			_PoluchatelRS.DataSource.Hranitel.Fixed = true;
			_PoluchatelRS.DataSource.Rasporyaditel.Fixed = true;
			_PoluchatelRS.V3EV_BeforeSearch += new EventHandler(PoluchatelRS_V3EV_BeforeSearch);
			_PoluchatelRS.Validator = new V3.RequiredValidator();

			if (_PoluchatelBankRS != null)
			{
				_PoluchatelBankRS.DataSource.KindType.Set(1);
				_PoluchatelBankRS.DataSource.KindType.Enabled = _PoluchatelBankRS.DataSource.KindType.Fixed = true;
			}

			_PoluchatelBankName.Binder = new Binder(_sz, "_PoluchatelBank");
			_PoluchatelBankName.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			_PoluchatelBankName.DataSource.Type.Enabled = _PoluchatelBankName.DataSource.Type.Fixed = true;
			_PoluchatelBankName.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			_PoluchatelBankName.Validator = new V3.RequiredValidator(_PoluchatelRS);

			_NaznacheniePlatezha.Binder = new Binder(_sz, "_NaznacheniePlatezha");
			_NaznacheniePlatezha.Validator = new RequiredValidator();

			if (_KursFromDate != null)
				_KursFromDate.V3EV_Changed += new ChangedEventHandler(_KursFromDate_V3EV_Changed);

			if (_Dogovor != null)
			{
				SetBaseDocTypes(_Dogovor, _sz.DogovorField._ID);
				_Dogovor.PreRender += new EventHandler(Dogovor_PreRender);
				_Dogovor.V3EV_Changed += new ChangedEventHandler(Dogovor_V3EV_Changed);
				_Dogovor.V3EV_BeforeSearch += new EventHandler(Dogovor_V3EV_BeforeSearch);


				_Dogovor.RefreshRequired = true;
			}
			if (_NewDokumentOsnovanie != null)
			{
				_NewDokumentOsnovanie.DataSource.Type.ItemFlagsDefault = FOptItemFlags.Equals | FOptItemFlags.SameAs;

				//счета
				SetBaseDocTypes(_NewDokumentOsnovanie, _sz.DokumentyOsnovaniyaField._ID);
				_NewDokumentOsnovanie.V3EV_BeforeSearch += new EventHandler(NewDokumentOsnovanie_V3EV_BeforeSearch);
				_NewDokumentOsnovanie.V3EV_Changed += new ChangedEventHandler(NewDokumentOsnovanie_V3EV_Changed);
				_NewDokumentOsnovanie.PreRender += new EventHandler(NewDokumentOsnovanie_PreRender);
			}

			if (!this.postRequest)
				ndsStavka = string.Empty;

			SZ_.Position[] positions = (SZ_.Position[])_sz.Positions.ToArray(typeof(SZ_.Position));
			foreach (SZ_.Position pos in positions)
				pos.LongLiver = true;

			if (_PasportSdelki != null)
			{
				SetBaseDocTypes(_PasportSdelki, _sz.PasportSdelkiField._ID);
				_PasportSdelki.PreRender += new EventHandler(PasportSdelki_PreRender);
			}
			if (_sz._DokumentyOsnovaniya != string.Empty && _sz.DokumentyOsnovaniyaOld == string.Empty)
				_sz.DokumentyOsnovaniyaOld = _sz._DokumentyOsnovaniya;

			if (_Period != null)
				_Period.V3EV_Changed += new ChangedEventHandler(Period_V3EV_Changed);

			if (!postRequest)
			{
				if (Request.QueryString["auto"] != null && Request.QueryString["auto"] == "1")
				{
					if (Request.QueryString["contractId"] == null || Request.QueryString["contractId"].Length == 0
					    || Request.QueryString["docId"] == null || Request.QueryString["docId"].Length == 0
					    || Request.QueryString["fieldId"] == null || Request.QueryString["fieldId"].Length == 0)
					{
						V3CS_Alert("Не переданы необходимые параметры для автоматического создания служебной записки.");
						FillDocument();
						return;
					}

					AutoCreateSZ(Request.QueryString["docId"], Request.QueryString["contractId"],
					    Request.QueryString["fieldId"]);
				}
				else
				{
					if (Request.QueryString["docId"] != null && Request.QueryString["docId"].Length > 0
					    && Request.QueryString["fieldId"] != null && Request.QueryString["fieldId"].Length > 0)
					{
						var d = new V2.Docs.Doc(Request.QueryString["docId"]);
						if (!d.Unavailable && (d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata) || d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._ActUSL)))
						{
							FillDocumentByActOrPredoplata(d, Request.QueryString["fieldId"]);
							return;
						}
					}

					FillDocument();
				}
			}
			else
			{
				FillDocument();
			}
		}

		private void _PoluchatelName_V3EV_SetWeakStrongList(object sender, EventArgs e)
		{
			if (_sz.DokumentyOsnovaniya != null && _sz.DokumentyOsnovaniya.Length > 0)
			{
				var first = _sz.DokumentyOsnovaniya[0];
				if (!first.Unavailable)
				{
					_PoluchatelName.WeakList = first._Persons;
				}
			}
			else if (_sz._Dogovor.Length > 0 && !_sz.Dogovor.Unavailable)
			{
				_PoluchatelName.WeakList = _sz.Dogovor._Persons;
			}
		}

		private void _Platelschik_V3EV_SetWeakStrongList(object sender, EventArgs e)
		{
			if (_sz.DokumentyOsnovaniya != null && _sz.DokumentyOsnovaniya.Length > 0)
			{
				var first = _sz.DokumentyOsnovaniya[0];
				if (!first.Unavailable)
				{
					_Platelschik.WeakList = first._Persons;
				}
			}
			else if (_sz._Dogovor.Length > 0 && !_sz.Dogovor.Unavailable)
			{
				_Platelschik.WeakList = _sz.Dogovor._Persons;
			}
		}

		private void FillDocumentByActOrPredoplata(V2.Docs.Doc d, string fieldId)
		{
			DataTable dtDogs = new DataTable();
			var types = d.Type.GetAllDogovoraTypes();
			d.LoadBaseDocs(types, "", dtDogs);
			if (dtDogs.Rows.Count == 1)
				AutoCreateSZ(d._ID, dtDogs.Rows[0]["КодДокумента"].ToString(), fieldId);

		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "FillDescription":
					FillDescription();
					break;
				case "CalculateNaznacheniePlatezha":
					CalculateNaznacheniePlatezha();
					break;
				case "RefreshFilter":
					break;
				case "EditBudgetPosition":
					EditBudgetPosition(
					    ElCmd.GetAttribute("arg0"), //КодПозиции
					    ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null //dialogResult
					    );
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}

		protected override void RefreshView()
		{
			base.RefreshView();
			if (_ConvertType != null) V3CS_RefreshValyutaPlatezha();


			if (_Dogovor != null) _Dogovor.RefreshRequired = true;
			if (_NewDokumentOsnovanie != null) _NewDokumentOsnovanie.RefreshRequired = true;
			if (_PasportSdelki != null) _PasportSdelki.RefreshRequired = true;
		}

		protected override void RefreshViewBaseDocs()
		{
			base.RefreshViewBaseDocs();
			if (_NewDokumentOsnovanie != null)
				V3CS_RefreshOsnovaniya();
		}

		protected override void RemoveListItem(string listID, string item)
		{
			switch (listID)
			{
				case "DokumentyOsnovaniya":
					RemoveDokumentOsnovanie(item);
					V3CS_RefreshOsnovaniyaSumCheckRes();
					break;
				default:
					base.RemoveListItem(listID, item);
					break;
			}
		}

		protected override void CheckBeforeSave(Hashtable ht)
		{
			base.CheckBeforeSave(ht);

			if (_sz._NaznacheniePlatezha.Length > BC_NAZNACHENIE_LENGTH) ht["X210"] = new V3.OnCheckNotification("Невозможно сохранить служебную записку, т.к. длина текста назначения платежа превышает 210 символов.", true);
		}

		#endregion


		#region RefreshView

		protected virtual void V3CS_RefreshPositions()
		{
		}

		protected void V3CS_RefreshValyutaPlatezha()
		{
			JS.Write("document.getElementById('ValyutaPlatezhaContainer').style.display='{0}';", ShowValutaPlatezha);
			JS.Write("document.getElementById('ConvertDiv1').innerHTML='{0}';", ConvertDiv1);
			JS.Write("document.getElementById('ConvertDiv2').innerHTML='{0}';", ConvertDiv2);
		}

		protected void V3CS_RefreshOsnovaniya()
		{
			if (!IsCommercPayment) return;
			Refresh("notByDogovorWarning", new RenderDelegate(RenderNotByDogovorWarningContent));
			StringWriter w = new StringWriter();
			RenderDokumentyOsnovaniya(w);
			JS.Write("document.getElementById('DokumentyOsnovaniya').innerHTML={0};", AddJSArg(w.ToString()));
			_Platelschik.RefreshRequired = true;
			_PoluchatelName.RefreshRequired = true;
			_PoluchatelRS.RefreshRequired = true;
		}
		protected void V3CS_RefreshOsnovaniyaSumCheckRes()
		{
			StringWriter w = new StringWriter();
			RenderOsnovaniyaSumCheckRes(w);
			if (w.ToString().Length == 0)
				JS.Write("document.getElementById('OsnovaniyaSumCheckRes').style.display = 'none';");
			else
				JS.Write("document.getElementById('OsnovaniyaSumCheckRes').style.display = 'block';document.getElementById('OsnovaniyaSumCheckRes').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void V3CS_RefreshNdsTotalCheck()
		{
			StringWriter w = new StringWriter();
			RenderNdsTotalCheck(w);
			if (w.ToString().Length == 0)
				JS.Write("document.getElementById('NdsTotalCheck').style.display = 'none';");
			else
				JS.Write("document.getElementById('NdsTotalCheck').style.display = 'block';document.getElementById('NdsTotalCheck').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void V3CS_RefreshNDSData()
		{
			if ((_sz._Summa.Length == 0 || _sz.Summa == 0) && _sz.Positions.Count != 0)
				_sz.DeletePosition(_sz.Positions[0] as SZ_.Position, null);
			_sz.ClearNDSDublicate();
			if (_sz == null)
				return;

			if (_sz.Positions.Count == 1 && ((SZ_.Position)_sz.Positions[0])._Sum == _sz._Summa)
			{
				SZ_.Position nPos = (SZ_.Position)_sz.Positions[0];
				decimal posSum = (nPos._Sum.Length != 0 ? decimal.Parse(nPos._Sum.Replace(".", ",")) : 0);

				if (nPos._Nds.Length > 0 && !nPos.Nds.Unavailable)
				{
					nPos._Sum = _sz._Summa;
					nPos._SumNds = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Round(posSum * nPos.Nds.Value / (1 + nPos.Nds.Value), 2), 2);
					//V3CS_RefreshPositions();
				}

				if (ndsStavka != nPos._Nds)
				{
					ndsStavka = nPos._Nds;
					RefreshView();
				}
			}
			else if (_sz._Positions.Length == 0 && ndsStavka != null && ndsStavka.Length != 0)
			{
				ndsStavka = string.Empty;
				RefreshView();
			}
			V3CS_RefreshPositions();
		}
		protected void V3CS_RefreshNDSSumm()
		{
			StringWriter w = new StringWriter();
			RenderNDSSumm(w);
			JS.Write("if (document.getElementById('tdNDSSum')) document.getElementById('tdNDSSum').innerHTML={0};", AddJSArg(w.ToString()));
			JS.Write("if (document.getElementById('ndssimple')) document.getElementById('ndssimple').style.display='{0}';", (_sz._Positions.Length > 0 && _sz.Positions.Count == 1) ? "block" : "none");
		}

		protected void V3CS_RefreshBudgetPositions()
		{
			_sz.ClearBudgetDublicate();
			// перерисовываем таблицу
			StringWriter w = new StringWriter();
			RenderBudgetPositions(w);
			JS.Write("document.getElementById('RenderBudgetPositions').innerHTML={0};", AddJSArg(w.ToString()));

		}
		protected void V3CS_RefreshBudgetTotalCheck()
		{
			StringWriter w = new StringWriter();
			RenderBudgetTotalCheck(w);
			if (w.ToString().Length == 0)
				JS.Write("document.getElementById('BudgetTotalCheck').style.display = 'none';");
			else
				JS.Write("document.getElementById('BudgetTotalCheck').style.display = 'block';document.getElementById('BudgetTotalCheck').innerHTML={0};", AddJSArg(w.ToString()));
		}
		protected void V3CS_RefreshBudgetData()
		{
			if ((_sz._Summa.Length == 0 || _sz.Summa == 0) && _sz.BudgetPositions.Count != 0)
				_sz.DeleteBudgetPosition(_sz.BudgetPositions[0] as BudgetPosition, null);
			_sz.ClearBudgetDublicate();
			Dogovor dogovor = null;
			if (_sz._Dogovor.Length != 0)
				dogovor = new Dogovor(_sz._Dogovor);

			bool showBudgetFlag = (dogovor != null && !dogovor.Unavailable && dogovor._BudgetLine.Length != 0);
			if (!showBudgetFlag && (_sz._BudgetPositions.Length != 0))
			{
				_sz.DeleteBudgetPosition(_sz.BudgetPositions[0] as BudgetPosition, null);
				V3CS_RefreshBudgetPositions();
			}
			if (IsPrintVersion && _sz.BudgetPositions.Count == 0)
				showBudgetFlag = false;

			ShowBudgetLine(showBudgetFlag);

			decimal szSum = (_sz._Summa.Length != 0 ? decimal.Parse(_sz._Summa.Replace(".", ",")) : 0);
			if (_sz == null)
				return;

			if (_sz.BudgetPositions.Count == 1)
			{
				BudgetPosition bPos = (BudgetPosition)_sz.BudgetPositions[0];
				decimal posSum = (bPos._Sum.Length != 0 ? decimal.Parse(bPos._Sum.Replace(".", ",")) : 0);

				if (posSum != szSum)
				{
					bPos._Sum = _sz._Summa;
					V3CS_RefreshBudgetPositions();
				}

				if (budgetStavka != bPos._Budget)
				{
					budgetStavka = bPos._Budget;
					RefreshView();
				}
			}
			else if (_sz._BudgetPositions.Length == 0 && budgetStavka != null && budgetStavka.Length != 0)
			{
				budgetStavka = string.Empty;
				RefreshView();
			}
		}


		protected void V3CS_RefreshNotByDogovorWarning()
		{
			Refresh("notByDogovorWarning", new RenderDelegate(RenderNotByDogovorWarningContent));
			V3CS_RefreshOsnovaniya();
		}

		protected void V3CS_RefreshSummaRUR()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderSummaRUR(w);
			JS.Write("document.getElementById('SummaRUR').innerHTML={0};", AddJSArg(w.ToString()));

		}
		protected void V3CS_RefreshKurs2Data()
		{
			StringWriter w = new StringWriter();
			RenderKurs2Data(w);

			if (w.ToString().Length == 0 || IsPrintVersion || !DocEditable)
				JS.Write("document.getElementById('Kurs2DataArea').style.display = 'none';");
			else
				JS.Write("document.getElementById('Kurs2DataArea').style.display = 'block';document.getElementById('Kurs2DataArea').innerHTML={0};", AddJSArg(w.ToString()));
		}

		protected void V3CS_RefreshPoluchatelRS()
		{
			StringWriter w = new StringWriter();
			RenderPoluchatelRS(w);
			JS.Write("document.getElementById('PoluchatelNameArea').innerHTML={0};", AddJSArg(w.ToString()));
		}


		#endregion


		#region Handlers

		protected virtual void DataPlatezha_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			_Platelschik.RefreshRequired = _PoluchatelName.RefreshRequired = _PoluchatelBankName.RefreshRequired = true;
		}
		protected virtual void PoluchatelRS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			_PoluchatelRS.DataSource.StoreActual.Clear();
			_PoluchatelRS.DataSource.StoreActual.Value = _sz.DataPlatezha == DateTime.MinValue ? DateTime.Today : _sz.DataPlatezha;
			_PoluchatelRS.DataSource.StoreActual.Enabled = _PoluchatelRS.DataSource.StoreActual.Fixed = true;

			if (_PoluchatelRS.DataSource.Rasporyaditel.Enabled = (_PoluchatelName.Value.Length > 0))
				_PoluchatelRS.DataSource.Rasporyaditel.Set(int.Parse(_PoluchatelName.Value));
			if (_PoluchatelRS.DataSource.Hranitel.Enabled = (_PoluchatelBankName.Value.Length > 0))
				_PoluchatelRS.DataSource.Hranitel.Set(int.Parse(_PoluchatelBankName.Value));
			//_PoluchatelRS.DataSource.Alive.Set();
		}
		protected virtual void PasportSdelki_PreRender(object sender, EventArgs e)
		{
			ValidateBaseDocDate(_PasportSdelki, _sz.PasportSdelki);
		}

		private void DataPlatezha_PreRender(object sender, EventArgs e)
		{
			if (_sz.DataPlatezha < _sz.Date)
				_DataPlatezha.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentDateIsEarlierDocumentDate", string.Empty));

			if (_sz._DataPlatezha.Length > 0 &&
			    _sz.DataPlatezha < DateTime.Today.AddDays(DateTime.Now.Hour < 18 ? 0 : 1) &&
			    !_sz.Finished)
				_DataPlatezha.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentExpired", string.Empty));

			if (_sz._DataPlatezha.Length > 0)
				if (!IsWorkingDay(_sz.DataPlatezha))
					_DataPlatezha.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NotWorkingDay", string.Empty));


		}


		private void _KursFromDate_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (_sz.Valyuta == null)
			{
				JS.Write("alert('Укажите валюту');");
				return;
			}

			if (e.NewValue.Length != 0)
				_sz._ConvertKurs = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(GetKursForCurrentValyuta(_KursFromDate.ValueDateTime), 0);
			V3CS_RefreshKurs2Data();
		}

		protected void Person_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (sender is V3.Person || sender is V3.PersonInn || sender is V3.PersonBik || sender is V3.PersonKs || sender is V3.PersonSwift)
				SetPersonRestrictions((V3.Person)sender, _sz._DataPlatezha);




		}


		private void Platelschik_TextChanged(KescoControl sender, ChangedEventArgs e)
		{
			if (e.NewValue.Length > 0 && e.NewValue.Equals(_PoluchatelName.ValueText))
			{
				SwapPlatelshikPoluchatel();
				_Platelschik.CancelSearch = true;
			}
			V3CS_RefreshOsnovaniya();
		}
		private void PoluchatelName_TextChanged(KescoControl sender, ChangedEventArgs e)
		{
			if (e.NewValue.Length > 0 && e.NewValue.Equals(_Platelschik.ValueText))
			{
				SwapPlatelshikPoluchatel();
				_PoluchatelName.CancelSearch = true;
			}
			V3CS_RefreshOsnovaniya();
		}

		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			_Dogovor.DataSource.Person.Clear();
			if (_sz._Platelschik.Length > 0) _Dogovor.DataSource.Person.Add(int.Parse(_sz._Platelschik));
			if (_sz._Poluchatel.Length > 0) _Dogovor.DataSource.Person.Add(int.Parse(_sz._Poluchatel));
			_Dogovor.DataSource.Person.Enabled = (_Dogovor.DataSource.Person.Count > 0);
		}
		private void Dogovor_PreRender(object sender, EventArgs e)
		{
			if (_sz._Platelschik.Length == 0 || !_sz._Platelschik.Equals(_sz._Poluchatel))
				if (_sz._Dogovor.Length == 0 && _sz._DokumentyOsnovaniya.Length == 0)
					_Dogovor.BackColor = KescoControl.EmergencyColor;

			if (_sz._Dogovor.Length == 0)
			{
				_Dogovor.ValueText = "";
				return;
			}

			ValidateBaseDocDate(_Dogovor, _sz.Dogovor);

			Dogovor dg = _sz.Dogovor;
			if (dg.Unavailable)
			{
				_Dogovor.Ntf.Add(NTF_NotAvailable);
				_Dogovor.ValueText = "#" + dg.ID;
			}
			else
			{

				if (_sz._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ1) || _sz._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ2) || _sz._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ3))
				{
					if (_sz._Dogovor.Length > 0 && _sz.Dogovor._VidVzaimoraschetov.Equals("1") && _sz._Prilozhenie.Length == 0)
						_Dogovor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NecessarySpecifyAttachment", string.Empty));
				}

				if (!dg.DataUnavailable && dg._Summa.Length > 0 && !dg._Summa.Equals("0") && _sz._DokumentyOsnovaniya.Length == 0)
				{
					decimal ss = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dg._Summa);
					if (_sz._Positions.Length > 0)
						for (int i = 0; i < _sz.Positions.Count; i++)
							ss += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(((V2.Docs.SZ.SZ_.Position)_sz.Positions[i])._SumNds);

					if (ss != _sz.Summa)
						_Dogovor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "DogSummNotEqual", string.Empty));
				}

				if (dg.DataUnavailable)
					_Dogovor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "DocHasNotEForm", string.Empty));
				//				if (!dg.SignedByRole(V2.Corporate.Role._АдминистраторДоговоров))
				//					_Dogovor.Ntf.Add( NTF_DogovorIsNotSignedByAdministrator );

				switch (dg.GetValidAtStatus(_sz.DataPlatezha))
				{
					case ValidAtStatuses.Undecidable:
						_Dogovor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "ImpossibleToCheckContract", string.Empty));
						break;
					case ValidAtStatuses.NotValidYet:
						_Dogovor.Ntf.Add(string.Format("{0} {1}", ResourceAccessor.GetResourceString("NTF", "ContractStartsOperate", string.Empty),
						    dg.ValidFrom.ToString("dd.MM.yyyy")));
						break;
					case ValidAtStatuses.NotValidAlready:
						_Dogovor.Ntf.Add(string.Format("{0} {1}", ResourceAccessor.GetResourceString("NTF", "ContractOperateExpires", string.Empty),
						    dg.ValidTill.ToString("dd.MM.yyyy")));
						break;
				}

				_Dogovor.ValueText = dg.FullName;
			}
		}
		private void Dogovor_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{

			if (e.OldValue.Equals(e.NewValue)) return;
			SetInfo_ByDogovor(e.NewValue);

		}

		private void NewDokumentOsnovanie_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			_NewDokumentOsnovanie.DataSource.Person.Clear();
			if (_sz._Platelschik.Length > 0) _NewDokumentOsnovanie.DataSource.Person.Add(int.Parse(_sz._Platelschik));
			if (_sz._Poluchatel.Length > 0) _NewDokumentOsnovanie.DataSource.Person.Add(int.Parse(_sz._Poluchatel));
			_NewDokumentOsnovanie.DataSource.Person.Enabled = (_NewDokumentOsnovanie.DataSource.Person.Count > 0);

			if (_sz._Dogovor.Length > 0) _NewDokumentOsnovanie.DataSource.LinkedDoc.Add(int.Parse(_sz._Dogovor));
			_NewDokumentOsnovanie.DataSource.LinkedDoc.Enabled = (_NewDokumentOsnovanie.DataSource.LinkedDoc.Count > 0);

		}
		private void NewDokumentOsnovanie_PreRender(object sender, EventArgs e)
		{
			if (_sz._Platelschik.Length == 0 || !_sz._Platelschik.Equals(_sz._Poluchatel))
				if (_sz._Dogovor.Length == 0 && _sz._DokumentyOsnovaniya.Length == 0)
					_NewDokumentOsnovanie.BackColor = KescoControl.EmergencyColor;
		}
		private void NewDokumentOsnovanie_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			FillDocumentByOsnovanie(e.NewValue, true);
			CalculateNaznacheniePlatezha();
			V3CS_RefreshOsnovaniyaSumCheckRes();
			_Dogovor.RefreshRequired = true;
		}

		private void Period_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
		}

		#endregion


		#region Render

		protected void RenderOrder(TextWriter w)
		{
			if (_OrderCode.Value.Length == 0) { w.Write(""); return; }

			var da = new SqlDataAdapter(@"
SELECT  КодЗаявки, 'Заявка № ' + CONVERT(varchar,КодЗаявки) + ' от ' + CONVERT(varchar, ДатаЗаявки,4) + ISNULL(' ['+ Приложение + ']','') + ' отв. ' +  Сотрудники.ФИО  Заявка, Задания
FROM	Заявки INNER JOIN
	    Инвентаризация.dbo.Сотрудники  Сотрудники ON Заявки.КодОтветственногоСотрудника=Сотрудники.КодСотрудника LEFT JOIN
	    Приложения ON Заявки.КодПриложения = Приложения.КодПриложения
WHERE	КодЗаявки = @КодЗаявки
", Kesco.Lib.Web.Config.Settings.DS_errors);

			var dt = new DataTable();
			var orderName = "";
			var title = "";

			da.SelectCommand.Parameters.AddWithValue("@КодЗаявки", _OrderCode.ValueInt);

			da.Fill(dt);

			if (dt.Rows.Count != 1)
			{
				orderName = "#" + _OrderCode.Value;
			}
			else
			{
				orderName = dt.Rows[0][1].ToString();
				title = dt.Rows[0][2].ToString();
			}

			RenderLink(w, _OrderCode.Value, Kesco.Lib.Web.Config.Settings.error_form);
			w.Write($"<span title='{System.Web.HttpUtility.HtmlEncode(title)}'>");
			w.Write(orderName);
			w.Write("</span>");
			RenderLinkEnd(w);
		}

		protected virtual void RenderSwifts(TextWriter w)
		{
			if (EntityID <= 0) return;
			if (IsPrintVersion) return;

			DsoDoc dso = new DsoDoc();
			dso.LinkedDoc.Add(EntityID, FOptItemFlags.DirectChildOf);
			dso.LinkedDoc.Enabled = true;
			dso.Type.Add(2259, FOptItemFlags.Equals | FOptItemFlags.ChildOf);
			dso.Type.Enabled = true;

			Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc pp;
			DataTable dt = dso.GetData();
			if (dt.Rows.Count == 0) return;


			w.Write("<table style=\"BORDER-COLLAPSE:collapse\" cellspacing=\"0\" cellpadding=\"2\">");
			w.Write("<tr><td colspan=\"3\">Свифты ({0})</td></tr>", dt.Rows.Count);
			w.Write("<tr>");
			w.Write("<td></td>");
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Number", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Date", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Sum", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Description", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Signed", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Completed", string.Empty)));
			w.Write("</tr>");

			foreach (DataRow row in dt.Rows)
			{
				pp = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc(row["КодДокумента"].ToString());
				pp.Populate(row, Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc.DefaultMapping);

				w.Write("<tr>");

				w.Write(
				    "<td><a href='#' onclick=\"docView_show({0});\"><img border=\"0\" src=\"/styles/docmain.gif\" alt={1}></a></td>",
				    pp._ID, ResourceAccessor.GetResourceString("NTF", "OpenDocArchiveDoc", string.Empty));

				w.Write("<td class=\"btg brg\">{0}</td>", pp._Number);
				w.Write("<td class=\"btg brg\">{0}</td>", pp._Date.Length > 0 ? pp.Date.ToString("dd.MM.yyyy") : "");

				w.Write("<td class=\"btg brg\" align=\"right\">");
				if (pp.DataUnavailable)
					w.Write(string.Format("<span style=\"cursor:default;color:red\" title={0}>?</span>", ResourceAccessor.GetResourceString("NTF", "DocHasNoElectronicForm", string.Empty)));
				else if (pp._Money1.Length == 0)
					w.Write(string.Format("<span color=\"cursor:default;color:red\" title={0}>?</span>", ResourceAccessor.GetResourceString("NTF", "SumIsNotSpecified", string.Empty)));
				else w.Write("<nobr>" + Number.FormatNumber(pp._Money1, 2, 2, " ") + pp.Resource1.Unit._SymbolRus + "</nobr>");
				w.Write("</td>");

				w.Write("<td class=\"btg brg\">{0}</td>", pp._Description);
				w.Write("<td class=\"btg brg\" align=\"center\">{0}</td>", pp.Signed ? ResourceAccessor.GetResourceString("NTF", "Yes", string.Empty) : ResourceAccessor.GetResourceString("NTF", "No", string.Empty));
				w.Write("<td class=\"btg \" align=\"center\">{0}</td>", pp.Finished ? ResourceAccessor.GetResourceString("NTF", "Yes", string.Empty) : ResourceAccessor.GetResourceString("NTF", "No", string.Empty));
				w.Write("</tr>");

			}

			w.Write("</table>");
		}

		protected virtual void RenderPP(TextWriter w)
		{
			if (EntityID <= 0) return;
			if (IsPrintVersion) return;

			DsoDoc dso = new DsoDoc();
			dso.LinkedDoc.Add(EntityID, FOptItemFlags.DirectChildOf);
			dso.LinkedDoc.Enabled = true;
			dso.Type.Add(2066, FOptItemFlags.Equals | FOptItemFlags.ChildOf);
			dso.Type.Enabled = true;

			Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc pp;
			DataTable dt = dso.GetData();
			if (dt.Rows.Count == 0) return;

			Currency rur = new Currency(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency);


			w.Write("<table style=\"BORDER-COLLAPSE:collapse\" cellspacing=\"0\" cellpadding=\"2\">");
			w.Write(string.Format("<tr><td colspan=\"3\">{0} ({1})</td></tr>", ResourceAccessor.GetResourceString("NTF", "PaymentAssignments", string.Empty), dt.Rows.Count));
			w.Write("<tr>");
			w.Write("<td></td>");
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Number", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Date", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Sum", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Description", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Signed", string.Empty)));
			w.Write(string.Format("<td align=\"center\"><i>{0}</i></td>", ResourceAccessor.GetResourceString("NTF", "Completed", string.Empty)));
			w.Write("</tr>");
			foreach (DataRow row in dt.Rows)
			{
				pp = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc(row["КодДокумента"].ToString());
				pp.Populate(row, Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc.DefaultMapping);

				w.Write("<tr>");
				w.Write(
				    "<td class=\"\"><a href='#' onclick=\"docView_show({0});\"><img border=\"0\" src=\"/styles/docmain.gif\" alt=\"открыть в Архиве документов\"></a></td>",
				    pp._ID);
				w.Write("<td class=\"btg brg\">{0}</td>", pp._Number);
				w.Write("<td class=\"btg brg\">{0}</td>", pp._Date.Length > 0 ? pp.Date.ToString("dd.MM.yyyy") : "");

				w.Write("<td class=\"btg brg\" align=\"right\">");
				if (pp.DataUnavailable)
					w.Write(string.Format("<span style=\"cursor:default;color:red\" title={0}>?</span>", ResourceAccessor.GetResourceString("NTF", "DocHasNoElectronicForm", string.Empty)));
				else if (pp._Money1.Length == 0)
					w.Write(string.Format("<span style=\"cursor:default;color:red\" title={0}>?</span>", ResourceAccessor.GetResourceString("NTF", "SumIsNotSpecified", string.Empty)));
				else w.Write("<nobr>" + Number.FormatNumber(pp._Money1, 2, 2, " ") + " " + rur.Unit._SymbolRus + "</nobr>");
				w.Write("</td>");

				w.Write("<td class=\"btg brg\">{0}</td>", pp._Description);
				w.Write("<td class=\"btg brg\" align=\"center\">{0}</td>", pp.Signed ? ResourceAccessor.GetResourceString("NTF", "Yes", string.Empty) : ResourceAccessor.GetResourceString("NTF", "No", string.Empty));
				w.Write("<td class=\"btg \" align=\"center\">{0}</td>", pp.Finished ? ResourceAccessor.GetResourceString("NTF", "Yes", string.Empty) : ResourceAccessor.GetResourceString("NTF", "No", string.Empty));
				w.Write("</tr>");
			}

			w.Write("</table>");
		}

		protected virtual void RenderMTR(TextWriter w)
		{
			if (_sz.New)
			{
				w.Write("");
				return;
			}
			var sql = @"
SELECT DISTINCT Позиции.* 
FROM	vwПозицииЗаявокМТР (nolock) Позиции INNER JOIN
	(SELECT СчетаЗаявкиМТР.КодДокументаОснования КодЗаявкиМТР, СчетаЗаявкиМТР.КодДокументаВытекающего КодСчета, СлужебкиСчета.КодСлужебки 
	 FROM vwСвязиДокументов СчетаЗаявкиМТР INNER JOIN 
		(SELECT КодДокументаОснования, КодДокументаВытекающего КодСлужебки FROM vwСвязиДокументов ОснованияСлужебки (nolock) 
		 WHERE ОснованияСлужебки.КодДокументаВытекающего = @КодДокумента) СлужебкиСчета ON СчетаЗаявкиМТР.КодДокументаВытекающего = СлужебкиСчета.КодДокументаОснования) СвязиМТР 
		 ON Позиции.КодДокумента = СвязиМТР.КодЗаявкиМТР
WHERE EXISTS(SELECT * FROM vwПозицииЗаявокМТРСвязи X (nolock) WHERE X.КодПозицииЗаявокМТР = Позиции.КодПозицииЗаявокМТР AND X.КодДокументаОснованияОплаты = СвязиМТР.КодСчета)
	OR NOT EXISTS(SELECT * FROM vwПозицииЗаявокМТРСвязи X (nolock) WHERE X.КодПозицииЗаявокМТР = Позиции.КодПозицииЗаявокМТР)
";
			DataTable dtMTR = new DataTable("MTR");
			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
			SqlCommand cm = new SqlCommand(sql, cn);
			cm.Parameters.AddWithValue("@КодДокумента", _sz.ID);
			SqlDataReader dr = null;

			Kesco.Lib.Web.DocTypes.DocType mtrType = new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._MTRClaim);
			try
			{
				cn.Open();
				dr = cm.ExecuteReader(CommandBehavior.CloseConnection);
				dtMTR.Load(dr);
				if (dtMTR.Rows.Count != 0)
				{

					w.Write("<table class=\"grid8\">");
					w.Write("<tr class=\"gridHeader\">");
					w.Write("<td>{0}</td>", mtrType.Name);
					w.Write("<td>{0}</td>", "Наименование");
					w.Write("<td>{0}</td>", "Характеристики");
					w.Write("<td>{0}</td>", "Цель приобретения");
					w.Write("<td>{0}</td>", "Количество");
					w.Write("<td>{0}</td>", "Ед.изм.");
					w.Write("</tr>");


					for (int i = 0; i < dtMTR.Rows.Count; i++)
					{
						var mtrDoc = new V2.Docs.Doc(dtMTR.Rows[i]["КодДокумента"].ToString());
						if (mtrDoc.Unavailable) continue;

						w.Write("<tr>");

						w.Write("<td>");
						RenderLinkDoc(w, dtMTR.Rows[i]["КодДокумента"].ToString());
						w.Write(string.Format("{0} от {1}", (mtrDoc._Number.Length > 0 ? "№" : "") + mtrDoc._Number, mtrDoc.Date.ToString("dd.MM.yy")).Trim());
						RenderLinkEnd(w);
						w.Write("</td>");
						w.Write("<td>{0}</td>", dtMTR.Rows[i]["Наименование"]);
						w.Write("<td>{0}</td>", dtMTR.Rows[i]["ТехническиеХарактеристики"]);
						w.Write("<td>{0}</td>", dtMTR.Rows[i]["ЦельПриобретения"]);
						w.Write("<td>{0}</td>", dtMTR.Rows[i]["Количество"]);
						w.Write("<td>{0}</td>", dtMTR.Rows[i]["ЕдиницаИзмерения"]);

						w.Write("</tr>");
					}

					w.Write("</table>");

				}
			}
			catch (Exception ex)
			{
				Logger.WriteEx(new Kesco.Lib.Log.DetailedException("Ошибка получения списка заявок МТР", ex));
				throw ex;
			}
			finally
			{
				if (cn.State != ConnectionState.Closed) cn.Close();
			}

		}

		protected virtual void RenderButtons(TextWriter w)
		{
			Kesco.Lib.Web.DocTypes.DocType type = new Kesco.Lib.Web.DocTypes.DocType("2066");

			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			if (!IsPrintVersion && doc.Finished)
			//				if (p.CheckRole("74", doc._Person1))
			{
				w.Write("<br><a href=\"");
				w.Write(type._Url + "?docid=" + entityID);
				w.Write(string.Format("\" class=\"lnkbtn\" target=\"_blank\">{0}</a> ", ResourceAccessor.GetResourceString("NTF", "CreatePaymentAssignment", string.Empty)));
			}
		}

		protected virtual void RenderPoluchatelRS(TextWriter w)
		{
			_PoluchatelName.NextControl = _PoluchatelRS;
			_PoluchatelName.CLID = 29;
			_PoluchatelName.Render(w);
		}


		protected string ShowValutaPlatezha
		{
			get { return _sz._Valyuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency) ? "none" : "block"; }
		}

		protected string ShowNDSTable
		{
			get { return (IsPrintVersion || !DocEditable) ? "0px!" : "2px!"; }
		}

		protected void ShowBudgetLine(bool isTableVisible)
		{
			if (isTableVisible)
			{
				JS.Write(string.Format("document.getElementById('budgetstavka').style.display='{0}';", (_sz.BudgetPositions.Count < 2 ? "block" : "none")));
				JS.Write(string.Format("document.getElementById('budgetdetail').style.display='{0}';", (_sz.BudgetPositions.Count > 1 ? "block" : "none")));
			}
			else
			{
				JS.Write(string.Format("document.getElementById('budgetstavka').style.display='none';"));
				JS.Write(string.Format("document.getElementById('budgetdetail').style.display='none';"));
			}

		}


		protected string ConvertDiv1
		{
			get
			{
				if (!DocEditable || IsPrintVersion)
					if (_sz._ConvertKurs.Length == 0 || _sz._ConvertKurs.Equals("0"))
						return "";

				return _sz._ConvertType.Equals("2") ? "=" : "+";
			}
		}

		protected string ConvertDiv2
		{
			get
			{
				if (!DocEditable || IsPrintVersion)
					if (_sz._ConvertKurs.Length == 0 || _sz._ConvertKurs.Equals("0"))
						return "";

				return _sz._ConvertType.Equals("2") ? "р." : "%";
			}
		}


		protected void RenderNdsTotalCheck(TextWriter w)
		{
			decimal ndsDiffirances = CheckNdsTotal();
			if (ndsDiffirances != 0)
				w.Write(string.Format(@"<span style='FONT-WEIGHT: normal; FONT-SIZE: 7pt; COLOR: red; FONT-FAMILY: Verdana'>-сумма платежа {0} общей суммы позиций НДС на {1} {2}</span></td>",
				    (ndsDiffirances < 0 ? "больше" : "меньше"), Math.Round(Math.Abs(ndsDiffirances), 2), (_sz.Valyuta != null ? _sz.Valyuta.CurrencySymbol : string.Empty)));
		}
		protected void RenderNDSSumm(TextWriter w)
		{
			if (_sz._Positions.Length > 0 && _sz.Positions.Count == 1)//&&_sz._Valyuta.Equals(Env._RusCurrency))
			{
				SZ_.Position pos = new SZ_.Position(_sz._Positions);
				if (pos._Nds.Length > 0)
				{
					RenderNumber(w, pos.Nds.GetNdsFromTotal(pos._Sum), 2);
					if (!_sz._Valyuta.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency)) w.Write(" (в валюте)");
				}
			}
			else w.Write("");
		}
		protected void RenderBudgetTotalCheck(TextWriter w)
		{
			decimal budgetPosDiffirances = CheckBudgetTotal();
			if (budgetPosDiffirances != 0)
				w.Write(string.Format(@"<span style='FONT-WEIGHT: normal; FONT-SIZE: 7pt; COLOR: red; FONT-FAMILY: Verdana'>-сумма платежа {0} общей суммы позиций статей бюджета на {1} {2}</span></td>",
				    (budgetPosDiffirances < 0 ? "больше" : "меньше"), Math.Round(Math.Abs(budgetPosDiffirances), 2), (_sz.Valyuta != null ? _sz.Valyuta.CurrencySymbol : string.Empty)));
		}


		protected void RenderOsnovaniyaSumCheckRes(TextWriter w)
		{
			if (_sz._Dogovor.Length > 0 && !_sz.Dogovor.Unavailable && _sz.Dogovor.UE)
				return;

			if (_sz._DokumentyOsnovaniya.Length == 0) return;

			var sql = @"
SET NOCOUNT ON

DECLARE @cnt int = 1, @cntTrade int = 0	


DECLARE @Основания TABLE(КодДокументаОснования int)	
DECLARE @Служебки TABLE(КодДокументаСлужебнойЗаписки int, ДатаСлужебки date, Сумма money)
DECLARE @Оплаты TABLE(КодДокументаОплаты int, ДатаОплаты date, Сумма money)
DECLARE @Реализации TABLE(КодДокументаРеализации int, КодТипаДокументаРеализации int, ДатаРеализации date, Сумма money)

INSERT @Основания(КодДокументаОснования)
SELECT DISTINCT value FROM Инвентаризация.dbo.fn_SplitInts(@КодыОснованийТекущейСлужебнойЗаписки)

--записываем информации о текущей служебке
INSERT	@Служебки(КодДокументаСлужебнойЗаписки, ДатаСлужебки, Сумма)
SELECT	@КодДокументаТекущейСлужебнойЗаписки, ISNULL(@ДатаДокументаТекущейСлужебнойЗаписки,GETDATE()), ISNULL(@СуммаТекущейСлужебнойЗаписки,0)

--получаем информации о документах основаниях текущей служебки
INSERT	@Реализации(КодДокументаРеализации, КодТипаДокументаРеализации, ДатаРеализации)
SELECT	КодДокумента, КодТипаДокумента, ДатаДокумента
FROM	vwДокументы Д (nolock)
WHERE	Д.КодТипаДокумента IN(2283, 2284, 2078, 2145, 2176) AND EXISTS(SELECT * FROM @Основания X WHERE X.КодДокументаОснования = Д.КодДокумента)
UNION
SELECT	КодДокумента, КодТипаДокумента, ДатаДокумента
FROM	vwДокументы Д (nolock)
WHERE	Д.КодТипаДокумента IN(2283, 2284, 2078, 2145, 2176) AND 
	EXISTS(SELECT * FROM (SELECT * FROM vwСвязиДокументов (nolock) WHERE КодДокументаВытекающего = @КодДокументаТекущейСлужебнойЗаписки) Связи WHERE Связи.КодДокументаОснования = Д.КодДокумента)

WHILE @cnt > 0
BEGIN
	--поищем оплаты по реализациям
	INSERT	@Оплаты(КодДокументаОплаты, ДатаОплаты)
	SELECT	КодДокумента, ДатаДокумента
	FROM	vwДокументы Д (nolock)
	WHERE	Д.КодТипаДокумента IN(2066, 2259)
		AND EXISTS(SELECT * FROM (SELECT * FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования IN (SELECT КодДокументаРеализации FROM @Реализации)) Связи
			  WHERE Связи.КодДокументаВытекающего = Д.КодДокумента)
		AND NOT EXISTS(SELECT * FROM @Оплаты X WHERE X.КодДокументаОплаты = Д.КодДокумента)
	SET @cnt = @@ROWCOUNT
	
	--поищем реализации по оплатам
	INSERT	@Реализации(КодДокументаРеализации, КодТипаДокументаРеализации, ДатаРеализации)
	SELECT	КодДокумента, КодТипаДокумента, ДатаДокумента
	FROM	vwДокументы Д (nolock)
	WHERE	Д.КодТипаДокумента IN(2283, 2284, 2078, 2145, 2176)
		AND EXISTS(SELECT * FROM (SELECT * FROM vwСвязиДокументов (nolock) WHERE КодДокументаВытекающего IN (SELECT КодДокументаОплаты FROM @Оплаты)) Связи
			  WHERE Связи.КодДокументаОснования = Д.КодДокумента)
		AND NOT EXISTS(SELECT * FROM @Реализации X WHERE X.КодДокументаРеализации = Д.КодДокумента)
	SET @cntTrade = @@ROWCOUNT
	SET @cnt = CASE WHEN @cnt = 0 THEN @cntTrade ELSE @cnt END	
END


--проставляем суммы
UPDATE X SET Сумма = ДД.Money1
FROM @Реализации X INNER JOIN vwДокументыДанные ДД (nolock) ON X.КодДокументаРеализации = ДД.КодДокумента

--удаляем из реализации без эф. и счета-фактуры
DELETE @Реализации WHERE Сумма IS NULL

--удаляем из реализации такие акты, по которым там же есть связанные счета c электронной формой
DELETE	X FROM @Реализации X
WHERE	X.КодТипаДокументаРеализации IN(2078, 2145, 2176)
	AND EXISTS(	SELECT	* 
			FROM	@Реализации Счета INNER JOIN 
				vwСвязиДокументов Связи ON Связи.КодДокументаВытекающего IN(X.КодДокументаРеализации, Счета.КодДокументаРеализации) 
							AND Связи.КодДокументаОснования IN(X.КодДокументаРеализации, Счета.КодДокументаРеализации) 
			WHERE	Счета.КодТипаДокументаРеализации IN(2283, 2284))

DECLARE @СуммаРеализаций money, @СуммаОплат money, @Оплатить money, @Недоплата money, @КодДокументаДоговора int, @ВозможнаяПредоплата money
SET @СуммаРеализаций = (SELECT SUM(Сумма) FROM @Реализации)
SET @СуммаОплат =(SELECT SUM(Сумма) FROM @Оплаты)
SET @Оплатить = ISNULL(@СуммаРеализаций,0) - ISNULL(@СуммаОплат,0)
SET @Недоплата = @Оплатить - ISNULL(@СуммаТекущейСлужебнойЗаписки,0)
IF @Недоплата > 0
BEGIN
	--попытаемся найти оплаты, по договору служебки, но где в документах основаниях нет документов реализаций	
	SELECT @КодДокументаДоговора = КодДокументаОснования 
	FROM @Основания X
	WHERE EXISTS(	SELECT	1 
			FROM	ТипыДокументов Parent INNER JOIN 
				ТипыДокументов Child ON Parent.L <= Child.L AND Parent.R >= Child.R 
			WHERE	Parent.КодТипаДокумента = 2039 AND 
				EXISTS(	SELECT * FROM vwДокументы Д(nolock) 
					WHERE Д.КодДокумента = X.КодДокументаОснования AND Д.КодТипаДокумента = Child.КодТипаДокумента)
	
	)
	IF @@ROWCOUNT = 1 AND @КодДокументаДоговора IS NOT NULL
	BEGIN
		SET @ВозможнаяПредоплата = ISNULL((
			SELECT SUM(Money1) Сумма
			FROM vwДокументыДанные (nolock)
			WHERE КодДокумента IN(SELECT Д.КодДокумента 
					      FROM (	SELECT КодДокументаВытекающего 
							FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования  = @КодДокументаДоговора) X INNER JOIN
							vwДокументы Д (nolock) ON X.КодДокументаВытекающего = Д.КодДокумента 			
					      WHERE Д.КодТипаДокумента IN(2066, 2259) AND Д.ДатаДокумента < @ДатаДокументаТекущейСлужебнойЗаписки
							AND NOT EXISTS(SELECT * FROM (	SELECT * FROM vwСвязиДокументов (nolock) 
											WHERE	КодДокументаВытекающего = Д.КодДокумента) Y INNER JOIN
												vwДокументы ДР (nolock) ON Y.КодДокументаОснования = ДР.КодДокумента 
											WHERE	ДР.КодТипаДокумента IN(2078, 2145, 2176)))),0)	      
		IF @Недоплата = @ВозможнаяПредоплата 
			SET @Оплатить =  @Оплатить-@ВозможнаяПредоплата	      
	END
	
END


SELECT @СуммаРеализаций СуммаРеализаций, @СуммаОплат СуммаОплат, @Оплатить Оплатить
";

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_sz._DokumentyOsnovaniya);

			if (_sz._Dogovor.Length > 0) col.Add(_sz._Dogovor);

			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(sql, Kesco.Lib.Web.Config.Settings.DS_document);
			da.SelectCommand.Parameters.AddWithValue("@КодДокументаТекущейСлужебнойЗаписки", _sz._ID);
			da.SelectCommand.Parameters.AddWithValue("@ДатаДокументаТекущейСлужебнойЗаписки", _sz._Date);
			da.SelectCommand.Parameters.AddWithValue("@СуммаТекущейСлужебнойЗаписки", _sz._Summa);
			da.SelectCommand.Parameters.AddWithValue("@КодыОснованийТекущейСлужебнойЗаписки", Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col));

			try
			{
				da.Fill(dt);
			}
			catch (Exception ex)
			{
				Logger.WriteEx(new DetailedException(ex.Message, ex, da.SelectCommand));
			}

			if (dt.Rows.Count != 1) return;

			var summaTrade = dt.Rows[0]["СуммаРеализаций"];
			var summaPay = dt.Rows[0]["СуммаОплат"];
			var summaNeedPay = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(dt.Rows[0]["Оплатить"].ToString());

			var span = "<div style=\"color:red;font-size:7pt;font-family:Verdana;font-weight:normal;\">";

			if (_sz.Summa < summaNeedPay)
			{
				w.Write("{0}-сумма документов реализации больше суммы<BR>служебной записки и суммы вытекающих документов оплаты на ",
					   span);

				RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(summaNeedPay - _sz.Summa, 2), 2);
				w.Write(" {0}", (_sz.Valyuta != null ? _sz.Valyuta.CurrencySymbol : string.Empty));
				w.Write("</div>");
			}
			else if (_sz.Summa > summaNeedPay && summaNeedPay != 0)
			{
				w.Write("{0}-сумма служебной записки превышает<BR>необходимую сумму оплаты на ",
				    span);

				RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(_sz.Summa - summaNeedPay, 2), 2);
				w.Write(" {0}", (_sz.Valyuta != null ? _sz.Valyuta.CurrencySymbol : string.Empty));
				w.Write("</div>");

			}
			sql = @"
DECLARE @СуммаПоУсловиям money

SET @СуммаПоУсловиям = (SELECT	TOP 1 СуммаАбонентскойПлаты FROM vwДокументыДоговораОказанияУслуг
			            WHERE	КодДокументаДоговораОказанияУслуг = @КодДоговора AND СуммаАбонентскойПлаты > 0)

IF @СуммаПоУсловиям IS NOT NULL AND ISNULL(@СуммаСлужебки,0) <> 0 AND @СуммаПоУсловиям <> @СуммаСлужебки
	SELECT @СуммаПоУсловиям СуммаПоУсловиям
ELSE
	SELECT 0 СуммаПоУсловиям
";
			da = new SqlDataAdapter(sql, Kesco.Lib.Web.Config.Settings.DS_document);
			da.SelectCommand.Parameters.AddWithValue("@КодДоговора", _sz._Dogovor);
			da.SelectCommand.Parameters.AddWithValue("@СуммаСлужебки", _sz.Summa);

			dt = new DataTable();

			try
			{
				da.Fill(dt);
			}
			catch (Exception ex)
			{
				Logger.WriteEx(new DetailedException(ex.Message, ex, da.SelectCommand));
			}


			decimal d = Convert.ToDecimal(dt.Rows[0]["СуммаПоУсловиям"]);
			if (d != 0)
			{
				w.Write("{0}-сумма служебной записки не соответствует<BR> сумме абонентской платы по условиям договора - ",
				    span);
				RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(d, 2), 2);
				w.Write(" {0}", (_sz.Valyuta != null ? _sz.Valyuta.CurrencySymbol : string.Empty));
				w.Write("</div>");
			}
		}

		protected void RenderOsnovaniyaSumCheckRes1(TextWriter w)
		{
			decimal difference = 0;
			{
				StringCollection docIDs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_sz._DokumentyOsnovaniya);
				if (_sz._Dogovor.Length > 0 && !_sz.Dogovor.Unavailable && _sz.Dogovor.UE)
				{
					return;
				}
				decimal predplSum = 0;
				decimal LinkedSum = 0;
				decimal predplLinkedSum = 0;
				decimal realizSum = 0;

				int predplCount = 0;
				int realizCount = 0;

				string lockedDocs = "";
				string predopllockedDocs = "";

				foreach (string id in docIDs)
				{
					V2.Docs.Doc doc = new V2.Docs.Doc(id);

					if (doc.Unavailable || doc.DataUnavailable)
						continue;

					if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata))
					{
						V2.Docs.SCH.Predoplata predopl = new Predoplata(id);
						predplSum += predopl.VsegoAll;
						predplLinkedSum += GetRezilDocForwardDocs(doc, ref predopllockedDocs);
						predplCount++;
					}

					if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie))
					{
						V2.Docs.Dogovora.Prilozhenie predopl = new Prilozhenie(id);
						if (!predopl._Summa.Equals("0") && predopl._Summa.Length > 0)
						{
							predplSum += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(predopl._Summa);
							if (ndsStavka.Length > 0)
							{
								V2.StavkaNds sn = new V2.StavkaNds(ndsStavka);
								predplSum += decimal.Round(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sn.GetNdsFromSum(predopl._Summa)), 2);
							}
							predplLinkedSum += GetRezilDocForwardDocs(doc, ref predopllockedDocs);
							predplCount++;
						}
					}

					if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._ActUSL))
					{
						AktUsl usl = new AktUsl(id);
						realizSum += usl.VsegoAll;
						LinkedSum += GetRezilDocForwardDocs(doc, ref lockedDocs);
						realizCount++;
					}
					if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._TTN))
					{
						Nakladnaya ttn = new Nakladnaya(id);
						realizSum += ttn.VsegoAll;
						LinkedSum += GetRezilDocForwardDocs(doc, ref lockedDocs);
						realizCount++;
					}

				}


				decimal paymentBySZ = 0;
				V2.Docs.Doc[] dd = _sz.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie);
				foreach (V2.Docs.Doc d in dd)
					if (!d.DataUnavailable)
						paymentBySZ += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(d._Money1);


				dd = _sz.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._Swift);
				foreach (V2.Docs.Doc d in dd)
					if (!d.DataUnavailable)
						paymentBySZ += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(d._Money1);


				dd = _sz.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._MemorialnyiOrder);
				foreach (V2.Docs.Doc d in dd)
					if (!d.DataUnavailable)
						paymentBySZ += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(d._Money1);


				if (realizCount > 0)
				{
					//difference = realizSum - _sz.Summa - realizLinkedSum; //бред.... или я дурак
					difference = realizSum - (LinkedSum + _sz.Summa) + paymentBySZ;// (LinkedSum!=0?LinkedSum:_sz.Summa);
												       //difference = realizSum - (LinkedSum!=0?LinkedSum:_sz.Summa);
					if (difference != 0)
						w.Write("<span style=\"color:red;font-size:7pt;font-family:Verdana;font-weight:normal;\">-сумма документ{1} реализации {2} суммы служебной записки<BR> и суммы вытекающих документов оплаты на {0} {3}</span>",
						    Math.Abs(difference), (realizCount == 1 ? "а" : "ов"), (difference > 0 ? "больше" : "меньше"), (_sz.Valyuta != null ? _sz.Valyuta.CurrencySymbol : string.Empty));
					return;
				}
				else if (predplCount > 0)
				{
					difference = predplSum - (predplLinkedSum + _sz.Summa) + paymentBySZ;
					//difference = predplSum - (predplLinkedSum!=0?predplLinkedSum:_sz.Summa);
					if (difference != 0)
						w.Write("<span style=\"color:red;font-size:7pt;font-family:Verdana;font-weight:normal;\">-сумма счет{1} на предоплату {2} суммы служебной записки<BR> и суммы вытекающих документов оплаты на {0} {3}</span>",
						    Math.Abs(difference), (predplCount == 1 ? "а" : "ов"), (difference > 0 ? "больше" : "меньше"), (_sz.Valyuta != null ? _sz.Valyuta.CurrencySymbol : string.Empty));
					return;
				}
			}
		}

		protected void RenderDokumentyOsnovaniya(TextWriter w)
		{
			rndDokumentyOsnovaniya.SzPaymentDate = _sz.DataPlatezha;
			rndDokumentyOsnovaniya.SzChangeDate = _sz._Edited.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_sz._Edited) : DateTime.MinValue;
			rndDokumentyOsnovaniya.Render(w, _sz._DokumentyOsnovaniya);
		}

		protected void RenderPoluchetelLabelName(TextWriter w)
		{
			if (IsRusLocal)
				w.Write("Наименование");
			else
				w.Write("Name");
		}

		protected void RenderCalculateNaznacheniePlatezhaButton(TextWriter w)
		{
			if (IsPrintVersion || !DocEditable) return;

			w.Write("<div align=\"right\">");
			if (IsRusLocal)
				w.Write("<a  class=\"lnkbtn\" tabindex=\"0\" href=\"javascript:doSrvCmd('CalculateNaznacheniePlatezha');\" title=\"Формирует предварительный текст назначения платежа и заполняет им поле. Текст находящийся в поле будет утерян. Сформированный текст необходимо будет проверить и дополнить.\">заполнить н/п</a>");
			else
				w.Write("<a  class=\"lnkbtn\" tabindex=\"0\" href=\"javascript:doSrvCmd('CalculateNaznacheniePlatezha');\" title=\"Forms the preliminary text of purpose of payment and fills it in a field.\">fill p/p</a>");
			w.Write("</div>");
		}



		protected void RenderNotByDogovorWarning(TextWriter w)
		{
			w.Write("<span id=\"notByDogovorWarning\">");
			RenderNotByDogovorWarningContent(w);
			w.Write("</span>");
		}

		protected void RenderNotByDogovorWarningContent(TextWriter w)
		{
			bool prepayment = _sz.IsPrepayment;


			if (_sz._Dogovor.Length > 0)
			{
				if (_sz.Dogovor._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorZaim)) prepayment = false;
			}


			string opl = string.Empty;
			if (IsRusLocal)
				opl = prepayment ? "предоплата" : "оплата";
			else
				opl = prepayment ? "advance payment" : "payment";


			if (_sz._Dogovor.Length == 0)
				w.Write("<b>{0} {1}</b>", opl, (IsRusLocal) ? "не по договору" : "not by contract");
			else if (prepayment) w.Write("<br><b>{0}</b>", opl);

		}

		protected void RenderNtfKurator(TextWriter w)
		{
			if (_sz._Dogovor.Length == 0 || _sz.Dogovor.Unavailable || _sz.Dogovor.DataUnavailable
			    || _sz.Dogovor._Kurator.Length == 0)
				return;

			if (_sz.SignedByUser(_sz.Dogovor._Kurator) || _sz._DataEditor == _sz.Dogovor._Kurator || EntityID <= 0)
				return;

			w.Write(string.Format("<div align='right' style='FONT-SIZE: 12px! important; WIDTH: 100%; COLOR: red'>{0}</div>", ResourceAccessor.GetResourceString("NTF", "NotSignbyKurator", string.Empty)));
		}

		protected void RenderLabelText(System.IO.TextWriter w, string stringType, string fieldName)
		{
			string labelText = ResourceAccessor.GetResourceString(stringType, fieldName, Request.Url.AbsolutePath);
			if (labelText != null && labelText.Length > 0)
				w.WriteLine(labelText + ":");
		}



		private void RenderSumWithVATRub(TextWriter w, SZ_.Position pos, decimal psrur)
		{
			// столбец "Сумма с НДС(рубли)"
			w.Write("<td align='center' nowrap>");
			if (pos.Nds._Name != "не облагается"
			    && pos.Nds._Name != "0 %"
			    && psrur == 0)
				w.Write(string.Format("<span style='color:red'>{0}</span>", ResourceAccessor.GetResourceString("NTF", "CalculationImpossible", string.Empty)));
			else
				RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(psrur, 0),
				    (_sz._Valyuta.Length > 0) ? _sz.SummaField.DecimalScale : 2, 4, " ");
		}

		protected void RenderUnpayedSumm(TextWriter w)
		{
			if (_sz._SequelDocsAll.Length > 0)
			{
				decimal paymentBySZ = 0;
				V2.Docs.Doc[] dd = _sz.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie);
				decimal k = 0;
				decimal sign = 1;
				foreach (V2.Docs.Payments.Payment d in dd)
					if (!d.DataUnavailable && d.Finished && (_sz._Poluchatel.Equals(d._PlatelschikBy) || _sz._Poluchatel.Equals(d._PoluchatelBy)))
					{
						sign = (_sz._Poluchatel == d._PoluchatelBy) ? -1 : 1;
						// сумму нужно привести к валюте СЗ
						k = _sz.GetRubleKurs(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(d._DatePay));
						k = (k == 0) ? 1 : k;
						paymentBySZ += sign * Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(d._Money1) / k;
					}


				dd = _sz.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._Swift);
				foreach (V2.Docs.Payments.SWIFT d in dd)
					if (!d.DataUnavailable && d.Finished && (_sz._Poluchatel.Equals(d._PlatelschikBy) || _sz._Poluchatel.Equals(d._PoluchatelBy)))
					{
						sign = (_sz._Poluchatel == d._PoluchatelBy) ? -1 : 1;
						k = (_sz._ConvertType.Length == 0 ? 1 : Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(d._KursPay, 1));
						k = (k == 0) ? 1 : k;
						paymentBySZ += sign * Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(d._Money1) / k;
					}

				dd = _sz.GetLinkedDocs(Kesco.Lib.Web.DocTypes.DocType._MemorialnyiOrder);
				foreach (V2.Docs.Payments.MOrder d in dd)
					if (!d.DataUnavailable && d.Finished && (_sz._Poluchatel.Equals(d._PlatelschikBy) || _sz._Poluchatel.Equals(d._PoluchatelBy)))
					{
						sign = (_sz._Poluchatel == d._PoluchatelBy) ? -1 : 1;
						k = (_sz._ConvertType.Length == 0 ? 1 : Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(d._KursPay, 1));
						k = (k == 0) ? 1 : k;
						paymentBySZ += sign * Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(d._Money1) / k;
					}

				// paymentBySZ подсчитан в валюте платежа ???

				decimal delta = _sz.Summa + paymentBySZ;
				if (paymentBySZ != 0 && Math.Abs(delta) > (decimal)0.1)
					w.Write("<TABLE cellpadding='0' cellspacing='3' border='0' class='btg v3ctrl' style='margin-top:4px' width=100% ><TR><TD valign=bottom><span style='color:red'>{1}{2} - {0} &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; {3}{2} - опл. </span></TD></TR></TABLE>",
						delta > 0 ? "ост. по С.З." : "переплата",
						((double)Math.Round(Math.Abs(delta), 2)).ToString("C", nfiDouble),
						_sz._Valyuta.Length > 0 ? _sz.Valyuta.CurrencySymbol : "руб.",
						((double)Math.Abs(paymentBySZ)).ToString("C", nfiDouble)
					);

			}
		}
		protected void RenderKurs2Data(TextWriter w)
		{
			if (_sz.Valyuta == null || _sz._Valyuta == "183" || _sz._ConvertType != "2" || _KursFromDate.Value.Length == 0)
				return;

			if (GetKursForCurrentValyuta(_KursFromDate.ValueDateTime) == _sz.ConvertKurs)
				w.Write(string.Format("<span>на дату: {0}</span>", _KursFromDate.ValueDateTime.ToShortDateString()));
		}
		protected void RenderSummaRUR(TextWriter w)
		{
			string srur = SummaRUR_SetValue();
			w.Write(srur);
		}


		protected void RenderNaznacheniePlatezha(TextWriter w)
		{
			if (IsPrintVersion || !DocEditable)
				w.Write(string.Format("<div style=\"PADDING:4px\">{0}</div>", _sz._NaznacheniePlatezha.Replace("\r\n", "<br>")));
		}

		protected void RenderBudgetPositions(TextWriter w)
		{
			BudgetPosition[] positions = (BudgetPosition[])_sz.BudgetPositions.ToArray(typeof(BudgetPosition));
			if (IsPrintVersion || !DocEditable)
			{
				w.Write(
				    @"<table class='grid8' width='100%' cellpadding=0 cellspacing=0 border=1 style='important;border-collapse:collapse;color:#91887A;border-color:#91887A;BORDER-TOP-WIDTH: 0px;BORDER-BOTTOM-WIDTH: 0px;");
				w.Write(@"BORDER-LEFT-WIDTH: 0px;");
			}
			else
				w.Write(
				    @"<table class='grid8' width='100%' cellpadding=0 cellspacing=0 border=1 style='important;border-collapse:collapse;border-color:darkgray;BORDER-TOP-WIDTH: 0px;BORDER-BOTTOM-WIDTH: 0px;");
			w.Write(@"'>");
			w.Write("<tr style='height:20px;");

			if (positions.Length == 0)
				w.Write(" background-color:#{0:x}{1:x}{2:x};", KescoControl.EmergencyColor.R, KescoControl.EmergencyColor.G,
				    KescoControl.EmergencyColor.B);


			w.Write("'>");
			if (!IsPrintVersion && _return.Length > 0)
			{
				w.Write(@"<td style=""WIDTH:40px"" align=""center"">&nbsp;</td>");
				return;
			}

			if (!IsPrintVersion && DocEditable)
				w.Write(
				    @"
				<td style=""WIDTH:16px"" align=""center"">
					<a href=""#""
						onkeydown=""if(event.keyCode==13){event.returnValue=false;doSrvCmd('EditBudgetPosition','');}""
						onclick=""doSrvCmd('EditBudgetPosition','');""><img src=""/styles/new.gif"" border=0></a></td>");

			string sumLabelText = ResourceAccessor.GetResourceString("NTF", "Sum", string.Empty);
			string budgetLabelText = ResourceAccessor.GetResourceString("NTF", "Budget", string.Empty);

			w.Write(
			    string.Format(@"<td align=""center"" style=""width:180px"">{0}</td>", sumLabelText));
			w.Write(
			    string.Format(@"<td align=""center"">{0}</td>", budgetLabelText));
			w.Write("</tr>");


			// рендерим позиции таблицы
			System.Collections.SortedList list = new SortedList();
			foreach (BudgetPosition pos in positions)
				list.Add(pos._Order, pos);
			for (int i = 0; i < list.Count; i++)
			{
				BudgetPosition pos = list.GetByIndex(i) as BudgetPosition;
				w.Write("<tr style='height:24px;'>");
				if (!IsPrintVersion && _return.Length > 0)
				{
					w.Write(@"<td>");
					RenderButtonReturn(w, pos._ID);
					w.Write("</td>");
				}

				if (!IsPrintVersion && DocEditable)
				{
					w.Write(@"<td align='center'><a href='#' onkeydown=""if(event.keyCode==13){");
					w.Write("event.returnValue=false;doSrvCmd('EditBudgetPosition','{0}');", pos._ID);
					w.Write("}");
					w.Write(
					    @""" onclick=""doSrvCmd('EditBudgetPosition','{0}');""><IMG src=""/styles/edit.gif"" tabindex='0' border=0/></a></td>",
					    pos._ID);
					w.Write("</td>");
				}

				// столбец "Сумма"
				w.Write("<td align='center' nowrap>");
				if (pos._Sum.Length > 0)
					RenderNumber(w, pos._Sum, (_sz._Valyuta.Length > 0) ? _sz.SummaField.DecimalScale : 2, 4, " ");
				w.Write("</td>");

				// столбец "Статья бюджета"
				w.Write("<td align='left' nowrap>");
				if (pos._Budget.Length > 0 && !pos.Budget.Unavailable)
				{
					string budgetUrl = System.Configuration.ConfigurationSettings.AppSettings["budgetline_form"];
					w.Write("<A onclick=\"Kesco.windowOpen('{0}?id={1}','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');\" href=\"#\">{2}</A>", budgetUrl, pos.Budget._ID, System.Web.HttpUtility.HtmlEncode(pos.Budget._Name));
				}
				w.Write("</td>");
				w.Write("</tr>");
			}
			w.Write(@"</table>");

			V3CS_RefreshBudgetTotalCheck();
		}
		protected void RenderNDSPositions(TextWriter w)
		{
			SZ_.Position[] positions = (SZ_.Position[])_sz.Positions.ToArray(typeof(SZ_.Position));


			if (IsPrintVersion || !DocEditable)
			{
				w.Write(
				    @"<table class='grid8' width='100%' cellpadding=0 cellspacing=0 border=1 style='important;border-collapse:collapse;color:#91887A;border-color:#91887A;BORDER-TOP-WIDTH: 0px;BORDER-BOTTOM-WIDTH: 0px;");
				w.Write(@"BORDER-LEFT-WIDTH: 0px;");
			}
			else
				w.Write(
				    @"<table class='grid8' width='100%' cellpadding=0 cellspacing=0 border=1 style='important;border-collapse:collapse;border-color:darkgray;BORDER-TOP-WIDTH: 0px;BORDER-BOTTOM-WIDTH: 0px;");
			w.Write(@"'>");
			w.Write("<tr style='height:20px;");

			if (!IsPrintVersion && DocEditable && positions.Length == 0)
				w.Write(" background-color:#{0:x}{1:x}{2:x};", KescoControl.EmergencyColor.R, KescoControl.EmergencyColor.G,
					KescoControl.EmergencyColor.B);

			w.Write("'>");
			if (!IsPrintVersion && _return.Length > 0)
				w.Write(@"<td style=""WIDTH:20px"" align=""center"">&nbsp;</td>");

			if (!IsPrintVersion && DocEditable)
				w.Write(
				    @"
				<td style=""WIDTH:16px"" align=""center"">
					<a href=""#""
						onkeydown=""if(event.keyCode==13){event.returnValue=false;doSrvCmd('EditPosition','');}""
						onclick=""doSrvCmd('EditPosition','');""><img src=""/styles/new.gif"" border=0></a></td>");

			string textSumWithVat = ResourceAccessor.GetResourceString("NTF", "SumWithVAT", string.Empty);
			string textVatSum = ResourceAccessor.GetResourceString("NTF", "VATSum", string.Empty);


			w.Write(
			    string.Format(@"<td align=""center"">{0}</td>", ResourceAccessor.GetResourceString("NTF", "VAT", string.Empty)));

			if (_sz.Valyuta == null || _sz.Valyuta._Oklt == "RUB")
				w.Write(string.Format(@"<td align=""center"">{1}</td>
					<td align=""center"">{0}</td>", textSumWithVat, textVatSum));
			else
			{
				string textCurrency = ResourceAccessor.GetResourceString("NTF", "Currency", string.Empty);
				string textRouble = ResourceAccessor.GetResourceString("NTF", "Ruble", string.Empty);
				w.Write(string.Format(@"<td align=""center"">{0}({1})</td>
						<td align=""center"">{0}({2})</td>", textSumWithVat, textCurrency, textRouble));
				if (_sz._ConvertType != "2")
					w.Write(string.Format(@"<td align=""center"">{0}</td>", ResourceAccessor.GetResourceString("NTF", "PresumableVATSumValue", string.Empty)));

			}

			w.Write("</tr>");


			NumberFormatInfo nfiDouble = (NumberFormatInfo)NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 0;

			// рендерим позиции таблицы
			System.Collections.SortedList list = new SortedList();
			foreach (SZ_.Position pos in positions)
				if (!list.Contains(pos._Order))
					list.Add(pos._Order, pos);

			for (int i = 0; i < list.Count; i++)
			{
				SZ_.Position pos = list.GetByIndex(i) as SZ_.Position;
				w.Write("<tr style='height:24px;'>");
				if (!IsPrintVersion && _return.Length > 0)
				{
					w.Write(@"<td>");
					RenderButtonReturn(w, pos._ID);
					w.Write("</td>");
				}

				if (!IsPrintVersion && DocEditable)
				{
					w.Write(@"<td align='center'><a href='#' onkeydown=""if(event.keyCode==13){");
					w.Write("event.returnValue=false;doSrvCmd('EditPosition','{0}');", pos._ID);
					w.Write("}");
					w.Write(
					    @""" onclick=""doSrvCmd('EditPosition','{0}');""><IMG src=""/styles/edit.gif"" tabindex='0' border=0/></a></td>",
					    pos._ID);
					w.Write("</td>");
				}


				// столбец "НДС"
				w.Write("<td align='center' nowrap>");
				if (pos != null && pos._Nds.Length > 0 && !pos.Nds.Unavailable)
				{
					w.Write(pos.Nds._Name);
					
					var validatFrom = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(pos.Nds._ValidAtFrom);
					var validatTo = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(pos.Nds._ValidAtTo);

					if (!(validatFrom <= _sz.DateForNds && validatTo > _sz.DateForNds))						
						w.Write("<div style=\"color:red; font-size:7pt;\">{0}</div>",
						    DocPage_GetResxValue("sz_nds_validat"));
				}

				w.Write("</td>");

				if (_sz.Valyuta != null && _sz.Valyuta._Oklt != "RUB")
				{
					// столбец "Сумма с НДС(валюта)"
					w.Write("<td align='center'>");
					RenderNumber(w, pos._Sum, (_sz._Valyuta.Length > 0) ? _sz.SummaField.DecimalScale : 2, 4, " ");
					w.Write("</td>");
				}

				if (_sz.Valyuta != null && _sz.Valyuta._Oklt != "RUB")
				{
					decimal psrur = _sz.ConvertSummaToRUR(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum), _sz.DataPlatezha);
					RenderSumWithVATRub(w, pos, psrur);

					if (_sz._ConvertType != "2")
					{
						StavkaNds stavka = new StavkaNds(pos._Nds);
						decimal ndsFromTotal =
						    Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(
							stavka.GetNdsFromTotal(Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(psrur, 0)));
						// столбец "Предположительное значение НДС"
						w.Write("<td align='center' nowrap>");
						// да простят меня люди за хардкод
						if (pos.Nds._Name != "не облагается" && pos.Nds._Name != "0 %" && ndsFromTotal == 0)
							w.Write(string.Format("<span style='color:red'>{0}</span>", ResourceAccessor.GetResourceString("NTF", "CalculationImpossible", string.Empty)));
						else
							RenderNumber(w, Math.Round(ndsFromTotal, 2).ToString(), (_sz._Valyuta.Length > 0) ? _sz.SummaField.DecimalScale : 2, 4, " ");
						w.Write("</td>");
					}
				}
				else
				{
					// столбец "Сумма НДС"
					w.Write("<td align='center' nowrap>");
					RenderNumber(w, pos._SumNds, (_sz._Valyuta.Length > 0) ? _sz.SummaField.DecimalScale : 2, 4, " ");
					w.Write("</td>");

					RenderSumWithVATRub(w, pos, Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum));
				}
				w.Write("</tr>");
			}
			w.Write(@"</table>");
			_Dogovor.RefreshRequired = true;
		}

		protected void RenderStatus(TextWriter w)
		{
			w.Write("<div id=\"docStatus\">");
			w.Write("</div>");
		}



		protected void RenderSriptBlock(TextWriter w)
		{
			w.Write("<script language=\"javascript\">");
			w.Write("document.onhelp = function() { ");
			w.Write("return false; } ");
			w.Write("</script>");
		}

		#endregion


		#region Check

		public bool IsCommercPayment
		{
			get
			{
				if (_sz == null) return false;

				if (_sz._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ4) || _sz._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ5))
					return false;

				return true;
			}

		}

		protected bool IsBudgetEmpty
		{
			get
			{
				Dogovor dogovor = null;
				if (_sz._Dogovor.Length != 0)
					dogovor = new Dogovor(_sz._Dogovor);

				bool showBudgetFlag = (dogovor != null && dogovor._BudgetLine.Length != 0);
				return (showBudgetFlag && (_sz._BudgetPositions.Length == 0));
			}
		}

		protected bool IsWorkingDay(DateTime d)
		{
			return Kesco.Lib.Web.Corporate.Env.DBM_Corporate.Получить_КоличествоРабочихДней(d, d) == 0 ? false : true;
		}



		protected decimal CheckBudgetTotal()
		{
			BudgetPosition[] positions = (BudgetPosition[])_sz.BudgetPositions.ToArray(typeof(BudgetPosition));
			decimal totalSum = 0;

			foreach (BudgetPosition pos in positions)
				totalSum += decimal.Parse(pos._Sum.Replace(".", ","));

			if (_sz._Summa.Length == 0 || totalSum == 0)
				return 0;

			return totalSum - _sz.Summa;
		}

		protected decimal CheckNdsTotal()
		{
			SZ_.Position[] positions = (SZ_.Position[])_sz.Positions.ToArray(typeof(SZ_.Position));
			decimal totalSum = 0;

			foreach (SZ_.Position pos in positions)
				totalSum += decimal.Parse(pos._Sum.Replace(".", ","));

			if (_sz._Summa.Length == 0 || totalSum == 0)
				return 0;

			return totalSum - _sz.Summa;
		}




		protected bool CheckRequiredPasportSdelki(bool alert)
		{

			if (_sz._Platelschik.Length == 0 || _sz.Platelschik.Unavailable) { PasportSdelki_Alert(alert, sz_ps_EmptyPlatelschik); return false; }
			if (_sz._Poluchatel.Length == 0 || _sz.Poluchatel.Unavailable) { PasportSdelki_Alert(alert, sz_ps_EmptyPoluchatel); return false; }

			if (_sz.Platelschik._Area.Length == 0) { PasportSdelki_Alert(alert, sz_ps_EmptyPlatelschikArea); return false; }
			if (_sz.Poluchatel._Area.Length == 0) { PasportSdelki_Alert(alert, sz_ps_EmptyPoluchatelArea); return false; }

			bool reqPSdelka = false;
			bool platResident = _sz.Platelschik._Area.Equals(V2.Corporate.Area.RussiaID);
			bool polResident = _sz.Poluchatel._Area.Equals(V2.Corporate.Area.RussiaID);

			reqPSdelka = (platResident && !polResident)
			    || (!platResident && polResident && _sz.Poluchatel._BProject.Length > 0);

			if (!reqPSdelka) return reqPSdelka;

			if (_sz._Date.Length == 0) { PasportSdelki_Alert(alert, sz_ps_EmptySZDate); return false; }
			if (_sz._Valyuta.Length == 0 || _sz.Valyuta.Unavailable) { PasportSdelki_Alert(alert, sz_ps_EmptySZValyuta); return false; }
			if (_sz._Summa.Length == 0) { PasportSdelki_Alert(alert, sz_ps_EmptySZSumma); return false; }


			string dateSdelka = _sz._Date;
			string _USD = "184";
			decimal sumUSD = 50000;
			decimal sumRUR_USD = 0M;
			decimal sumRUR_Val = 0M;

			if (_sz._Dogovor.Length > 0 && !_sz.Dogovor.Unavailable && _sz.Dogovor._Date.Length > 0)
				dateSdelka = _sz.Dogovor._Date;

			V2.Resources.Currency USD = new Currency(_USD);
			if (USD.Unavailable) { PasportSdelki_Alert(alert, sz_ps_NotValidUSD); return false; }

			try
			{
				sumRUR_USD = Kesco.Lib.Web.ConvertExtention.Convert.Round(sumUSD * USD.GetKursCbrf(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dateSdelka)), 2);
				if (_sz._Valyuta.Equals("183"))
					sumRUR_Val = _sz.Summa;
				else
					sumRUR_Val = Kesco.Lib.Web.ConvertExtention.Convert.Round(_sz.Summa * _sz.Valyuta.GetKursCbrf(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dateSdelka)), 2);

				reqPSdelka = sumRUR_Val > sumRUR_USD;
			}
			catch (Exception ex)
			{
				V3CS_Alert(ex.Message);
			}

			return reqPSdelka;
		}

		#endregion


		#region Calc

		protected void CalcBudgetPosition()
		{
			if (_sz._Summa == string.Empty)
				_sz._Summa = "0";

			double difSum = GetBudgetSumDiff(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_sz._Summa));
			if (difSum > 0 && _sz.BudgetPositions.Count == 0)
			{
				if (budgetStavka.Length == 0)
					return;

				if (_sz.BudgetPositions.Count != 0 && budgetStavka != ((BudgetPosition)_sz.BudgetPositions[0])._Budget)
				{
					((BudgetPosition)_sz.BudgetPositions[0])._Budget = budgetStavka;
					return;
				}

				BudgetPosition pos = new BudgetPosition(Entity.GetNewID());
				pos.LongLiver = true;
				pos._Budget = budgetStavka;
				pos._Doc = _sz.ID.ToString();
				pos._Order = (_sz.BudgetMaxOrder + 1).ToString();
				pos._Sum = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(difSum, 0);

				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_sz._BudgetPositions);
				if (!col.Contains(pos._ID))
					col.Add(pos._ID);
				_sz._BudgetPositions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}
			if (_sz.BudgetPositions.Count == 1 && budgetStavka != ((BudgetPosition)_sz.BudgetPositions[0])._Budget)
				((BudgetPosition)_sz.BudgetPositions[0])._Budget = budgetStavka;

			if (_sz.BudgetPositions.Count == 0)
				budgetStavka = string.Empty;
		}
		protected void CalcNdsPosition()
		{
			if (_sz._Summa == string.Empty)
				_sz._Summa = "0";


			double difSum = GetSumDiff(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(_sz._Summa));
			if (/*difSum == 0 && */_sz.Positions.Count == 1)
			{
				((SZ_.Position)_sz.Positions[0])._Sum = _sz._Summa;
				var stavka = new StavkaNds(((SZ_.Position)_sz.Positions[0])._Nds);
				var ndsFromTotal = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(stavka.GetNdsFromTotal(_sz._Summa));
				((SZ_.Position)_sz.Positions[0])._SumNds = ndsFromTotal.ToString("N");
			}

			if (difSum > 0 && _sz.Positions.Count == 0)
			{
				if (ndsStavka.Length == 0)
					return;

				if (_sz.Positions.Count != 0 && ndsStavka != ((SZ_.Position)_sz.Positions[0])._Nds)
				{
					((SZ_.Position)_sz.Positions[0])._Nds = ndsStavka;
					return;
				}

				SZ_.Position pos = new SZ_.Position(Entity.GetNewID());
				pos.LongLiver = true;
				pos._Nds = ndsStavka;
				pos._Doc = _sz.ID.ToString();
				pos._Order = (_sz.MaxOrder + 1).ToString();
				pos._Sum = Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(difSum, 0);
				StavkaNds stavka = new StavkaNds(pos._Nds);
				decimal ndsFromTotal = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(stavka.GetNdsFromTotal(Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(difSum, 0)));
				pos._SumNds = ndsFromTotal.ToString("N");

				if (_sz.Positions.Count == 0)
					ndsStavka = pos._Nds;

				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_sz._Positions);
				if (!col.Contains(pos._ID))
					col.Add(pos._ID);
				_sz._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}

			if (_sz.Positions.Count == 1 && ((SZ_.Position)_sz.Positions[0])._Sum.Equals(_sz._Summa) && ndsStavka != ((SZ_.Position)_sz.Positions[0])._Nds)
				((SZ_.Position)_sz.Positions[0])._Nds = ndsStavka;

			if (_sz.Positions.Count == 0)
				ndsStavka = string.Empty;
		}
		protected void CalcSummTotal()
		{
			SZ_.Position[] positions = (SZ_.Position[])_sz.Positions.ToArray(typeof(SZ_.Position));
			decimal totalSum = 0;

			foreach (SZ_.Position pos in positions)
				totalSum += decimal.Parse(pos._Sum.Replace(".", ","));

			if (_sz._Summa.Length == 0 || totalSum == 0) return;

			_sz._Summa = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(totalSum, 0);

		}

		protected void UpdateBudgetTable()
		{

			if (_sz._Dogovor.Length == 0 || _sz.Dogovor._BudgetLine.Length == 0)
			{
				if (_sz.Positions.Count > 0)
					_sz.DeleteBudgetPosition(_sz.BudgetPositions[0] as BudgetPosition, null);
				budgetStavka = string.Empty;
			}
			else
				CalcBudgetPosition();

			V3CS_RefreshBudgetPositions();
		}
		protected void UpdateNdsTable()
		{
			if (_sz._Platelschik.Length == 0)
			{
				if (_sz.Positions.Count > 0)
					_sz.DeletePosition(_sz.Positions[0] as SZ_.Position, null);
				ndsStavka = string.Empty;
			}
			else CalcNdsPosition();

			V3CS_RefreshPositions();
		}

		protected string SummaRUR_SetValue()
		{
			if (_sz._Summa.Length == 0 || _sz._Valyuta.Length == 0 || _sz.Valyuta._Oklt == "RUB"
			    || _sz._ConvertKurs.Length == 0 || _sz._ConvertType.Length == 0)
				return "";

			StringWriter w = new StringWriter();

			DateTime dataPlatezha = (_sz._DataPlatezha != string.Empty) ? _sz.DataPlatezha : DateTime.Today;

			decimal s2rur = _sz.SummaToRUR(dataPlatezha);

			if (s2rur == -1 && dataPlatezha > DateTime.Today)
			{
				string _convertType = _sz._ConvertType;
				dataPlatezha = DateTime.Today; _sz._ConvertType = "0";
				s2rur = _sz.SummaToRUR(dataPlatezha); _sz._ConvertType = _convertType;

				if (s2rur == -1)
					Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.LogicalException(string.Format("Нет курса на дату {0}", dataPlatezha.ToString("dd.MM.yyyy")), "Валюта " + _sz._Valyuta, System.Reflection.Assembly.GetExecutingAssembly().GetName()));
			}
			else if (s2rur == -1)
				Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.LogicalException(string.Format("Нет курса на дату {0}", dataPlatezha.ToString("dd.MM.yyyy")), "Валюта " + _sz._Valyuta, System.Reflection.Assembly.GetExecutingAssembly().GetName()));

			if (!_sz._ConvertType.Equals("2"))
			{
				if (_sz._ConvertKurs.Length > 0 && s2rur > 0)
					s2rur = s2rur + ((s2rur / 100) * _sz.ConvertKurs);

				w.Write("<span style=\"color:gray;\">на {0}:</span> ", (_sz._ConvertType.Equals("1") && s2rur != -1) ? dataPlatezha.AddDays(-1).ToString("dd.MM.yyyy") : dataPlatezha.ToString("dd.MM.yyyy"));
			}


			RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(s2rur, 2), 2);
			w.Write(" " + Kesco.Lib.Web.DataObjectModel.Env.RusCurrency.CurrencySymbol);
			return w.ToString();
		}

		protected decimal GetTotalNdsSum
		{
			get
			{
				SZ_.Position[] positions = (SZ_.Position[])_sz.Positions.ToArray(typeof(SZ_.Position));
				decimal dTotalNdsSum = 0;

				foreach (SZ_.Position pos in positions)
					dTotalNdsSum += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum);

				return dTotalNdsSum;
			}
		}

		protected decimal GetTotalBudgetSum
		{
			get
			{
				BudgetPosition[] positions = (BudgetPosition[])_sz.BudgetPositions.ToArray(typeof(BudgetPosition));
				decimal dTotalNdsSum = 0;

				foreach (BudgetPosition pos in positions)
					dTotalNdsSum += Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum);

				return dTotalNdsSum;
			}
		}

		protected double GetSumDiff(decimal dSum)
		{
			return (double)(dSum - GetTotalNdsSum);
		}

		protected double GetBudgetSumDiff(decimal dSum)
		{
			return (double)(dSum - GetTotalBudgetSum);
		}

		protected decimal GetKursForCurrentValyuta(DateTime date)
		{
			return _sz.Valyuta.GetKursCbrf(date);
		}


		#endregion


		#region Help

		protected string FieldHelpClick
		{
			get
			{
				return string.Format("Kesco.windowShowModalDialog('NalogPeriodInfo{0}.htm',null,'dialogWidth:700px;dialogHeight:600px');",
				    (IsRusLocal ? "Ru" : "En"));
			}
		}
		protected string FieldHelp
		{
			get
			{
				return ResourceAccessor.GetResourceString("label", "FieldHelp", Request.Url.AbsolutePath);
			}
		}

		#endregion


		#region Manage Controls

		protected virtual void DeleteNdsInfo(string _doc)
		{
			//лень бегать двойными циклами в поисках вхождений. будем искать через хэш таблицу
			string deletedDocs = _sz.DeleteFromDoc(_doc);
			// формируем хэш таблицу.
			Hashtable table = new Hashtable();
			foreach (string docID in deletedDocs.Split(','))
				table.Add(docID, docID);
			// проверяем вхождение по ключу
			string updatedDocList = string.Empty;
			foreach (string docID in _sz.DokumentyOsnovaniyaOld.Split(','))
			{
				if (!table.ContainsKey(docID))
					updatedDocList = string.Format("{0},{1}", updatedDocList, docID);
			}
			_sz.DokumentyOsnovaniyaOld = updatedDocList;
		}
		protected virtual bool LoadOsnDocData(string sNewDokumentOsnovanieID, bool bShowAlertIfContainID)
		{
			return true;
		}


		protected void SetRSFilter(string poluchatelID, string dogovorID)
		{
			string filterState = "0";

			if (dogovorID.Length > 0)
				filterState = "1";

			if (poluchatelID.Length > 0)
			{
				V2.Person per = new V2.Person(poluchatelID);
				filterState = (per._GosOrg == "1" ? "1" : filterState);
			}

			El.SetAttribute("ExtendedAdvSearchEnabled", filterState);
		}

		protected void RemoveDokumentOsnovanie(string _doc)
		{
			if (_sz is SZ1_ || _sz is SZ2_)
				DeleteNdsInfo(_doc);
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_sz._DokumentyOsnovaniya);
			col.Remove(_doc);
			_sz._DokumentyOsnovaniya = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			V3CS_RefreshOsnovaniya();
		}

		protected void FillDescription()
		{
			if (_sz._Dogovor.Length == 0 || _sz._Platelschik.Length == 0 || _sz._Poluchatel.Length == 0)
			{
				V3CS_Alert("Для заполнения описания необходимо заполнить следующие поля: Плательщик; Получатель; Договор");
				return;
			}

			string sql = @"
SELECT TOP 1 КодДокумента, Описание 
FROM vwДокументыДокументыДанные ДД(nolock)  
WHERE КодТипаДокумента = @DocType AND КодЛица1 = @Person1 AND КодЛица2 = @Person2
AND EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаВытекающего = ДД.КодДокумента AND КодДокументаОснования=@ContractId AND КодПоляДокумента=@ContactFieldId)
AND _КодДокумента <> @DocId
ORDER BY ДатаДокумента DESC
";
			SqlDataAdapter da = new SqlDataAdapter(sql, Kesco.Lib.Web.Config.Settings.DS_document);
			DataTable dt = new DataTable();

			da.SelectCommand.Parameters.AddWithValue("@DocId", _sz._ID);
			da.SelectCommand.Parameters.AddWithValue("@DocType", _sz._Type);
			da.SelectCommand.Parameters.AddWithValue("@Person1", _sz._Platelschik);
			da.SelectCommand.Parameters.AddWithValue("@Person2", _sz._Poluchatel);
			da.SelectCommand.Parameters.AddWithValue("@ContractId", _sz._Dogovor);
			da.SelectCommand.Parameters.AddWithValue("@ContactFieldId", _sz.DogovorField._ID);

			da.Fill(dt);

			if (dt.Rows.Count == 1)
			{
				var descr = dt.Rows[0]["Описание"].ToString();
				if (descr.Length > 0) _sz._Description = descr;
			}


		}

		protected void CalculateNaznacheniePlatezha()
		{
			_NaznacheniePlatezha.Value = _sz.CalculateNaznacheniePlatezha();
			JS.Write("getLenNaznachenie(document.getElementById('NaznacheniePlatezhaInp'));");
			V3CS_RefreshNDSSumm();
		}

		private decimal GetRezilDocForwardDocs(V2.Docs.Doc doc, ref string lockedDocs)
		{
			decimal sum = 0;

			StringBuilder query = new StringBuilder();

			query.Append("SELECT DISTINCT t2.КодДокументаВытекающего, t3.КодЛица1 AS SZP, t4.КодЛица1 AS PPP ");
			query.Append("FROM (SELECT КодДокументаВытекающего ");
			query.Append("FROM vwСвязиДокументов ");
			query.Append(string.Format("WHERE (КодПоляДокумента = 74 OR КодПоляДокумента = 176 OR КодПоляДокумента = 550) AND КодДокументаОснования = {0}) t1 ", doc._ID));
			query.Append("INNER JOIN vwСвязиДокументов t2 ON t1.КодДокументаВытекающего = t2.КодДокументаОснования ");
			query.Append("INNER JOIN vwДокументыДанные t3 ON t2.КодДокументаОснования = t3.КодДокумента ");
			query.Append("INNER JOIN vwДокументыДанные t4 ON t2.КодДокументаВытекающего = t4.КодДокумента ");
			query.Append("WHERE t2.КодПоляДокумента = 50 OR t2.КодПоляДокумента = 492");

			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(query.ToString(), dt);

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(lockedDocs);

			foreach (DataRow row in dt.Rows)
			{
				string payID = row[0].ToString();
				V2.Docs.Doc linkedPaymentDoc = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc(payID);

				if (linkedPaymentDoc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie)
				    || linkedPaymentDoc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._Swift))
				{
					if (linkedPaymentDoc._Money1.Length != 0 && !col.Contains(payID))
					{
						if (row["SZP"].ToString().Trim() == row["PPP"].ToString().Trim())
							sum += decimal.Parse(linkedPaymentDoc._Money1.Replace(".", ","));
						else
							sum -= decimal.Parse(linkedPaymentDoc._Money1.Replace(".", ","));

						col.Add(payID);

					}

				}

			}

			lockedDocs = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			return sum;
		}

		public void SetInfo_ByDogovor(string v)
		{
			_sz.SetDogovor(v, null);

			if (_NewDokumentOsnovanie != null)
				_NewDokumentOsnovanie.RefreshRequired = true;

			V3CS_RefreshNotByDogovorWarning();
			if (!(_sz is SZ3_))
				V3CS_RefreshValyutaPlatezha();
			V3CS_RefreshOsnovaniyaSumCheckRes();

			_Platelschik.RefreshRequired = true;
			_PoluchatelName.RefreshRequired = true;
			_PoluchatelRS.RefreshRequired = true;
		}

		protected void SwapPlatelshikPoluchatel()
		{
			_sz.SwapPlatelshikPoluchatel();
			if (_sz._PoluchatelRS.Length == 0) _PoluchatelRS.TryFindSingleValue();
			if (_sz.PoluchatelBankRSField != null) _PoluchatelBankRS.TryFindSingleValue();

			if (_Dogovor != null) _Dogovor.RefreshRequired = true;
			if (_NewDokumentOsnovanie != null) _NewDokumentOsnovanie.RefreshRequired = true;
			if (_PasportSdelki != null) _PasportSdelki.RefreshRequired = true;
		}

		protected void SetEasyTypeSelectVisible()
		{
			JS.Write(string.Format("document.getElementById('EasyTypeSelectArea').style.display = '{0}';", (_sz.Valyuta == null || _sz._ConvertType != "2" || IsPrintVersion || !DocEditable ? "none" : "block")));
		}

		protected void EditBudgetPosition(string _pos, string dialogResult)
		{
			if (_sz._Summa.Length == 0)
			{
				V3CS_Alert(ResourceAccessor.GetResourceString("NTF", "SumIsNotSpecified", string.Empty));
				return;
			}

			if (_pos.Length == 0)
			{
				_pos = Entity.GetNewID();
				BudgetPosition pos = new BudgetPosition(_pos);
				pos.LongLiver = true;
				pos._Doc = _sz.ID.ToString();
				pos._Sum = (_sz.BudgetPositions.Count == 0 ? _sz._Summa : string.Empty);
				pos._Order = (_sz.BudgetMaxOrder + 1).ToString();
			}

			if (dialogResult == null)
			{
				ChannelWrite();

				JS.Write("doSrvCmd('EditBudgetPosition','{0}',Kesco.windowShowModalDialog('SZBudgetPosition.aspx?id={0}&&lock={2}',null,{1}));",
				    _pos,
				    AddJSArg(new DialogWindowFeatures(600, 150, true, true).ToString()),
				    _sz.BudgetPositions.Count == 0 ? "1" : "0");

				return;
			}

			if (dialogResult.Equals("1"))
			{
				ChannelRead();
				V3CS_RefreshBudgetData();
				V3CS_RefreshBudgetPositions();
				V3CS_RefreshBudgetTotalCheck();
			}

			//очищаем, чтоб не гонять туда-сюда
			ChannelClose();
		}

		private void PasportSdelki_Alert(bool alert, string text)
		{
			if (!alert) return;
			V3CS_Alert(text);
		}

		#endregion


		private void FillDocument()
		{
			if (Request.QueryString["docid"] != null && Request.QueryString["docid"].Length > 0 && !postRequest)
				FillDocumentByOsnovanie(Request.QueryString["docid"], false, !postRequest);
		}
		private void FillDocumentByOsnovanie(string sNewDokumentOsnovanieID, bool bShowAlertIfContainID, bool isOpen = false)
		{
			_NewDokumentOsnovanie.Value = "";
			_NewDokumentOsnovanie.ValueText = "";

			if (sNewDokumentOsnovanieID.Length == 0) return;

			if (Request.QueryString["fieldid"] != null && !Request.QueryString["fieldid"].Equals(_sz.DokumentyOsnovaniyaField._ID)) return;

			var osn = new V2.Docs.Doc(sNewDokumentOsnovanieID);
			if (postRequest && !osn.Unavailable && (osn._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetPredoplata) || osn._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._ActUSL)))
				FillDocumentByActOrPredoplata(osn, _sz.DokumentyOsnovaniyaField._ID);


			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_sz._DokumentyOsnovaniya);
			if (col.Contains(sNewDokumentOsnovanieID))
			{
				if (isOpen)
				{
					_sz.DokumentyOsnovaniyaOld = "";
					LoadOsnDocData(sNewDokumentOsnovanieID, bShowAlertIfContainID);
					CalculateNaznacheniePlatezha();
				}
				return;
			}

			if (!LoadOsnDocData(sNewDokumentOsnovanieID, bShowAlertIfContainID))
				return;


			if (osn._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie))
			{
				Prilozhenie p = new Prilozhenie(sNewDokumentOsnovanieID);
				if (p._Dogovor.Length > 0 && !_sz._Dogovor.Equals(p._Dogovor))
				{
					_sz.SetDogovor(p._Dogovor, p);
					V3CS_RefreshNotByDogovorWarning();
				}
				col.Add(sNewDokumentOsnovanieID);
			}
			else if (osn._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SchetFaktura))
			{
				Faktura factura = new Faktura(sNewDokumentOsnovanieID);

				if (factura._Osnovanie.Length != 0)
					foreach (string osnID in Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(factura._Osnovanie))
					{
						if (osnID.Length != 0 && !col.Contains(osnID))
							col.Add(osnID);
					}
				else
					col.Add(sNewDokumentOsnovanieID);
			}
			else
				col.Add(sNewDokumentOsnovanieID);

			_sz._DokumentyOsnovaniya = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			V3CS_RefreshOsnovaniya();
			if (_Dogovor != null)
				_Dogovor.RefreshRequired = true;

			if (_sz is SZ1_ || _sz is SZ2_)
				V3CS_RefreshNdsTotalCheck();
		}

		private void AutoCreateSZ(string _docId, string _contractId, string _fieldId)
		{

			Dogovor d = new Dogovor(_contractId);
			if (d.Unavailable || d.DataUnavailable)
			{
				FillDocument();
				return;
			}

			if (!postRequest && d.Parameters == null || d.Parameters.Length == 0)
			{
				FillDocument();
				return;
			}

			string sql = @"
SELECT TOP 1 КодДокумента FROM vwДокументыДокументыДанные ДД(nolock)  
WHERE КодТипаДокумента = @DocType AND КодЛица1 = @Person2 AND КодЛица2 = @Person1
AND EXISTS(SELECT * FROM vwСвязиДокументов WHERE КодДокументаВытекающего = ДД.КодДокумента AND КодДокументаОснования=@ContractId AND КодПоляДокумента=@ContactFieldId)
ORDER BY ДатаДокумента DESC
";
			SqlDataAdapter da = new SqlDataAdapter(sql, Kesco.Lib.Web.Config.Settings.DS_document);
			DataTable dt = new DataTable();

			da.SelectCommand.Parameters.AddWithValue("@DocType", _sz._Type);
			da.SelectCommand.Parameters.AddWithValue("@Person2", d._Person2);
			da.SelectCommand.Parameters.AddWithValue("@Person1", d._Person1);
			da.SelectCommand.Parameters.AddWithValue("@ContractId", d._ID);
			da.SelectCommand.Parameters.AddWithValue("@ContactFieldId", _sz.DogovorField._ID);

			try
			{
				da.Fill(dt);
				d.LoadStores();
				if (dt.Rows.Count == 0)
				{
					AutoCreateSZByDogovor(d, _docId, _sz.DogovorField._ID);
					return;
				}
				AutoCreateSZByPrevSZ(dt.Rows[0]["КодДокумента"].ToString(), d, _docId, _sz.DogovorField._ID);
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(
				    new Kesco.Lib.Log.DetailedException("Ошибка получения информации о предыдущей служебки!", ex,
					da.SelectCommand));
				throw ex;
			}


		}

		protected virtual void AutoCreateSZByPrevSZ(string _sz_prevId, Dogovor d, string docId, string fieldID)
		{

		}

		protected virtual void AutoCreateSZByDogovor(Dogovor d, string docId, string fieldId)
		{

		}


	}
}