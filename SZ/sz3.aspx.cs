using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Text;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.Entities;
using sz;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace docs.SZ
{
	public partial class sz3 :SZPage
	{
		protected V2.Docs.SZ.SZ3_ sz;

		protected V3.Person PoluchatelName;

		protected System.Web.UI.HtmlControls.HtmlGenericControl DokumentyOsnovaniya;		

		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc=_sz=sz=new V2.Docs.SZ.SZ3_(EntityID.ToString());
		}

		protected override void V3_Init()
        {
            Page.CodePage = 65001;

			Dogovor.AdvIcons=true;

			_DataPlatezha=DataPlatezha;
			_Platelschik=Platelschik;

			PoluchatelName = new V3.Person();
			_PoluchatelName=PoluchatelName;
			_PoluchatelRS=PoluchatelRS;
			_PoluchatelBankRS=PoluchatelBankRS;
			_PoluchatelBankName = PoluchatelBankName;

			_Dogovor=Dogovor;
			_NewDokumentOsnovanie=NewDokumentOsnovanie;
			_PasportSdelki=PasportSdelki;

			_NaznacheniePlatezha=NaznacheniePlatezha;

            _OrderCode = OrderCode;

            base.V3_Init();

			sz = (V2.Docs.SZ.SZ3_)_sz;

			Summa.Binder = new V3.Binder(sz ,"_Summa");
			Summa.V3MinScale = sz.SummaField.DecimalScale;
			Summa.V3EV_Changed +=new ChangedEventHandler(Summa_V3EV_Changed);
            Summa.PreRender += new EventHandler(Summa_PreRender);

			Valyuta.Binder = new V3.Binder(sz,"_Valyuta");
			Valyuta.V3EV_Changed += new ChangedEventHandler(Valyuta_V3EV_Changed);
			if(!postRequest) sz.ValyutaField.FillItems(Valyuta.Items);

			ValyutaPlatezha.Binder = new V3.Binder(sz,"_ValyutaPlatezha");
			ValyutaPlatezha.V3EV_Changed+=new V3.ChangedEventHandler(ValyutaPlatezha_V3EV_Changed);
			if(!postRequest) sz.ValyutaPlatezhaField.FillItems(ValyutaPlatezha.Items);

			Platelschik.V3EV_Changed+=new V3.ChangedEventHandler(Platelschik_V3EV_Changed);
			Platelschik.PreRender+=new EventHandler(Platelschik_PreRender);
			Platelschik.NextControl=PoluchatelName;

			PoluchatelName.V3EV_Changed+=new V3.ChangedEventHandler(Poluchatel_V3EV_Changed);
			PoluchatelName.PreRender+=new EventHandler(Poluchatel_PreRender);
			PoluchatelName.Page = this;
			v3Controls.Add(PoluchatelName.ID, PoluchatelName);
			PoluchatelName.NextControl=PoluchatelBankName;
			PoluchatelAddress.Master=PoluchatelName;

			#region Плательщик и получатель за

			PlatelschikFor.Binder = new Binder(sz, "_PlatelschikFor");
			PlatelschikFor.PreRender +=new EventHandler(PlatelschikFor_PreRender);
			PlatelschikForFlag.V3EV_Changed +=new ChangedEventHandler(PlatelschikForFlag_V3EV_Changed);
			PlatelschikForFlag.NextControl = PoluchatelName;

			PoluchatelFor.Binder = new Binder(sz, "_PoluchatelFor");
			PoluchatelFor.PreRender +=new EventHandler(PoluchatelFor_PreRender);
			PoluchatelForFlag.V3EV_Changed +=new ChangedEventHandler(PoluchatelForFlag_V3EV_Changed);
			PoluchatelForFlag.NextControl = PoluchatelRS;

			if (!postRequest)
			{
				Init_PersonFor();
				if (sz._PlatelschikFor.Length > 0) PlatelschikForFlag.Value ="1";
				if (sz._PoluchatelFor.Length > 0) PoluchatelForFlag.Value ="1";
			}
			#endregion

			PoluchatelRS.DataSource.Resource.Clear();
			PoluchatelRS.DataSource.Resource.Enabled = false;
			PoluchatelRS.V3EV_Changed+=new V3.ChangedEventHandler(PoluchatelRS_V3EV_Changed);
			PoluchatelRS.PreRender+=new EventHandler(PoluchatelRS_PreRender);
			PoluchatelRS.NextControl=KorBankName;
            PoluchatelRS.DataSource.Date = _DataPlatezha.ValueDateTime;
            //PoluchatelRS.DataSource.TypePerson = sz.Poluchatel._Type;
			PoluchatelBankFilial.Master=PoluchatelRS;

			Budget.V3EV_Changed += new ChangedEventHandler(Budget_V3EV_Changed);
			Budget.Binder = new Binder(this, "BudgetStavka");
			if (sz.BudgetPositions.Count > 0)
				Budget.Value = ((V2.Docs.SZ.BudgetPosition)sz.BudgetPositions[0])._Budget;
			Budget.PreRender += new EventHandler(Budget_PreRender);

			PoluchatelBankName.V3EV_Changed+=new V3.ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankName.PreRender+=new EventHandler(PoluchatelBank_PreRender);

			PoluchatelBankSWIFT.Binder = new V3.Binder(sz,"_PoluchatelBank");
			PoluchatelBankSWIFT.DataSource.Type.Value=V2.Persons.PersonTypes.Bank;
			PoluchatelBankSWIFT.DataSource.Type.Enabled = PoluchatelBankSWIFT.DataSource.Type.Fixed = true;
			PoluchatelBankSWIFT.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelBankSWIFT.V3EV_Changed+=new V3.ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankSWIFT.Master=PoluchatelBankName;
			PoluchatelBankAddress.Master=PoluchatelBankName;

			PoluchatelBankName.NextControl=PoluchatelBankSWIFT.NextControl=PoluchatelRS;

			PoluchatelBankRS.Binder = new V3.Binder(sz,"_PoluchatelBankRS");
			
            PoluchatelBankRS.DataSource.StoreActual.Value = (_sz.DataPlatezha == DateTime.MinValue ? DateTime.Today : _sz.DataPlatezha);
            PoluchatelBankRS.DataSource.StoreActual.Enabled = PoluchatelBankRS.DataSource.StoreActual.Fixed = true;

			PoluchatelBankRS.DataSource.NoName.Enabled = PoluchatelBankRS.DataSource.NoName.Fixed = true;
			PoluchatelBankRS.DataSource.NoName.Inverse = true;
			PoluchatelBankRS.DataSource.Resource.Fixed=true;
			PoluchatelBankRS.DataSource.Hranitel.Fixed=true;
			PoluchatelBankRS.DataSource.Rasporyaditel.Fixed=true;
			PoluchatelBankRS.V3EV_BeforeSearch+=new EventHandler(PoluchatelBankRS_V3EV_BeforeSearch);
			PoluchatelBankRS.V3EV_Changed+=new V3.ChangedEventHandler(PoluchatelBankRS_V3EV_Changed);
			PoluchatelBankRS.PreRender+=new EventHandler(PoluchatelBankRS_PreRender);
			PoluchatelBankRS.NextControl=Dogovor;
			KorBankFilial.Master = PoluchatelBankRS;

			KorBankName.Binder = new V3.Binder(sz,"_KorBank");
			KorBankName.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			KorBankName.DataSource.Type.Enabled = KorBankName.DataSource.Type.Fixed = true;
			KorBankName.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			KorBankName.V3EV_Changed+=new V3.ChangedEventHandler(KorBank_V3EV_Changed);
			KorBankName.PreRender+=new EventHandler(KorBank_PreRender);

			KorBankSWIFT.Binder = new V3.Binder(sz,"_KorBank");
			KorBankSWIFT.DataSource.Type.Value=V2.Persons.PersonTypes.Bank;
			KorBankSWIFT.DataSource.Type.Enabled = KorBankSWIFT.DataSource.Type.Fixed=true;
			KorBankSWIFT.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			KorBankSWIFT.V3EV_Changed+=new V3.ChangedEventHandler(KorBank_V3EV_Changed);
			KorBankSWIFT.Master=KorBankName;
			KorBankAddress.Master=KorBankName;
			KorBankName.NextControl=KorBankSWIFT.NextControl=PoluchatelBankRS;

			Dogovor.Binder = new V3.Binder(sz,"_Dogovor");
			Dogovor.V3EV_Changed += new ChangedEventHandler(Dogovor_V3EV_Changed);
            Dogovor.PreRender += new EventHandler(Dogovor_PreRender); 
			Dogovor.NextControl = NewDokumentOsnovanie;

            OrderCode.Binder = new Binder(sz, "_OrderCode");
            OrderCode.V3EV_Changed += new ChangedEventHandler(OrderCode_V3EV_Changed);

            PasportSdelki.Binder = new V3.Binder(sz,"_PasportSdelki");
			PasportSdelki.V3EV_BeforeSearch += new EventHandler(PasportSdelki_V3EV_BeforeSearch);
			PasportSdelki.V3EV_Changed += new V3.ChangedEventHandler(PasportSdelki_V3EV_Changed);
			PasportSdelki.NextControl = NaznacheniePlatezha;
		    NaznacheniePlatezha.NextControl = DocDescription;

			PlatelschikFor.ReadOnly = PoluchatelFor.ReadOnly = true;
			DataPlatezha.ReadOnly =
				Summa.ReadOnly =
				Valyuta.ReadOnly =
				ValyutaPlatezha.ReadOnly =

				Platelschik.ReadOnly =
				Budget.ReadOnly =
				PoluchatelName.ReadOnly =
				PoluchatelRS.ReadOnly =
				PoluchatelBankName.ReadOnly =
				PoluchatelBankSWIFT.ReadOnly =
				PoluchatelBankRS.ReadOnly =
				KorBankName.ReadOnly =
				KorBankSWIFT.ReadOnly =
 
                OrderCode.ReadOnly =

                Dogovor.ReadOnly =
				NewDokumentOsnovanie.ReadOnly =
				PasportSdelki.ReadOnly =

				NaznacheniePlatezha.ReadOnly =

				PlatelschikForFlag.ReadOnly = 
				PoluchatelForFlag.ReadOnly = !DocEditable;

			Budget.V3EV_BeforeSearch+=new System.EventHandler(BLine_V3EV_BeforeSearch);


			Summa.Validator =  new V3.RequiredValidator();
			Valyuta.Validator = new V3.RequiredValidator();
			ValyutaPlatezha.Validator = new V3.RequiredValidator();

			Platelschik.Validator =  new V3.RequiredValidator();

			PoluchatelBankSWIFT.Validator = new V3.RequiredValidator(PoluchatelRS);

			//			PoluchatelBankRS.Validator =
			//				KorBankName.Validator =
			//				KorBankSWIFT.Validator =new V3.RequiredValidator(PoluchatelBankRS);

			if (!postRequest)
				if (!IsInDocView || doc.New) DataPlatezha.SetFocus();

            _NaznacheniePlatezha.PreRender += new EventHandler(_NaznacheniePlatezha_PreRender); 

			V3CS_RefreshBudgetData();
		}

        void Summa_PreRender(object sender, EventArgs e)
        {
            if (sz._Summa.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa) <= 0)
                Summa.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentSumShouldBeMoreZero", string.Empty)); 
        }

        void _NaznacheniePlatezha_PreRender(object sender, EventArgs e)
        {
            if (Regex.IsMatch(sz._NaznacheniePlatezha, "[а-я]", RegexOptions.IgnoreCase))
               _NaznacheniePlatezha.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PurposeShouldBeFillediInEnglish", string.Empty));

        }

        void Dogovor_PreRender(object sender, EventArgs e)
        {
            //проверяем необходимые документы, если не сам себе
            if (sz._Platelschik.Length > 0 && sz._Poluchatel.Length > 0 && !sz._Platelschik.Equals(sz._Poluchatel))
            {
                if (sz._Dogovor.Length == 0 && sz._DokumentyOsnovaniya.Length == 0)
                    Dogovor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NecessarySpecifyDocumentBasis", string.Empty));
            }
        }

		private void BLine_V3EV_BeforeSearch(object sender, System.EventArgs e)
		{
			Budget.DataSource.Root.Clear();
			if (sz._Dogovor.Length != 0 && sz.Dogovor._BudgetLine.Length != 0)
				Budget.DataSource.Root.Add(int.Parse(sz.Dogovor._BudgetLine));
			Budget.DataSource.Root.Enabled=Budget.DataSource.Root.Fixed=(Budget.DataSource.Root.Count>0);
		}

		#region RefreshView
		protected override void RefreshView()
		{
			base.RefreshView ();
			RefreshPlatelshikLook();
			RefreshPoluchatelLook();
			RefreshPoluchatelRSLook();
			RefreshPoluchatelBankLook();
			RefreshPoluchatelBankRSLook();
			RefreshKorBankLook();


		}
		protected void RefreshPlatelshikLook()
		{
			Platelschik.RefreshRequired=true;
		}
		protected void RefreshPoluchatelLook()
		{
			PoluchatelName.RefreshRequired=
				PoluchatelAddress.RefreshRequired=true;
		}
		protected void RefreshPoluchatelRSLook()
		{
			PoluchatelRS.RefreshRequired=true;
		}
		protected void RefreshPoluchatelBankLook()
		{
			PoluchatelBankName.RefreshRequired=
				PoluchatelBankSWIFT.RefreshRequired=
				PoluchatelBankAddress.RefreshRequired=true;
		}

		protected void RefreshPoluchatelBankRSLook()
		{
			PoluchatelBankRS.RefreshRequired=true;
		}
		protected void RefreshKorBankLook()
		{
			KorBankSWIFT.RefreshRequired=
				KorBankName.RefreshRequired=
				KorBankAddress.RefreshRequired=true;
		}

		#endregion

		#region PreRender

		private void Platelschik_PreRender(object sender, EventArgs e)
		{
			if(sz._Platelschik.Length==0)
			{
				Platelschik.ValueText="";
				return;
			}

			V2.Person p = sz.Platelschik;
			if(p.Unavailable)
			{
				Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				Platelschik.ValueText="#"+p._ID;
				return;
			}

			if(!p.Checked)
				Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(Platelschik, sz._Platelschik, sz._DataPlatezha);

			V2.Person.Card crd=p.GetCard(sz.DataPlatezha);

			if(crd!=null&&crd.NameLat.Length==0)
			{
				Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameLat", string.Empty));
				if (crd.NameRus.Length==0)
					Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));
			}
			
			if (sz._Dogovor.Length > 0  && !sz.Dogovor.DataUnavailable)
			{
				if (sz.Dogovor._Person1.Length > 0 && sz.Dogovor._Person2.Length > 0 &&
					!sz._Platelschik.Equals(sz.Dogovor._Person1) && !sz._Platelschik.Equals(sz.Dogovor._Person2)) 
					Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "SmthIsNotMatchDogovor", string.Empty));
			}
			
			if (crd!=null&&crd.NameLat.Length>0)
				Platelschik.ValueText = crd.NameLat;
			else if (crd!=null&&crd.NameRus.Length>0)
				Platelschik.ValueText = crd.NameRus;
			else Platelschik.ValueText = p._Name;

            if (!p.HasBProject)
            {
                Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNotHasBProject", string.Empty));
            }
		}

		private void Poluchatel_PreRender(object sender, EventArgs e)
		{
			if(sz._Poluchatel.Length==0)
			{
				PoluchatelAddress.Value=
					PoluchatelName.ValueText="";
				return;
			}

			V2.Person p = sz.Poluchatel;
			if(p.Unavailable)
			{
				PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelName.ValueText="#"+p._ID;
				PoluchatelAddress.Value="";
				return;
			}

			if(!p.Checked)
				PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(PoluchatelName, sz._Poluchatel, sz._DataPlatezha);

			V2.Person.Card crd=p.GetCard(sz.DataPlatezha);

			if(crd!=null&&crd.NameLat.Length==0)
			{
				PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameLat", string.Empty));
				if(crd.NameRus.Length==0)
					PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));
			}

			if(p._Type.Equals("1")) //проверка адреса для физ лица не обязательна
				if(crd!=null&&crd._AddressLat.Length==0)
				{
					PoluchatelAddress.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotAddressLat", string.Empty));
					if (crd._Address.Length==0)
						PoluchatelAddress.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotAddressRus", string.Empty));
				}

			
			if (sz._Dogovor.Length > 0  && !sz.Dogovor.DataUnavailable)
			{
				if (sz.Dogovor._Person1.Length > 0 && sz.Dogovor._Person2.Length > 0 &&
					!sz._Poluchatel.Equals(sz.Dogovor._Person1) && !sz._Poluchatel.Equals(sz.Dogovor._Person2)) 
					PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "SmthIsNotMatchDogovor", string.Empty));
			}


			if(crd!=null&&crd.NameLat.Length>0)
				PoluchatelName.ValueText = crd.NameLat;
			else if (crd!=null&&crd.NameRus.Length>0)
				PoluchatelName.ValueText = crd.NameRus;
			else PoluchatelName.ValueText = p._Name;

            if (crd != null && crd._AddressLat.Length > 0)
                PoluchatelAddress.Value = crd._AddressLat;
            else if (crd!=null&&crd._Address.Length>0)
				PoluchatelAddress.Value = crd._Address;
			else PoluchatelAddress.Value="";
		}

		private void PoluchatelRS_PreRender(object sender, EventArgs e)
		{
            if (sz._PoluchatelRS.Length == 0)
			{
				PoluchatelRS.ValueText="";
				PoluchatelBankFilial.Value="";
				return;
			}

			V2.Persons.Sklad2 rs = sz.PoluchatelRS;
			if(rs.Unavailable)
			{
				PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSIsNotAvailable", string.Empty));

				PoluchatelRS.ValueText="#"+rs._ID;
				PoluchatelBankFilial.Value="";
				return;
			}

            if (!rs.IsActual(sz.DataPlatezha == DateTime.MinValue ? DateTime.Today : sz.DataPlatezha))
				PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NotValid", string.Empty));
			if(!rs._Resource.Equals(sz._ValyutaPlatezha))
				PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSCurrencyIsNotMatchPaymentCurrency", string.Empty));
			if(!rs._Rasporyaditel.Equals(sz._Poluchatel))
				PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "AddresseeNotAccountManager", string.Empty));
			
			string _pril = sz._Prilozhenie;
			if (_pril.Length > 0)
			{
				if (!sz.Prilozhenie.DataUnavailable)
				{
					if ((sz.Prilozhenie._Sklad1.Length > 0 && sz._Poluchatel.Equals(sz.Prilozhenie._Person1)&&!sz.Prilozhenie._Sklad1.Equals(rs._ID) ) ||
						(sz.Prilozhenie._Sklad2.Length > 0 && sz._Poluchatel.Equals(sz.Prilozhenie._Person2)&&!sz.Prilozhenie._Sklad2.Equals(rs._ID) ))
						PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "SmthIsNotMatchPrilozhenie", string.Empty));
				}
			}
			else
			{
				if (sz._Dogovor.Length > 0 && !sz.Dogovor.DataUnavailable)
				{
					if ((sz.Dogovor._Sklad1.Length > 0 && sz._Poluchatel.Equals(sz.Dogovor._Person1)&&!sz.Dogovor._Sklad1.Equals(rs._ID) ) ||
						(sz.Dogovor._Sklad2.Length > 0 && sz._Poluchatel.Equals(sz.Dogovor._Person2)&&!sz.Dogovor._Sklad2.Equals(rs._ID) ))
						PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "SmthIsNotMatchDogovor", string.Empty));
				}
			}
		
			PoluchatelRS.ValueText= NameOfAccount(rs);	// IBAN/счет
			if(rs._Filial.Length>0)
				PoluchatelBankFilial.Value=rs._Filial+"<br>";
			else
				PoluchatelBankFilial.Value="";
		}

		private void PoluchatelBank_PreRender(object sender, EventArgs e)
		{
			if (sz._PoluchatelBank.Length==0)
			{
				PoluchatelBankAddress.Value=
					PoluchatelBankSWIFT.ValueText=
					PoluchatelBankName.ValueText="";
				return;
			}

			V2.Person p = sz.PoluchatelBank;
			if(p.Unavailable)
			{
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelBankSWIFT.ValueText="#"+p._ID;
				PoluchatelBankName.ValueText="#"+p._ID;
				PoluchatelBankAddress.Value="";
				return;
			}

			if(!p.Checked)
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(PoluchatelBankName, sz._PoluchatelBank, sz._DataPlatezha);

			V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

            if (crd == null)
                PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNoCard", string.Empty));

			if(crd!=null&&crd.NameLat.Length==0)
			{
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameLat", string.Empty));
				if(crd.NameRus.Length==0)
					PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));
			}
			if(p._Swift.Length==0)
				PoluchatelBankSWIFT.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotSwift", string.Empty));
			if(crd!=null&&crd._AddressLat.Length==0)
			{
				PoluchatelBankAddress.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotAddressLat", string.Empty));
				if(crd._Address.Length==0)
					PoluchatelBankAddress.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotAddressRus", string.Empty));
			}

			if(p._Swift.Length>0)
				PoluchatelBankSWIFT.ValueText = p._Swift;
			else
				PoluchatelBankSWIFT.ValueText = PoluchatelBankSWIFT.ReadOnly||IsPrintVersion?"":ResourceAccessor.GetResourceString("NTF", "Person_Swift", string.Empty);

			if(crd!=null&&crd.NameLat.Length>0)
				PoluchatelBankName.ValueText = crd.NameLat;
			else if (crd!=null&&crd.NameRus.Length>0)
				PoluchatelBankName.ValueText = crd.NameRus;
			else
				PoluchatelBankName.ValueText = p._Name;

			if(crd!=null&&crd._AddressLat.Length>0)
				PoluchatelBankAddress.Value = crd._AddressLat;
			else if (crd!=null&&crd._Address.Length>0)
				PoluchatelBankAddress.Value = crd._Address;
			else
				PoluchatelBankAddress.Value="";


		}
		private void PoluchatelBankRS_PreRender(object sender, EventArgs e)
		{
			if(sz._PoluchatelBankRS.Length==0)
			{
				PoluchatelBankRS.ValueText="";

				KorBankFilial.Value="";
				return;
			}

			V2.Persons.Sklad2 rs = sz.PoluchatelBankRS;
			if(rs.Unavailable)
			{
				PoluchatelBankRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSIsNotAvailable", string.Empty));

				PoluchatelBankRS.ValueText="#"+rs._ID;
				KorBankFilial.Value="";
				return;
			}

            if (!rs.IsActual(sz.DataPlatezha == DateTime.MinValue ? DateTime.Today : sz.DataPlatezha))
                PoluchatelBankRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NotValid", string.Empty));
			//на валюту не проверяем
			if (!rs._Rasporyaditel.Equals(sz._PoluchatelBank))
				PoluchatelBankRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "AddresseeBankNotAccountManager", string.Empty));

			PoluchatelBankRS.ValueText=NameOfAccount(rs); //IBAN/счет
			if(rs._Filial.Length>0)
				KorBankFilial.Value=rs._Filial+"<br>";
			else
				KorBankFilial.Value="";

		}

		private void KorBank_PreRender(object sender, EventArgs e)
		{

			if(sz._KorBank.Length==0)
			{
				KorBankName.ValueText=
					KorBankSWIFT.ValueText=
					KorBankAddress.Value="";

				return;
			}

			V2.Person p = sz.KorBank;
			if(p.Unavailable)
			{
				KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				KorBankSWIFT.ValueText="#"+p._ID;
				KorBankName.ValueText="#"+p._ID;
				KorBankAddress.Value="";
				return;
			}

			if(!p.Checked)
				KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(KorBankName, sz._KorBank, sz._DataPlatezha);

			V2.Person.Card crd=p.GetCard(sz.DataPlatezha);

            if (crd == null)
                KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNoCard", string.Empty));

			if(crd!=null&&crd.NameLat.Length==0)
			{
				KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameLat", string.Empty));
				if(crd.NameRus.Length==0)
					KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));
			}
			if(p._Swift.Length==0)
				KorBankSWIFT.Ntf.Add(ESG_Person_Swift);
			if(crd!=null&&crd._AddressLat.Length==0)
			{
				KorBankAddress.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotAddressLat", string.Empty));
				if(crd._Address.Length==0)
					KorBankAddress.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotAddressRus", string.Empty));
			}


			if(p._Swift.Length>0)
				KorBankSWIFT.ValueText = p._Swift;
			else
				KorBankSWIFT.ValueText = KorBankSWIFT.ReadOnly||IsPrintVersion?"":ResourceAccessor.GetResourceString("NTF", "Person_Swift", string.Empty);

			if(crd!=null&&crd.NameLat.Length>0)
				KorBankName.ValueText = crd.NameLat;
			else if (crd!=null&&crd.NameRus.Length>0)
				KorBankName.ValueText = crd.NameRus;
			else
				KorBankName.ValueText = p._Name;

			if (crd!=null&&crd._AddressLat.Length>0)
				KorBankAddress.Value = crd._AddressLat;
			else if (crd!=null&&crd._Address.Length>0)
				KorBankAddress.Value = crd._Address;
			else
				KorBankAddress.Value="";


		}


		protected override void PasportSdelki_PreRender(object sender, EventArgs e)
		{
			base.PasportSdelki_PreRender(sender, e);

			if (sz._PasportSdelki.Length == 0 && CheckRequiredPasportSdelki(false))
				PasportSdelki.Ntf.Add(sz_ps_required);
		}


		#endregion

		#region Handlers

		protected override void DataPlatezha_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			base.DataPlatezha_V3EV_Changed( sender, e );
			KorBankName.RefreshRequired = PlatelschikFor.RefreshRequired = PoluchatelFor.RefreshRequired = true;

			V3CS_RefreshOsnovaniya();
			PasportSdelki.RefreshRequired =true;

            if (sz.PoluchatelBank == null) return;
            V2.Person p = sz.PoluchatelBank;
            V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

            if (crd == null)
            {
                sz._PoluchatelRS = sz._PoluchatelBank = "";
                PoluchatelBankName.Ntf.Clear();
                RefreshView();
            }
		}

		private void ValyutaPlatezha_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length>0)
				if (sz._PoluchatelRS.Length==0) PoluchatelRS.TryFindSingleValue();
				else if (!sz.PoluchatelRS._Resource.Equals(e.NewValue))
				{
					sz._PoluchatelRS="";
					PoluchatelRS.TryFindSingleValue();
				}

		}

		protected void Budget_PreRender(object sender, EventArgs e)
		{
			if (_sz._BudgetPositions.Length == 0)
				Budget.BackColor = V3.KescoControl.EmergencyColor;

            if (IsBudgetEmpty)
                Budget.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "SpecifyPositionsOfClausesTheBudget", string.Empty));

            if (_sz._BudgetPositions.Length > 0)
            {
                decimal budgetPosDiffirances = CheckBudgetTotal();
                if (budgetPosDiffirances != 0)
                {
                    string msg = string.Format(@"Сумма платежа {0} общей суммы позиций статей бюджета на {1} {2}",
                            (budgetPosDiffirances < 0 ? "больше" : "меньше"),
                            Math.Abs(budgetPosDiffirances),
                            (_sz.Valyuta != null ? _sz.Valyuta.CurrencySymbol : string.Empty));

                    Budget.Ntf.Add(msg);
                }
            }
		}

		private void Budget_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{

			if(_sz.Summa == 0)
			{
				JS.Write("alert('Необходимо указать сумму');");
				budgetStavka = e.OldValue;
				return;
			}
			else
			{

				if (e.NewValue.Length == 0 && sz.BudgetPositions.Count == 1)
				{
					Budget.Value = "";
					sz.DeleteBudgetPosition((BudgetPosition)sz.BudgetPositions[0], null);
				}
				UpdateBudgetTable();
			}
		}

		private void Platelschik_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			
			ClearInfo_Platelschik();
			
			if (sz._Platelschik.Equals(sz._Poluchatel))
			{
				SwapPlatelshikPoluchatel();
				return;
			}

			bool fl=false;
			if (sz._Dogovor.Length > 0)
			{
				fl = (sz.Dogovor.GetPersonIndex(sz._Platelschik) == -1);
				if (!fl && sz._PlatelschikFor.Length > 0 && !sz._PlatelschikFor.Equals(sz._Platelschik)) fl = (sz.Dogovor.GetPersonIndex(sz._PlatelschikFor) == -1);
				if (!fl) sz._Dogovor = "";
			}

		
			Dogovor.RefreshRequired=true;
			NewDokumentOsnovanie.RefreshRequired=true;
			PasportSdelki.RefreshRequired=true;
			V3CS_RefreshOsnovaniya(); 
		}


		private void Poluchatel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			ClearInfo_Poluchatel();

			if (sz._Poluchatel.Equals(sz._Platelschik))
			{
			
				SwapPlatelshikPoluchatel();
				return;
			}
			
			sz._PoluchatelRS="";
			sz._PoluchatelBank="";
			sz._PoluchatelBankRS="";
			sz._KorBank="";

			bool fl=false;
			if (sz._Dogovor.Length > 0)
			{
				fl = (sz.Dogovor.GetPersonIndex(sz._Poluchatel) == -1);
				if (!fl && sz._PoluchatelFor.Length > 0 && !sz._PoluchatelFor.Equals(sz._Poluchatel)) fl = (sz.Dogovor.GetPersonIndex(sz._PoluchatelFor) == -1);
				if (!fl) sz._Dogovor = "";
			}

			
			if(e.NewValue.Length>0)
			{
				PoluchatelRS.TryFindSingleValue();
				PoluchatelBankRS.TryFindSingleValue();
			}

			Dogovor.RefreshRequired=true;
			NewDokumentOsnovanie.RefreshRequired=true;
			PasportSdelki.RefreshRequired=true;
			SetRSFilter(sz._Poluchatel, sz._Dogovor);
			V3CS_RefreshOsnovaniya();
		}

		private void Dogovor_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			V3CS_RefreshBudgetData();
			SetRSFilter(sz._Poluchatel, sz._Dogovor);
			CalculateNaznacheniePlatezha();
			PasportSdelki.RefreshRequired =true;
		}


		protected override void PoluchatelRS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			base.PoluchatelRS_V3EV_BeforeSearch(sender, e);

			if(PoluchatelRS.DataSource.Resource.Enabled=(sz._ValyutaPlatezha.Length>0))
				PoluchatelRS.DataSource.Resource.Set(int.Parse(sz._ValyutaPlatezha));
		}

		private void PoluchatelRS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sz._PoluchatelRS=e.NewValue;

			if (sz._PoluchatelRS.Length > 0 && sz._Poluchatel.Length == 0)
			{
				V2.Persons.Sklad2 rs = sz.PoluchatelRS;
				if(!rs.Unavailable)
				{
					sz._Poluchatel=rs._Rasporyaditel;
					sz._PoluchatelBank=rs._Hranitel;
					PoluchatelBankRS.TryFindSingleValue();
				}
			}
			V3CS_RefreshPoluchatelRS();
			RefreshView();
		}


		private void PoluchatelBank_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			sz._PoluchatelRS="";
			sz._PoluchatelBankRS="";
			sz._KorBank="";
			sz._PoluchatelBank=e.NewValue;
			if(e.NewValue.Length>0)
			{
				PoluchatelRS.TryFindSingleValue();
				PoluchatelBankRS.TryFindSingleValue();
			}
			RefreshView();
		}


		private void PoluchatelBankRS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if(PoluchatelBankRS.DataSource.Rasporyaditel.Enabled=(sz._PoluchatelBank.Length>0))
				PoluchatelBankRS.DataSource.Rasporyaditel.Set(int.Parse(sz._PoluchatelBank));
			if(PoluchatelBankRS.DataSource.Hranitel.Enabled=(sz._KorBank.Length>0))
				PoluchatelBankRS.DataSource.Hranitel.Set(int.Parse(sz._KorBank));
		}
		private void PoluchatelBankRS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			sz._PoluchatelBankRS=e.NewValue;

			if (sz._PoluchatelRS.Length > 0 && sz._Poluchatel.Length == 0)
			{
				V2.Persons.Sklad2 rs = sz.PoluchatelBankRS;
				if(!rs.Unavailable)
				{
					sz._PoluchatelBank=rs._Rasporyaditel;
					sz._KorBank=rs._Hranitel;
				}
			}
			V3CS_RefreshPoluchatelRS();
		}

        private void OrderCode_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
        {
            if (e.OldValue.Equals(e.NewValue))
                return;

            sz._OrderCode = e.NewValue;
            if (e.NewValue.Length > 0)
                OrderCode.TryFindSingleValue();
            RefreshView();
        }

        private void KorBank_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			sz._PoluchatelBankRS="";
			sz._KorBank=e.NewValue;
			if(e.NewValue.Length>0) PoluchatelBankRS.TryFindSingleValue();
		}


		private void PasportSdelki_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//PasportSdelki.ValueText="";
			//doc.RemoveAllBaseDocs(sz.PasportSdelkiField._ID);
			//if (PasportSdelki.Value.Length>0) doc.AddBaseDoc(PasportSdelki.Value,sz.PasportSdelkiField._ID);
		}


		private void PasportSdelki_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			PasportSdelki.DataSource.Person.Clear();
			//PasportSdelki.DataSource.Person.MatchAnyItem=true;
			if(_sz._Platelschik.Length>0) PasportSdelki.DataSource.Person.Add(int.Parse(_sz._Platelschik));
			if(_sz._Poluchatel.Length>0) PasportSdelki.DataSource.Person.Add(int.Parse(_sz._Poluchatel));
			PasportSdelki.DataSource.Person.Enabled=(PasportSdelki.DataSource.Person.Count>0);
		}


		#endregion

		protected override void RenderButtons(System.IO.TextWriter w)
		{
			Kesco.Lib.Web.DocTypes.DocType type = new Kesco.Lib.Web.DocTypes.DocType("2259");

			if(!IsPrintVersion&&doc.Finished)
//				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
//				if(p.CheckRole("74",doc._Person1))
				{
					w.Write("<br><a href=\"");
					w.Write(type._Url+"?docid="+entityID);
					w.Write(string.Format("\" class=\"lnkbtn\" target=\"_blank\">{0}</a> ", ResourceAccessor.GetResourceString("label", "CreateSWIFT", Request.Url.AbsolutePath)));
				}
		}

		protected override void CheckBeforeSave(Hashtable ht)
		{
			base.CheckBeforeSave(ht);	//обязательно
			BeforeSave_PersonFor();
		}

	
		
		private void Summa_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.NewValue.Length > 0 && decimal.Parse(e.NewValue.Replace(".", ",")) < 0)
				Summa.Value = e.OldValue;

			Dogovor.RefreshRequired	= true;
			V3CS_RefreshBudgetPositions();
			V3CS_RefreshOsnovaniyaSumCheckRes();
			CalculateNaznacheniePlatezha();
			PasportSdelki.RefreshRequired =true;
		}

		private void Valyuta_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			V3CS_RefreshOsnovaniyaSumCheckRes();
			PasportSdelki.RefreshRequired =true;
		}

		
		//------------------------------------------------------------------------------
		
		private void PlatelschikForFlag_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			SetInfo_PlatelschikFor();
			Platelschik.SetFocus();
			Platelschik.RefreshRequired = PlatelschikFor.RefreshRequired = Dogovor.RefreshRequired = true; 
		}

		private void PoluchatelForFlag_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			SetInfo_PoluchatelFor();
			
			PoluchatelName.SetFocus();
			PoluchatelName.RefreshRequired = PoluchatelAddress.RefreshRequired =
				PoluchatelBankSWIFT.RefreshRequired = PoluchatelBankFilial.RefreshRequired =
				PoluchatelBankName.RefreshRequired =
				PoluchatelRS.RefreshRequired = true;
				
			PoluchatelFor.RefreshRequired = Dogovor.RefreshRequired =true; 
			
		}

		private void SetInfo_PlatelschikFor()
		{
			if (PlatelschikForFlag.Value.Equals("1")) 
			{
				if (sz._Platelschik.Length == 0) return;

				sz._PlatelschikFor = sz._Platelschik;
				sz._Platelschik = "";
			}
			else
			{
				if (sz._PlatelschikFor.Length == 0) return;
				sz._Platelschik = sz._PlatelschikFor;
				sz._PlatelschikFor = "";
			}
			
			if (sz._Dogovor.Length > 0 && sz._PlatelschikFor.Length == 0) SetInfo_ByDogovor(sz._Dogovor);
		}

		private void SetInfo_PoluchatelFor()
		{
			if (PoluchatelForFlag.Value.Equals("1")) 
			{
				if (sz._Poluchatel.Length == 0) return;

				sz._PoluchatelFor = sz._Poluchatel;
				sz._Poluchatel = "";
			}
			else
			{
				if (sz._PoluchatelFor.Length == 0) return;
				sz._Poluchatel = sz._PoluchatelFor;
				sz._PoluchatelFor = "";
			}
			sz._PoluchatelBank = sz._PoluchatelRS = "";

			if (sz._Dogovor.Length > 0 && sz._PoluchatelFor.Length == 0 ) SetInfo_ByDogovor(sz._Dogovor);
		}
		
		private void PlatelschikFor_PreRender(object sender, EventArgs e)
		{
			if (sz._PlatelschikFor.Length == 0)
			{
				PlatelschikFor.ValueText = "";
				return;
			}

			V2.Person p = new V2.Person(sz._PlatelschikFor) ;
			if (p.Unavailable)
			{
				PlatelschikFor.ValueText = "#" + p._ID;
				PlatelschikFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));
			}
			else
			{

				if (!p.Checked) PlatelschikFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

				SetPersonValidAtNtf(PlatelschikFor, sz._PlatelschikFor, sz._DataPlatezha);

				V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

				if (crd != null && crd.NameLat.Length == 0)
					PlatelschikFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NTF_PersonHasNotShortNameLat", string.Empty));

				if (crd != null && crd.NameLat.Length > 0)
					PlatelschikFor.ValueText = crd.NameLat;
				else
					PlatelschikFor.ValueText = p._Name;
			}
		}


		private void PoluchatelFor_PreRender(object sender, EventArgs e)
		{
			if (sz._PoluchatelFor.Length == 0)
			{
				PoluchatelFor.ValueText = "";
				return;
			}

			V2.Person p = new V2.Person(sz._PoluchatelFor) ;
			if (p.Unavailable)
			{
				PoluchatelFor.ValueText = "#" + p._ID;
				PoluchatelFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));
			}
			else
			{
				if (!p.Checked)
					PoluchatelFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

				SetPersonValidAtNtf(PoluchatelFor, sz._PoluchatelFor, sz._DataPlatezha);

				V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

				if (crd != null && crd.NameLat.Length == 0)
					PoluchatelFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NTF_PersonHasNotShortNameLat", string.Empty));

				if (crd != null && crd.NameLat.Length > 0)
					PoluchatelFor.ValueText = crd.NameLat;
				else
					PoluchatelFor.ValueText = p._Name;
			}
		}


		private void ClearInfo_Platelschik()
		{
			if (sz._Platelschik.Length == 0 && sz._PlatelschikFor.Length > 0)
			{
				sz._Platelschik = sz._PlatelschikFor;
				ClearInfo_PlatelschikFor();
				Refresh_Platelschik();
			}
			else if (sz._Platelschik.Length > 0 && sz._Platelschik.Equals(sz._PlatelschikFor))
			{
				ClearInfo_PlatelschikFor();
				Refresh_Platelschik();
			}
		}

		private void ClearInfo_PlatelschikFor()
		{
			sz._PlatelschikFor = "";
			PlatelschikForFlag.Value = "0";
		}
		
		private void Refresh_Platelschik()
		{
			PlatelschikForFlag.RefreshRequired = true;
			PlatelschikFor.RefreshRequired = true;
			Platelschik.RefreshRequired = true;
		}
		
	
		
		private void ClearInfo_Poluchatel()
		{
			if (sz._Poluchatel.Length == 0 && sz._PoluchatelFor.Length > 0)
			{
				sz._Poluchatel = sz._PoluchatelFor;
				ClearInfo_PoluchatelFor();
				Refresh_Poluchatel();
			}
			else if (sz._Poluchatel.Length > 0 && sz._Poluchatel.Equals(sz._PoluchatelFor))
			{
				ClearInfo_PoluchatelFor();
				Refresh_Poluchatel();
			}

		}

		private void ClearInfo_PoluchatelFor()
		{
			sz._PoluchatelFor = "";
			PoluchatelForFlag.Value = "0";
		}

		private void Refresh_Poluchatel()
		{
			PoluchatelForFlag.RefreshRequired = true;
			PoluchatelFor.RefreshRequired = true;
			PoluchatelName.RefreshRequired = true;
		}



		private void Init_PersonFor()
		{
			if (sz._Platelschik.Equals(sz._PlatelschikFor))  sz._PlatelschikFor = "";
			if (sz._Poluchatel.Equals(sz._PoluchatelFor))  sz._PoluchatelFor = "";

		}

		private void BeforeSave_PersonFor()
		{
			if (sz._PlatelschikFor.Length == 0)   sz._PlatelschikFor = sz._Platelschik;
			if (sz._PoluchatelFor.Length == 0)   sz._PoluchatelFor = sz._Poluchatel;

		}

        protected void NaznacheniePlatezhaChanged(V3.KescoControl sender, V3.ChangedEventArgs e)
        {
            DocDescription.SetFocus();
        }

        protected override void AutoCreateSZByDogovor(Dogovor d, string docId, string fieldId)
        {
            var autoSzInfo = new AutoSZDateInfo(docId, d.ID, fieldId);
            if (autoSzInfo == null) return;
            if (autoSzInfo.Error != null && autoSzInfo.Error.Count != 0)
            {
                string errorList = autoSzInfo.Error.Aggregate("", (current, error) => current + string.Format("{0} \n", error));
                V3CS_Alert(string.Format("{0}", errorList));

                if (string.IsNullOrEmpty(autoSzInfo.Summ))
                    return;
            }

            d.LoadStores();
            sz._Summa = string.IsNullOrEmpty(autoSzInfo.Summ) ? d._Summa.Replace(',', '.') : autoSzInfo.Summ.Replace(',', '.');
            if (autoSzInfo.PayDate < DateTime.Now)
            {
                sz._Date2 = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Now);
            }
            else
            {
                sz._Date2 = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(autoSzInfo.PayDate);
            }

            sz._Valyuta = d._Valyuta;
            sz._ValyutaPlatezha = d._Valyuta; //    ???
            //sz._ConvertType = d._ConvertType; ????
            sz._Poluchatel = d._Person1;
            sz._Platelschik = d._Person2;

            sz._PoluchatelBank = d.Store1.Hranitel.ID.ToString();
            sz._PoluchatelRS = d.Sklad1.ID.ToString();
            sz._Dogovor = d.ID.ToString();

            if (sz.PlatelschikFor != null)
            {
                sz._Description = Regex.Replace(autoSzInfo.Comment, "@Заказчик", sz.PlatelschikFor._Name,
                    RegexOptions.IgnoreCase);
                sz._Description = Regex.Replace(sz._Description, "@Исполнитель", sz.PoluchatelFor._Name,
                    RegexOptions.IgnoreCase);

            }
            else
            {
                sz._Description = Regex.Replace(autoSzInfo.Comment, "@Заказчик", sz.Platelschik._Name,
                 RegexOptions.IgnoreCase);
                sz._Description = Regex.Replace(sz._Description, "@Исполнитель", sz.Poluchatel._Name,
                    RegexOptions.IgnoreCase);
            }

            SZ_.Position pos = null;
            StringCollection col = new StringCollection();

            DataTable NDS = new V3.Dso4Select.StavkaNDS().GetData("", 10);

            int i = 0;
            foreach (Dogovor.Position pos_prev in d.Positions)
            {
                pos = new SZ_.Position(Entity.GetNewID());
                pos.LongLiver = true;
                pos._Doc = sz._ID;
                pos._Nds = pos_prev._RateVAT;
                pos._Order = i.ToString();
                pos._Sum = autoSzInfo.Summ;
                pos._SumNds = (Convert.ToDecimal(NDS.Select(string.Format("КодСтавкиНДС = {0}", pos_prev._RateVAT))[0]["Величина"]) * Convert.ToDecimal(autoSzInfo.Summ)).ToString();
                col.Add(pos._ID);
                i++;
            }
            sz._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
            V3CS_RefreshPositions();
            CalculateNaznacheniePlatezha();
        }

        protected override void AutoCreateSZByPrevSZ(string _sz_prev, Dogovor d, string docId, string fieldID)
        {
            SZ1_ sz_prev = new SZ1_(_sz_prev);
            if (sz_prev.Unavailable || sz_prev.DataUnavailable) ;

            AutoSZDateInfo autoSZInfo = new AutoSZDateInfo(docId, d.ID, fieldID);
            if (autoSZInfo.Error.Count != 0)
            {
                string errorList = "";
                foreach (var error in autoSZInfo.Error)
                {
                    errorList += string.Format("{0} \n", error);
                }
                V3CS_Alert(string.Format("{0}", errorList));

                if (string.IsNullOrEmpty(autoSZInfo.Summ))
                    return;
            }
            sz._Summa = string.IsNullOrEmpty(autoSZInfo.Summ) ? d._Summa.Replace(',', '.') : autoSZInfo.Summ.Replace(',', '.');
            if (autoSZInfo.PayDate < DateTime.Now)
            {
                sz._Date2 = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Now);
            }
            else
            {
                sz._Date2 = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(autoSZInfo.PayDate);
            }
            
            sz._PoluchatelBankRS = sz_prev._PoluchatelBankRS;

            sz._Resource1 = sz_prev._Resource1;
            sz._Resource2 = sz_prev._Resource2;
            //sz._ValyutaPlatezha = sz_prev._ValyutaPlatezha;
            //sz._Valyuta = sz_prev._Valyuta;
            if (!string.IsNullOrEmpty(sz_prev._ConvertType)) sz._ConvertType = sz_prev._ConvertType;
            sz._Platelschik = sz_prev._Platelschik;
            sz._PlatelschikFor = sz_prev._PlatelschikFor;
            sz._Poluchatel = sz_prev._Poluchatel;
            sz._PoluchatelFor = sz_prev._PoluchatelFor;
            sz._PoluchatelBank = sz_prev._PoluchatelBank;
            sz._PoluchatelRS = sz_prev._PoluchatelRS;
            sz._Dogovor = sz_prev._Dogovor;
            sz._PoluchatelBankRS = sz_prev._Sklad2;
            sz._Description = sz_prev._Description;

            

            //Комментарий //Валютная оплата, @месяц, @Год, @Заказчик для @Исполнитель 
            if (autoSZInfo.Comment.Length > 0)
            {
                if (sz.PlatelschikFor != null)
                {
                    sz._Description = Regex.Replace(autoSZInfo.Comment, "@Заказчик", sz.PlatelschikFor._Name,
                        RegexOptions.IgnoreCase);
                    sz._Description = Regex.Replace(sz._Description, "@Исполнитель", sz.PoluchatelFor._Name,
                        RegexOptions.IgnoreCase);

                }
                else
                {
                    sz._Description = Regex.Replace(autoSZInfo.Comment, "@Заказчик", sz.Platelschik._Name,
                        RegexOptions.IgnoreCase);
                    sz._Description = Regex.Replace(sz._Description, "@Исполнитель", sz.Poluchatel._Name,
                        RegexOptions.IgnoreCase);
                }
            }
            SZ_.Position pos = null;
            StringCollection col = new StringCollection();

            foreach (SZ_.Position pos_prev in sz_prev.Positions)
            {
                pos = new SZ_.Position(Entity.GetNewID());
                pos.LongLiver = true;
                pos._Doc = sz._ID;
                pos._Nds = pos_prev._Nds;
                pos._Order = pos_prev._Order;
                pos._Sum = pos_prev._Sum;
                pos._SumNds = pos_prev._SumNds;
                col.Add(pos._ID);
            }
            sz._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
            V3CS_RefreshPositions();
            CalculateNaznacheniePlatezha();

            if (sz._Prilozhenie.Length > 0)
            {
                sz._DokumentyOsnovaniya = sz_prev._Prilozhenie;
            }
        }
	}
}

