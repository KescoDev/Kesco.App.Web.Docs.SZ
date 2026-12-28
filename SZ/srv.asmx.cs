using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Xml;


namespace documentAnaliz
{
	public class srv : System.Web.Services.WebService
	{

		protected System.Resources.ResourceManager resxData = Kesco.Lib.Web.DataObjectModel.Web.V3.DocPage.rc4DocPage;
		protected System.Resources.ResourceManager resxOwn = new System.Resources.ResourceManager(typeof(srv));

		public const string ПустоеПоле = "-------------------------------------------------------------------------------";

		DataTable dtTypes = null;


		public srv()
		{
			//CODEGEN: This call is required by the ASP.NET Web Services Designer
			InitializeComponent();
		}

		public string docSERVER = "";
		private void fillTypes()
		{
			dtTypes = new DataTable();
			SqlCommand cm = new SqlCommand();
			try
			{
				SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM ТипыДокументов",new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
				da.Fill(dtTypes);
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm, "t:unpayedDetail-->fillTypes" ) );
			}
		}


		[WebMethod]
		public string checkDocument(int docID)
		{
			string _ret="";
			SqlCommand cm= new SqlCommand("SELECT * FROM vwДокументы WHERE КодДокумента=@КодДокумента",new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
			cm.Parameters.Add("@КодДокумента",docID);
			cm.Connection.Open();
			try
			{
				SqlDataReader dr=cm.ExecuteReader();
				if (dr.HasRows) return "1";
				dr.Close();
				cm.CommandText = "sp_ПраваНаДокумент";
				cm.CommandType = CommandType.StoredProcedure;
				dr=cm.ExecuteReader();
				while(dr.Read())
					_ret += (_ret.Length>0?";":"")+ (string)dr[1];
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm ) );
			}

			return _ret;
		}

		
		class ОшибкаПроверки 
		{
			public string Поле			= String.Empty;
			public string Причина		= String.Empty;
			public string Параметры		= String.Empty;
		}

		[WebMethod]
		public string ValidateDocument(int docID)
		{
			StringBuilder sb = new StringBuilder("");
			SqlCommand cm = new SqlCommand();
			try
			{
				cm.CommandTimeout = 600;
				cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
				cm.Connection.Open();
				cm.CommandText = @"sp_Документы_ПроверкаДокумента";
				cm.CommandType = CommandType.StoredProcedure;
				cm.Parameters.Add("@КодДокумента",docID);
				cm.Parameters.Add("@БыстраяПроверка", 1);
				SqlDataReader dr = cm.ExecuteReader();
				if (dr.HasRows) 
				{
					
					string поле = ПустоеПоле;
					// откроем список
					sb.Append(@"
						<div style='position: relative; padding: 2px; height: 100%; overflow: auto;'>
						<ul style='list-style: square outside;margin-left: 5px; margin-top: 5px; padding-top: 0px;'>");
					while(dr.Read()) 
					{
						if (поле != dr["КодПоляДокумента"].ToString()) 
						{
							// закроем группу по полю
							if (поле != ПустоеПоле)
								sb.Append("</ul></li>");
							// откроем новую группу по полю
							sb.AppendFormat("<li><span style='font-weight: bold; font-size: 11px'>{0}</span> <ul style='list-style: none; padding-left: 0; margin-left: 0;'>", dr["ПолеДокумента"]);
							поле = dr["КодПоляДокумента"].ToString();
						}


						string reason = Kesco.Lib.Web.DataObjectModel.Web.V3.ResourceAccessor.GetNtfResourceString(dr["Сообщение"].ToString());

						sb.AppendFormat("<li style='color: red; font-size: 10px;'>- {0}</li>", reason);
					}
					// закроем последнюю группу по полю
					sb.Append("</ul></li>");
					// закроем список
					sb.Append("</ul></div>");
				}
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm ) );
				//throw new ApplicationException(String.Format("Возникла ошибка в процессе проверки документа. {0}", ex.Message));
				sb.AppendFormat("<div style='padding: 10px 5px; color: red;'>Невозможно проверить документ в текущий момент. Возникла ошибка приложения.</div>");
			}
			finally
			{
				cm.Connection.Close();
			}


			return sb.ToString();
		}

		[WebMethod]
		public string CreateTable(int type, string docType, int oID, int rID, 
			string dateFrom,
			string dateTo,
			string signers, bool allSigners, 
			string unsigners, bool allUnsigners,
			string employeeID,
			string culture)
		{

			if (culture != null && culture != String.Empty)
				System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo( culture );

			StringBuilder sb = new StringBuilder();

			SqlCommand cm = new SqlCommand();
			try
			{
//				if (oID == 506)
//					throw new Exception("TEST");
				Server.ScriptTimeout = 600;
				cm.CommandTimeout = 600;
				cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
				cm.Connection.Open();
				cm.CommandText = @"sp_СлужебныеЗапискиНаОплатуАнализ";
				cm.CommandType = CommandType.StoredProcedure;
				cm.Parameters.Add("@Тип", type + 10);
				if (employeeID != null && employeeID != String.Empty) 
					cm.Parameters.Add("@КодСотрудникаЗА", employeeID);
				if (docType != null && docType != String.Empty) 
					cm.Parameters.Add("@КодТипаДокумента", docType);
				cm.Parameters.Add("@КодЛица", oID);
				cm.Parameters.Add("@КодРесурса", rID);
				if (dateFrom != null && dateFrom != String.Empty)
					cm.Parameters.Add("@НачальнаяДата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dateFrom));
				if (dateTo != null && dateTo != String.Empty)
					cm.Parameters.Add("@КонечнаяДата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(dateTo));
				cm.Parameters.Add("@КодыПодписавших", signers);
				cm.Parameters.Add("@ВсеИзПодписавших", allSigners);
				cm.Parameters.Add("@КодыНеПодписавших", unsigners);
				cm.Parameters.Add("@ВсеИзНеПодписавших", allUnsigners);

//				if (System.Configuration.ConfigurationSettings.AppSettings["AnalizStartDate"] !=null)
//					cm.Parameters.Add("@НачалоАнализа", DateTime.Parse(System.Configuration.ConfigurationSettings.AppSettings["AnalizStartDate"]));
				

				SqlDataReader dr = cm.ExecuteReader();

				sb.Append("<TABLE>");
				var currencyFieldName = CurrencyFieldName(dr);
				while (dr.Read()) 				
					sb.Append(stringRow(dr, type, currencyFieldName));
				

				// читаем summary
				dr.NextResult();
				while(dr.Read()) 
				{
					sb.AppendFormat(@"
							<SUMMARY payerID='{0}' currencyID='{1}' total='{2}' />
							", 
							dr["КодПлательщика"], 
							dr["КодВалюты"],
							((decimal) dr["ОбщаяСумма"]).ToString("N")	
						);
				}

				dr.Close();
				sb.Append("</TABLE>");

			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm ) );
				throw ex;
			}
			finally
			{
				cm.Connection.Close();
			}

			return sb.ToString();
		}

		private string CurrencyFieldName(SqlDataReader reader)
		{
			var ret = "АббревиатураВалютыСлужебнойЗаписки";			
			var ret_new = "ЕдиницаИзмеренияВалютыСлужебнойЗаписки";


			DataTable schemaTable = reader.GetSchemaTable();
			bool hasColumn = schemaTable.Rows.Cast<DataRow>()
			    .Any(row => row["ColumnName"].ToString() == ret_new);
			if (hasColumn)
				ret = ret_new;

			return ret;
		}

//		private HtmlTableRow itemRow(SqlDataReader dr)
//		{
//
//			HtmlTableCell tc;
//			HtmlTableRow tr = new HtmlTableRow();
//
//			//tr.Attributes["class"] = (dr.Depth%2 ==0)?"gridItem":"gridItemA";
//
//			tr.Attributes["class"] = "gridItem";
//
//			tc = new HtmlTableCell();
//			tc.InnerText = dr[1].ToString();
//			tc.Width = "100";
//			tc.Align = "right";
//			tr.Cells.Add(tc);
//
//			return tr;
//		}

		private string stringRow(SqlDataReader dr, int type, string currencyFieldName)
		{
			string dd = "";

			if (dr["ДатаДокумента"] != DBNull.Value)
				dd = " от " +((DateTime)dr["ДатаДокумента"]).ToString("dd.MM.yyyy");

			StringBuilder sb = new StringBuilder();

			sb.AppendFormat("\n<TR class='personCurrencyOrder' documentID='{0}'>", dr["КодДокумента"]);
			sb.AppendFormat("\n\t<TD align='left' ><SPAN><A id='rowSZ_{0}' href='javascript: docView_show(\"{0}\")'>{1}</A></SPAN></TD>", dr["КодДокумента"], ((dr["НомерДокумента"].ToString()=="")?"б/н":("№ " + dr["НомерДокумента"].ToString())) +  dd);
			sb.AppendFormat("\n\t<TD align='left' ><A id='person_{0}' target='_blank' href='{3}?id={2}' >{1}</A></TD>", 
					dr["КодДокумента"],
					HttpUtility.HtmlEncode(dr["Получатель"].ToString()
				),
					dr["КодПолучателя"],
					Kesco.Lib.Web.DataObjectModel.Env.PersonsParameters["person_form"]
				);
			sb.AppendFormat("\n\t<TD align='left' ><NOBR>{0}</NOBR></TD>", ((DateTime)dr["ДатаОплаты"]).ToString("dd.MM.yyyy"));

			
			sb.AppendFormat("\n\t<TD align='right' class='gridItem' ><NOBR>{0}</NOBR></TD>", ((Decimal)dr["СуммаСлужебнойЗаписки"]).ToString("N") + " " + dr[currencyFieldName].ToString());

			

			sb.AppendFormat("\n\t<TD align='left' >{0}</TD>", HttpUtility.HtmlEncode(dr["НазначениеПлатежа"].ToString()));
			sb.AppendFormat("\n\t<TD align='left' ><NOBR><A id='п_{0}' target='_blank' href='{2}?id={1}' onmouseout='mouseOut();'  onmouseover='mouseOver({1});'>{3}</A></NOBR></TD>", 
						dr["КодДокумента"], 
						dr["Изменил"],
						Kesco.Lib.Web.DataObjectModel.Env.CorporateParameters["user_form"],
						dr["Сотрудник"]
				);
			sb.AppendFormat("\n\t<TD align='center' >{0}</TD>", String.Format(
				@"<nobr>
						<input type='image' class='warningImg' src='/styles/warning.gif' style='display: none;position: relative; cursor: pointer; top: 2px; visibility: hidden;' 
							title='Есть замечания по данному документу' 
							onclick='showWarning(this); this.focus(); return false;' /> {1} 
						<input class='cbxItem' type='checkbox' value='{0}' onclick='highlight(this);' />
						<span class='warning' style='display: none;'>{1}</span>
					</nobr>",
				dr["КодДокумента"],
				(char) 160
				));

			bool bSigned = dr["Подписал"] != DBNull.Value && ((int) dr["Подписал"]) == 1;
			bool bCompleted = (dr["РаботаЗавершена"] != DBNull.Value && ((int) dr["РаботаЗавершена"]) == 1);
			bool bCompletedByEmployee = (dr["РаботаЗавершенаРаботником"] != DBNull.Value && ((int) dr["РаботаЗавершенаРаботником"]) == 1);

			string signed = (bSigned)
				? String.Format("<table border='0' cellspacing='0' cellpadding='0'  style='border: 0px;'><tr><td style='border: 0px;'>{1}</td><td  style='border: 0px;'>{0}</td></tr></table>", 
						(!bCompleted && ((DateTime) dr["ПоследняяДатаПодписиСотрудника"]) == ((DateTime) dr["ПоследняяДатаПодписи"]))
							? String.Format("<input type='image' src='/styles/delete.gif' border='1' onclick='doSrvCmd(\"RemoveLastSignFromDocument\", \"{0}\"); return false;' title='{1}'/>", dr["КодДокумента"], resxOwn.GetString("RemoveSignHint"))
							: String.Empty,
						resxOwn.GetString("Signed")
					)
				: (bCompleted)
					? String.Empty
					: String.Format("<a href='javascript: void(0);' id='linkSignDoc_{0}' onclick='doSrvCmd(\"SignDocument\", \"{0}\", \"0\")' style='color: blue; '>{1}</a>", dr["КодДокумента"], resxData.GetString("cmdSign"));

			sb.AppendFormat("\n\t<TD align='center' ><NOBR>{0}</NOBR></TD>", signed);

			string completed = (bCompleted)
				? String.Format("<span ><table border='0' cellspacing='0' cellpadding='0' style='border: 0px;'><tr><td style='border: 0px;'>{1}</td><td style='border: 0px;'>{0}</td></tr></table></span>",
						(bCompletedByEmployee)
							? String.Format("<input type='image' src='/styles/delete.gif' border='1' onclick='doSrvCmd(\"RemoveLastSignFromDocument\", \"{0}\");return false;' title='{1}'/>", dr["КодДокумента"], resxOwn.GetString("RemoveSignHint"))
							: String.Empty,
						resxData.GetString("cmdSignFinal")
					)
				: String.Format("<a href='javascript: void(0);' onclick='doSrvCmd(\"SignDocument\", \"{0}\", \"1\")' style='color: blue; '>{1}</a>", dr["КодДокумента"], resxData.GetString("cmdSignFinal"));
			
			sb.AppendFormat("\n\t<TD align='center' ><NOBR>{0}</NOBR></TD>", completed);

            sb.AppendFormat("\n\t<TD align='left'>{0}</TD>", dr["Подписанты"].Equals(DBNull.Value) || string.IsNullOrEmpty(dr["Подписанты"].ToString())?"-": dr["Подписанты"].ToString());

			sb.Append("</TR>");

			return sb.ToString();
		}

		#region Component Designer generated code

		//Required by the Web Services Designer
		private IContainer components = null;

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if(disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#endregion

	}
}
