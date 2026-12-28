using System;
using System.Collections.Specialized;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using System.Resources;
using Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select;
using Kesco.Lib.Web.DBManager;
using StavkaNDS = Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select.StavkaNDS;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace SZ
{
	/// <Summary>
	/// Summary description for ClaimPosition.
	/// </Summary>
	public partial class SzPosition : EntityPage
	{
		#region Validator messages

		private string sEmptySumMsg = "Не указана сумма.";
		private string sNotPositiveSumMsg = "Сумма должна быть больше 0.";
		private string sEmptyNdsMsg = "Не указано ндс.";

		#endregion

		/// <summary>
		/// Сумма
		/// </summary>
		protected Number Sum;

		/// <summary>
		/// НДС
		/// </summary>
		protected Select NDS;

		private SZ_ sz;

		/// <summary>
		/// Объект с данными позиции
		/// </summary>
		public SZ_.Position pos;

		protected void RenderLabelText(System.IO.TextWriter w, string fieldName)
		{
			Kesco.Lib.Web.Corporate.ContextParams contex = new Kesco.Lib.Web.Corporate.ContextParams();
			if (contex._CurrentEmployee == string.Empty)
				return;

			string[] urlPart = Request.Url.AbsolutePath.Split('/');
			string pageName = urlPart[urlPart.Length - 1].Split('.')[0];
			string assemblyName = System.Reflection.Assembly.GetExecutingAssembly().FullName.Split(',')[0];
			string resourceFieldName = string.Format("{0}_{1}_{2}", pageName, fieldName, contex.CurrentEmployee._Language);
			ResourceManager rm = new ResourceManager(string.Format("{0}.{1}_LabelList", assemblyName, pageName), System.Reflection.Assembly.GetExecutingAssembly());

			string labelText = rm.GetString(resourceFieldName);
			if (labelText != null)
				w.WriteLine(labelText);
		}

		/// <summary>
		/// Инициализация страницы
		/// </summary>
		protected override void V3_Init()
		{
			base.V3_Init();

			pos = new SZ_.Position(entityID.ToString());
			pos.LongLiver = true;

			#region Инициализация контролов

			Sum.Binder = new Binder(pos, "_Sum");
			Sum.PreRender += new EventHandler(Sum_PreRender);
			Sum.V3EV_Changed += new ChangedEventHandler(Sum_V3EV_Changed);
			Sum.NextControl = NDS;

			NDS.Binder = new Binder(pos, "_NDS");
			NDS.V3EV_Changed += new ChangedEventHandler(NDS_V3EV_Changed);
			NDS.V3EV_BeforeSearch += new EventHandler(NDS_V3EV_BeforeSearch);
			NDS.PreRender += new EventHandler(NDS_PreRender);

			#endregion

			if (!postRequest)
			{
				ChannelRead();
				ChannelClose();
			}
			InitNdsFilter();

			if (Request.QueryString["lock"] == "1")
			{
				JS.Write("document.getElementById('btDelete').setAttribute('disabled', 'disabled');");
			}

			Sum.MinScale = sz.SummaField.DecimalScale;
			Sum.MaxScale = sz.SummaField.DecimalScale;

			#region Validators

			Sum.Validator = new RequiredValidator();
			NDS.Validator = new RequiredValidator();

			#endregion
		}

		protected string LabelConfirmDocs
		{
			get
			{
				return ResourceAccessor.GetResourceString("label", "confirm", Request.Url.AbsolutePath);
			}

		}
		protected string LabelDeleteDocs
		{
			get
			{
				return ResourceAccessor.GetResourceString("label", "delete", Request.Url.AbsolutePath);
			}

		}
		protected string LabelCloseDocs
		{
			get
			{
				return ResourceAccessor.GetResourceString("label", "Cancel", Request.Url.AbsolutePath);
			}

		}

		/// <summary>
		/// Инициализация фильтра
		/// </summary>
		private void InitNdsFilter()
		{
			V2.Docs.Doc doc = new V2.Docs.Doc(pos._Doc);

			if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ1))
				sz = new SZ1_(pos._Doc);
			else if (doc._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._SZ2))
				sz = new SZ2_(pos._Doc);


			if (sz == null)
				return;

			StavkaNDS dsoStavkaNds;
			NDS.DataSource = dsoStavkaNds = new StavkaNDS();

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
			//--------------------------------------------------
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

			if (pos._Nds.Length == 0)
			{
				V3CS_Alert(sEmptyNdsMsg);
				NDS.SetFocus();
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

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sz._Positions);
			if (!col.Contains(pos._ID))
				col.Add(pos._ID);
			sz._Positions = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ChannelWrite();
			JS.Write("window.returnValue='1';window.close();");
		}

		/// <summary>
		/// Обработка события удаления введеных данных
		/// </summary>
		private void Delete()
		{
			JS.Write("window.returnValue='2';window.close();");
		}

		/// <summary>
		/// Обновить сумму НДС
		/// </summary>
		private void V3CS_RefreshNdsSum()
		{
			StringWriter w = new StringWriter();
			RenderNDSSum(w);
			JS.Write("document.getElementById('NDSSum').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderButtons(System.IO.TextWriter w)
		{
			w.Write("<input id=\"btAccept\" style=\"text-align:right;BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px\" onclick=\"if(document.activeElement==this) doSrvCmd(\"Accept\");\" type=\"button\" value={0}>", ResourceAccessor.GetResourceString("label", "confirm", Request.Url.AbsolutePath));
			w.Write("<input id=\"btDelete\" style=\"text-align:right;BACKGROUND: url(/Styles/delete.gif) buttonface no-repeat left center; HEIGHT: 25px\" onclick=\"if(document.activeElement==this) doSrvCmd(\"Delete');\" type=\"button\" value={0}>", ResourceAccessor.GetResourceString("label", "delete", Request.Url.AbsolutePath));
			w.Write("<input id=\"btCancel\" style=\"text-align:right;BACKGROUND: url(/Styles/cancel.gif) no-repeat left center; HEIGHT: 25px\" onclick=\"if(document.activeElement==this) window.close();\" type=\"button\" value={0}>", ResourceAccessor.GetResourceString("label", "Cancel", Request.Url.AbsolutePath));

			//w.Write("<input type=button\" style=\"BACKGROUND: buttonface url(/Styles/cancel.gif) no-repeat left center; height:25px;\" id=\"btCancel\" onclick=\"if(document.activeElement==this) window.close();\"");
			//w.Write(" value=\"  {0}\">",ResourceAccessor.GetResourceString("label", "Cancel", Request.Url.AbsolutePath));
		}

		#region Events

		private void NDS_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			InitNdsFilter();
		}

		/// <summary>
		/// Обработчик события изменения значения НДС
		/// </summary>
		/// <param name="sender">Отправитель</param>
		/// <param name="e">Аргументы</param>
		private void NDS_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			pos._Nds = (NDS.Value.Length != 0) ? Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(NDS.ValueInt, 0) : string.Empty;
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

		/// <summary>
		/// Обработчик события отрисовки контрола "НДС"
		/// </summary>
		/// <param name="sender">Отправитель</param>
		/// <param name="e">Аргументы</param>
		private void NDS_PreRender(object sender, EventArgs e)
		{
			V3CS_RefreshNdsSum();

			var posNds = pos._Nds.Length > 0 ? pos.Nds : null;
			if (posNds == null)
				return;

			var validatFrom = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(posNds._ValidAtFrom);
			var validatTo = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(posNds._ValidAtTo);

			if (!(validatFrom <= sz.DateForNds && validatTo > sz.DateForNds))
				NDS.Ntf.Add("не действует на дату документа ");
		}

		/// <summary>
		/// Обработчик события отрисовки контрола "Сумма"
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void Sum_PreRender(object sender, EventArgs e)
		{
			V3CS_RefreshNdsSum();
		}

		/// <summary>
		/// Обработчик отрисовки "Сумма НДС"
		/// </summary>
		/// <param name="w"></param>
		protected void RenderNDSSum(TextWriter w)
		{
			try
			{
				StavkaNds stavka = new StavkaNds(NDS.Value);
				decimal ndsFromTotal = Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(stavka.GetNdsFromTotal(Sum.ValueDecimal.ToString()));
				pos._SumNds = ndsFromTotal.ToString("N");
			}
			catch
			{
				pos._SumNds = "0";
			}
			w.WriteLine(string.Format(@"<span  align='right' width='100%'>{0}</span>", pos._SumNds));
		}

		#endregion
	}
}