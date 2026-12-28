using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using Kesco.Lib.Web.DataObjectModel;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;

namespace sz
{
    public class AutoSZDateInfo
    {
        public string DocID { get; set; }

        public string ContractID { get; set; }

        private Dogovor Contact { get; set; }

        private Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc Doc { get; set; }

        public List<string> Error { get; private set; }

        //public DateTime ReviceDate { get; private set; }

        public DateTime PayDate { get; private set; }

        private int TypeID { get; set; }

        public string FieldID { get; private set; }

        public string Summ { get; private set; }

        public string Comment { get; private set; }

        private bool PlusMounth = false;

        private DateTime DocumentDate { get; set; }

        public AutoSZDateInfo(string docID, int contractID, string fieldID)
        {
            Error = new List<string>();
            FieldID = fieldID;
            DocID = docID;
            ContractID = contractID.ToString();

            Doc = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc(docID);
            Contact = new Dogovor(contractID.ToString());
            SetError(Doc, Contact);

            if (!Doc.Unavailable)
            {
                TypeID = Doc.Type.ID;
                DocumentDate = Doc.Date;
            }

            if (!Contact.Unavailable)
                FindContractPayDate();
        }

        public AutoSZDateInfo(Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc doc, Dogovor dogovor,string fieldID)
        {
            Error = new List<string>();
            DocID = doc.ID.ToString();
            ContractID = Contact.ID.ToString();
            FieldID = fieldID;
            Contact = dogovor;
            Doc = doc;
            TypeID = Doc.Type.ID;
            SetError(Doc, Contact);
            DocumentDate = Doc.Date;
            FindContractPayDate();
        }

        private class DocsContractsService
        {
            public int ContractID { get; set; }
            public int ContractTypeID { get; set; }
            public int ReviceDate { get; set; }
            public int PayDate { get; set; }
            public List<string> Error { get; set; }
            public string Summ { get; private set; }
            public string Comment { get; private set; }

            public DocsContractsService(string contractID, string contractTypeID)
            {
                Error = new List<string>();
                ContractID = !String.IsNullOrEmpty(contractID) ? Convert.ToInt32(contractID) : -1;
                ContractTypeID = !String.IsNullOrEmpty(contractTypeID) ? Convert.ToInt32(contractTypeID) : -1;

                if (!String.IsNullOrEmpty(contractID) && !String.IsNullOrEmpty(contractTypeID))
                {
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(@"
                            SELECT КодДокументаДоговораОказанияУслуг
                                  ,КодТипаДокументаОснованияАвтооплаты
                                  ,ДеньМесяцаПолученияДокументов
                                  ,ДеньМесяцаОплатыПоДоговору
                                  ,СуммаАбонентскойПлаты
                                  ,ШаблонОписанияСлужебкиНаОплату
                            FROM Документы.dbo.ДокументыДоговораОказанияУслуг
                            WHERE КодДокументаДоговораОказанияУслуг = @docid AND КодТипаДокументаОснованияАвтооплаты = @contacttypeid
                    ", Kesco.Lib.Web.Config.Settings.DS_document);

                    da.SelectCommand.Parameters.AddWithValue("@docid", ContractID);
                    da.SelectCommand.Parameters.AddWithValue("@contacttypeid", ContractTypeID);

                    try
                    {
                        da.Fill(dt);
                        if (dt.Rows.Count == 1)
                        {
                            ContractID = Convert.ToInt32(dt.Rows[0]["КодДокументаДоговораОказанияУслуг"]);
                            ContractTypeID = Convert.ToInt32(dt.Rows[0]["КодТипаДокументаОснованияАвтооплаты"]);
                            ReviceDate = (dt.Rows[0]["ДеньМесяцаПолученияДокументов"] != DBNull.Value) ? Convert.ToInt32(dt.Rows[0]["ДеньМесяцаПолученияДокументов"]) : 0;
                            PayDate = (dt.Rows[0]["ДеньМесяцаОплатыПоДоговору"] != DBNull.Value) ? Convert.ToInt32(dt.Rows[0]["ДеньМесяцаОплатыПоДоговору"]) : 0;
                            Summ = (dt.Rows[0]["СуммаАбонентскойПлаты"] != DBNull.Value) ? dt.Rows[0]["СуммаАбонентскойПлаты"].ToString() : null;
                            Comment = (dt.Rows[0]["ШаблонОписанияСлужебкиНаОплату"] != DBNull.Value) ? dt.Rows[0]["ШаблонОписанияСлужебкиНаОплату"].ToString() : null; 
                        }
                        else
                        {
                            Error.Add("Автозаполнение не предусмотрено, не прописаны условия договора.");
                        }
                           
                    }
                    catch (Exception ex)
                    {
                        Kesco.Lib.Log.Logger.WriteEx(
                            new Kesco.Lib.Log.DetailedException("Ошибка при определении наличия записи автозаполнения документа договора оказания услуг!", ex, da.SelectCommand));
                        throw ex;
                    }
                }

            }
        }

        private void SetError(Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc doc, Dogovor dogovor)
        {
            if (Doc.Unavailable)
            {
                Error.Add(string.Format("Договор с кодом {0} не найден или не имеет электронной формы!", ContractID));
                return;
            }
            if (Contact.Unavailable || Contact.DataUnavailable)
            {
                Error.Add(string.Format("Документ основание с кодом {0} не найден или не доступен!", DocID));
                return;
            }
        }

        private void FindContractPayDate()
        {
            //месяц оказания услуги
            int mounthService = -1;

            //Переменная для хранения промежуточных расчетов даты
            DateTime tempDate;
            tempDate = DateTime.MinValue;

            //Получаем данные о максимальных числах месяца получения и оплаты
            
            var service = new DocsContractsService(ContractID, TypeID.ToString());


            if (service.Error!=null && service.Error.Count != 0)
            {
                Error = service.Error;
                return;
            }

            Summ = service.Summ;

            //Получаем месяц оказания услуги
            if (service.ReviceDate != 0)
            {
                int tempDayPay = Convert.ToInt32(service.PayDate.ToString().Substring(1, 2));
                var tempDayRecive = Convert.ToInt32(service.ReviceDate.ToString().Substring(1, 2));
                if (tempDayRecive == 99)
                {
                    tempDayRecive = DateTime.DaysInMonth(DocumentDate.Year, DocumentDate.Month);
                }

                tempDayPay = Convert.ToInt32(service.PayDate.ToString().Substring(1, 2));
                if (tempDayPay == 99)
                {
                    tempDayPay = DateTime.DaysInMonth(DocumentDate.Year, DocumentDate.Month);
                }

                switch (service.ReviceDate.ToString().Substring(0, 1))
                {
                    case "1"://Предоплата
                        mounthService = DocumentDate.Month + 1;
                        if (tempDayPay == 99)
                        {
                            tempDayPay = DateTime.DaysInMonth(DocumentDate.Year, (DocumentDate.Month + 1) == 13 ? 1 : DocumentDate.Month + 1);
                        }

                        if (DocumentDate.Day > tempDayRecive && DocumentDate.Day > tempDayPay && !PlusMounth)
                        {
                            PlusMounth = true;
                            DocumentDate= DocumentDate.AddMonths(1);
                            FindContractPayDate();
                            return;
                        }
                       // if (DocumentDate.Day > tempDayRecive && DocumentDate.Day < tempDayPay)
                        //{
                        //    Error.Add(
                        //            String.Format(
                        //                "{0} должен был прийти до {1}.",
                        //                Doc.Type.Name, new DateTime(DocumentDate.Year, DocumentDate.Month, tempDayRecive).ToShortDateString()));
                        //}
                        break;
                    case "2"://Постоплата
                        mounthService = DocumentDate.Month;
                        if (tempDayPay == 99)
                        {
                            tempDayPay = DateTime.DaysInMonth(DocumentDate.Year, DocumentDate.Month);
                        }
                        if (DocumentDate.Day > tempDayRecive && DocumentDate.Day > tempDayPay && !PlusMounth)
                        {
                            PlusMounth = true;
                            DocumentDate.AddMonths(1);
                            FindContractPayDate();
                            return;
                        }
                        //if (DocumentDate.Day > tempDayRecive && DocumentDate.Day < tempDayPay)
                        //{
                        //    Error.Add(
                        //            String.Format(
                        //                "{0} должен был прийти до {1}.",
                        //                Doc.Type.Name, new DateTime(DocumentDate.Year, DocumentDate.Month, tempDayRecive).ToShortDateString()));
                        //}
                        break;
                    case "3"://Постоплата
                        //Если день даты документа основания = последний день меясца
                        if (DateTime.DaysInMonth(DocumentDate.Year, DocumentDate.Month) == DocumentDate.Day)
                        {
                            mounthService = DocumentDate.Month;
                        }
                        else
                        {
                            mounthService = DocumentDate.Month - 1;
                            if (tempDayPay == 99)
                            {
                                tempDayPay = DateTime.DaysInMonth(DocumentDate.Year, (DocumentDate.Month - 1) == 0 ? 12 : DocumentDate.Month - 1);
                            }
                            if (DocumentDate.Day > tempDayRecive && DocumentDate.Day > tempDayPay && !PlusMounth)
                            {
                                PlusMounth = true;
                                DocumentDate.AddMonths(1);
                                FindContractPayDate();
                                return;
                            }
                            //if (DocumentDate.Day > tempDayRecive && DocumentDate.Day < tempDayPay)
                            //{
                            //    Error.Add(
                            //        String.Format(
                            //            "{0} должен был прийти до {1}.",
                            //            Doc.Type.Name, new DateTime(DocumentDate.Year, DocumentDate.Month, tempDayRecive).ToShortDateString()));
                            //}
                        }
                        break;
                }
            }

           var tempPayDate = DocumentDate.AddMonths(-1);
           //if (Contact.Date2 < new DateTime(tempPayDate.Year, tempPayDate.Month, 1))
           //     if (!CheckOldDocument())
           //     {
           //         Error.Add(
           //                     String.Format( 
           //                         "Для документа {3} {0} нет служебной записки на оплату за {1} {2}",
           //                         !String.IsNullOrEmpty(Contact._Number) ? "№" + Contact._Number : "", (mounthService - 1).ToString() == "0" ? CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(12) : CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(mounthService - 1), (mounthService - 1).ToString() == "0" ? DocumentDate.Year - 1 : DocumentDate.Year, !String.IsNullOrEmpty(Contact.NameRus) ? Contact.NameRus : ""));
           //     }

            if(mounthService == 13)
            {
                tempDate = new DateTime(DocumentDate.Year + 1, 1, DateTime.DaysInMonth(DocumentDate.Year + 1, 1));
            }
            else if(mounthService == 0)
            {
                tempDate = new DateTime(DocumentDate.Year - 1, 12, DateTime.DaysInMonth(DocumentDate.Year - 1, 12));
            }
            else
            {
                tempDate = new DateTime(DocumentDate.Year, mounthService, DateTime.DaysInMonth(DocumentDate.Year, mounthService));
            }

            //Проверяем то, что на момент оказания услуги договор еще не закончил действовать
            if ((Contact.Date2 != DateTime.MinValue && Contact.Date2 > new DateTime(tempDate.Year, tempDate.Month, 1)) || (Contact.Date3 != DateTime.MinValue && Contact.Date3 < tempDate))
            {
                Error.Add("Время оказания услуги выходит за рамки действия договора.");
            }

            //Получаем максимальную дату оплаты документа
            if (service.PayDate != 0)
            {
                var tempDayPay = Convert.ToInt32(service.PayDate.ToString().Substring(1, 2));
                if (tempDayPay == 99)
                {
                    tempDayPay = DateTime.DaysInMonth(DocumentDate.Year, DocumentDate.Month);
                }

                switch (service.PayDate.ToString().Substring(0, 1))
                {
                    case "1"://Предоплата
                        var tempPayDate1 = tempDate.AddMonths(-1);
                        if (tempDayPay == 99)
                        {
                            tempDayPay = DateTime.DaysInMonth(tempPayDate1.Year, tempPayDate1.Month);
                        }
                        PayDate = new DateTime(tempPayDate1.Year, tempPayDate1.Month, tempDayPay);
                        break;
                    case "2"://Постоплата
                        if (tempDayPay == 99)
                        {
                            tempDayPay = DateTime.DaysInMonth(tempDate.Year, tempDate.Month);
                        }
                        PayDate = new DateTime(tempDate.Year, tempDate.Month, tempDayPay);
                        break;
                    case "3"://Постоплата
                        var tempPayDate3 = tempDate.AddMonths(1);
                        if (tempDayPay == 99)
                        {
                            tempDayPay = DateTime.DaysInMonth(tempPayDate3.Year, tempPayDate3.Month);
                        }
                        PayDate = new DateTime(tempPayDate3.Year, tempPayDate3.Month, tempDayPay);
                        break;
                }
            }

            //Находим последний рабочий день
            bool flag = false;
            while (!flag)
            {
                PayDate = PayDate.AddDays(-1);
                DataTable dt = new DataTable();
                SqlCommand cmd = new SqlCommand("SELECT dbo.fn_РабочиеДни(@ДатаОт,@ДатаДо, @КодТерритории) РД");
                cmd.Parameters.AddWithValue("@ДатаОт", PayDate);
                cmd.Parameters.AddWithValue("@ДатаДо", PayDate.AddDays(1));
                cmd.Parameters.AddWithValue("@КодТерритории", 188); 
                Env.Corporate.Find(cmd, dt);
                if (dt.Rows != null && dt.Rows.Count == 1 && dt.Rows[0]["РД"].ToString() == "1")
                    flag = true;

            }
            DateTime serviceDate = new DateTime();
            if (mounthService == 13)
            {
                serviceDate = new DateTime(PayDate.Year+1, 1, 1);
            }
            else if (mounthService == 0)
            {
                serviceDate = new DateTime(PayDate.Year-1, 12, 1);
            }
            else
            {
                serviceDate = new DateTime(PayDate.Year, mounthService, 1);
            }
            //Комментарий //Валютная оплата, @месяц, @Год, @Заказчик для @Исполнитель 
            Comment = Regex.Replace(service.Comment, "@месяц", CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(serviceDate.Month), RegexOptions.IgnoreCase);
            Comment = Regex.Replace(Comment, "@год", serviceDate.Year.ToString(), RegexOptions.IgnoreCase);
        }


        private bool CheckOldDocument()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(@"
                                DECLARE @dtBegin datetime;
                                DECLARE @dtEnd datetime;
                                SET @dtBegin = @begindate;
                                SET @dtEnd = @enddate;
                                SELECT  ДокументыОплаты.* 
                                  FROM [Документы].[dbo].[vwСвязиДокументов] СвязиДокументов
                                  INNER JOIN [Документы].[dbo].vwДокументы Документы ON СвязиДокументов.КодДокументаВытекающего = Документы.КодДокумента
                                  JOIN [Документы].[dbo].[vwСвязиДокументов] СвязиДокументовОснования ON СвязиДокументов.КодДокументаВытекающего = СвязиДокументовОснования.КодДокументаОснования
                                  INNER JOIN [Документы].[dbo].vwДокументыДанные ДокументыОплаты ON СвязиДокументовОснования.КодДокументаВытекающего = ДокументыОплаты.КодДокумента
                                  where СвязиДокументов.КодДокументаОснования = @docid AND Документы.КодТипаДокумента = @sztype AND ДокументыОплаты.Дата2 > @dtBegin AND ДокументыОплаты.Дата2 < @dtEnd
            ", Kesco.Lib.Web.Config.Settings.DS_document);

            var tempPayDate = DocumentDate.AddMonths(-1);
            da.SelectCommand.Parameters.AddWithValue("@docid", ContractID);
            da.SelectCommand.Parameters.AddWithValue("@sztype", Doc.Type.ID);
            da.SelectCommand.Parameters.AddWithValue("@begindate", new DateTime(tempPayDate.Year, tempPayDate.Month, 1));
            da.SelectCommand.Parameters.AddWithValue("@enddate", new DateTime(tempPayDate.Year, tempPayDate.Month, DateTime.DaysInMonth(tempPayDate.Year, tempPayDate.Month)));
            try
            {
                da.Fill(dt);
                if (dt.Rows.Count != 0 )
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Kesco.Lib.Log.Logger.WriteEx(
                    new Kesco.Lib.Log.DetailedException("Ошибка при попытки найти служебные записки на оплату!", ex, da.SelectCommand));
                throw ex;
            }

        }


    }
}