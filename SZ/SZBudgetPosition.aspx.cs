using System.Collections.Specialized;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;


namespace SZ
{
	public partial class SZBudgetPosition  : EntityPage
	{
		# region Validator messages

		private string sEmptySumMsg = "Не указана сумма.";
		private string sNotPositiveSumMsg = "Сумма должна быть больше 0.";
		private string sEmptyBLineMsg = "Не указана статья бюджета.";

		#endregion

		/// <summary>
		/// Сумма
		/// </summary>
		protected Number Sum;

		/// <summary>
		/// НДС
		/// </summary>
		protected BudgetLine BLine;

		/// <summary>
		/// Объект с данными позиции
		/// </summary>
		public BudgetPosition pos;

		private SZ_ sz;
		/// <summary>
		/// Инициализация страницы
		/// </summary>
		protected override void V3_Init()
		{
			base.V3_Init();

			pos = new BudgetPosition(entityID.ToString());
			pos.LongLiver = true;

			Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc doc = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc(pos._Doc);
			
			if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ1))
				sz = new SZ1_(pos._Doc);
			else if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ2))
				sz = new SZ2_(pos._Doc);

			#region Инициализация контролов

			Sum.Binder = new Binder(pos, "_Sum");
			Sum.V3EV_Changed += new ChangedEventHandler(Sum_V3EV_Changed);
			Sum.NextControl = BLine;

			BLine.Binder = new Binder(pos, "_Budget");
			BLine.V3EV_Changed += new ChangedEventHandler(BLine_V3EV_Changed);

			
			
			#endregion

			if (!postRequest)
			{
				ChannelRead();
				ChannelClose();
			}

			
			BLine.V3EV_BeforeSearch+=new System.EventHandler(BLine_V3EV_BeforeSearch);
			

			if (pos._Sum.Length > 0)
				BLine.SetFocus();
			if (Request.QueryString["lock"] == "1")
				Sum.ReadOnly = true;
			
			#region Validators

			Sum.Validator = new RequiredValidator();
			BLine.Validator = new RequiredValidator();

			#endregion
		}

		private void BLine_V3EV_BeforeSearch(object sender, System.EventArgs e)
		{	
			string budgetLineRoot = GetDogovorBudgetLine();
			if (budgetLineRoot.Length != 0)
			{
				BLine.DataSource.Root.Add(int.Parse(budgetLineRoot));
				BLine.DataSource.Root.Enabled=BLine.DataSource.Root.Fixed=(BLine.DataSource.Root.Count>0);
			}
		}

		private string GetDogovorBudgetLine()
		{
			Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc doc = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc(pos._Doc);
			SZ_ sz = null;
			
			if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ1))
				sz = new SZ1_(pos._Doc);
			else if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ2))
				sz = new SZ2_(pos._Doc);
			else if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ3))
				sz = new SZ3_(pos._Doc);

			if (sz == null)
				return string.Empty;

			Dogovor dogovor = null;
			if (sz._Dogovor.Length != 0)
				dogovor = new Dogovor(sz._Dogovor);

			if (dogovor != null && dogovor._BudgetLine.Length != 0)
				return dogovor._BudgetLine;

			return string.Empty;
		}

		/// <summary>
		/// Обработка команд со стороны клиента
		/// </summary>
		/// <param name="name">Имя команды</param>
		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "Accept":
					Accept();
					break;
				case "Delete":
					Delete();
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}

		/// <summary>
		/// Проверка валидности формы
		/// </summary>
		/// <returns>Результат проверки</returns>
		private bool PreSave()
		{
			if (pos._Sum.Length == 0)
			{
				V3CS_Alert(sEmptySumMsg);
				Sum.SetFocus();
				return false;
			}
			else if (Sum.ValueDouble <= 0)
			{
				V3CS_Alert(sNotPositiveSumMsg);
				Sum.SetFocus();
				return false;
			}

			if (pos._Budget.Length == 0)
			{
				V3CS_Alert(sEmptyBLineMsg);
				BLine.SetFocus();
				return false;
			}

			return true;
		}

		/// <summary>
		/// Обратка события подтверждения введеных данных
		/// </summary>
		private void Accept()
		{
			if (!PreSave())
				return;

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sz._BudgetPositions);
			if (!col.Contains(pos._ID))
				col.Add(pos._ID);
			sz._BudgetPositions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ChannelWrite();
			JS.Write("window.returnValue='1';window.close();");
		}

		/// <summary>
		/// Обработка события удаления введеных данных
		/// </summary>
		private void Delete()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sz._BudgetPositions);

			for (int i = col.Count - 1; i >= 0; i--)
				if (col[i].Equals(pos._ID))
					col.RemoveAt(i);

			sz._BudgetPositions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ChannelWrite();
			JS.Write("window.returnValue='1';window.close();");
		}


		#region Events

		/// <summary>
		/// Обработчик события изменения значения НДС
		/// </summary>
		/// <param name="sender">Отправитель</param>
		/// <param name="e">Аргументы</param>
		private void BLine_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			pos._Budget = (BLine.Value.Length != 0) ? Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(BLine.ValueInt, 0) : string.Empty;
		}

		/// <summary>
		/// Обработчик события изменения значения суммы
		/// </summary>
		/// <param name="sender">Отправитель</param>
		/// <param name="e">Аргументы</param>
		private void Sum_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (Sum.Value.Length != 0)
			{
				if (Sum.ValueDecimal > 0)
					pos._Sum = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Sum.ValueDecimal, 0);
				else
					pos._Sum = e.OldValue;
				
			}
			else
				pos._Sum = string.Empty;
		}

				
		#endregion
	}
}