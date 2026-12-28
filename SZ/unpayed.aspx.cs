using Kesco.Lib.BaseExtention;

using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;

using sz.Controls;

using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace documentAnaliz
{
	public partial class unpayed : Kesco.Lib.Web.DataObjectModel.Web.V3.Page
	{
		protected static string RolesPermitted = "73,74";
		protected static string delimiter = ",";

		protected System.Resources.ResourceManager resx = new System.Resources.ResourceManager(
			"documentAnaliz.unpayed",
			System.Reflection.Assembly.GetExecutingAssembly()
			);



		SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
		SqlCommand cm = null;





		protected void Page_Load(object sender, System.EventArgs e)
		{
			Response.CacheControl = "no-cache";

			RolesDemand();

		}

		protected void RolesDemand()
		{
			Kesco.Lib.Web.DBManager.DBModule db = new Kesco.Lib.Web.DBManager.DBModule(Kesco.Lib.Web.Config.Settings.DS_user);
			string matches = db.ExecuteScalar(String.Format(@"
					SELECT COUNT(*)  оличество—овпадений 
					FROM »нвентаризаци€.dbo.fn_“екущие–оли() 
					WHERE  од–оли IN ({0})",
				RolesPermitted
				));
			if (matches == "0")
			{
				Response.Clear();
				Response.Write("ѕриложение недоступно. ќбратитесь к службе поддержки.");
				Response.End();
			}
		}

		protected override void V3_SaveState()
		{
			base.V3_SaveState();
		}


		private string “екстовоеѕредставление—татуса«аписки(int status)
		{
			switch (status)
			{
				case 1:
					return R("MemorandumStatus_NotFinished");
				case 2:
					return R("MemorandumStatus_FinishedNoFinOperations");
				case 3:
					return R("MemorandumStatus_FinishedNoPaymentDocs");
				case 4:
					return R("MemorandumStatus_Finished");
				default:
					return "? неизвестный статус служебной записки ?";
			}
		}

		private string “екстовоеѕредставление“ипа—л«аписки(string docType)
		{
			if (docType == null || docType == String.Empty)
				return R("MemorandumType_ALL");

			Kesco.Lib.Web.DocTypes.DocType documentType = new Kesco.Lib.Web.DocTypes.DocType(docType);

			return documentType._Name;

		}

		private string “екстовоеѕредставление—писка—отрудников(string employeeIDs)
		{
			if (employeeIDs == "")
				return R("NotSpecified");
			string[] ids = employeeIDs.Split(',');
			ArrayList names = new ArrayList();
			foreach (string s in ids)
			{
				if (s.Length == 0)
					continue;
				Kesco.Lib.Web.Corporate.Employee d = new Kesco.Lib.Web.Corporate.Employee(s);
				names.Add(d._Name);
			}

			return String.Join(", ", (string[])names.ToArray(typeof(string)));
		}

		private string RenderEmployeeList(string[] ids, string removeSrvCommand)
		{
			if (ids == null || ids.Length == 0)
				return "";
			System.IO.TextWriter w = new System.IO.StringWriter();

			w.Write("<TABLE cellspacing=\"0\" cellpadding=\"0\"   value=" + String.Join(",", ids) + ">");

			foreach (string s in ids)
			{
				if (s.Length == 0)
					continue;
				Kesco.Lib.Web.Corporate.Employee d = new Kesco.Lib.Web.Corporate.Employee(s);

				w.Write("<TR>");

				if (!IsPrintVersion)
					w.Write(@"<TD><IMG style=""cursor:hand;"" alt=""убрать из списка"" src=""/styles/removeFromList.gif"" onclick=""doSrvCmd('{1}','{0}')""></TD>", s, removeSrvCommand);

				w.Write("<TD>");

				if (!IsPrintVersion)
					w.Write(@"<A target=_blank href='" + Kesco.Lib.Web.Config.Settings.person_form + "?employeeid={0}' >", s);

				w.Write(d._Name);

				if (!IsPrintVersion)
					w.Write("</A>");

				w.Write("</TD>");

				w.Write("</TR>");
			}
			w.Write("</TABLE>");

			return w.ToString();
		}

		protected void «аполнить—писок«амещений—отрудника()
		{
			string sql = "SELECT * FROM dbo.fn_“екущий—отрудник()";
			using (Kesco.Lib.Web.DBManager.ReaderHelper rh = Kesco.Lib.Web.DataObjectModel.Env.Corporate.GetReaderHelper(sql))
			{
				while (rh.Reader.Read())
				{
					Kesco.Lib.Web.Corporate.Employee emp = new Kesco.Lib.Web.Corporate.Employee(rh.GetInt32(" од—отрудника").ToString());

					if (emp.Unavailable)
						continue;

					п—отрудник«а.Items.Add(rh.GetInt32(" од—отрудника").ToString(), emp._NameFull);
				}
				if (п—отрудник«а.Items.Count > 0)
					п—отрудник«а.Value = п—отрудник«а.Items.GetKey(0);

				if (п—отрудник«а.Items.Count < 2)
					—отрудник«а онтейнер.Visible = false;

			}
		}

		protected void «аполнить—татусы—лужебных«апискок()
		{
			п“ип.Items.Add("1", R("MemorandumStatus_NotFinished"));
			п“ип.Items.Add("4", R("MemorandumStatus_Finished"));
			п“ип.Items.Add("2", R("MemorandumStatus_FinishedNoFinOperations"));
			п“ип.Items.Add("3", R("MemorandumStatus_FinishedNoPaymentDocs"));

			пѕоискЌеподписанта_”словиеќбъединени€.Items.Add("0", R("SignsUnionCondition_AnyFromList"));
			пѕоискЌеподписанта_”словиеќбъединени€.Items.Add("1", R("SignsUnionCondition_AllFromList"));
			пѕодпись_”словиеќбъединени€.Items.Add("0", R("SignsUnionCondition_AnyFromList"));
			пѕодпись_”словиеќбъединени€.Items.Add("1", R("SignsUnionCondition_AllFromList"));
		}

		protected void «аполнить“ипы—лужебных«апискок()
		{
			//sz.Controls.DocTypeDsoEx dso = new sz.Controls.DocTypeDsoEx();
			//dso.IDs.Enabled = true;
			//dso.IDs.Inverse = true;
			//dso.IDs.Add(2350);
			//dso.ParentIDs.Enabled = true;
			//dso.ParentIDs.Add(2218);

			var sqlQuery = @"
SELECT * FROM “ипыƒокументов WHERE “ипƒокумента IS NOT NULL
AND ( NOT ( од“ипаƒокумента=2350))
AND (Parent=2218)
";

			п‘ильтр“ип—лужебной«аписки.Items.Add(
					"",
					R("MemorandumType_ALL")
				);



			using (Kesco.Lib.Web.DBManager.ReaderHelper rh = Kesco.Lib.Web.DataObjectModel.Env.Docs.GetReaderHelper(sqlQuery))
			{
				while (rh.Reader.Read())
					п‘ильтр“ип—лужебной«аписки.Items.Add(
						rh.GetInt32(" од“ипаƒокумента").ToString(),
						("ru".Equals(culture)) ? rh.GetString("“ипƒокумента").ToString() : rh.GetString("TypeDoc").ToString()
						);
			}
		}

		private void AddRecepient(string id)
		{
			Kesco.Lib.Web.Corporate.Employee d = new Kesco.Lib.Web.Corporate.Employee(id);

			if (d.Unavailable)
				return;

			string recipients = El.GetAttribute("recipientIDs").Trim();
			if (recipients != String.Empty)
			{
				// если уже добавлен, то выходим
				if (String.Concat(delimiter, recipients, delimiter)
					.IndexOf(String.Concat(delimiter, id, delimiter), 0) >= 0)
					return;

				// ƒобавл€ем в список через зап€тую
				recipients = String.Concat(recipients, delimiter, id);
			}
			else
				recipients = id;

			// сохраним.
			El.SetAttribute("recipientIDs", recipients);

		}

		private void distributionListBtn_Selected(Object sender, DistributionListSelectedEventArgs e)
		{
			sz.Controls.DistributionListUserDSO dso = new sz.Controls.DistributionListUserDSO();
			DataTable dt = dso.GetData(e.SelectedID);
			for (int i = 0; i < dt.Rows.Count; i++)
				AddRecepient(dt.Rows[i][" од—отрудника"].ToString());
			ќбновить—писок—отрудников();
			//EnsureCanSend();
		}

		private void NewRecepient_V3EV_Changed(Kesco.Lib.Web.DataObjectModel.Web.V3.KescoControl sender, Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventArgs e)
		{
			if (NewRecepient.Value.Length == 0)
				return;

			string newRecepient = NewRecepient.Value;
			string newRecepientText = NewRecepient.ValueText;
			NewRecepient.Value = String.Empty;

			AddRecepient(newRecepient);
			ќбновить—писок—отрудников();
			//EnsureCanSend();

		}

		protected override void V3_Init()
		{
			base.V3_Init();

			NewRecepient.DataSource.AccountDisabled.Enabled = true;


			if (!postRequest)
			{

				El.SetAttribute("recipientIDs", "");

				«аполнить—писок«амещений—отрудника();

				«аполнить—татусы—лужебных«апискок();

				«аполнить“ипы—лужебных«апискок();

				DateTime today = DateTime.Today;

				btnSendMessage.Value = R("Send");
				btnSendMessageAndRemoveFromWork.Value = R("SendAndRemoveFromWork");

				пѕодпись_”словиеќбъединени€.ValueInt = 0;
				пѕоискЌеподписанта_”словиеќбъединени€.ValueInt = 0;

				п»нтервал.DateFrom.ValueDateTime = today.AddDays(1 - today.Day);
				п»нтервал.DateTo.ValueDateTime = today;
				п»нтервал.ConditionType.ValueInt = 0;

			}

			distributionListBtn.Selected += new DistributionListSelectedEventHandler(distributionListBtn_Selected);

			NewRecepient.V3EV_Changed += new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(NewRecepient_V3EV_Changed);

			пѕодпись.DataSource.AccountDisabled.Enabled = true;
			пѕоискЌеподписанта.DataSource.AccountDisabled.Enabled = true;


			п—отрудник«а.V3EV_Changed += new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(п“ип_V3EV_Changed);

			п“ип.V3EV_Changed += new V3.ChangedEventHandler(п“ип_V3EV_Changed);
			п“ип.PreRender += new EventHandler(п“ип_PreRender);

			п»нтервал.ValueChanged += new EventHandler(п»нтервал_ValueChanged);

			п‘ильтрЅизнесѕроект.V3EV_Changed += new V3.ChangedEventHandler(п‘ильтрЅизнесѕроект_V3EV_Changed);
			п‘ильтр од«а€вки.V3EV_Changed += new V3.ChangedEventHandler(п‘ильтр од«а€вки_V3EV_Changed);
			п‘ильтр“ип—лужебной«аписки.V3EV_Changed += new V3.ChangedEventHandler(п‘ильтр“ип—лужебной«аписки_V3EV_Changed);

			пѕодпись.V3EV_Changed += new V3.ChangedEventHandler(пѕодпись_V3EV_Changed);
			пѕоискЌеподписанта.V3EV_Changed += new V3.ChangedEventHandler(пѕоискЌеподписанта_V3EV_Changed);

			флажокќтправить—ообщениеѕриѕодписании.V3EV_Changed += new V3.ChangedEventHandler(флажокќтправить—ообщениеѕриѕодписании_V3EV_Changed);
			флажок”далить»з–аботыѕриѕодписании.V3EV_Changed += new V3.ChangedEventHandler(флажок”далить»з–аботыѕриѕодписании_V3EV_Changed);

			V3EV_Closing += new EventHandler(unpayed_V3EV_Closing);

			//ss= El.GetAttribute("Signers");
			if (Request.HttpMethod == "GET")
			{
				NameValueCollection parameters = new NameValueCollection();
				parameters.Add("SZSigner", System.Configuration.ConfigurationSettings.AppSettings["SZSigner"]);
				Kesco.Lib.Web.Config.Env.DBM_Config.LoadParameters(CLID, parameters);

			}

			п“ип.RefreshRequired = true;


		}

		protected void CheckSignAndDoActions(string docID, bool confirmed)
		{
			int empForID = 0;
			if (п—отрудник«а.Value.Length > 0)
				empForID = п—отрудник«а.ValueInt;

			DateTime whenSigned = DocMessenger.GetLastTimeWhenSignedByEmployee(Int32.Parse(docID), empForID);

			TimeSpan difference = (DateTime.UtcNow - whenSigned);

			if (difference.TotalMinutes <= 3)
			{

				string recipientIDs = El.GetAttribute("recipientIDs").Trim();
				string message = Message.Value.Trim();
				string notification = String.Empty;

				if (флажокќтправить—ообщениеѕриѕодписании.Value == "1")
				{
					notification += SendMessage(docID, recipientIDs, message);
				}

				if (флажок”далить»з–аботыѕриѕодписании.Value == "1")
				{
					DocMessenger.RemoveDocumentFromWork(int.Parse(docID), empForID);
				}

				if (notification != String.Empty)
					V3CS_Alert(notification);
			}
		}

		protected void SignDocument(string docID, string completedSign)
		{
			if (флажокќтправить—ообщениеѕриѕодписании.Value == "1")
			{
				string recipientIDs = El.GetAttribute("recipientIDs").Trim();
				string message = Message.Value.Trim();

				if (recipientIDs.Length == 0)
				{
					V3CS_Alert(R("MSG_SpecifyMessageRecepients"));
					return;
				}
				else if (message.Length == 0)
				{
					V3CS_Alert(R("MSG_SpecifyMessageText"));
					return;
				}

			}
			V2.Docs.Doc doc = new V2.Docs.Doc(docID);
			if (doc.Unavailable)
			{
				V3CS_Alert(R("MSG_DocumentNotAccessible"));
				return;
			}

			if (DocumentIsValid(Int32.Parse(docID)))
			{
				string recipientIDs = El.GetAttribute("recipientIDs").Trim();
				string message = Message.Value.Trim();
				if (флажокќтправить—ообщениеѕриѕодписании.Value == "1")
				{
					if (recipientIDs.Length == 0)
					{
						V3CS_Alert(R("MSG_SpecifyMessageRecepients"));
						return;
					}
					else if (message.Length == 0)
					{
						V3CS_Alert(R("MSG_SpecifyMessageText"));
						return;
					}
				}

				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
				string empID = p._CurrentEmployee;
				string empForID = p._CurrentEmployee;
				if (п—отрудник«а.Value.Length > 0)
					empForID = п—отрудник«а.Value;

				try
				{
					string notification = String.Format("ƒокумент #{0} ({1}) подписан.", docID, FormatDocNumber(doc));

					DocMessenger.SignDocument(int.Parse(docID), int.Parse(empID), int.Parse(empForID), completedSign == "1");

					if (флажокќтправить—ообщениеѕриѕодписании.Value == "1")
					{
						notification += "\n\n" + SendMessage(docID, recipientIDs, message);
					}

					if (флажок”далить»з–аботыѕриѕодписании.Value == "1")
					{
						DocMessenger.RemoveDocumentFromWork(int.Parse(docID), int.Parse(empForID));
					}

					V3CS_Alert(notification);

					JS.Write(@"
							setTimeout(function() {{ refreshLevel(document.getElementById('rowSZ_{0}')); }}, 10);
						", docID
						);
				}
				catch (Exception ex)
				{
					string msg = String.Format("¬озникла ошибка во врем€ подписани€ документа #{0} ({1}) - {2}",
							docID,
							(doc._Number == String.Empty) ? "б/н" : FormatDocNumber(doc),
							ex.Message
						);
					Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException(msg, ex));
					V3CS_Alert(msg);

				}
			}
			else
			{
				string url = doc.Type._Url;
				JS.Write(@"
						var r = Kesco.windowShowModalDialog(
								'{1}?id={0}&noSign=0&readonly=yes&noSendMsg=yes',
								null,
								'help=no;dialogHeight=600px;dialogWidth=700px;center=yes;resizable=yes;scroll=yes;status=no;unadorned=yes;'
							);
						var doAction = {2};
						if (doAction && r) {{
							setTimeout(function() {{ doSrvCmdAsync('CheckSignAndDoActions', r.toString()) }}, 0);
						}}
						setTimeout(function() {{ refreshLevel(document.getElementById('rowSZ_{0}')); }}, 10);

						", docID, url,
						(флажокќтправить—ообщениеѕриѕодписании.Value == "1" || флажок”далить»з–аботыѕриѕодписании.Value == "1") ? "true" : "false"
					);
			}
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "CheckSignAndDoActions":
					CheckSignAndDoActions(ElCmd.GetAttribute("arg0"), true);
					break;
				case "RemoveLastSignFromDocument":
					RemoveLastSignFromDocument(ElCmd.GetAttribute("arg0"));
					break;
				case "SendMessageToDocList":
					SendMessageToDocList(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1") == "1");
					break;
				case "SignDocument":
					SignDocument(ElCmd.GetAttribute("arg0"), ElCmd.GetAttribute("arg1"));
					break;
				case "RemoveFromList":
					El.SetAttribute("recipientIDs", Regex.Replace(El.GetAttribute("recipientIDs"), "(^|,)" + ElCmd.GetAttribute("arg0") + "(,|$)", new MatchEvaluator(CapText)));
					ќбновить—писок—отрудников();
					//EnsureCanSend();
					break;
				case ("RemoveSigner"):
					El.SetAttribute("Signers", Regex.Replace(El.GetAttribute("Signers"), "(^|,)" + ElCmd.GetAttribute("arg0") + "(,|$)", new MatchEvaluator(CapText)));
					ќбновитьЁлементы”правлени€(true, false);
					break;
				case ("RemoveUnsigner"):
					El.SetAttribute("Unsigners", Regex.Replace(El.GetAttribute("Unsigners"), "(^|,)" + ElCmd.GetAttribute("arg0") + "(,|$)", new MatchEvaluator(CapText)));
					ќбновитьЁлементы”правлени€(false, true);
					break;
				case ("OpenLevel"):
					JS.Write(ElCmd.GetAttribute("arg0"));
					break;
				case ("PrepareAndSearch"):
					ToggleSearchControls(true);
					JS0.Write(@"
							document.all('tableCell').innerHTML={0};
							document.all('actionsButton').style.display = 'none';
							toggleSendMessageForm();
							setTimeout(function() {{ doSrvCmdAsync('Search'); }}, 100);
						",
						AddJSArg(String.Format("<center style='color: red; font-size: 15px;'>{0}</center>", R("Searching"))));
					break;
				case ("Search"):
					try
					{
						JS0.Write(@"
								document.all('tableCell').innerHTML={0};
								setTimeout(function() {{ openLevel2_All(); }}, 100);
								", AddJSArg(buildTable())
							);
					}
					catch
					{
						ToggleSearchControls(false);
						JS0.Write(@"
							document.all('tableCell').innerHTML={0};
							toggleSendMessageForm();
						",
							AddJSArg(""));
						throw;
					}
					break;
				case ("SearchComplete"):
					ToggleSearchControls(false);
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}

		protected void ToggleSearchControls(bool disabled)
		{
			JS0.Write(String.Format(@"document.all('btnSearch').disabled = {0};", disabled.ToString().ToLower()));

			п“ип.Disabled = disabled;
			п“ип.RefreshRequired = true;
			пѕодпись.Disabled = disabled;
			пѕодпись.RefreshRequired = true;
			пѕоискЌеподписанта.Disabled = disabled;
			пѕоискЌеподписанта.RefreshRequired = true;
			п‘ильтр“ип—лужебной«аписки.Disabled = disabled;
			п‘ильтр“ип—лужебной«аписки.RefreshRequired = true;
			п‘ильтрЅизнесѕроект.Disabled = disabled;
			п‘ильтрЅизнесѕроект.RefreshRequired = true;
			п‘ильтр од«а€вки.Disabled = disabled;
			п‘ильтр од«а€вки.RefreshRequired = true;
			п»нтервал.ConditionType.Disabled = disabled;
			п»нтервал.ConditionType.RefreshRequired = true;
			п»нтервал.DateFrom.Disabled = disabled;
			п»нтервал.DateFrom.RefreshRequired = true;
			п»нтервал.DateTo.Disabled = disabled;
			п»нтервал.DateTo.RefreshRequired = true;
		}

		static string CapText(Match m)
		{
			string _ret = "";
			if (m.Groups[1].Value == m.Groups[2].Value && m.Groups[2].Value == ",")
				_ret = ",";

			return _ret;
		}


		private string buildTable()
		{
			string s = "";
			bool exist = false;

			if (п“ип.Value.Length == 0)
			{
				п“ип.SetFocus();
				return "";
			}

			try
			{
				cn.Open();

				cm = new SqlCommand(@"sp_—лужебные«апискиЌаќплатујнализ", cn);

				Server.ScriptTimeout = 600;

				cm.CommandTimeout = 600;

				cm.CommandType = CommandType.StoredProcedure;

				if (п—отрудник«а.Value.Length > 0)
					cm.Parameters.Add("@ од—отрудника«ј", п—отрудник«а.ValueInt);

				if (Math.Abs(п»нтервал.ConditionType.ValueInt) == 1 && п»нтервал.DateTo.Value.Length > 0)
					cm.Parameters.Add("@Ќачальна€ƒата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(п»нтервал.DateTo.Value));
				else if (п»нтервал.DateFrom.Value.Length > 0)
					cm.Parameters.Add("@Ќачальна€ƒата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(п»нтервал.DateFrom.Value));

				if (п»нтервал.DateTo.Value.Length > 0)
					cm.Parameters.Add("@ онечна€ƒата", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(п»нтервал.DateTo.Value));

				if (п‘ильтр“ип—лужебной«аписки.Value.Length > 0)
					cm.Parameters.Add("@ од“ипаƒокумента", п‘ильтр“ип—лужебной«аписки.ValueInt);

				if (п‘ильтрЅизнесѕроект.Value.Length > 0)
					cm.Parameters.Add("@ одЅизнесѕроекта", п‘ильтрЅизнесѕроект.ValueInt);

				if (п‘ильтр од«а€вки.Value.Length > 0)
					cm.Parameters.Add("@ од«а€вки", п‘ильтр од«а€вки.ValueInt);

				if (El.GetAttribute("Signers") != String.Empty)
					cm.Parameters.Add("@ одыѕодписавших", El.GetAttribute("Signers"));

				cm.Parameters.Add("@¬се»зѕодписавших", пѕодпись_”словиеќбъединени€.ValueInt);

				if (El.GetAttribute("Unsigners") != String.Empty)
					cm.Parameters.Add("@ одыЌеѕодписавших", El.GetAttribute("Unsigners"));

				cm.Parameters.Add("@¬се»зЌеѕодписавших", пѕоискЌеподписанта_”словиеќбъединени€.ValueInt);

				cm.Parameters.Add("@“ип", п“ип.Value);

				SqlDataReader dr = cm.ExecuteReader();

				string cOrg = String.Empty;

				if (!dr.HasRows && Request.HttpMethod != "GET")
					s += String.Format("<TR><TD colspan='9' align='center'><br>{0}<br>&nbsp;</TD></TR>", R("NoData"));
				//V3CS_Alert("Ќет данных дл€ указаных параметров!!");

				exist = dr.HasRows;

				s += columnsRow();

				while (dr.Read())
				{

					if (cOrg != dr["ѕлательщик"].ToString())
					{
						s += headerRow(dr);
						cOrg = dr["ѕлательщик"].ToString();
					}

					s += itemRow(dr);
				}

				dr.Close();
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, cm, "t:unpayed-->buildTable");
			}
			finally
			{
				cn.Close();
			}

			string btnAlls = "";
			if (exist)
			{
				if (false && п“ип.ValueInt == 1)
					btnAlls = @"
							<a href='javascript: void(0);' onclick='signDocs(0);' >подписать<a> 
							| <a href='javascript: void(0);' onclick='signDocs(1);' >выполнено - работа завершена</a> 
						";
				//btnAlls += @"<input style=""BACKGROUND: url(/Styles/LevelOne.gif) buttonface no-repeat center center; WIDTH: 16px; HEIGHT: 16px;""  type=""button"" class='noprint' onclick='openLevel2_HideAll()'>";
				//btnAlls += @"<input style=""BACKGROUND: url(/Styles/LevelTwo.gif) buttonface no-repeat center center; WIDTH: 16px; HEIGHT: 16px;""  type=""button"" class='noprint' onclick='openLevel2_All();'>";
			}

			return
				btnAlls +
				//((exist)?string.Format(@"<nobr><img src='\styles\LevelOne.gif' onclick=""doSrvCmdAsync('OpenLevel',1,'');"" border=0><img src='\styles\LevelTwo.gif' onclick=""doSrvCmdAsync('OpenLevel',2,'{0}');"" border=0><nobr>",Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(colFunc)):"") +
				"<TABLE class='grid8' cellspacing='0' width='100%' style='border-top: silver 1px solid; border-left: silver 1px solid;'>" + s + "</TABLE>";
		}


		private string columnsRow()
		{
			return String.Format(@"
					<CAPTION class='printOnly'>
						<div style='margin-bottom: 10px; text-align: right;'>{21} {22}</div>
						<div style='font-size: 12pt;'>{6}</div>
						<div style='clear: both'>
							<span style='float: left;'>
								{7}: {0}
							</span>
							<span style='float: right;'>
								{8}: {1}
							</span>
						</div>
						<div style='clear: both'>
							<span style='float: left;'>
								{9}: {2}
							</span>
							<span style='float: right;'>
								{10}: {3}
							</span>
						</div>
						<div style='clear: both'>
							<span style='float: left;'>
								{11}: {4}
							</span>
							<span style='float: right;'>
								{12}: {5}
							</span>
						</div>
						<br>&nbsp;
					</CAPTION>
					<COLGROUP>
						<COL  WIDTH='10%'/>
						<COL  WIDTH='15%'/>
						<COL  WIDTH='5%'/>
					</COLGROUP>
					<COLGROUP>
						<COL  WIDTH='10%' align='right'/>
					</COLGROUP>
					<COLGROUP>
						<COL WIDTH='34%'/>
						<COL WIDTH='8%'/>
					</COLGROUP>
					<COLGROUP class='noprint'>
						<COL WIDTH='3%'/>
						<COL WIDTH='6%'/>
						<COL WIDTH='6%'/>
					</COLGROUP>
					<THEAD class='printEachPageTableHead'>
					<TR>
						<TH>{13}</TH>
						<TH>{14}</TH>
						<TH>{15}</TH>
						<TH>{16}</TH>
						<TH>{17}</TH>
						<TH>{18}</TH>                      
						<TH>
							<img src='/styles/email.gif' border='0'  />
						</TH>
						<TH>{19}</TH>
						<TH>{20}</TH>
                        <TH>{23}</TH>
					</TR>
					</THEAD>
					"
		, “екстовоеѕредставление—татуса«аписки(п“ип.ValueInt)
				, “екстовоеѕредставление“ипа—л«аписки(п‘ильтр“ип—лужебной«аписки.Value)
				, “екстовоеѕредставление»нтервалаƒл€ƒатыќплаты()
				, (п‘ильтрЅизнесѕроект.ValueText != String.Empty) ? п‘ильтрЅизнесѕроект.ValueText : R("NotSpecified")
				, “екстовоеѕредставление—писка—отрудников(El.GetAttribute("Signers"))
				, “екстовоеѕредставление—писка—отрудников(El.GetAttribute("Unsigners")), // 5
				R("PageTitle"),
				R("MemorandumStatus"),
				R("MemorandumType"),
				R("PaymentDate"),
				R("BusinessProject"),
				R("SignedBy"),
				R("NotSignedBy"), // 12
				R("CAPTION_NumberAndData"),
				R("CAPTION_Payee"),
				R("CAPTION_PaymentDate"),
				R("CAPTION_MemorandumSumma"),
				R("CAPTION_Description"),
				R("CAPTION_Creator"),
				R("CAPTION_Sign"),
				R("CAPTION_Finished"), // 20
				DateTime.Now.ToLongDateString(),
				DateTime.Now.ToShortTimeString(),
		R("CAPTION_Signers") //23
				);
		}

		private string “екстовоеѕредставление»нтервалаƒл€ƒатыќплаты()
		{
			string format1 = R("fromDate");
			string format2 = R("toDate");

			if (Math.Abs(п»нтервал.ConditionType.ValueInt) == 1)
				return п»нтервал.DateTo.Value.Length > 0 ? п»нтервал.DateTo.ValueDateTime.ToString("dd.MM.yyyy") : R("intervalNotSpecified");
			else
			{
				if (п»нтервал.DateFrom.Value.Length == 0 && п»нтервал.DateTo.Value.Length == 0)
					return R("intervalNotSpecified");
				return
					(п»нтервал.DateFrom.Value.Length > 0 ? String.Format(format1, п»нтервал.DateFrom.ValueDateTime.ToString("dd.MM.yyyy")) : String.Empty)
					+ " " +
					(п»нтервал.DateTo.Value.Length > 0 ? String.Format(format2, п»нтервал.DateTo.ValueDateTime.ToString("dd.MM.yyyy")) : String.Empty);
			}
		}

		private string headerRow(SqlDataReader dr)
		{
			return String.Format(@"
					<tbody class='person' personID='{1}'><TR><TD class='gridHeader' colspan='10' align='left' style='padding: 3px 3px 3px 20px; text-align: left !important; text-transform: uppercase; font-size: 12px; font-weight: bold;'>{0}</TD></TR></tbody>",
					dr["ѕлательщик"],
					dr[" одѕлательщика"]
				);
		}


		private string itemRow(SqlDataReader dr)
		{

			return String.Format(@"
					<tbody class='personGroup' personID='{0}' currencyID='{1}'>
					<TR class='personCurrencySummary gridItem'>
						<TD colspan='3' nowrap='nowrap'>
							<input type='checkbox' class='cbxGroup' onclick='doSelectAll(this.checked, getPersonGroupElement(this))' style='float: left; display: none;'>
							<img class='imgGroupToggle' src='/styles/plus.gif' onclick = 'openLevel2(this);' style='float: left; display: none;'>
							<span class='personGroupTools2' style='float: left; display: none;'
								><a href='javascript: void(0);' class='noprint' onclick='refreshLevel(this);'>обновить</a></span>
							<span style='font-weight: bold;'>{4}</span>
							&nbsp;
						</TD>
						<TD noWrap>
							<span style='font-weight: bold;'>
								<span class='personGroupTotal'>{2}</span> {3}
							</span>
						</TD>
						<TD colspan='6' nowrap>
							<span class='personGroupLoading'></span>&nbsp;
						</TD>
					</TR>
					</tbody>",
				dr[" одѕлательщика"],
				dr[CorrectFieldName(dr, " од¬алюты—лужебных«аписок", " од¬алюты—лужебной«аписки") ],
				((decimal)dr["—умма—лужебных«аписок"]).ToString("N"),

				dr[CorrectFieldName(dr, "јббревиатура¬алюты—лужебных«аписок", "≈диница»змерени€¬алюты—лужебной«аписки") ],
				dr[CorrectFieldName(dr, "¬алюта—лужебных«аписок", "¬алюта—лужебной«аписки")]

				);
		}

		private string CorrectFieldName(SqlDataReader reader, string name1, string name2)
		{
			var ret = name1;
			
			DataTable schemaTable = reader.GetSchemaTable();
			bool hasColumn = schemaTable.Rows.Cast<DataRow>()
			    .Any(row => row["ColumnName"].ToString() == name2);
			if (hasColumn)
				ret = name2;

			return ret;
		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{

		}
		#endregion

		private void п“ип_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//			JS0.Write(String.Format(@"
			//					document.all('rowActionsSendAndSign').style.display='{0}';
			//					", (п“ип.ValueInt == 1)?"block":"none")
			//				);
			ќбновитьЁлементы”правлени€();
			//			string view = "block";
			//			string dateCaption = "—рок оплаты по:";
			//			if (((Kesco.Lib.Web.DataObjectModel.Web.V3.List)sender).ValueInt !=1)
			//				view = "none";
			//			if (((Kesco.Lib.Web.DataObjectModel.Web.V3.List)sender).ValueInt == 3)
			//				dateCaption = "ƒата подписи по:";
			//			JS0.Write(@"
			//				document.all('rPodpis').style.display = '{0}';"
			//				,view, dateCaption);

			пѕодпись.RefreshRequired = true;
		}

		private void ќбновитьЁлементы”правлени€()
		{
			ќбновитьЁлементы”правлени€(false, false);
		}

		private void ќбновитьЁлементы”правлени€(bool обновить—писокѕодписантов, bool обновить—писокЌеѕодписантов)
		{
			JS.Write(@"
	document.all('actionsButton').style.display = 'none';
	document.all('tableCell').innerHTML = '';
	toggleSendMessageForm();
				"
				);
			if (обновить—писокѕодписантов)
			{
				string signers = El.GetAttribute("Signers").Trim();
				string[] ids = signers.Split(',');

				// ѕодписи_”словиеќбъединени€
				JS.Write(@"
	document.all('ѕодписи').innerHTML={0};",
					AddJSArg(RenderEmployeeList(ids, "RemoveSigner"))
					);

			}
			if (обновить—писокЌеѕодписантов)
			{
				string unsigners = El.GetAttribute("Unsigners").Trim();
				string[] uids = unsigners.Split(',');
				JS.Write(@"document.all('Ќеподписанты').innerHTML={0};",
						AddJSArg(RenderEmployeeList(uids, "RemoveUnsigner")),
						AddJSArg(uids.Length > 1 ? "block" : "none")
					);
			}
		}

		private void п»нтервал_ValueChanged(object sender, EventArgs e)
		{
			ќбновитьЁлементы”правлени€();
		}

		private void п‘ильтрЅизнесѕроект_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			ќбновитьЁлементы”правлени€();
		}

		private void п‘ильтр“ип—лужебной«аписки_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			ќбновитьЁлементы”правлени€();
		}

		private void пѕодпись_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			string newSigner = пѕодпись.Value;
			string newSignerText = пѕодпись.ValueText;
			пѕодпись.Value = "";
			пѕодпись.ValueText = "";

			string unsigners = El.GetAttribute("Unsigners").Trim();
			// если уже добавлен в неподписантов, то сообщение и выходим
			if (String.Concat(delimiter, unsigners, delimiter)
				.IndexOf(String.Concat(delimiter, newSigner, delimiter), 0) >= 0)
			{
				V3CS_Alert("—отрудник уже добавлен в список неподписавших.");
				return;
			}


			string signers = El.GetAttribute("Signers").Trim();

			if (signers != String.Empty)
			{
				// если уже добавлен, то выходим
				if (String.Concat(delimiter, signers, delimiter)
					.IndexOf(String.Concat(delimiter, newSigner, delimiter), 0) >= 0)
					return;

				// ƒобавл€ем в список через зап€тую
				signers = String.Concat(signers, delimiter, newSigner);
			}
			else
				signers = newSigner;

			El.SetAttribute("Signers", signers);

			ќбновитьЁлементы”правлени€(true, false);
		}


		private void флажокќтправить—ообщениеѕриѕодписании_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			JS.Write(@"toggleSendMessageForm();");
		}


		private void флажок”далить»з–аботыѕриѕодписании_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			JS.Write(@"toggleSendMessageForm();");
		}

		private void пѕоискЌеподписанта_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			string newUnsigner = пѕоискЌеподписанта.Value;
			string newUnsignerText = пѕоискЌеподписанта.ValueText;
			пѕоискЌеподписанта.Value = "";
			пѕоискЌеподписанта.ValueText = "";

			string signers = El.GetAttribute("Signers").Trim();
			// если уже добавлен в подписантов, то сообщение и выходим
			if (String.Concat(delimiter, signers, delimiter)
				.IndexOf(String.Concat(delimiter, newUnsigner, delimiter), 0) >= 0)
			{
				V3CS_Alert(R("ERR_EmployeeAlreadyAddedInSignedBys"));
				return;
			}

			string unsigners = El.GetAttribute("Unsigners").Trim();

			if (unsigners != String.Empty)
			{
				// если уже добавлен, то выходим
				if (String.Concat(delimiter, unsigners, delimiter)
					.IndexOf(String.Concat(delimiter, newUnsigner, delimiter), 0) >= 0)
					return;

				// ƒобавл€ем в список через зап€тую
				unsigners = String.Concat(unsigners, delimiter, newUnsigner);
			}
			else
				unsigners = newUnsigner;

			El.SetAttribute("Unsigners", unsigners);

			ќбновитьЁлементы”правлени€(false, true);
		}

		private void unpayed_V3EV_Closing(object sender, EventArgs e)
		{
			NameValueCollection col = new NameValueCollection();
			col.Add("SZSigner", El.GetAttribute("Signers"));
			Kesco.Lib.Web.Config.Env.DBM_Config.SaveParameters(CLID, col);
		}

		private void п“ип_PreRender(object sender, EventArgs e)
		{
			if (п“ип.Value.Length == 0)
			{
				п“ип.Ntf.Add(R("SelectMemorandumStatus"));
			}
		}

		protected void ќбновить—писок—отрудников()
		{
			JS.Write(@"
						document.all('RecepientsDIV').innerHTML={0};
					",
				AddJSArg(ќтрисовать—писок—отрудников(El.GetAttribute("recipientIDs")))
				);
		}


		private string ќтрисовать—писок—отрудников(string employeeIDs)
		{
			if (employeeIDs == "")
				return "";

			//			if (EmployeeStats == null) 
			//			{ 
			//				EmployeeStats = DocMessenger.GetEmployeeStatsOnDocuments(El.GetAttribute("docIDs"));
			//			}
			//
			System.IO.TextWriter w = new System.IO.StringWriter();

			string[] ids = employeeIDs.Split(',');

			bool followed = false;

			foreach (string s in ids)
			{
				if (s.Length == 0)
					continue;

				Kesco.Lib.Web.Corporate.Employee d = new Kesco.Lib.Web.Corporate.Employee(s);

				if (d.Unavailable)
					continue;

				w.Write(@"
						{4}<div style='position: relative; display: inline; padding-left: 15px; ' class='{2}'>
							<IMG style='cursor:hand; position: absolute; top: 0px; left: 0px; ' alt='убрать из списка'
								src='/styles/delete.gif' onclick='doSrvCmd(""RemoveFromList"", ""{0}"")'
							><A target=_blank href='{5}?employeeid={0}' >{3}{1}</a>
						</div>
						"
					, s
					, d._NameFull
					, (d._Status.Length > 0 && d._Status != "0") ? "emp_red" : ""
					, String.Empty //EmployeeStats.Contains(s) ? String.Format("<span style='float: right;'>{0} / {1}</span>", EmployeeStats[s].ToString(), El.GetAttribute("docCount")) : String.Empty
					, (followed) ? ", " : String.Empty
					, Kesco.Lib.Web.Config.Settings.person_form
					);

				followed = true;

			}
			w.Write("</TABLE>");

			return w.ToString();
		}

		public bool DocumentIsValid(int docID)
		{
			SqlCommand cm = new SqlCommand();
			try
			{
				cm.CommandTimeout = 600;
				cm.Connection = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
				cm.Connection.Open();
				cm.CommandText = @"sp_ƒокументы_ѕроверкаƒокумента";
				cm.CommandType = CommandType.StoredProcedure;
				cm.Parameters.Add("@ одƒокумента", docID);
				cm.Parameters.Add("@Ѕыстра€ѕроверка", 1);
				SqlParameter returnParameter = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
				returnParameter.Direction = ParameterDirection.ReturnValue;
				cm.Parameters.Add(returnParameter);

				cm.ExecuteNonQuery();
				return ((int)returnParameter.Value) == 0;
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException(ex.Message, ex, cm));
			}
			finally
			{
				cm.Connection.Close();
			}

			return false;
		}

		private string FormatDocNumber(V2.Docs.Doc doc)
		{
			DateTime docDate = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(doc._Date);
			return (doc._Number == String.Empty)
				? "б/н"
				: String.Format("є {0} от {1}", doc._Number, docDate.ToString("dd.MM.yyyy"));
		}

		//RemoveLastSignFromDocument
		protected void RemoveLastSignFromDocument(string docID)
		{
			V2.Docs.Doc doc = new V2.Docs.Doc(docID);
			if (doc.Unavailable)
				return;

			string docTitle = String.Format("#{0} ({1})", docID, FormatDocNumber(doc));

			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
			string empForID = p._CurrentEmployee;
			if (п—отрудник«а.Value.Length > 0)
				empForID = п—отрудник«а.Value;

			try
			{
				string notification = String.Format(R("MSG_RemoveLastSign_SignatureRemoved"), docTitle);

				DocMessenger.RemoveLastSignFromDocument(int.Parse(docID), int.Parse(empForID));

				V3CS_Alert(notification);

				JS.Write(@"
						setTimeout(function() {{ refreshLevel(document.getElementById('rowSZ_{0}')); }}, 10);
						", docID
					);
			}
			catch (Exception ex)
			{
				string msg = String.Format(R("ERR_RemoveLastSign_OnRemove"),
						docTitle,
						ex.Message
					);
				Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException(msg, ex));
				V3CS_Alert(msg);

			}
		}

		protected void SendMessageToDocList(string docIDs, bool removeFromWork)
		{
			string[] ids = docIDs.Split(',');
			string recipientIDs = El.GetAttribute("recipientIDs").Trim();
			string message = Message.Value.Trim();

			if (recipientIDs.Length == 0)
			{
				V3CS_Alert(R("MSG_SpecifyMessageRecepients"));
				return;
			}
			else if (message.Length == 0)
			{
				V3CS_Alert(R("MSG_SpecifyMessageText"));
				return;
			}
			else
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
				string empID = p._CurrentEmployee;
				string empForID = p._CurrentEmployee;
				ArrayList results = new ArrayList();

				if (п—отрудник«а.Value.Length > 0)
					empForID = п—отрудник«а.Value;

				foreach (string id in ids)
				{
					if (id == String.Empty)
						continue;
					string result = SendMessage(id, recipientIDs, message);
					if (result != null)
						results.Add(result);
					if (removeFromWork)
						DocMessenger.RemoveDocumentFromWork(int.Parse(id), int.Parse(empForID));
				}

				if (results.Count > 0)
				{
					V3CS_Alert(String.Join("\n", (string[])results.ToArray(typeof(string))));
				}
				JS.Write("doSearch();");
			}

		}

		private string SendMessage(string docID, string recipientIDs, string message)
		{

			Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

			string curEmpl = p._CurrentEmployee;

			V2.Docs.Doc doc = new V2.Docs.Doc(docID);

			if (doc.Unavailable)
				return String.Format(R("ERR_SendMessage_DocumentUnavailable"), docID);

			try
			{
				DocMessenger.SendMessage(int.Parse(docID), int.Parse(curEmpl), recipientIDs, message, true);
			}
			catch (Exception ex2)
			{
				Kesco.Lib.Log.Logger.WriteEx(ex2);

				return String.Format(R("ERR_SendMessage_OnSend"),
						docID,
						(doc._Number == String.Empty) ? "б/н" : FormatDocNumber(doc),
						ex2.Message
					);
			}

			return String.Format(R("MSG_SendMessage_MessageDelivered"),
					docID,
					(doc._Number == String.Empty) ? "б/н" : FormatDocNumber(doc)
				);
		}

		protected string R(string resourceString)
		{
			return resx.GetString(resourceString);
		}

		protected void п‘ильтр од«а€вки_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			п‘ильтр од«а€вки.DataSource.ResUser.Clear();
			if (!п‘ильтр од«а€вки.Value.IsNullEmptyOrZero())
				п‘ильтр од«а€вки.DataSource.ResUser.Add(п‘ильтр од«а€вки.Value);
		}
	}
}
