using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Web;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DataObjectModel.Web.V3.Renderers.DocForm;

namespace sz.Handlers
{
    public class AutoSZ : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            if (context.Request.QueryString["contractId"] == null ||
                context.Request.QueryString["contractId"].Length == 0
                || context.Request.QueryString["docId"] == null || context.Request.QueryString["docId"].Length == 0)
            {
                string errMsg = "Неправильный вызов формы автосоздания служебной записки!";
                string errBody=
                string.Format(
                    "{0} Переданы не все параметры contractId='{1}';docId='{2}'.",
                    errMsg,
                    context.Request.QueryString["contractId"], 
                    context.Request.QueryString["docId"]);
                context.Response.Write(errBody);
                Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.LogicalException(errMsg, errBody, System.Reflection.Assembly.GetExecutingAssembly().GetName(), Kesco.Lib.Log.Priority.Error));
                context.Response.End();
                return;
            }
            string _docId = context.Request["docId"];
            string _contractId = context.Request["contractId"];
            string _filedId = "";
            string _url = "";
            Kesco.Lib.Web.DocTypes.DocType dType = null;
            
            Dogovor d = new Dogovor(_contractId);
            if (d.Unavailable || d.DataUnavailable)
            {
                context.Response.Write(string.Format("Договор с кодом {0} не найден или не имеет электронной формы!", _contractId));
                context.Response.End();
                return;
            }

            Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc doc =
                new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc(_docId);
            if (d.Unavailable)
            {
                context.Response.Write(string.Format("Документ основание с кодом {0} не найден или не доступен!", _docId));
                context.Response.End();
                return;
            }

            int personStateType = PersonIsResident(d._Person1);
            if (personStateType == 0)
            {
                if (!(d._Valyuta.Equals("0") || d._Valyuta.Equals("183")))
                    dType = new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._SZ3);
                else
                    dType = new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._SZ1);
            }
            else if (personStateType == 1)
            {
                dType = new Kesco.Lib.Web.DocTypes.DocType(Kesco.Lib.Web.DocTypes.DocType._SZ2);
            }
            else
            {
                context.Response.Write(string.Format("Не удалось определить код поля документа в таблице СвязиТиповДокументов для типа {0}", doc._Type));
                context.Response.End();
                return;
            }

            _url = dType._Url; //.Replace("beta", "ktz-vorobev");
            _filedId = GetFieldId(doc._Type, dType._ID);
            
            if (_filedId.Length==0)
            {
                context.Response.Write(string.Format("Нет доступа к исполнителю {0}. Либо у исполнителя не указана страна.", d._Person1));
                context.Response.End();
                return;
            }

            _url += string.Format("?auto=1&docId={0}&contractId={1}&fieldId={2}", _docId, _contractId, _filedId);
            context.Response.Redirect(_url);
        }

        //0 - разидент, 1 - не резидент, 2-нет страны
        private int PersonIsResident(string id)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT КодТерритории FROM vwЛица WHERE КодЛица = @personID
                ", Kesco.Lib.Web.Config.Settings.DS_person);

            da.SelectCommand.Parameters.AddWithValue("@personID", id);

            try
            {
                da.Fill(dt);
                if (dt.Rows != null && dt.Rows.Count == 1)
                {
                    if (dt.Rows[0]["КодТерритории"].ToString() == "188")
                        return 0;
                    if (dt.Rows[0]["КодТерритории"].ToString() != "188")
                        return 1;
                    if (dt.Rows[0]["КодТерритории"] == DBNull.Value)
                        return 2;
                }
            }
            catch (Exception ex)
            {
                Kesco.Lib.Log.Logger.WriteEx(
                    new Kesco.Lib.Log.DetailedException("Ошибка при определении страны контрагента!", ex, da.SelectCommand));
                throw ex;
            }

            return 2;
        }

        private string GetFieldId(string _typeParent, string _typeChild)
        {
            string _filedId = "";
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(@"
SELECT КодПоляДокумента FROM СвязиТиповДокументов 
WHERE КодТипаДокументаВытекающего = @typeChild
	AND	((	РежимПоискаОснования = 0 AND КодТипаДокументаОснования = @typeParent)
			OR (РежимПоискаОснования = 1 AND EXISTS(SELECT 1 FROM ТипыДокументов Parent --подчиненные КодТипаДокументаОснования
									INNER JOIN ТипыДокументов Child ON Parent.L <= Child.L AND Parent.R >= Child.R
								WHERE Parent.КодТипаДокумента = КодТипаДокументаОснования AND Child.КодТипаДокумента = @typeParent ))
			OR (РежимПоискаОснования = 3 AND EXISTS(SELECT 1 FROM ТипыДокументов Parent --подчиненные КодТипаДокументаОснования
										INNER JOIN ТипыДокументов Child ON Parent.L <= Child.L AND Parent.R >= Child.R
								WHERE Parent.КодТипаДокумента = КодТипаДокументаОснования AND Child.КодТипаДокумента = @typeParent
								UNION 
								SELECT 1 FROM ТипыДокументов Child --синонимы КодТипаДокументаОснования
								WHERE Parent IN (SELECT Parent FROM ТипыДокументов WHERE КодТипаДокумента=КодТипаДокументаОснования)
											AND Child.КодТипаДокумента = @typeParent)))
", Kesco.Lib.Web.Config.Settings.DS_document);

            da.SelectCommand.Parameters.AddWithValue("@typeChild", _typeChild);
            da.SelectCommand.Parameters.AddWithValue("@typeParent", _typeParent);

            try
            {
                da.Fill(dt);
                if (dt.Rows.Count == 1)
                    _filedId = dt.Rows[0]["КодПоляДокумента"].ToString();
            }
            catch (Exception ex)
            {
                Kesco.Lib.Log.Logger.WriteEx(
                    new Kesco.Lib.Log.DetailedException("Ошибка при определении поля документа!", ex, da.SelectCommand));
                throw ex;
            }

            return _filedId;
        }

        public bool IsReusable
        {
            get { return true; }
        }
    }
}