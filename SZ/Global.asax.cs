using System;
using System.Collections;
using Kesco;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Log;

namespace SZ
{
	public class Global : System.Web.HttpApplication
	{
		public static string domain
		{
			get
			{
				string d = System.Configuration.ConfigurationSettings.AppSettings["domain"];
				if (d == null || d.Length == 0)
				{
					string ex = "В web.config отсутствует параметр 'domain'";
					throw new Exception(ex);
				}
				return d;
			}
		}

		protected void Application_Start(Object sender, EventArgs e)
		{
			//первоначальная инициализация приложения
			LogModule log = new LogModule(Kesco.Lib.Web.Config.Settings.appName );
			log.Init(Kesco.Lib.Web.Config.Settings.smtpServer,Kesco.Lib.Web.Config.Settings.email_Support );
			log.OnDispose += new DisposeEventHandler(log_OnDispose);
			Kesco.Lib.Log.Logger.Init( log );
             
			Kesco.Lib.Web.Config.Env.DBM_Config = new Kesco.Lib.Web.Config.ConfigModule();
			Kesco.Lib.Web.Corporate.Env.DBM_Corporate = new CorporateModule();

			Kesco.Lib.Web.DataObjectModel.Env.Resources = new Kesco.Lib.Web.DataObjectModel.Business.V2.Resources.ResourcesModule();
			Kesco.Lib.Web.DataObjectModel.Env.Buh = new Kesco.Lib.Web.DataObjectModel.Business.V2.Buh.BuhModule();
			Kesco.Lib.Web.DataObjectModel.Env.Corporate = new Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate.CorporateModule();
			Kesco.Lib.Web.DataObjectModel.Env.Docs = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DocsModule();
			Kesco.Lib.Web.DataObjectModel.Env.BLines = new Kesco.Lib.Web.DataObjectModel.Business.V2.BudgetLines.BudgetLineModule();
			Kesco.Lib.Web.DataObjectModel.Env.Persons = new Kesco.Lib.Web.DataObjectModel.Business.V2.Persons.PersonsModule();
			Kesco.Lib.Web.DataObjectModel.Env.CashFlowItems = new Kesco.Lib.Web.DataObjectModel.Business.V2.CashFlowItems.CFIModule();
            Kesco.Lib.Web.DataObjectModel.Env.Errors = new Kesco.Lib.Web.DataObjectModel.Business.V2.Errors.ErrorModule();

        }


        private void log_OnDispose(LogModule sender)
		{
			sender.Init(Kesco.Lib.Web.Config.Settings.smtpServer,Kesco.Lib.Web.Config.Settings.email_Support );
		}


		protected void Session_Start(Object sender, EventArgs e)
		{
		}


		protected void Application_BeginRequest(Object sender, EventArgs e)
		{
			if (Request.Url.Host.IndexOf(domain) == -1)
			{
				UriBuilder uriBuilder = new UriBuilder(Request.Url);
				uriBuilder.Host = Server.MachineName + "." + domain;
				Response.Redirect(uriBuilder.Uri.ToString(), false);
			}
		}

		protected void Application_EndRequest(Object sender, EventArgs e)
		{
		}

		/// <summary>
		/// Handles the AuthenticateRequest event of the Application control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
		protected void Application_AuthenticateRequest(Object sender, EventArgs e)
		{
			if (Context.Request.UserHostAddress.Equals(Request.ServerVariables["LOCAL_ADDR"])) return;

			string auth = Context.Request.ServerVariables["HTTP_AUTHORIZATION"];

			if (auth != null && auth.Length > 0 && !(auth.Substring(0, 6).Equals("Basic ") || auth.Substring(0, 11).Equals("Negotiate Y"))) 
			{

				if (Request.Url.Scheme.Equals("http")) 
				{
	
					string url = Request.Url.ToString().Replace("http", "https");
					Response.Status = "302 Redirect";
					Response.AddHeader("Location", url);
					Response.End();

				} 
				else 
				{

					Response.Redirect("/errorPage.htm");

				}

			}


		} 

		protected void Application_Error(Object sender, EventArgs e)
		{
			Exception ex = Server.GetLastError();
			Kesco.Lib.Log.Logger.WriteEx( ex );
		}

		protected void Session_End(Object sender, EventArgs e)
		{
		}

		protected void Application_End(Object sender, EventArgs e)
		{
		}
	}
}