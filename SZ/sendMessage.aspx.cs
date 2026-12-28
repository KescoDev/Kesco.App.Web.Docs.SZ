using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
using sz.Controls;

namespace sz
{
	/// <summary>
	/// Summary description for signDocs.
	/// </summary>
	public partial class sendMessagePage : Kesco.Lib.Web.DataObjectModel.Web.V3.Page
	{
		protected const string ОбычнаяПодпись = "0";
		protected const string ЗавершающаяПодпись = "1";

		protected const string ПодписатьИОтправитьСообщение = "Подписать и отправить сообщение";
		protected const string ПодписатьБезСообщения = "Подписать без сообщения";
		protected const string ОтправитьСообщение = "Отправить сообщение";

		protected static string delimiter = ",";

		protected HybridDictionary EmployeeStats = null;

		private static string CapText(Match m)
		{
			string _ret = "";
			if (m.Groups[1].Value==m.Groups[2].Value &&m.Groups[2].Value==",")	_ret=",";

			return _ret;
		}




		protected void Page_Load(object sender, System.EventArgs e)
		{
			// Put user code to initialize the page here
			Response.CacheControl = "no-cache";
			
		}

		protected override void V3_SaveState()
		{

			base.V3_SaveState();
		}

		protected void ОбновитьСписокСотрудников()
		{
			JS.Write(@"
						document.getElementById('RecepientsDIV').innerHTML={0};
					", 
					AddJSArg(ОтрисоватьСписокСотрудников(El.GetAttribute("recipientIDs")))
				);
		}


		protected override void V3_Init()
		{
			base.V3_Init ();
			
			NewRecepient.DataSource.AccountDisabled.Enabled = true;

			distributionListBtn.Selected += new DistributionListSelectedEventHandler(distributionListBtn_Selected);
			NewRecepient.V3EV_Changed += new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(NewRecepient_V3EV_Changed);
			Message.V3EV_Changed += new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(Message_V3EV_Changed);
			
			if(!postRequest) 
			{
				El.SetAttribute("recipientIDs", "");
				
				StringCollection docIDs = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(Request["ids"]);
				StringCollection uniqueDocIDs = new StringCollection();
				foreach(string id in docIDs)
					if (!uniqueDocIDs.Contains(id)) uniqueDocIDs.Add(id);
				
				string ids = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(uniqueDocIDs);
				El.SetAttribute("docIDs", ids);
				El.SetAttribute("docCount", uniqueDocIDs.Count.ToString());

				EmployeeStats = DocMessenger.GetEmployeeStatsOnDocuments(ids);

				foreach(object s in EmployeeStats.Keys) AddRecepient(s.ToString());

				ОбновитьСписокСотрудников();
				string sign = (Request["sign"] == null)?"-1":Request["sign"];
				El.SetAttribute("sign", sign);
				warning.Visible = false;
				switch (sign) 
				{
					case ОбычнаяПодпись: 
						Message.Value = "Согласен(на), оплатить";
						pageTitle.InnerText = "Подписать документ(ы) и отправить сообщение";
						btnSignAndSend.Value = "Подписать и отправить сообщение";
						break;
					case ЗавершающаяПодпись: 
						warning.Visible = true;
						Message.Value = "Выполнено, работа завершена";
						pageTitle.InnerText = "Подписать документ(ы) и отправить сообщение";
						btnSignAndSend.Value = "Подписать";
						break;
					default:
						pageTitle.InnerText = "Отправить сообщение";
						btnSignAndSend.Value = "Отправить сообщение";
						break;
				}
				EnsureCanSend();
			}

		}

		private void SignAndSend()
		{
			string sign = El.GetAttribute("sign");
			string message = Message.Value.Trim();

			if(sign != ЗавершающаяПодпись && message.Length==0)
			{
				V3CS_Alert("Введите текст сообщения!");
				return;
			}

			string recipientIDs = El.GetAttribute("recipientIDs");
			if (sign != ЗавершающаяПодпись && recipientIDs.Length == 0)
			{
				V3CS_Alert("Введите получателей сообщения!");
				return;
			}
			
			try 
			{

				string[] ids = Request.QueryString["ids"].Split(',');
			
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

				string curEmpl = p._CurrentEmployee;

				foreach(string id in ids)
				{
					if (id == String.Empty) continue;
					V2.Docs.Doc doc = new V2.Docs.Doc(id);
					if(doc.Unavailable)
						continue;

					try 
					{
							switch (sign) 
							{
								case ОбычнаяПодпись: 
								case ЗавершающаяПодпись: 
									DocMessenger.SignDocument(int.Parse(id), int.Parse(curEmpl), int.Parse(curEmpl), sign == ЗавершающаяПодпись);
									break;
								default:
									break;
							}
					} 
					catch (Exception ex) 
					{
						throw new Exception(String.Format("Не удалось подписать документ #{0} ({1})", 
									id, 
									(doc._Number == String.Empty) ? "б/н" : ("№ " + doc._Number + " от " + doc._Date)
								), 
								ex
							);
					}

					try 
					{
						if (recipientIDs.Length > 0 && message.Length > 0)
						DocMessenger.SendMessage(int.Parse(id), int.Parse(curEmpl), recipientIDs, message, true);
					} 
					catch (Exception ex2) 
					{
						throw new Exception(String.Format("Не удалось отправить сообщение по документу #{0} ({1})", 
									id, 
									(doc._Number == String.Empty) ? "б/н" : ("№ " + doc._Number + " от " + doc._Date)
								), 
								ex2
							);
					}

				}

				JS0.Write(@" DialogPageReturn('1', 0); ");
			} 
			catch 
			{
				//JS.Write("window.close();");
				throw;
			}

			
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "RemoveFromList":
					El.SetAttribute("recipientIDs", Regex.Replace(El.GetAttribute("recipientIDs"),"(^|,)"+	ElCmd.GetAttribute("arg0")+"(,|$)", new MatchEvaluator(CapText)));
					ОбновитьСписокСотрудников();
					EnsureCanSend();
					break;
				case "Sign":
					SignAndSend();
					break;
				default:
					base.V3_ProcessClientCommand (name);
					break;
			}
		}

		
		private void distributionListBtn_Selected(Object sender, DistributionListSelectedEventArgs e)
		{
			sz.Controls.DistributionListUserDSO dso = new sz.Controls.DistributionListUserDSO();
			DataTable dt = dso.GetData(e.SelectedID);
			for(int i=0; i < dt.Rows.Count; i++)
				AddRecepient(dt.Rows[i]["КодСотрудника"].ToString());
			ОбновитьСписокСотрудников();
			EnsureCanSend();
		}

		private void Message_V3EV_Changed(Kesco.Lib.Web.DataObjectModel.Web.V3.KescoControl sender, Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventArgs e)
		{
			EnsureCanSend();
		}
		
		private void NewRecepient_V3EV_Changed(Kesco.Lib.Web.DataObjectModel.Web.V3.KescoControl sender, Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventArgs e)
		{
			if(NewRecepient.Value.Length==0) return;
			
			string newRecepient = NewRecepient.Value;
			string newRecepientText = NewRecepient.ValueText;
			NewRecepient.Value = String.Empty; 

			AddRecepient(newRecepient);
			ОбновитьСписокСотрудников();
			EnsureCanSend();

		}

		private void AddRecepient(string id)
		{
			Kesco.Lib.Web.Corporate.Employee d = new Kesco.Lib.Web.Corporate.Employee(id);

			if (d.Unavailable) return;

			string recipients = El.GetAttribute("recipientIDs").Trim();
			if (recipients != String.Empty) 
			{	
				// если уже добавлен, то выходим
				if(String.Concat(delimiter, recipients, delimiter)
					.IndexOf(String.Concat(delimiter, id, delimiter), 0) >= 0)
					return;

				// Добавляем в список через запятую
				recipients = String.Concat(recipients, delimiter, id);
			}
			else recipients = id;
			
			// сохраним.
			El.SetAttribute("recipientIDs", recipients);

		}

		private void EnsureCanSend() 
		{
			bool disabled = false;
			string recipients = El.GetAttribute("recipientIDs").Trim();
			string sign = El.GetAttribute("sign");
			string buttonCaption = ОтправитьСообщение;
			if (sign == ЗавершающаяПодпись) 
			{
				if (recipients == String.Empty || Message.Value == String.Empty)
					buttonCaption = ПодписатьБезСообщения;
				else
					buttonCaption = ПодписатьИОтправитьСообщение;
			}
			else 
			{
				disabled = (recipients == String.Empty || Message.Value == String.Empty);
				if (sign == "0") buttonCaption = ПодписатьИОтправитьСообщение;
			}

			JS0.Write(String.Format(@" 
						//document.getElementById('btnSignAndSend').disabled = {0}; 
						document.getElementById('btnSignAndSend').value = '{1}';
					", 
					disabled.ToString().ToLower(), 
					buttonCaption)
				); 
		}

		private void AddRecepients(int[] ids)
		{
			if (ids == null || ids.Length == 0) return;
			for(int i = 0; i < ids.Length; i++)
				AddRecepient(ids[i].ToString());
			ОбновитьСписокСотрудников();
		}

		private string ОтрисоватьСписокСотрудников(string employeeIDs)
		{
			if (employeeIDs == "") return "";

			if (EmployeeStats == null) 
			{ 
				EmployeeStats = DocMessenger.GetEmployeeStatsOnDocuments(El.GetAttribute("docIDs"));
			}

			System.IO.TextWriter w = new System.IO.StringWriter();

			string[] ids = employeeIDs.Split(',');

			foreach(string s in ids)
			{
				if (s.Length==0) continue;

				Kesco.Lib.Web.Corporate.Employee d = new Kesco.Lib.Web.Corporate.Employee(s);

				if (d.Unavailable) continue;

				w.Write(@"
						<div style='clear: both; padding: 2px 3px;' class='{2}'>
							<IMG style='cursor:hand; float: left; top: 2px;' alt='убрать из списка'
								src='/styles/removeFromList.gif' onclick='doSrvCmd(""RemoveFromList"", ""{0}"")'>
							{3}
							<span>{1}</span>
						</div>
						"
						, s
						, d._NameFull
						, (d._Status.Length > 0 && d._Status != "0")?"emp_red":""
						, EmployeeStats.Contains(s) ? String.Format("<span style='float: right;'>{0} / {1}</span>", EmployeeStats[s].ToString(), El.GetAttribute("docCount")) : String.Empty
					);


			}
			w.Write("</TABLE>");

			return w.ToString();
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
	}

}
