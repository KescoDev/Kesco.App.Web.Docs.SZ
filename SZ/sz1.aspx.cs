using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using Kesco.Lib.BaseExtention;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.Entities;
using sz;
using Person = Kesco.Lib.Web.DataObjectModel.Business.V2.Person;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace docs.SZ
{
	public partial class sz1 : SZPage
	{
		public Root root;

		protected SZ1_ sz;

		protected V3.Person PoluchatelName;

		protected HtmlGenericControl DokumentyOsnovaniya;

		public string PasportSdelkiContainerStyleDisplay
		{
			get
			{
				return "block";
			}
		}

		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc = _sz = sz = new SZ1_(EntityID.ToString());

		}

		protected override void OnPreRender(EventArgs e)
		{
			DataBind();
			base.OnPreRender(e);
		}

		/// <summary>
		/// Инициализация фильтра
		/// </summary>
		private void InitNdsFilter()
		{
			if (sz == null) return;

			V3.Dso4Select.StavkaNDS dsoStavkaNds;
			NDS.DataSource = dsoStavkaNds = new V3.Dso4Select.StavkaNDS();

			dsoStavkaNds.Areaid.Add(0);

			if (sz._Platelschik.Length > 0 && !sz.Platelschik.Unavailable && sz.Platelschik._Area.Length > 0)
			{
				dsoStavkaNds.Areaid.Add(int.Parse(sz.Platelschik._Area));
				if (sz._Poluchatel.Length > 0 && sz.Poluchatel._Area.Length > 0)
					dsoStavkaNds.Areaid.Add(int.Parse(sz.Poluchatel._Area));
			}
			dsoStavkaNds.Areaid.Enabled = dsoStavkaNds.Areaid.Fixed = true;

			dsoStavkaNds.ValidDateFrom.Add(sz.DateForNds, FOptItemFlags.EqualsOrLess);
			dsoStavkaNds.ValidDateFrom.Enabled = dsoStavkaNds.ValidDateFrom.Fixed = true;
			dsoStavkaNds.ValidDateTo.Add(sz.DateForNds, FOptItemFlags.More);
			dsoStavkaNds.ValidDateTo.Enabled = dsoStavkaNds.ValidDateFrom.Fixed = true;


		}


		protected override void V3_Init()
		{
			Dogovor.AdvIcons = true;

			root = Root.Create(Context);

			_DataPlatezha = DataPlatezha;
			_Platelschik = Platelschik;

			PoluchatelName = new V3.Person();
			_PoluchatelName = PoluchatelName;
			_PoluchatelRS = PoluchatelRS;
			_PoluchatelBankName = PoluchatelBankName;

			_Summa = Summa; //sm
			_Valyuta = Valyuta; //cr
			_ConvertType = ConvertType; //ct
			_ConvertKurs = ConvertKurs; //ck

			_KursFromDate = KursFromDate;

			_Dogovor = Dogovor; //dg osn
			_NewDokumentOsnovanie = NewDokumentOsnovanie; //osn dg

			_PasportSdelki = PasportSdelki; //ps

			_OrderCode = OrderCode;

			_NaznacheniePlatezha = NaznacheniePlatezha;


			base.V3_Init();

			sz = (V2.Docs.SZ.SZ1_)_sz;

			if (!postRequest && sz.New)
				ShowBudgetLine(false);

			Summa.Binder = new Binder(sz, "_Summa");
			Summa.MaxScale = Summa.MinScale = sz.SummaField.DecimalScale;
			Summa.V3EV_Changed += new ChangedEventHandler(Summa_V3EV_Changed);
			Summa.PreRender += new EventHandler(Summa_PreRender);
			Summa.NextControl = Valyuta;

			Valyuta.Binder = new Binder(sz, "_Valyuta");
			Valyuta.V3EV_Changed += new ChangedEventHandler(Valyuta_V3EV_Changed);
			if (!postRequest) sz.ValyutaField.FillItems(Valyuta.Items);

			ConvertType.Binder = new Binder(sz, "_ConvertType");
			ConvertType.V3EV_Changed += new ChangedEventHandler(ConvertType_V3EV_Changed);
			if (!postRequest) sz.ConvertTypeField.FillItems(ConvertType.Items);

			ConvertKurs.Binder = new Binder(sz, "_ConvertKurs");
			ConvertKurs.V3EV_Changed += new ChangedEventHandler(ConvertKurs_V3EV_Changed);
			ConvertKurs.MaxScale = ConvertKurs.MinScale = 4;

			Budget.V3EV_Changed += new ChangedEventHandler(Budget_V3EV_Changed);
			Budget.Binder = new Binder(this, "BudgetStavka");
			if (sz.BudgetPositions.Count > 0)
				Budget.Value = ((V2.Docs.SZ.BudgetPosition)sz.BudgetPositions[0])._Budget;
			Budget.PreRender += new EventHandler(Budget_PreRender);

			NDS.V3EV_Changed += new ChangedEventHandler(NDS_V3EV_Changed);
			NDS.V3EV_BeforeSearch += new System.EventHandler(NDS_V3EV_BeforeSearch);

			NDS.Binder = new Binder(this, "NdsStavka");
			if (sz.Positions.Count > 0)
				NDS.Value = ((SZ_.Position)sz.Positions[0])._Nds;
			NDS.PreRender += new EventHandler(NDS_PreRender);
			NDS.NextControl = NaznacheniePlatezha;
			Budget.V3EV_BeforeSearch += new System.EventHandler(BLine_V3EV_BeforeSearch);


			Platelschik.V3EV_Changed += new ChangedEventHandler(Platelschik_V3EV_Changed);
			Platelschik.PreRender += new EventHandler(Platelschik_PreRender);
			Platelschik.NextControl = PlatelschikForFlag;

			PoluchatelName.V3EV_Changed += new ChangedEventHandler(Poluchatel_V3EV_Changed);
			PoluchatelName.PreRender += new EventHandler(Poluchatel_PreRender);
			PoluchatelName.Page = this;
			v3Controls.Add(PoluchatelName.ID, PoluchatelName);
			PoluchatelName.NextControl = PoluchatelRS;


			PoluchatelINN.Binder = new Binder(sz, "_Poluchatel");
			PoluchatelINN.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelINN.V3EV_Changed += new ChangedEventHandler(Poluchatel_V3EV_Changed);
			PoluchatelINN.Master = PoluchatelName; //вместо PreRender
			PoluchatelName.NextControl = PoluchatelINN.NextControl = PoluchatelForFlag;

			#region Плательщик и получатель за

			PlatelschikFor.Binder = new Binder(sz, "_PlatelschikFor");
			PlatelschikFor.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PlatelschikFor.PreRender += new EventHandler(PlatelschikFor_PreRender);
			PlatelschikForFlag.V3EV_Changed += new ChangedEventHandler(PlatelschikForFlag_V3EV_Changed);
			PlatelschikForFlag.NextControl = PoluchatelName;

			PoluchatelFor.Binder = new Binder(sz, "_PoluchatelFor");
			PoluchatelFor.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelFor.PreRender += new EventHandler(PoluchatelFor_PreRender);
			PoluchatelForFlag.V3EV_Changed += new ChangedEventHandler(PoluchatelForFlag_V3EV_Changed);
			PoluchatelForFlag.NextControl = PoluchatelRS;

			if (!postRequest)
			{
				Init_PersonFor();
				if (sz._PlatelschikFor.Length > 0) PlatelschikForFlag.Value = "1";
				if (sz._PoluchatelFor.Length > 0) PoluchatelForFlag.Value = "1";
			}
			#endregion

			PoluchatelRS.V3EV_Changed += new ChangedEventHandler(PoluchatelRS_V3EV_Changed);
			PoluchatelRS.PreRender += new EventHandler(PoluchatelRS_PreRender);
			PoluchatelRS.NextControl = Dogovor;
			PoluchatelRS.DataSource.Date = _DataPlatezha.ValueDateTime;
			//PoluchatelRS.DataSource.TypePerson = sz.Poluchatel._Type;
			PoluchatelBankFilial.Master = PoluchatelRS;

			PoluchatelBankName.V3EV_Changed += new ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankName.PreRender += new EventHandler(PoluchatelBank_PreRender);
			//PoluchatelBankName.DataSource.ValidAt.Enabled = true;
			//PoluchatelBankName.DataSource.ValidAt.Value = DateTime.Today;

			PoluchatelBankBIK.Binder = new Binder(sz, "_PoluchatelBank");
			PoluchatelBankBIK.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			PoluchatelBankBIK.DataSource.Type.Enabled = PoluchatelBankBIK.DataSource.Type.Fixed = true;
			PoluchatelBankBIK.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelBankBIK.V3EV_Changed += new ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankBIK.Master = PoluchatelBankName;

			PoluchatelBankKS.Binder = new Binder(sz, "_PoluchatelBank");
			PoluchatelBankKS.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			PoluchatelBankKS.DataSource.Type.Enabled = PoluchatelBankKS.DataSource.Type.Fixed = true;
			PoluchatelBankKS.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelBankKS.V3EV_Changed += new ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankKS.Master = PoluchatelBankName;

			InitNdsFilter();

			PoluchatelBankName.NextControl = PoluchatelBankBIK.NextControl = PoluchatelBankKS.NextControl = PoluchatelRS.NextControl = Dogovor;

			Dogovor.Binder = new Binder(sz, "_Dogovor");
			Dogovor.V3EV_Changed += new ChangedEventHandler(Dogovor_V3EV_Changed);
			Dogovor.PreRender += new EventHandler(Dogovor_PreRender);
			Dogovor.NextControl = NewDokumentOsnovanie;

			PasportSdelki.Binder = new Binder(sz, "_PasportSdelki");
			PasportSdelki.V3EV_BeforeSearch += new EventHandler(PasportSdelki_V3EV_BeforeSearch);
			PasportSdelki.NextControl = NaznacheniePlatezha;
			NaznacheniePlatezha.NextControl = DocDescription;

			OrderCode.Binder = new Binder(sz, "_OrderCode");
			OrderCode.V3EV_BeforeSearch += new EventHandler(OrderCode_V3EV_BeforeSearch);
			OrderCode.V3EV_Changed += new ChangedEventHandler(OrderCode_V3EV_Changed);

			//StavkaNDS.Binder = new Binder(sz, "_StavkaNds");
			//StavkaNDS.V3EV_Changed += new ChangedEventHandler(StavkaNDS_V3EV_Changed);
			//if (!postRequest) StavkaNds.FillItems(StavkaNDS.Items);

			PlatelschikFor.ReadOnly = PoluchatelFor.ReadOnly = true;

			DataPlatezha.ReadOnly =
				Summa.ReadOnly =
				Valyuta.ReadOnly =
				ConvertType.ReadOnly =
				ConvertKurs.ReadOnly =
				Platelschik.ReadOnly =
				PoluchatelName.ReadOnly =
				PoluchatelINN.ReadOnly =
				PoluchatelRS.ReadOnly =
				PoluchatelBankName.ReadOnly =
				NDS.ReadOnly =
				PoluchatelBankKS.ReadOnly =
		PoluchatelBankBIK.ReadOnly =
				Budget.ReadOnly =
				Dogovor.ReadOnly =
				NewDokumentOsnovanie.ReadOnly =
				PasportSdelki.ReadOnly =
		OrderCode.ReadOnly =
		//StavkaNDS.ReadOnly =
		NaznacheniePlatezha.ReadOnly =
				PlatelschikForFlag.ReadOnly =
				PoluchatelForFlag.ReadOnly = !DocEditable;


			NaznacheniePlatezha.MultiLine = true;

			Summa.Validator = new RequiredValidator();
			Valyuta.Validator = new RequiredValidator();

			ConvertType.Validator = new ConvertTypeValidator(Valyuta);
			ConvertKurs.Validator = new ConvertTypeValidator(Valyuta);

			Platelschik.Validator = new RequiredValidator();
			PoluchatelINN.Validator = new RequiredValidator(PoluchatelName);
			PoluchatelBankKS.Validator = PoluchatelBankBIK.Validator = new RequiredValidator(PoluchatelRS);

			if (!DocEditable || IsPrintVersion)
				if (ConvertKurs.Value.Equals("") || ConvertKurs.Value.Equals("0"))
					ConvertKurs.Visible = false;

			if (!postRequest)
			{
				if (!IsInDocView || doc.New) DataPlatezha.SetFocus();

				V3CS_RefreshNDSData();
				V3CS_RefreshBudgetData();
				SetEasyTypeSelectVisible();
			}

		}

		protected void Page_Load(object sender, System.EventArgs e)
		{
			if (!RolesOnOrder())
			{
				JS.Write($"document.getElementById('OrderCodeContainer').style.display='{(OrderCode.Value.IsNullEmptyOrZero() ? "none" : "block")}';");

				if (OrderCode.Value.IsNullEmptyOrZero())
				{
					JS.Write($"document.getElementById('OrderCodeContainer').style.display='none';");
				}
				else
				{
					JS.Write($"document.getElementById('OrderCodeContainer').style.display='block';");
					OrderCode.ReadOnly = true;
				}
			}
		}


		protected bool RolesOnOrder()
		{
			DBModule db = new DBModule(Kesco.Lib.Web.Config.Settings.DS_user);
			string matches = db.ExecuteScalar(@"
					SELECT COUNT(*) КоличествоСовпадений 
					FROM Инвентаризация.dbo.fn_ТекущиеРоли() 
					WHERE КодРоли IN (103)"
			);
			if (matches == "0")
			{
				return false;
			}

			return true;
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

		void Summa_PreRender(object sender, EventArgs e)
		{
			if (sz._Summa.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa) <= 0)
				Summa.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentSumShouldBeMoreZero", string.Empty));
		}


		private void BLine_V3EV_BeforeSearch(object sender, System.EventArgs e)
		{
			Budget.DataSource.Root.Clear();
			if (sz._Dogovor.Length != 0 && sz.Dogovor._BudgetLine.Length != 0)
				Budget.DataSource.Root.Add(int.Parse(sz.Dogovor._BudgetLine));
			Budget.DataSource.Root.Enabled = Budget.DataSource.Root.Fixed = (Budget.DataSource.Root.Count > 0);
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "NDS":
					break;
				case "EditPosition":
					EditPosition(
						ElCmd.GetAttribute("arg0"), //КодПозиции
						ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null //dialogResult
						);
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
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

		protected void NDS_PreRender(object sender, EventArgs e)
		{
			if (_sz._Positions.Length == 0)
				NDS.BackColor = V3.KescoControl.EmergencyColor;

			//проверяем валидность данных в таблице "Детали НДС"
			if (_sz._Positions.Length == 0 && _sz._BudgetPositions.Length == 0)
				NDS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "TypeNDS", string.Empty));
			else if (_sz._Positions.Length > 0)
			{
				if ((_sz.Valyuta != null && _sz.Valyuta._Oklt == "RUB") || _sz._ConvertType == "2")
				{
					decimal difSum = CheckNdsTotal();
					string msg = string.Format(@"Сумма платежа {0} общей суммы позиций НДС на {1} {2}",
						(difSum < 0 ? "больше" : "меньше"),
						Math.Abs(difSum),
						(_sz.Valyuta != null ? _sz.Valyuta.CurrencySymbol : string.Empty));

					if (difSum != 0)
						NDS.Ntf.Add(msg);
				}
			}

			if (_sz.Positions.Count != 1) return;
			var positions = (SZ_.Position[])_sz.Positions.ToArray(typeof(SZ_.Position));

			var pos = positions[0]._Nds.Length > 0 ? positions[0].Nds : null;
			if (pos == null) return;
			
			var validatFrom = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(pos._ValidAtFrom);
			var validatTo = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(pos._ValidAtTo);

			if (!(validatFrom <= _sz.DateForNds && validatTo > _sz.DateForNds))				
				NDS.Ntf.Add(DocPage_GetResxValue("sz_nds_validat"));


		}

		protected override void RemoveListItem(string listID, string item)
		{
			switch (listID)
			{
				case "DokumentyOsnovaniya":
					RemoveDokumentOsnovanie(item);
					CalcNdsPosition();
					V3CS_RefreshPositions();
					CalculateNaznacheniePlatezha();
					V3CS_RefreshOsnovaniyaSumCheckRes();
					break;
				default: base.RemoveListItem(listID, item); break;
			}

		}

		/// <summary>
		/// Изменить данные позиции
		/// </summary>
		private void EditPosition(string _pos, string dialogResult)
		{
			if (sz._Platelschik == string.Empty)
			{
				V3CS_Alert(ResourceAccessor.GetResourceString("NTF", "FillPayerField", string.Empty));
				return;
			}

			if (sz._Summa.Length == 0)
			{
				V3CS_Alert(ResourceAccessor.GetResourceString("NTF", "SumIsNotSpecified", string.Empty));
				return;
			}

			var isNew = false;
			if (_pos.Length == 0)
			{
				isNew = true;
				_pos = Entity.GetNewID();
				SZ_.Position pos = new SZ_.Position(_pos);
				pos.LongLiver = true;
				pos._Doc = sz.ID.ToString();
				pos._Order = (sz.MaxOrder + 1).ToString();
				pos._Sum = (sz.Positions.Count == 0 ? sz._Summa : string.Empty);
				pos._SumNds = string.Empty;
			}

			if (dialogResult == null)
			{
				ChannelWrite();
				var _form = Kesco.Lib.Web.Config.Settings.AbsoluteUriByRequest(Context.Request, "SzPosition.aspx");

				JS.Write("doSrvCmd('EditPosition','{0}',Kesco.windowShowModalDialog('{3}?id={0}&&lock={2}',null,{1}));",
					_pos,
					AddJSArg(new DialogWindowFeatures(430, 150, true, true).ToString()),
					isNew ? "1" : "0",
					_form
					);

				return;
			}

			if (dialogResult.Equals("1"))
			{
				ChannelRead();

			}
			else if (dialogResult.Equals("2"))
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sz._Positions);

				for (int i = col.Count - 1; i >= 0; i--)
					if (col[i].Equals(_pos))
						col.RemoveAt(i);

				sz._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}
			if (dialogResult.Equals("1") || dialogResult.Equals("2"))
			{
				V3CS_RefreshNDSData();


				CalcSummTotal();
				Summa.RefreshRequired = true;
				V3CS_RefreshNdsTotalCheck();
			}

			//очищаем, чтоб не гонять туда-сюда
			ChannelClose();
			CalculateNaznacheniePlatezha();
		}

		protected override void V3CS_RefreshPositions()
		{
			// удаляем дублирующиеся коды ставок НДС
			sz.ClearNDSDublicate();
			// перерисовываем таблицу
			StringWriter w = new StringWriter();
			RenderNDSPositions(w);
			JS.Write("document.getElementById('Positions').innerHTML={0};", AddJSArg(w.ToString()));
			if (sz.Positions.Count == 0 /*|| (sz.Positions.Count == 1 && ((SZ_.Position)_sz.Positions[0])._Sum.Equals(sz._Summa))*/)
				JS.Write("document.getElementById('ndsstavka').style.display='block';document.getElementById('ndsdetail').style.display='none';");
			else
				JS.Write("document.getElementById('ndsstavka').style.display='none';document.getElementById('ndsdetail').style.display='block';");
			if (_sz.Positions.Count == 1)
			{
				NDS.Value = ((SZ_.Position)_sz.Positions[0])._Nds;
				NDS.RefreshRequired = true;
			}

			Dogovor.RefreshRequired = true;
		}


		protected override void V3_SaveState()
		{
			base.V3_SaveState();
			El.SetAttribute("root", root.ID.ToString());
		}

		#region RefreshView

		protected override void RefreshView()
		{
			base.RefreshView();
			RefreshPlatelshikLook();
			RefreshPoluchatelLook();
			RefreshPoluchatelRSLook();
			RefreshPoluchatelBankLook();
			V3CS_RefreshPasportSdelkiContainer();
			//RefreshNdsDetails();
		}

		protected void RefreshPlatelshikLook()
		{
			Platelschik.RefreshRequired = true;
		}

		protected void RefreshPoluchatelLook()
		{
			PoluchatelName.RefreshRequired =
				PoluchatelINN.RefreshRequired = true;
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

		//определение внешнего вида элементов управления, в зависимости от данных
		#region PreRender

		private void Platelschik_PreRender(object sender, EventArgs e)
		{
			if (sz._Platelschik.Length == 0)
			{
				Platelschik.ValueText = "";
				return;
			}

			Person p = sz.Platelschik;
			if (p.Unavailable)
			{
				Platelschik.ValueText = "#" + p._ID;
				Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));
			}
			else
			{
				if (!p.Checked) Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

				SetPersonValidAtNtf(Platelschik, sz._Platelschik, sz._DataPlatezha);

				Person.Card crd = p.GetCard(sz.DataPlatezha);

				if (crd != null && crd.NameRus.Length == 0)
					Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));

				if (crd != null && crd.NameRus.Length > 0)
					Platelschik.ValueText = crd.NameRus;
				else
					Platelschik.ValueText = p._Name;
			}

			if (sz._Dogovor.Length > 0 && !sz.Dogovor.DataUnavailable)
			{
				if (sz.Dogovor._Person1.Length > 0 && sz.Dogovor._Person2.Length > 0 &&
					!sz._Platelschik.Equals(sz.Dogovor._Person1) && !sz._Platelschik.Equals(sz.Dogovor._Person2))
					Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "SmthIsNotMatchDogovor", string.Empty));
			}

			if (!p.HasBProject)
			{
				Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNotHasBProject", string.Empty));
			}
		}

		private void Poluchatel_PreRender(object sender, EventArgs e)
		{
			if (sz._Poluchatel.Length == 0)
			{
				PoluchatelName.ValueText = "";
				PoluchatelINN.ValueText = "";
				return;
			}

			Person p = sz.Poluchatel;

			if (p.Unavailable)
			{
				PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelName.ValueText = "#" + p._ID;
				PoluchatelINN.ValueText = "#" + p._ID;

				return;
			}

			if (!p.Checked) PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			if (p._Inn.Length == 0) PoluchatelINN.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotInn", string.Empty));

			SetPersonValidAtNtf(PoluchatelName, sz._Poluchatel, sz._DataPlatezha);

			Person.Card crd = p.GetCard(sz.DataPlatezha);

			if (crd != null && crd.NameRus.Length == 0)
				PoluchatelINN.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));

			if (crd != null && crd.NameRus.Length > 0)
				PoluchatelName.ValueText = crd.NameRus;
			else
				PoluchatelName.ValueText = p._Name;

			if (p._Inn.Length > 0)
				PoluchatelINN.ValueText = p._Inn;
			else
				PoluchatelINN.ValueText = PoluchatelINN.ReadOnly || IsPrintVersion ? "" : ResourceAccessor.GetResourceString("NTF", "Person_Inn", string.Empty);


			if (sz._Dogovor.Length > 0 && !sz.Dogovor.DataUnavailable)
			{
				if (sz.Dogovor._Person1.Length > 0 && sz.Dogovor._Person2.Length > 0 &&
					!sz._Poluchatel.Equals(sz.Dogovor._Person1) && !sz._Poluchatel.Equals(sz.Dogovor._Person2))
					PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "SmthIsNotMatchDogovor", string.Empty));
			}
		}

		private void PoluchatelRS_PreRender(object sender, EventArgs e)
		{
			if (sz._PoluchatelRS.Length == 0)
			{
				PoluchatelRS.ValueText = "";
				PoluchatelBankFilial.Value = "";
				return;
			}

			Sklad2 rs = sz.PoluchatelRS;

			if (rs.Unavailable)
			{
				PoluchatelRS.ValueText = "#" + rs._ID;
				PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSIsNotAvailable", string.Empty));
				PoluchatelBankFilial.Value = "";
			}
			else
			{
				PoluchatelRS.ValueText = NameOfAccount(rs);
				if (!rs.IsActual(sz.DataPlatezha == DateTime.MinValue ? DateTime.Today : sz.DataPlatezha))
					PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NotValid", string.Empty));
				if (!rs._Resource.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
					PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSCurrencyIsNotMatchPaymentCurrency", string.Empty));

				if (!rs._Rasporyaditel.Equals(sz._Poluchatel))
					PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "AddresseeNotAccountManager", string.Empty));

				string _pril = sz._Prilozhenie;
				if (_pril.Length > 0)
				{
					if (!sz.Prilozhenie.DataUnavailable)
					{
						if ((sz.Prilozhenie._Sklad1.Length > 0 && sz._Poluchatel.Equals(sz.Prilozhenie._Person1) && !sz.Prilozhenie._Sklad1.Equals(rs._ID)) ||
							(sz.Prilozhenie._Sklad2.Length > 0 && sz._Poluchatel.Equals(sz.Prilozhenie._Person2) && !sz.Prilozhenie._Sklad2.Equals(rs._ID)))
							PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "SmthIsNotMatchPrilozhenie", string.Empty));
					}
				}
				else
				{

					if (sz._Dogovor.Length > 0 && !sz.Dogovor.DataUnavailable)
					{
						if ((sz.Dogovor._Sklad1.Length > 0 && sz._Poluchatel.Equals(sz.Dogovor._Person1) && !sz.Dogovor._Sklad1.Equals(rs._ID)) ||
						(sz.Dogovor._Sklad2.Length > 0 && sz._Poluchatel.Equals(sz.Dogovor._Person2) && !sz.Dogovor._Sklad2.Equals(rs._ID)))
							PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "SmthIsNotMatchDogovor", string.Empty));
					}

				}

				if (rs._Filial.Length > 0)
					PoluchatelBankFilial.Value = "в " + rs._Filial + "<br>";
				else
					PoluchatelBankFilial.Value = "";
			}
		}

		private void PoluchatelBank_PreRender(object sender, EventArgs e)
		{
			if (sz._PoluchatelBank.Length == 0)
			{
				PoluchatelBankName.ValueText = "";
				PoluchatelBankBIK.ValueText = "";
				PoluchatelBankKS.ValueText = "";
				return;
			}

			Person p = sz.PoluchatelBank;

			if (p.Unavailable)
			{
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelBankName.ValueText = "#" + p._ID;
				PoluchatelBankBIK.ValueText = "#" + p._ID;
				PoluchatelBankKS.ValueText = "#" + p._ID;
				return;
			}

			if (!p.Checked) PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));
			if (p.NotRusResident) PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotRFResident", string.Empty));
			if (p._Bik.Length == 0) PoluchatelBankBIK.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotBik", string.Empty));
			if (p.KsRequired && p._Ks.Length == 0) PoluchatelBankKS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotKs", string.Empty));


			SetPersonValidAtNtf(PoluchatelBankName, sz._PoluchatelBank, sz._DataPlatezha);

			Person.Card crd = p.GetCard(sz.DataPlatezha);

			if (crd == null)
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNoCard", string.Empty));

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


		protected override void PasportSdelki_PreRender(object sender, EventArgs e)
		{
			base.PasportSdelki_PreRender(sender, e);

			if (sz._PasportSdelki.Length == 0 && CheckRequiredPasportSdelki(false))
				PasportSdelki.Ntf.Add(sz_ps_required);
		}

		#endregion

		protected void V3CS_RefreshPasportSdelkiContainer()
		{
			JS.Write("document.getElementById('PasportSdelkiContainer').style.display='{0}';", PasportSdelkiContainerStyleDisplay);
		}

		//обработчики событий от контролов
		#region Handlers

		protected override void DataPlatezha_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			base.DataPlatezha_V3EV_Changed(sender, e);
			PlatelschikFor.RefreshRequired = PoluchatelFor.RefreshRequired = true;

			UpdateNdsTable();
			V3CS_RefreshValyutaPlatezha();
			V3CS_RefreshOsnovaniya();
			V3CS_RefreshSummaRUR();
			PasportSdelki.RefreshRequired = true;

			if (sz.PoluchatelBank == null) return;
			Person p = sz.PoluchatelBank;
			Person.Card crd = p.GetCard(sz.DataPlatezha);

			if (crd == null)
			{
				sz._PoluchatelRS = sz._PoluchatelBank = "";
				PoluchatelBankName.Ntf.Clear();
				RefreshView();
			}
		}

		private void Valyuta_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			V3CS_RefreshValyutaPlatezha();

			UpdateNdsTable();
			_sz._ConvertType = "";
			_sz._ConvertKurs = "";
			ConvertType.RefreshRequired = true;
			ConvertKurs.RefreshRequired = true;

			V3CS_RefreshOsnovaniyaSumCheckRes();
			V3CS_RefreshNdsTotalCheck();
			V3CS_RefreshBudgetTotalCheck();
			V3CS_RefreshKurs2Data();
			SetEasyTypeSelectVisible();
			CalculateNaznacheniePlatezha();
			V3CS_RefreshSummaRUR();
			PasportSdelki.RefreshRequired = true;
		}

		private void ConvertType_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			V3CS_RefreshValyutaPlatezha();
			UpdateNdsTable();
			V3CS_RefreshKurs2Data();
			SetEasyTypeSelectVisible();
			V3CS_RefreshSummaRUR();
		}

		private void ConvertKurs_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			UpdateNdsTable();

			KursFromDate.Value = string.Empty;
			V3CS_RefreshKurs2Data();
			V3CS_RefreshSummaRUR();
		}

		private void Platelschik_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			ClearInfo_Platelschik();

			if (sz._Platelschik.Equals(sz._Poluchatel))
			{
				SwapPlatelshikPoluchatel();
				return;
			}

			bool fl = false;
			if (sz._Dogovor.Length > 0)
			{
				fl = (sz.Dogovor.GetPersonIndex(sz._Platelschik) == -1);
				if (!fl && sz._PlatelschikFor.Length > 0 && !sz._PlatelschikFor.Equals(sz._Platelschik)) fl = (sz.Dogovor.GetPersonIndex(sz._PlatelschikFor) == -1);
				if (!fl) sz._Dogovor = "";
			}
			UpdateNdsTable();
			Summa.RefreshRequired = true;
			Dogovor.RefreshRequired = true;
			NewDokumentOsnovanie.RefreshRequired = true;
			PasportSdelki.RefreshRequired = true;
			V3CS_RefreshOsnovaniya();
		}

		private void Poluchatel_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			sz._Poluchatel = e.NewValue;

			ClearInfo_Poluchatel();

			if (sz._Poluchatel.Equals(sz._Platelschik))
			{
				SwapPlatelshikPoluchatel();
				V3CS_RefreshPasportSdelkiContainer();
				return;
			}

			sz._PoluchatelRS = "";
			sz._PoluchatelBank = "";


			bool fl = false;
			if (sz._Dogovor.Length > 0)
			{
				fl = (sz.Dogovor.GetPersonIndex(sz._Poluchatel) == -1);
				if (!fl && sz._PoluchatelFor.Length > 0 && !sz._PoluchatelFor.Equals(sz._Poluchatel)) fl = (sz.Dogovor.GetPersonIndex(sz._PoluchatelFor) == -1);
				if (!fl) sz._Dogovor = "";
			}

			V3CS_RefreshPasportSdelkiContainer();
			if (sz._Poluchatel.Length > 0)
				PoluchatelRS.TryFindSingleValue();


			Dogovor.RefreshRequired = true;
			PoluchatelRS.RefreshRequired = true;
			NewDokumentOsnovanie.RefreshRequired = true;
			PasportSdelki.RefreshRequired = true;
			SetRSFilter(sz._Poluchatel, sz._Dogovor);
			V3CS_RefreshOsnovaniya();
		}


		private void PoluchatelRS_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sz._PoluchatelRS = e.NewValue;

			if (sz._PoluchatelRS.Length > 0 && sz._Poluchatel.Length == 0)
			{
				Sklad2 rs = sz.PoluchatelRS;
				if (!rs.Unavailable)
				{
					sz._Poluchatel = rs._Rasporyaditel;
					sz._PoluchatelBank = rs._Hranitel;
				}
			}
			RefreshView();
		}

		private void Dogovor_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (_sz.BudgetPositions.Count == 0)
				Budget.Value = string.Empty;
			V3CS_RefreshBudgetData();
			SetRSFilter(sz._Poluchatel, sz._Dogovor);
			CalculateNaznacheniePlatezha();
			PasportSdelki.RefreshRequired = true;
		}


		private void PoluchatelBank_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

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
			if (e.NewValue.Length > 0)
				OrderCode.TryFindSingleValue();
			RefreshView();
		}

		private void PasportSdelki_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			PasportSdelki.DataSource.Person.Clear();
			//PasportSdelki.DataSource.Person.MatchAnyItem = true;
			if (_sz._Platelschik.Length > 0)
				PasportSdelki.DataSource.Person.Add(int.Parse(_sz._Platelschik));
			if (_sz._Poluchatel.Length > 0)
				PasportSdelki.DataSource.Person.Add(int.Parse(_sz._Poluchatel));
			PasportSdelki.DataSource.Person.Enabled = (PasportSdelki.DataSource.Person.Count > 0);
		}

		private void OrderCode_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			OrderCode.DataSource.ResUser.Clear();
			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			OrderCode.DataSource.ResUser.Add(p._CurrentEmployee);
		}

		private void Summa_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.NewValue.Length > 0 && decimal.Parse(e.NewValue.Replace(".", ",")) < 0)
				Summa.Value = e.OldValue;

			UpdateNdsTable();
			Dogovor.RefreshRequired = true;
			V3CS_RefreshValyutaPlatezha();
			V3CS_RefreshBudgetPositions();
			V3CS_RefreshNDSData();
			V3CS_RefreshBudgetData();
			V3CS_RefreshNdsTotalCheck();
			V3CS_RefreshBudgetTotalCheck();
			V3CS_RefreshOsnovaniyaSumCheckRes();
			CalculateNaznacheniePlatezha();
			V3CS_RefreshSummaRUR();
			PasportSdelki.RefreshRequired = true;
		}

		#endregion

		protected override void CheckBeforeSave(Hashtable ht)
		{
			if (sz._ConvertKurs.Equals("2") && sz._ConvertKurs.Equals("")) sz._ConvertKurs = "0";
			base.CheckBeforeSave(ht);

			BeforeSave_PersonFor();
		}

		protected override bool LoadOsnDocData(string sNewDokumentOsnovanieID, bool bShowAlertIfContainID)
		{
			try
			{
				if (Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_sz.DokumentyOsnovaniyaOld).Contains(sNewDokumentOsnovanieID)
																				&& bShowAlertIfContainID)
				{
					V3CS_Alert(ResourceAccessor.GetResourceString("NTF", "DocumentAlreadyAtList", string.Empty));
					return false;
				}
				// извлекаем данные
				_sz.DokumentyOsnovaniyaOld = _sz.FillFromDoc(_sz.DokumentyOsnovaniyaOld, sNewDokumentOsnovanieID, true);

				// в лоб пытаемся накатить данные договора
				if (_sz._Dogovor != string.Empty)
					_sz.SetDogovor(_sz._Dogovor, null);


				// рендерим снова таблицу с ндс
				V3CS_RefreshPositions();

				V3CS_RefreshValyutaPlatezha();
				V3CS_RefreshSummaRUR();

				//RefreshNdsTotalCheck();

				return true;
			}
			catch (SZ_.InsertOsnovanieException exc)
			{
				V3CS_Alert(exc.Message);
				return false;
			}
		}

		private void NDS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			InitNdsFilter();
		}

		private void NDS_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (_sz.Summa == 0)
			{
				JS.Write("alert('Необходимо указать сумму');");
				ndsStavka = e.OldValue;
				return;
			}
			if (_sz._Platelschik.Length == 0)
			{
				JS.Write("alert('Заполните поле плательщик');");
				ndsStavka = e.OldValue;
				return;
			}
			else
			{
				if (e.NewValue.Length == 0 && sz.Positions.Count == 1)
				{
					NDS.Value = "";
					sz.DeletePosition((SZ_.Position)sz.Positions[0], null);
				}
				UpdateNdsTable();
				CalculateNaznacheniePlatezha();
			}
			Dogovor.RefreshRequired = true;
			V3CS_RefreshOsnovaniyaSumCheckRes();
		}

		private void Budget_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{

			if (_sz.Summa == 0)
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
			PoluchatelName.RefreshRequired = PoluchatelINN.RefreshRequired =
			PoluchatelBankBIK.RefreshRequired = PoluchatelBankFilial.RefreshRequired =
			PoluchatelBankKS.RefreshRequired = PoluchatelBankName.RefreshRequired =
			PoluchatelRS.RefreshRequired = true;

			PoluchatelFor.RefreshRequired = Dogovor.RefreshRequired = true;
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

			if (sz._Dogovor.Length > 0 && sz._PoluchatelFor.Length == 0) SetInfo_ByDogovor(sz._Dogovor);
		}

		private void PlatelschikFor_PreRender(object sender, EventArgs e)
		{
			if (sz._PlatelschikFor.Length == 0)
			{
				PlatelschikFor.ValueText = "";
				return;
			}

			Person p = new Person(sz._PlatelschikFor);
			if (p.Unavailable)
			{
				PlatelschikFor.ValueText = "#" + p._ID;
				PlatelschikFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));
			}
			else
			{
				if (!p.Checked) PlatelschikFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

				SetPersonValidAtNtf(PlatelschikFor, sz._PlatelschikFor, sz._DataPlatezha);

				Person.Card crd = p.GetCard(sz.DataPlatezha);

				if (crd != null && crd.NameRus.Length == 0)
					PlatelschikFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));

				if (crd != null && crd.NameRus.Length > 0)
					PlatelschikFor.ValueText = crd.NameRus;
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

			Person p = new Person(sz._PoluchatelFor);
			if (p.Unavailable)
			{
				PoluchatelFor.ValueText = "#" + p._ID;
				PoluchatelFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));
			}
			else
			{
				if (!p.Checked) PoluchatelFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

				SetPersonValidAtNtf(PoluchatelFor, sz._PoluchatelFor, sz._DataPlatezha);

				Person.Card crd = p.GetCard(sz.DataPlatezha);

				if (crd != null && crd.NameRus.Length == 0)
					PoluchatelFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));

				if (crd != null && crd.NameRus.Length > 0)
					PoluchatelFor.ValueText = crd.NameRus;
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
			if (sz._Platelschik.Equals(sz._PlatelschikFor)) sz._PlatelschikFor = "";
			if (sz._Poluchatel.Equals(sz._PoluchatelFor)) sz._PoluchatelFor = "";

		}

		private void BeforeSave_PersonFor()
		{
			if (sz._PlatelschikFor.Length == 0) sz._PlatelschikFor = sz._Platelschik;
			if (sz._PoluchatelFor.Length == 0) sz._PoluchatelFor = sz._Poluchatel;

		}

		protected void NaznacheniePlatezhaChanged(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			DocDescription.SetFocus();
		}

		protected override void AutoCreateSZByDogovor(Dogovor d, string docId, string fieldId)
		{
			var autoSZInfo = new AutoSZDateInfo(docId, d.ID, fieldId);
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

			d.LoadStores();
			sz._Summa = string.IsNullOrEmpty(autoSZInfo.Summ) ? d._Summa.Replace(',', '.') : autoSZInfo.Summ.Replace(',', '.');
			if (autoSZInfo.PayDate < DateTime.Now)
			{
				sz._Date2 = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Now);
			}
			else
			{
				sz._Date2 = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(autoSZInfo.PayDate);
			}

			sz._Valyuta = d._Valyuta;
			//sz._ConvertType = d._ConvertType; ????
			sz._Poluchatel = d._Person1;
			sz._Platelschik = d._Person2;

			if (d.Store1 != null)
			{
				sz._PoluchatelBank = d.Store1.Hranitel.ID.ToString();
				sz._PoluchatelRS = d.Sklad1.ID.ToString();
			}
			sz._Dogovor = d.ID.ToString();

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
				pos._Sum = autoSZInfo.Summ;
				pos._SumNds = (Convert.ToDecimal(NDS.Select(string.Format("КодСтавкиНДС = {0}", pos_prev._RateVAT))[0]["Величина"]) * Convert.ToDecimal(autoSZInfo.Summ)).ToString();
				col.Add(pos._ID);
				i++;
			}
			sz._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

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

			sz._Valyuta = sz_prev._Valyuta;
			sz._ConvertType = sz_prev._ConvertType;
			sz._Platelschik = sz_prev._Platelschik;
			sz._PlatelschikFor = sz_prev._PlatelschikFor;
			sz._Poluchatel = sz_prev._Poluchatel;
			sz._PoluchatelFor = sz_prev._PoluchatelFor;
			sz._PoluchatelBank = sz_prev._PoluchatelBank;
			sz._PoluchatelRS = sz_prev._PoluchatelRS;
			sz._Dogovor = sz_prev._Dogovor;
			sz._Description = sz_prev._Description;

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

			if (_sz._Summa == sz_prev._Summa)
			{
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