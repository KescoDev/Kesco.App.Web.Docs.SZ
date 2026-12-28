using System;
using System.Collections;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace docs.SZ
{
	public partial class sz4 : SZPage
	{
		protected V2.Docs.SZ.SZ4_ sz;

		protected V3.Number ConvertKurs;
		protected V3.Person PoluchatelName;
		protected Hashtable STP = new Hashtable();
		protected bool IsStpState = false;
		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc = _sz = sz = new V2.Docs.SZ.SZ4_(EntityID.ToString());
		}

		private void CopySZ(V2.Docs.SZ.SZ4_ szNew)
		{
			sz._PayerStatus = szNew._PayerStatus;
			sz._VidNaloga = szNew._VidNaloga;
			sz._Summa = szNew._Summa;
			sz._Platelschik = szNew._Platelschik;
			sz._Poluchatel = szNew._Poluchatel;
			sz._PoluchatelBank = szNew._PoluchatelBank;
			sz._PoluchatelOKATO = szNew._PoluchatelOKATO;
			sz._PoluchatelOKTMO = szNew._PoluchatelOKTMO;
			sz._PoluchatelRS = szNew._PoluchatelRS;
			sz._KBK = szNew._KBK;
			sz._Period = szNew._Period;
			sz._NaznacheniePlatezha = szNew._NaznacheniePlatezha;
			sz._Description = szNew._Description;
		}

		protected override void V3_Init()
		{

			STP = (Hashtable)System.Configuration.ConfigurationManager.GetSection("STP");

			_DataPlatezha = DataPlatezha;
			_Platelschik = Platelschik;

			PoluchatelName = new V3.Person();
			_PoluchatelName = PoluchatelName;
			_PoluchatelRS = PoluchatelRS;
			_PoluchatelBankName = PoluchatelBankName;

			_Period = Period;
			_NaznacheniePlatezha = NaznacheniePlatezha;

			base.V3_Init();

			sz = (V2.Docs.SZ.SZ4_)_sz;

			if (!postRequest && sz.New && Request.QueryString["parentID"] != null)
			{
				V2.Docs.SZ.SZ4_ szNew = new V2.Docs.SZ.SZ4_(Request.QueryString["parentID"]);
				CopySZ(szNew);
			}

			Summa.Binder = new V3.Binder(sz, "_Summa");
			Summa.MinScale = sz.SummaField.DecimalScale;
			Summa.PreRender += new EventHandler(Summa_PreRender);

			VidNaloga.Binder = new V3.Binder(sz, "_VidNaloga");
			VidNaloga.V3EV_Changed += new V3.ChangedEventHandler(VidNaloga_V3EV_Changed);
			if (!postRequest) sz.VidNalogaField.FillItems(VidNaloga.Items);


			PayerStatus.Binder = new V3.Binder(sz, "_PayerStatus");
			PayerStatus.V3EV_Changed += new ChangedEventHandler(PayerStatus_V3EV_Changed);


			if (!postRequest)
			{
				

				sz.PayerStatusField._SqlQuery += ";19;19 - Плательщик задолженности по платежам в бюджет по исполнительному документу удержанием из ЗП должника";
				sz.PayerStatusField._SqlQuery += ";31;31 - Плательщик задолженности по исполнительному производству при наличии УИН в исполнительном документе";
				sz.PayerStatusField.FillItems(PayerStatus.Items); 
			}

			Platelschik.V3EV_Changed += new V3.ChangedEventHandler(Platelschik_V3EV_Changed);
			Platelschik.PreRender += new EventHandler(Platelschik_PreRender);


			PoluchatelName.V3EV_Changed += new V3.ChangedEventHandler(Poluchatel_V3EV_Changed);
			PoluchatelName.PreRender += new EventHandler(Poluchatel_PreRender);
			PoluchatelName.Page = this;
			v3Controls.Add(PoluchatelName.ID, PoluchatelName);

			PoluchatelINN.Binder = new V3.Binder(sz, "_Poluchatel");
			PoluchatelINN.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelINN.V3EV_Changed += new V3.ChangedEventHandler(Poluchatel_V3EV_Changed);
			PoluchatelINN.Master = PoluchatelName;
			PoluchatelKPP.Master = PoluchatelName;

			PoluchatelRS.V3EV_Changed += new V3.ChangedEventHandler(PoluchatelRS_V3EV_Changed);
			PoluchatelRS.PreRender += new EventHandler(PoluchatelRS_PreRender);
			PoluchatelRS.NextControl = Period;
			PoluchatelRS.DataSource.Date = _DataPlatezha.ValueDateTime;
			//PoluchatelRS.DataSource.TypePerson = sz.Poluchatel._Type;
			PoluchatelBankFilial.Master = PoluchatelRS;

			PoluchatelBankName.V3EV_Changed += new V3.ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankName.PreRender += new EventHandler(PoluchatelBank_PreRender);
			//PoluchatelBankName.DataSource.ValidAt.Enabled = true;
			//PoluchatelBankName.DataSource.ValidAt.Value = DateTime.Today;

			PoluchatelBankBIK.Binder = new V3.Binder(sz, "_PoluchatelBank");
			PoluchatelBankBIK.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelBankBIK.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			PoluchatelBankBIK.DataSource.Type.Enabled = PoluchatelBankBIK.DataSource.Type.Fixed = true;
			PoluchatelBankBIK.V3EV_Changed += new V3.ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankBIK.Master = PoluchatelBankName;

			PoluchatelBankKS.Binder = new V3.Binder(sz, "_PoluchatelBank");
			PoluchatelBankKS.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			PoluchatelBankKS.DataSource.Type.Enabled = PoluchatelBankKS.DataSource.Type.Fixed = true;
			PoluchatelBankKS.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelBankKS.V3EV_Changed += new V3.ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankKS.Master = PoluchatelBankName;

			PoluchatelOKATO.Binder = new V3.Binder(sz, "_PoluchatelOKATO");
			PoluchatelOKTMO.Binder = new V3.Binder(sz, "_PoluchatelOKTMO");

			KBK.Binder = new V3.Binder(sz, "_KBK");
			KBK.V3EV_Changed += new ChangedEventHandler(PoluchatelOKATO_V3EV_Changed);
			NaznacheniePlatezha.V3EV_Changed += new ChangedEventHandler(PoluchatelOKATO_V3EV_Changed);
			Period.Binder = new V3.Binder(sz, "_Period");

			PoluchatelOKATO.V3EV_Changed += new ChangedEventHandler(PoluchatelOKATO_V3EV_Changed);

			PoluchatelOKTMO.V3EV_Changed += new ChangedEventHandler(PoluchatelOKTMO_V3EV_Changed);
			PoluchatelKPP.V3EV_Changed += new ChangedEventHandler(PoluchatelOKATO_V3EV_Changed);
			Summa.V3EV_Changed += new ChangedEventHandler(PoluchatelOKATO_V3EV_Changed);

			PoluchatelOKATO.PreRender += new EventHandler(PoluchatelOKATO_PreRender);
			PoluchatelOKTMO.PreRender += new EventHandler(PoluchatelOKTMO_PreRender);


			DataPlatezha.ReadOnly =
				Summa.ReadOnly =
				PayerStatus.ReadOnly =
				VidNaloga.ReadOnly =

				Platelschik.ReadOnly =
				PoluchatelName.ReadOnly =
				PoluchatelINN.ReadOnly =
				PoluchatelOKATO.ReadOnly =
				PoluchatelOKTMO.ReadOnly =
				PoluchatelRS.ReadOnly =
				PoluchatelBankName.ReadOnly =
				PoluchatelBankKS.ReadOnly =
				PoluchatelBankBIK.ReadOnly =

				KBK.ReadOnly =
				Period.ReadOnly =
				NaznacheniePlatezha.ReadOnly = !DocEditable;


			Summa.Validator = new V3.RequiredValidator();
			VidNaloga.Validator = new V3.RequiredValidator();

			if (sz.PayerStatusField.IsRequired) PayerStatus.Validator = new V3.RequiredValidator();

			Platelschik.Validator = new V3.RequiredValidator();
			PoluchatelINN.Validator = new V3.RequiredValidator();
			//PoluchatelOKATO.Validator= new V3.RequiredValidator();
			// PoluchatelOKTMO.Validator = new V3.RequiredValidator();

			PoluchatelBankKS.Validator = PoluchatelBankBIK.Validator = new V3.RequiredValidator(PoluchatelRS);

			KBK.Validator = new V3.RequiredValidator();

			DataPlatezha.NextControl = VidNaloga;
			VidNaloga.NextControl = Summa;
			Summa.NextControl = Platelschik;
			Platelschik.NextControl = PoluchatelName;
			PoluchatelName.NextControl = PoluchatelINN.NextControl = PoluchatelBankName;
			PoluchatelBankName.NextControl = PoluchatelBankBIK.NextControl = PoluchatelBankKS.NextControl = PoluchatelRS;
			PoluchatelRS.NextControl = PoluchatelOKTMO;

			PoluchatelOKTMO.NextControl = KBK;
			KBK.NextControl = PayerStatus;
			PayerStatus.NextControl = Period;
			Period.NextControl = NaznacheniePlatezha;
			NaznacheniePlatezha.NextControl = DocDescription;

			
			IsStpState = STP != null && int.Parse(STP["Year"].ToString()) <= DateTime.Today.Year && (sz.New || !sz.New && sz._Poluchatel.Equals(STP["RecipientId"].ToString()));

			if (!postRequest)
			{
				if (!IsInDocView || EntityID < 0) DataPlatezha.SetFocus();

			}


		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "SetSTP":
					SetStpState();
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}

		}
		private void SetStpState()
		{

			if (IsStpState && sz.New)
			{
				KBK.Value = STP["KBK"].ToString();
				PoluchatelName.Value = STP["RecipientId"].ToString();
				PoluchatelRS.Value = STP["RecipientRSId"].ToString();
				NaznacheniePlatezha.Value = STP["Purpose"].ToString();
				
				VidNaloga.Value = "100";
				PoluchatelOKTMO.Value = "";
				PoluchatelOKATO.Value = "";
				


			}

			KBK.ReadOnly = true;
			PoluchatelName.ReadOnly = true;
			PoluchatelINN.ReadOnly = true;
			PoluchatelRS.ReadOnly = true;
			PoluchatelBankName.ReadOnly = true;
			PoluchatelBankBIK.ReadOnly = true;
			PoluchatelBankKS.ReadOnly = true;
			PoluchatelOKTMO.ReadOnly = true;
			PoluchatelOKATO.ReadOnly = true;
			VidNaloga.ReadOnly = true;
			VidNaloga.Validator = null;
			VidNaloga.RefreshRequired = true;

			PoluchatelOKTMO.RefreshRequired = PoluchatelOKATO.RefreshRequired = true;
		}

		void Summa_PreRender(object sender, EventArgs e)
		{
			if (sz._Summa.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa) <= 0)
				Summa.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentSumShouldBeMoreZero", string.Empty));

		}

		void PoluchatelOKTMO_PreRender(object sender, EventArgs e)
		{
			if (IsStpState)
			{
				PoluchatelOKTMO.Ntf.Clear();
				PoluchatelOKATO.Ntf.Clear();
				return;
			}
			if (sz._PoluchatelOKATO.Length == 0 && sz._PoluchatelOKTMO.Length == 0)
				PoluchatelOKTMO.BackColor = V3.KescoControl.EmergencyColor;

			if (sz._PoluchatelOKATO.Length == 0 && sz._PoluchatelOKTMO.Length == 0)
				PoluchatelOKTMO.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentNo_OKATO_OKTMO", string.Empty));

			if (sz._PoluchatelOKTMO.Length > 0 && (sz._PoluchatelOKTMO.Length != 8 && sz._PoluchatelOKTMO.Length != 11))
				PoluchatelOKTMO.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentNo_OKTMO_LEN", string.Empty));

			if (sz._PoluchatelOKTMO.Length > 0 && Regex.IsMatch(sz._PoluchatelOKTMO, "[^0-9]", RegexOptions.IgnoreCase))
				PoluchatelOKTMO.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentNo_OKTMO_LEN", string.Empty));


		}

		void PoluchatelOKATO_PreRender(object sender, EventArgs e)
		{
			if (IsStpState)
			{
				PoluchatelOKTMO.Ntf.Clear();
				PoluchatelOKATO.Ntf.Clear();
				return;
			}
			if (sz._PoluchatelOKATO.Length == 0 && sz._PoluchatelOKTMO.Length == 0)
				PoluchatelOKATO.BackColor = V3.KescoControl.EmergencyColor;

			if (sz._PoluchatelOKATO.Length == 0 && sz._PoluchatelOKTMO.Length == 0)
				PoluchatelOKATO.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentNo_OKATO_OKTMO", string.Empty));


		}

		#region RefreshView

		protected override void RefreshView()
		{
			base.RefreshView();
			RefreshPlatelshikLook();
			RefreshPoluchatelLook();
			RefreshPoluchatelRSLook();
			RefreshPoluchatelBankLook();
		}
		protected void RefreshPlatelshikLook()
		{
			Platelschik.RefreshRequired = true;
		}
		protected void RefreshPoluchatelLook()
		{
			PoluchatelINN.RefreshRequired =
				PoluchatelName.RefreshRequired =
				PoluchatelKPP.RefreshRequired = true;
		}
		protected void RefreshPoluchatelRSLook()
		{
			PoluchatelRS.RefreshRequired = true;
		}

		protected void RefreshPoluchatelBankLook()
		{
			PoluchatelBankBIK.RefreshRequired =
				PoluchatelBankKS.RefreshRequired =
				PoluchatelBankName.RefreshRequired = true;
		}


		#endregion

		/// <summary>
		/// Заполняет данные документа на основе другого документа
		/// </summary>
		/// <param name="_doc">код документа основания</param>
		/// <returns></returns>
		protected override bool CopyDataFrom(string _doc)
		{
			return true;
		}

		#region PreRender

		private void Platelschik_PreRender(object sender, EventArgs e)
		{
			if (sz._Platelschik.Length == 0)
			{
				Platelschik.ValueText = "";
				return;
			}
			V2.Person p = sz.Platelschik;
			if (p.Unavailable)
			{
				Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				Platelschik.ValueText = "#" + p._ID;
				return;
			}

			if (!p.Checked) Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(Platelschik, sz._Platelschik, sz._DataPlatezha);

			V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

			if (crd != null && crd.NameRus.Length == 0) Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));

			if (crd != null && crd.NameRus.Length > 0) Platelschik.ValueText = crd.NameRus;
			else Platelschik.ValueText = p._Name;

			if (!p.HasBProject)
			{
				Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNotHasBProject", string.Empty));
			}
		}

		bool poluchatelPreRendered = false;
		private void Poluchatel_PreRender(object sender, EventArgs e)
		{
			if (poluchatelPreRendered) return; poluchatelPreRendered = true;

			if (sz._Poluchatel.Length == 0)
			{
				PoluchatelName.ValueText =
					PoluchatelINN.ValueText =
					PoluchatelKPP.Value = "";
				return;
			}

			V2.Person p = sz.Poluchatel;

			if (p.Unavailable)
			{
				PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelName.ValueText = "#" + p._ID;
				PoluchatelINN.ValueText = "#" + p._ID;
				PoluchatelKPP.Value = "";
				return;
			}

			if (!p.Checked) PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(PoluchatelName, sz._Poluchatel, sz._DataPlatezha);

			V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

			if (p._Inn.Length == 0) PoluchatelINN.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotInn", string.Empty));
			if (crd == null || crd._Kpp.Length == 0) PoluchatelKPP.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotKpp", string.Empty));
			if (crd != null && crd.NameRus.Length == 0) PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));


			if (crd != null && crd._Kpp.Length > 0)
				PoluchatelKPP.Value = crd._Kpp;
			else
				PoluchatelKPP.Value = "";

			if (crd != null && crd.NameRus.Length > 0)
				PoluchatelName.ValueText = crd.NameRus;
			else
				PoluchatelName.ValueText = p._Name;

			if (p._Inn.Length > 0)
				PoluchatelINN.ValueText = p._Inn;
			else
				PoluchatelINN.ValueText = PoluchatelINN.ReadOnly || IsPrintVersion ? "" : ResourceAccessor.GetResourceString("NTF", "Person_Inn", string.Empty);
		}
		private void PoluchatelRS_PreRender(object sender, EventArgs e)
		{

			if (sz._PoluchatelRS.Length == 0)
			{
				PoluchatelRS.ValueText = "";
				PoluchatelBankFilial.Value = "";
				return;
			}

			V2.Persons.Sklad2 rs = sz.PoluchatelRS;

			if (rs.Unavailable)
			{
				PoluchatelRS.ValueText = "#" + rs._ID;
				PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSIsNotAvailable", string.Empty));

				PoluchatelBankFilial.Value = "";
				return;
			}

			if (!rs.IsActual(sz.DataPlatezha == DateTime.MinValue ? DateTime.Today : sz.DataPlatezha))
				PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NotValid", string.Empty));
			if (!rs._Resource.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency)) PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSCurrencyIsNotMatchPaymentCurrency", string.Empty));
			if (!rs._Rasporyaditel.Equals(sz._Poluchatel)) PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "AddresseeNotAccountManager", string.Empty));

			PoluchatelRS.ValueText = NameOfAccount(rs);

			if (rs._Filial.Length > 0) PoluchatelBankFilial.Value = "в " + rs._Filial + "<br>";
			else PoluchatelBankFilial.Value = "";
		}

		bool poluchatelBankPreRender = false;
		private void PoluchatelBank_PreRender(object sender, EventArgs e)
		{
			if (poluchatelBankPreRender) return; poluchatelBankPreRender = true;

			if (sz._PoluchatelBank.Length == 0)
			{
				PoluchatelBankName.ValueText =
					PoluchatelBankBIK.ValueText =
					PoluchatelBankKS.ValueText = "";
				return;
			}

			V2.Person p = sz.PoluchatelBank;

			if (p.Unavailable)
			{
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelBankName.ValueText =
					PoluchatelBankBIK.ValueText =
					PoluchatelBankKS.ValueText = "#" + p._ID;

				return;
			}

			if (!p.Checked)
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(PoluchatelBankName, sz._PoluchatelBank, sz._DataPlatezha);

			V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

			if (crd == null)
				PoluchatelBankBIK.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNoCard", string.Empty));


			if (p._Bik.Length == 0)
				PoluchatelBankBIK.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotBik", string.Empty));
			if (p.KsRequired && p._Ks.Length == 0)
				PoluchatelBankKS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotKs", string.Empty));
			if (crd != null && crd.NameRus.Length == 0)
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));


			if (crd != null && crd.NameRus.Length > 0)
				PoluchatelBankName.ValueText = crd.NameRus;
			else
				PoluchatelBankName.ValueText = p._Name;

			if (p._Bik.Length > 0)
				PoluchatelBankBIK.ValueText = p._Bik;
			else
				PoluchatelBankBIK.ValueText = PoluchatelBankBIK.ReadOnly || IsPrintVersion ? "" : ResourceAccessor.GetResourceString("NTF", "Person_Bik", string.Empty);

			if (p._Ks.Length > 0)
				PoluchatelBankKS.ValueText = p._Ks;
			else
				PoluchatelBankKS.ValueText = PoluchatelBankKS.ReadOnly || IsPrintVersion ? "" : ResourceAccessor.GetResourceString("NTF", "Person_Ks", string.Empty);
		}
		#endregion


		#region Handlers

		protected override void DataPlatezha_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			base.DataPlatezha_V3EV_Changed(sender, e);

			if (sz.PoluchatelBank == null) return;
			V2.Person p = sz.PoluchatelBank;
			V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

			if (crd == null)
			{
				sz._PoluchatelRS = sz._PoluchatelBank = "";
				PoluchatelBankName.Ntf.Clear();
			}
			RefreshView();
		}

		private void VidNaloga_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}


		private void Platelschik_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (e.NewValue.Length > 0 && e.NewValue.Equals(sz._Poluchatel))
			{
				SwapPlatelshikPoluchatel();
				return;
			}

			sz._Platelschik = e.NewValue;
		}


		private void Poluchatel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (e.NewValue.Length > 0 && e.NewValue.Equals(sz._Platelschik))
			{
				SwapPlatelshikPoluchatel();
				return;
			}
			sz._Poluchatel = e.NewValue;
			sz._PoluchatelRS = "";
			sz._PoluchatelBank = "";

			if (e.NewValue.Length > 0)
				PoluchatelRS.TryFindSingleValue();

			SetRSFilter(sz._Poluchatel, string.Empty);
		}


		private void PoluchatelRS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			sz._PoluchatelRS = e.NewValue;

			if (sz._PoluchatelRS.Length > 0 && sz._Poluchatel.Length == 0)
			{
				V2.Persons.Sklad2 rs = sz.PoluchatelRS;
				if (!rs.Unavailable)
				{
					sz._Poluchatel = rs._Rasporyaditel;
					sz._PoluchatelBank = rs._Hranitel;
				}
			}
			V3CS_RefreshPoluchatelRS();
			RefreshView();
		}

		private void PoluchatelBank_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			sz._PoluchatelRS = "";
			sz._PoluchatelBank = e.NewValue;
			if (e.NewValue.Length > 0)
				PoluchatelRS.TryFindSingleValue();
			RefreshView();
		}

		private void OrderCode_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sz._OrderCode = e.NewValue;
			RefreshView();
		}

		#endregion

		protected override void RenderButtons(System.IO.TextWriter w)
		{
			base.RenderButtons(w);
			if (sz.New)
				w.Write("<input onclick=\"doSrvCmd('SetSTP')\" title=\"Заполнить реквизиты служебной записки для осуществления единого налогового платежа(ЕНП)\" type=\"button\" style=\"height:25px; BACKGROUND: url(/Styles/OutDoc.GIF) buttonface no-repeat left center;\" value=\"Заполнить для ЕНП\"/>");
		}

		protected override void CheckBeforeSave(Hashtable ht)
		{
			sz._Resource1 = Kesco.Lib.Web.DataObjectModel.Env._RusCurrency;
			base.CheckBeforeSave(ht);

		}

		private void PoluchatelOKATO_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			PoluchatelOKTMO.RefreshRequired = true;
		}

		void PoluchatelOKTMO_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			PoluchatelOKATO.RefreshRequired = true;
		}

		private void PayerStatus_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
		}

		protected void NaznacheniePlatezhaChanged(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			DocDescription.SetFocus();
		}
	}
}
