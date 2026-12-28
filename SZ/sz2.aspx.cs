using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;

using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.Entities;

using sz;

using Doc = Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc;
using Person = Kesco.Lib.Web.DataObjectModel.Business.V2.Person;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace docs.SZ
{
	public partial class sz2 : SZPage
	{
		protected SZ2_ sz;

		protected V3.Person PoluchatelName;
		protected HtmlGenericControl DokumentyOsnovaniya;
		protected HtmlTableRow ValyutaPlatezhaContainer;



		protected override void CreateDoc(ref Doc doc)
		{
			doc = _sz = sz = new SZ2_(EntityID.ToString());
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
				default:
					base.RemoveListItem(listID, item);
					break;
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

		}

		/// <summary>
		/// Инициализация фильтра
		/// </summary>
		private void InitNdsFilter()
		{
			if (sz == null)
				return;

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

			_DataPlatezha = DataPlatezha;
			_Platelschik = Platelschik;

			PoluchatelName = new V3.Person();
			_PoluchatelName = PoluchatelName;
			_PoluchatelRS = PoluchatelRS;
			_PoluchatelBankName = PoluchatelBankName;

			_PoluchatelBankRS = PoluchatelBankRS;

			_Summa = Summa;
			_Valyuta = Valyuta;
			_ConvertType = ConvertType;
			_KursFromDate = KursFromDate;
			_ConvertKurs = ConvertKurs;

			_Dogovor = Dogovor;
			_NewDokumentOsnovanie = NewDokumentOsnovanie;
			_PasportSdelki = PasportSdelki;

			_OrderCode = OrderCode;

			_NaznacheniePlatezha = NaznacheniePlatezha;

			base.V3_Init();

			sz = (SZ2_)_sz;

			if (!postRequest && sz.New)
				ShowBudgetLine(false);

			Summa.Binder = new Binder(sz, "_Summa");
			Summa.MaxScale = Summa.MinScale = sz.SummaField.DecimalScale;
			Summa.V3EV_Changed += new ChangedEventHandler(Summa_V3EV_Changed);
			Summa.PreRender += new EventHandler(Summa_PreRender);

			Valyuta.Binder = new Binder(sz, "_Valyuta");
			Valyuta.V3EV_Changed += new ChangedEventHandler(Valyuta_V3EV_Changed);
			if (!postRequest)
				sz.ValyutaField.FillItems(Valyuta.Items);

			NDS.V3EV_Changed += new ChangedEventHandler(NDS_V3EV_Changed);
			NDS.V3EV_BeforeSearch += new System.EventHandler(NDS_V3EV_BeforeSearch);

			NDS.Binder = new Binder(this, "NdsStavka");
			NDS.PreRender += new EventHandler(NDS_PreRender);
			if (sz.Positions.Count > 0)
				NDS.Value = ((SZ_.Position)sz.Positions[0])._Nds;
			NDS.NextControl = NaznacheniePlatezha;


			ConvertType.Binder = new Binder(sz, "_ConvertType");
			ConvertType.V3EV_Changed += new ChangedEventHandler(ConvertType_V3EV_Changed);

			ConvertKurs.Binder = new Binder(sz, "_ConvertKurs");
			ConvertKurs.V3EV_Changed += new ChangedEventHandler(ConvertKurs_V3EV_Changed);
			ConvertKurs.MaxScale = ConvertKurs.MinScale = 4;
			if (!postRequest)
				sz.ConvertTypeField.FillItems(ConvertType.Items);
			//SummaRUR.PreRender += new EventHandler(SummaRUR_PreRender);


			Platelschik.V3EV_Changed += new ChangedEventHandler(Platelschik_V3EV_Changed);
			Platelschik.PreRender += new EventHandler(Platelschik_PreRender);
			Platelschik.NextControl = PlatelschikForFlag;
			InitNdsFilter();

			PoluchatelName.V3EV_Changed += new ChangedEventHandler(Poluchatel_V3EV_Changed);
			PoluchatelName.PreRender += new EventHandler(Poluchatel_PreRender);
			PoluchatelName.Page = this;
			v3Controls.Add(PoluchatelName.ID, PoluchatelName);

			PoluchatelINN.Binder = new Binder(sz, "_Poluchatel");
			PoluchatelINN.DataSource.SetAdvSearch(PersonAdvSeacrh.Inn);
			PoluchatelINN.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelINN.V3EV_Changed += new ChangedEventHandler(Poluchatel_V3EV_Changed);
			PoluchatelINN.Master = PoluchatelName;
			PoluchatelName.NextControl = PoluchatelINN.NextControl = PoluchatelRS;

			#region Плательщик и получатель за

			PlatelschikFor.Binder = new Binder(sz, "_PlatelschikFor");
			PlatelschikFor.PreRender += new EventHandler(PlatelschikFor_PreRender);
			PlatelschikForFlag.V3EV_Changed += new ChangedEventHandler(PlatelschikForFlag_V3EV_Changed);
			PlatelschikForFlag.NextControl = PoluchatelName;

			PoluchatelFor.Binder = new Binder(sz, "_PoluchatelFor");
			PoluchatelFor.PreRender += new EventHandler(PoluchatelFor_PreRender);
			PoluchatelForFlag.V3EV_Changed += new ChangedEventHandler(PoluchatelForFlag_V3EV_Changed);
			PoluchatelForFlag.NextControl = PoluchatelBankRS;

			if (!postRequest)
			{
				Init_PersonFor();
				if (sz._PlatelschikFor.Length > 0)
					PlatelschikForFlag.Value = "1";
				if (sz._PoluchatelFor.Length > 0)
					PoluchatelForFlag.Value = "1";
			}
			#endregion

			Budget.V3EV_Changed += new ChangedEventHandler(Budget_V3EV_Changed);
			Budget.Binder = new Binder(this, "BudgetStavka");
			if (sz.BudgetPositions.Count > 0)
				Budget.Value = ((V2.Docs.SZ.BudgetPosition)sz.BudgetPositions[0])._Budget;
			Budget.PreRender += new EventHandler(Budget_PreRender);

			PoluchatelRS.V3EV_Changed += new ChangedEventHandler(PoluchatelRS_V3EV_Changed);
			PoluchatelRS.PreRender += new EventHandler(PoluchatelRS_PreRender);
			PoluchatelRS.NextControl = KorBankName;
			PoluchatelRS.DataSource.Date = _DataPlatezha.ValueDateTime;
			//PoluchatelRS.DataSource.TypePerson = sz.Poluchatel._Type;
			PoluchatelBankFilial.Master = PoluchatelRS;

			PoluchatelBankName.V3EV_Changed += new ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankName.PreRender += new EventHandler(PoluchatelBank_PreRender);
			PoluchatelBankName.NextControl = PoluchatelForFlag;


			PoluchatelBankRS.Binder = new Binder(sz, "_PoluchatelBankRS");

			PoluchatelBankRS.DataSource.StoreActual.Value = (_sz.DataPlatezha == DateTime.MinValue ? DateTime.Today : _sz.DataPlatezha);
			PoluchatelBankRS.DataSource.StoreActual.Enabled = PoluchatelBankRS.DataSource.StoreActual.Fixed = true;

			//			PoluchatelBankRS.DataSource.NoName.Enabled = PoluchatelBankRS.DataSource.NoName.Fixed = true;
			//			PoluchatelBankRS.DataSource.NoName.Inverse = true;
			PoluchatelBankRS.DataSource.Resource.Fixed = true;
			PoluchatelBankRS.DataSource.Hranitel.Fixed = true;
			PoluchatelBankRS.DataSource.Rasporyaditel.Fixed = true;
			PoluchatelBankRS.V3EV_BeforeSearch += new EventHandler(PoluchatelBankRS_V3EV_BeforeSearch);
			PoluchatelBankRS.V3EV_Changed += new ChangedEventHandler(PoluchatelBankRS_V3EV_Changed);
			PoluchatelBankRS.PreRender += new EventHandler(PoluchatelBankRS_PreRender);
			PoluchatelBankRS.NextControl = Dogovor;
			KorBankFilial.Master = PoluchatelBankRS;

			KorBankName.Binder = new Binder(sz, "_KorBank");
			KorBankName.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			KorBankName.DataSource.Type.Enabled = KorBankName.DataSource.Type.Fixed = true;
			KorBankName.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			KorBankName.V3EV_Changed += new ChangedEventHandler(KorBank_V3EV_Changed);
			KorBankName.PreRender += new EventHandler(KorBank_PreRender);

			KorBankINN.Binder = new Binder(sz, "_KorBank");
			//KorBankINN.DataSource = new PersonINNDataSource();
			KorBankINN.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			KorBankINN.V3EV_Changed += new ChangedEventHandler(KorBank_V3EV_Changed);
			KorBankINN.Master = KorBankName;

			KorBankBIK.Binder = new Binder(sz, "_KorBank");
			KorBankBIK.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			KorBankBIK.DataSource.Type.Enabled = KorBankBIK.DataSource.Type.Fixed = true;
			KorBankBIK.DataSource.WhereSearch.Value = PersonWhereSearch.Cards;
			KorBankBIK.DataSource.WhereSearch.Enabled = KorBankBIK.DataSource.WhereSearch.Fixed = true;
			KorBankBIK.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			KorBankBIK.V3EV_Changed += new ChangedEventHandler(KorBank_V3EV_Changed);
			KorBankBIK.Master = KorBankName;

			KorBankKS.Binder = new Binder(sz, "_KorBank");
			KorBankKS.DataSource.Type.Value = V2.Persons.PersonTypes.Bank;
			KorBankKS.DataSource.Type.Enabled = KorBankKS.DataSource.Type.Fixed = true;
			KorBankKS.DataSource.WhereSearch.Value = PersonWhereSearch.Cards;
			KorBankKS.DataSource.WhereSearch.Enabled = KorBankKS.DataSource.WhereSearch.Fixed = true;
			KorBankKS.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			KorBankKS.V3EV_Changed += new ChangedEventHandler(KorBank_V3EV_Changed);
			KorBankKS.Master = KorBankName;
			KorBankName.NextControl = KorBankINN.NextControl = KorBankBIK.NextControl = KorBankKS.NextControl = PoluchatelBankRS;


			Dogovor.Binder = new Binder(sz, "_Dogovor");
			Dogovor.V3EV_Changed += new ChangedEventHandler(Dogovor_V3EV_Changed);
			Dogovor.PreRender += new EventHandler(Dogovor_PreRender);
			Dogovor.NextControl = NewDokumentOsnovanie;

			PasportSdelki.Binder = new Binder(sz, "_PasportSdelki");
			PasportSdelki.V3EV_BeforeSearch += new EventHandler(PasportSdelki_V3EV_BeforeSearch);
			PasportSdelki.NextControl = NaznacheniePlatezha;
			NaznacheniePlatezha.NextControl = DocDescription;

			OrderCode.Binder = new Binder(sz, "_OrderCode");
			OrderCode.V3EV_Changed += new ChangedEventHandler(OrderCode_V3EV_Changed);

			//StavkaNDSAbs.Visible = !IsSigned&&!IsPrintVersion;
			//StavkaNDSAbs.Value = GetStavkaNdsAbsValue(StavkaNDS.Value,Summa.Value);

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
				PoluchatelBankRS.ReadOnly =
				KorBankName.ReadOnly =
				Budget.ReadOnly =
				KorBankINN.ReadOnly =
				NDS.ReadOnly =
				KorBankKS.ReadOnly =
				KorBankBIK.ReadOnly =
				Dogovor.ReadOnly =
		OrderCode.ReadOnly =
				NewDokumentOsnovanie.ReadOnly =
				PasportSdelki.ReadOnly =
				NaznacheniePlatezha.ReadOnly =
				PlatelschikForFlag.ReadOnly =
				PoluchatelForFlag.ReadOnly = !DocEditable;

			Budget.V3EV_BeforeSearch += new System.EventHandler(BLine_V3EV_BeforeSearch);
			Summa.Validator = new RequiredValidator();
			Valyuta.Validator = new RequiredValidator();
			ConvertType.Validator = new ConvertTypeValidator(Valyuta);
			ConvertKurs.Validator = new ConvertTypeValidator(Valyuta);

			//	Platelschik.Validator = new V3.RequiredValidator();

			PoluchatelINN.Validator = new RequiredValidator();

			PoluchatelBankRS.Validator =
			KorBankName.Validator =
			KorBankINN.Validator =
			KorBankKS.Validator =
			KorBankBIK.Validator = new RequiredValidator(PoluchatelBankRS);

			if (!DocEditable || IsPrintVersion)
				if (ConvertKurs.Value.Equals("") || ConvertKurs.Value.Equals("0"))
					ConvertKurs.Visible = false;


			if (!postRequest)
			{
				if (!IsInDocView || EntityID < 0)
					DataPlatezha.SetFocus();

				V3CS_RefreshNDSData();
				V3CS_RefreshBudgetData();
				SetEasyTypeSelectVisible();
			}
		}

		void Summa_PreRender(object sender, EventArgs e)
		{
			if (sz._Summa.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa) <= 0)
				Summa.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentSumShouldBeMoreZero", string.Empty));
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
			Budget.DataSource.Root.Enabled = Budget.DataSource.Root.Fixed = (Budget.DataSource.Root.Count > 0);
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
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
					_form);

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
		}

		#region RefreshView

		protected override void RefreshView()
		{
			base.RefreshView();
			RefreshPlatelshikLook();
			RefreshPoluchatelLook();
			RefreshPoluchatelRSLook();
			RefreshPoluchatelBankLook();
			RefreshPoluchatelBankRSLook();
			RefreshKorBankLook();
		}

		protected void RefreshPlatelshikLook()
		{
			Platelschik.RefreshRequired = true;
		}

		protected void RefreshPoluchatelLook()
		{
			PoluchatelINN.RefreshRequired =
				PoluchatelName.RefreshRequired = true;
		}

		protected void RefreshPoluchatelRSLook()
		{
			PoluchatelBankRS.RefreshRequired = true;
		}

		protected void RefreshPoluchatelBankLook()
		{
			PoluchatelBankName.RefreshRequired = true;
		}

		protected void RefreshPoluchatelBankRSLook()
		{
			PoluchatelBankRS.RefreshRequired = true;
		}

		protected void RefreshKorBankLook()
		{
			KorBankName.RefreshRequired =
				KorBankBIK.RefreshRequired =
				KorBankINN.RefreshRequired =
				KorBankKS.RefreshRequired = true;
		}

		#endregion

		#region PreRender

		private void Platelschik_PreRender(object sender, EventArgs e)
		{
			if (sz.PlatelschikField.IsRequired && sz._Platelschik.Length == 0)
				Platelschik.BackColor = KescoControl.EmergencyColor;

			if (sz._Platelschik.Length == 0)
			{
				Platelschik.ValueText = "";
				return;
			}
			else
			{
				Person p = sz.Platelschik;
				if (p.Unavailable)
				{
					Platelschik.ValueText = "#" + p._ID;
					Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));
				}
				else
				{
					if (!p.Checked)
						Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

					SetPersonValidAtNtf(Platelschik, sz._Platelschik, sz._DataPlatezha);

					Person.Card crd = p.GetCard(sz.DataPlatezha);
					if (crd == null)
					{
						Platelschik.ValueText = p._Name;
					}
					else
					{
						if (crd.NameRus.Length == 0)
						{
							Platelschik.Ntf.Add(NTF_PersonHasNotShortNameRus);
							Platelschik.ValueText = p._Name;
						}
						else
						{
							Platelschik.ValueText = crd.NameRus;
						}
					}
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
		}


		private void Poluchatel_PreRender(object sender, EventArgs e)
		{
			if (sz._Poluchatel.Length == 0)
			{
				PoluchatelName.ValueText =
					PoluchatelINN.ValueText = "";
				return;
			}

			Person p = sz.Poluchatel;
			if (p.Unavailable)
			{
				PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelINN.ValueText =
					PoluchatelName.ValueText = "#" + p._ID;
				return;
			}
			if (!p.Checked)
				PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(PoluchatelName, sz._Poluchatel, sz._DataPlatezha);

			if (p._Inn.Length == 0)
				PoluchatelINN.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotInn", string.Empty));

			Person.Card crd = p.GetCard(sz.DataPlatezha);

			if (crd != null && crd.NameRus.Length == 0)
				PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));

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
				PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSIsNotAvailable", string.Empty));

				PoluchatelRS.ValueText = "#" + rs._ID;
				PoluchatelBankFilial.Value = "";
				return;
			}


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


			PoluchatelRS.ValueText = NameOfAccount(rs);

			if (rs._Filial.Length > 0)
				PoluchatelBankFilial.Value = "в " + rs._Filial + "<br>";
			else
				PoluchatelBankFilial.Value = "";
		}

		private void PoluchatelBank_PreRender(object sender, EventArgs e)
		{
			if (sz._PoluchatelBank.Length == 0)
			{
				PoluchatelBankName.ValueText = "";
				return;
			}

			Person p = sz.PoluchatelBank;
			if (p.Unavailable)
			{
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelBankName.ValueText = "#" + p._ID;
				return;
			}

			if (!p.Checked)
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));
			if (p._Area.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusArea))
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsRFResident", string.Empty));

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
		}

		private void PoluchatelBankRS_PreRender(object sender, EventArgs e)
		{
			if (sz._PoluchatelBankRS.Length == 0)
			{
				PoluchatelBankRS.ValueText = "";
				KorBankFilial.Value = "";
				return;
			}

			Sklad2 rs = sz.PoluchatelBankRS;
			if (rs.Unavailable)
			{
				PoluchatelBankRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSIsNotAvailable", string.Empty));

				PoluchatelBankRS.ValueText = "#" + rs._ID;
				KorBankFilial.Value = "";
				return;
			}

			if (!rs.IsActual(sz.DataPlatezha == DateTime.MinValue ? DateTime.Today : sz.DataPlatezha))
				PoluchatelBankRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NotValid", string.Empty));
			if (!rs._Rasporyaditel.Equals(sz._PoluchatelBank))
				PoluchatelBankRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "AddresseeBankNotAccountManager", string.Empty));

			PoluchatelBankRS.ValueText = NameOfAccount(rs);

			if (rs._Filial.Length > 0)
				KorBankFilial.Value = "в " + rs._Filial + "<br>";
			else
				KorBankFilial.Value = "";
		}

		private void KorBank_PreRender(object sender, EventArgs e)
		{
			if (sz._KorBank.Length == 0)
			{
				KorBankName.ValueText =
					KorBankINN.ValueText =
					KorBankBIK.ValueText =
					KorBankKS.ValueText = "";
				return;
			}

			Person p = sz.KorBank;
			if (p.Unavailable)
			{
				KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				KorBankINN.ValueText =
					KorBankBIK.ValueText =
					KorBankKS.ValueText =
					KorBankName.ValueText = "#" + p._ID;
				return;
			}

			bool rusResident = p.RusResident;

			if (!p.Checked)
				KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(KorBankName, sz._KorBank, sz._DataPlatezha);

			if (!rusResident)
				KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "IsNoRussiaResident", string.Empty));

			if (rusResident && p._Inn.Length == 0)
				KorBankINN.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotInn", string.Empty));
			if (rusResident && p._Bik.Length == 0)
				KorBankBIK.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotBik", string.Empty));
			if (p.KsRequired && p._Ks.Length == 0)
				KorBankKS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotKs", string.Empty));

			Person.Card crd = p.GetCard(sz.DataPlatezha);


			if (crd == null)
				KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNoCard", string.Empty));


			if (rusResident && crd != null && crd.NameRus.Length == 0)
				KorBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));

			if (crd != null && crd.NameRus.Length > 0)
				KorBankName.ValueText = crd.NameRus;
			else
				KorBankName.ValueText = p._Name;

			if (p._Inn.Length > 0)
				KorBankINN.ValueText = p._Inn;
			else
				KorBankINN.ValueText = KorBankINN.ReadOnly || IsPrintVersion ? "" : ResourceAccessor.GetResourceString("NTF", "Person_Inn", string.Empty);

			if (p._Bik.Length > 0)
				KorBankBIK.ValueText = p._Bik;
			else
				KorBankBIK.ValueText = KorBankBIK.ReadOnly || IsPrintVersion ? "" : ResourceAccessor.GetResourceString("NTF", "Person_Bik", string.Empty);

			if (p._Ks.Length > 0)
				KorBankKS.ValueText = p._Ks;
			else
				KorBankKS.ValueText = KorBankKS.ReadOnly || IsPrintVersion ? "" : ResourceAccessor.GetResourceString("NTF", "Person_Ks", string.Empty);
		}


		protected override void PasportSdelki_PreRender(object sender, EventArgs e)
		{
			base.PasportSdelki_PreRender(sender, e);

			if (sz._PasportSdelki.Length == 0 && CheckRequiredPasportSdelki(false))
				PasportSdelki.Ntf.Add(sz_ps_required);
		}
		#endregion

		#region Handlers

		protected override void DataPlatezha_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			base.DataPlatezha_V3EV_Changed(sender, e);
			KorBankName.RefreshRequired = PlatelschikFor.RefreshRequired = PoluchatelFor.RefreshRequired = true;

			UpdateNdsTable();
			V3CS_RefreshValyutaPlatezha();
			V3CS_RefreshOsnovaniya();
			SummaRUR.RefreshRequired = true;
			PasportSdelki.RefreshRequired = true;

			if (sz.PoluchatelBank == null)
				return;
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
			PasportSdelki.RefreshRequired = true;
			//SummaRUR.Value = SummaRUR_SetValue();
		}

		private void ConvertType_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			V3CS_RefreshValyutaPlatezha();
			UpdateNdsTable();
			V3CS_RefreshKurs2Data();
			SetEasyTypeSelectVisible();
			//SummaRUR.Value = SummaRUR_SetValue();
		}

		private void ConvertKurs_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			UpdateNdsTable();
			KursFromDate.Value = string.Empty;
			V3CS_RefreshKurs2Data();
			//SummaRUR.Value = SummaRUR_SetValue();
		}

		private void Platelschik_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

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
				if (!fl && sz._PlatelschikFor.Length > 0 && !sz._PlatelschikFor.Equals(sz._Platelschik))
					fl = (sz.Dogovor.GetPersonIndex(sz._PlatelschikFor) == -1);
				if (!fl)
					sz._Dogovor = "";
			}

			UpdateNdsTable();
			Dogovor.RefreshRequired = true;
			NewDokumentOsnovanie.RefreshRequired = true;
			PasportSdelki.RefreshRequired = true;
			V3CS_RefreshOsnovaniya();
			//SummaRUR.Value = SummaRUR_SetValue();
		}


		private void Poluchatel_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sz._Poluchatel = e.NewValue;

			ClearInfo_Poluchatel();

			if (sz._Poluchatel.Equals(sz._Platelschik))
			{
				SwapPlatelshikPoluchatel();
				return;
			}


			sz._PoluchatelRS = "";
			sz._PoluchatelBank = "";
			sz._PoluchatelBankRS = "";
			sz._KorBank = "";

			bool fl = false;
			if (sz._Dogovor.Length > 0)
			{
				fl = (sz.Dogovor.GetPersonIndex(sz._Poluchatel) == -1);
				if (!fl && sz._PoluchatelFor.Length > 0 && !sz._PoluchatelFor.Equals(sz._Poluchatel))
					fl = (sz.Dogovor.GetPersonIndex(sz._PoluchatelFor) == -1);
				if (!fl)
					sz._Dogovor = "";
			}

			if (sz._Dogovor.Length > 0 && sz.Dogovor.GetPersonIndex(sz._Poluchatel) == -1)
				sz._Dogovor = "";

			if (e.NewValue.Length > 0)
			{
				PoluchatelRS.TryFindSingleValue();
				PoluchatelBankRS.TryFindSingleValue();
			}

			Dogovor.RefreshRequired = true;
			NewDokumentOsnovanie.RefreshRequired = true;
			PasportSdelki.RefreshRequired = true;
			SetRSFilter(sz._Poluchatel, sz._Dogovor);
			V3CS_RefreshOsnovaniya();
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
					PoluchatelBankRS.TryFindSingleValue();
				}
			}
			V3CS_RefreshPoluchatelRS();
		}

		private void PoluchatelBank_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sz._PoluchatelRS = "";
			sz._PoluchatelBankRS = "";
			sz._KorBank = "";
			sz._PoluchatelBank = e.NewValue;
			if (e.NewValue.Length > 0)
			{
				PoluchatelRS.TryFindSingleValue();
				PoluchatelBankRS.TryFindSingleValue();
			}
		}

		private void PoluchatelBankRS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (PoluchatelBankRS.DataSource.Rasporyaditel.Enabled = sz._PoluchatelBank.Length > 0)
				PoluchatelBankRS.DataSource.Rasporyaditel.Set(int.Parse(sz._PoluchatelBank));
			if (PoluchatelBankRS.DataSource.Hranitel.Enabled = sz._KorBank.Length > 0)
				PoluchatelBankRS.DataSource.Hranitel.Set(int.Parse(sz._KorBank));
		}

		private void PoluchatelBankRS_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sz._PoluchatelBankRS = e.NewValue;

			if (sz._PoluchatelBankRS.Length > 0)
			{
				Sklad2 rs = sz.PoluchatelBankRS;
				if (!rs.Unavailable)
				{
					sz._PoluchatelBank = rs._Rasporyaditel;
					sz._KorBank = rs._Hranitel;
				}
			}
			RefreshView();
		}

		private void KorBank_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue))
				return;

			sz._PoluchatelBankRS = "";
			sz._KorBank = e.NewValue;
			if (e.NewValue.Length > 0)
				PoluchatelBankRS.TryFindSingleValue();
			RefreshView();
		}

		private void Dogovor_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			V3CS_RefreshBudgetData();
			SetRSFilter(sz._Poluchatel, sz._Dogovor);
			CalculateNaznacheniePlatezha();
			PasportSdelki.RefreshRequired = true;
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
			V3CS_RefreshOsnovaniyaSumCheckRes();
			V3CS_RefreshNdsTotalCheck();
			V3CS_RefreshBudgetTotalCheck();
			CalculateNaznacheniePlatezha();
			//SummaRUR.Value = SummaRUR_SetValue();
			PasportSdelki.RefreshRequired = true;
		}

		#endregion

		protected override void CheckBeforeSave(Hashtable ht)
		{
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
				//SummaRUR.RefreshRequired = true)/;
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
		}


		//-----------------------------------------------------------------------------------------------------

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
				PoluchatelBankFilial.RefreshRequired =
				PoluchatelBankRS.RefreshRequired = PoluchatelBankName.RefreshRequired =
				PoluchatelRS.RefreshRequired = true;

			PoluchatelFor.RefreshRequired = Dogovor.RefreshRequired = true;
		}

		private void SetInfo_PlatelschikFor()
		{
			if (PlatelschikForFlag.Value.Equals("1"))
			{
				if (sz._Platelschik.Length == 0)
					return;

				sz._PlatelschikFor = sz._Platelschik;
				sz._Platelschik = "";
			}
			else
			{
				if (sz._PlatelschikFor.Length == 0)
					return;
				sz._Platelschik = sz._PlatelschikFor;
				sz._PlatelschikFor = "";
			}

			if (sz._Dogovor.Length > 0 && sz._PlatelschikFor.Length == 0)
				SetInfo_ByDogovor(sz._Dogovor);
		}

		private void SetInfo_PoluchatelFor()
		{
			if (PoluchatelForFlag.Value.Equals("1"))
			{
				if (sz._Poluchatel.Length == 0)
					return;

				sz._PoluchatelFor = sz._Poluchatel;
				sz._Poluchatel = "";
			}
			else
			{
				if (sz._PoluchatelFor.Length == 0)
					return;
				sz._Poluchatel = sz._PoluchatelFor;
				sz._PoluchatelFor = "";
			}
			sz._PoluchatelBank = sz._PoluchatelRS = "";

			if (sz._Dogovor.Length > 0 && sz._PoluchatelFor.Length == 0)
				SetInfo_ByDogovor(sz._Dogovor);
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
				if (!p.Checked)
					PlatelschikFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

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
				if (!p.Checked)
					PoluchatelFor.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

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
			if (sz._Platelschik.Equals(sz._PlatelschikFor))
				sz._PlatelschikFor = "";
			if (sz._Poluchatel.Equals(sz._PoluchatelFor))
				sz._PoluchatelFor = "";

		}

		private void BeforeSave_PersonFor()
		{
			if (sz._PlatelschikFor.Length == 0)
				sz._PlatelschikFor = sz._Platelschik;
			if (sz._PoluchatelFor.Length == 0)
				sz._PoluchatelFor = sz._Poluchatel;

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

			sz._PoluchatelBank = d.Store1.Hranitel.ID.ToString();
			sz._PoluchatelRS = d.Sklad1.ID.ToString();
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
			sz._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			CalculateNaznacheniePlatezha();
		}

		protected override void AutoCreateSZByPrevSZ(string _sz_prev, Dogovor d, string docId, string fieldID)
		{
			SZ1_ sz_prev = new SZ1_(_sz_prev);
			if (sz_prev.Unavailable || sz_prev.DataUnavailable)
				;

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
			//sz._Sklad2 = sz_prev._Sklad2;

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
			sz._PoluchatelBankRS = sz_prev._Sklad2;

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