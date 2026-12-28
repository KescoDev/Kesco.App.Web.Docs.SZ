using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;

namespace sz.Controls
{
	/// <summary>
	/// Summary description for DocMessenger.
	/// </summary>
	public class DocMessenger
	{

		public class EmployeeStatsReaderListener : Kesco.Lib.Web.DBManager.ReaderListener
		{
			private HybridDictionary stats = new HybridDictionary(10);

			public HybridDictionary EmployeeStats { get { return stats; } }

			public override void Process(IDataReader r)
			{
				stats.Add(r["КодСотрудника"].ToString(), (int) r["ДокументыВРаботе"]);
			}

		}

		#region SQL Запросы
		
		private const string sql_ЗапросПроверкиПодписиСотрудника = @"

		DECLARE @КодСотрудникаЗА INT SET @КодСотрудникаЗА = NULLIF(@КодСотрудникаЗА, 0)

		IF @КодСотрудникаЗА IS NULL SET @КодСотрудникаЗА = (SELECT КодСотрудника FROM Инвентаризация.dbo.Сотрудники WHERE LoginFull = SYSTEM_USER)

		SELECT (
			SELECT MAX(CASE WHEN КодСотрудникаЗА = @КодСотрудникаЗА THEN Дата ELSE NULL END) ПоследняяДатаПодписиСотрудника
			FROM ПодписиДокументов (nolock) 
			WHERE КодДокумента = {0}
			HAVING MAX(CASE WHEN КодСотрудникаЗА = @КодСотрудникаЗА THEN Дата ELSE NULL END) = MAX(Дата)
		) ПоследняяДатаПодписиСотрудника

		";

		private const string sql_ЗапросДокументыВРаботе = @"
			SELECT ФИО, X.* 
			FROM (SELECT КодСотрудника, COUNT(*) ДокументыВРаботе	FROM vwПодписчикиДокументов WHERE КодДокумента IN ({0}) GROUP BY КодСотрудника) X
					INNER JOIN Инвентаризация.dbo.Сотрудники Сотрудник ON X.КодСотрудника = Сотрудник.КодСотрудника 
			WHERE Состояние < 3  
			ORDER BY ФИО
		";

		private const string sql_ЗапросУдаленияДокументаИзРаботы = @"
			DELETE vwДокументыВРаботе
			WHERE КодДокумента = {0} AND КодСотрудника = {1}
		";

		private const string sql_ЗапросУдаленияПоследнейПодписиСотрудникаУДокумента = @"
			DELETE ПодписиДокументов 
			WHERE КодДокумента = {0} AND КодСотрудникаЗА = {1} AND КодИзображенияДокумента IS NULL
				AND Дата = (
						SELECT MAX(Дата) 
						FROM ПодписиДокументов 
						WHERE КодДокумента = {0} AND КодСотрудникаЗА = {1} AND КодИзображенияДокумента IS NULL
					)
		";

		private const string sql_ЗапросПодписанияДокумента = @"
			INSERT ПодписиДокументов (КодДокумента,	КодСотрудника,	КодСотрудникаЗА,	Дата,			ТипПодписи)
			VALUES					 ({0},			{1},			{2},				GETUTCDATE(),	{3})

			IF @@ERROR > 0 BEGIN RAISERROR('При подписании документа произошли ошибки. Подпись не сохранена.',16,1) RETURN END

		";

		private const string sql_ЗапросСозданиеСообщения = @"
					DECLARE @КодСообщения int
					DECLARE @Получатели varchar(550)
					DECLARE @Recepients varchar(550)
					
					SELECT @Получатели = ISNULL(@Получатели + ', ','') + REPLACE(ФИО,' ',CHAR(160))
					FROM Инвентаризация.dbo.Сотрудники WHERE КодСотрудника IN({2}) 
					ORDER BY ФИО  

					SELECT @Recepients = ISNULL(@Получатели + ', ','') + REPLACE(IOF,' ',CHAR(160)) 
					FROM Инвентаризация.dbo.Сотрудники WHERE КодСотрудника IN({2}) 
					ORDER BY IOF

					-- Создание сообщения
					INSERT Сообщения (Сообщение, КодДокумента, КодСотрудникаОтправителя, Отправитель, Sender, Персональное, Получатели, Recipients)
					SELECT @Сообщение, {0} /* Код документа */, КодСотрудника, ФИО, IOF, {3} /* персональное */, @Получатели, @Recepients
					FROM Инвентаризация.dbo.Сотрудники WHERE КодСотрудника = {1} /* Код сотрудника */
					SET @КодСообщения = @@IDENTITY
	
					IF @КодСообщения IS NULL OR @КодСообщения < 1
					BEGIN
						RAISERROR('Не удалось добавить сообщениe', 16, 1)
						RETURN 
					END

					-- добавим получателей
					INSERT dbo.ПолучателиСообщенийНаОтправку (КодСообщения, КодСотрудникаПолучателя) 
					SELECT @КодСообщения, КодСотрудника FROM Инвентаризация.dbo.Сотрудники 
					WHERE КодСотрудника IN ({2})

					IF @@ROWCOUNT = 0 
					BEGIN
						RAISERROR('Не удалось добавить получателей сообщения', 16, 1)
						RETURN
					END

					SELECT @КодСообщения;

			";

		private const string sql_ЗапросОтправкиСообщения = @"sp_ОтправкаСообщения";

		#endregion

		#region SendMessage

		class SqlCommandContext 
		{
			public SqlCommand Command = null;
			public object State = null;
		}

		private static void InitCreateMessageSqlCommand(SqlCommand command, object context) 
		{
			SqlCommandContext ctx = context as SqlCommandContext;
			ctx.Command = command;
			AddParam(command, "@Сообщение", SqlDbType.VarChar, ctx.State as string);
		}

		private static void InitSendMessageSqlCommand(SqlCommand command, object context) 
		{
			SqlCommandContext ctx = context as SqlCommandContext;
			ctx.Command = command;
			ctx.Command.CommandType = CommandType.StoredProcedure;
			AddParam(command, "@КодСообщения", SqlDbType.VarChar, ctx.State as string);
		}

		
		public static void SendMessage(int кодДокумента, int кодСотрудника, string кодыПолучателей, string сообщение, bool персональное)
		{

			Kesco.Lib.Web.DBManager.DBModule db = new Kesco.Lib.Web.DBManager.DBModule(Kesco.Lib.Web.Config.Settings.DS_document);
			Kesco.Lib.Web.DBManager.SqlCommandInitializer cmdInitializer = null;
			cmdInitializer += new Kesco.Lib.Web.DBManager.SqlCommandInitializer(InitCreateMessageSqlCommand);
			int id = 0;

			SqlCommandContext context = new SqlCommandContext();
			context.State = сообщение;
			id = Int32.Parse(db.ExecuteScalar(
					String.Format(sql_ЗапросСозданиеСообщения, 
							кодДокумента, 
							кодСотрудника, 
							кодыПолучателей, 
							(персональное)?1:0
						), 
					cmdInitializer,
					context
				));

			if (id > 0) 
			{
				SqlCommandContext ctx = new SqlCommandContext();
				cmdInitializer = null;
				cmdInitializer += new Kesco.Lib.Web.DBManager.SqlCommandInitializer(InitSendMessageSqlCommand);
				
				ctx.State = id.ToString();

				try 
				{
					db.ExecuteNonQuery(sql_ЗапросОтправкиСообщения, cmdInitializer, ctx);
				} 
				catch {}
				finally 
				{	
					ctx.Command.Dispose();
				}
			}

		}

		public static DateTime GetLastTimeWhenSignedByEmployee(int кодДокумента, int кодСотрудника)
		{
			DateTime time = DateTime.MinValue;

			Kesco.Lib.Web.DBManager.DBModule db = new Kesco.Lib.Web.DBManager.DBModule(Kesco.Lib.Web.Config.Settings.DS_document);

			string timeWhenSigned = db.ExecuteScalar(
					String.Format(sql_ЗапросПроверкиПодписиСотрудника, кодДокумента, кодСотрудника)
				);

			if (timeWhenSigned != null)
				time = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(timeWhenSigned);

			return time;
		}

		#endregion

		public static HybridDictionary GetEmployeeStatsOnDocuments(string кодыДокументов)
		{
			Kesco.Lib.Web.DBManager.DBModule db = new Kesco.Lib.Web.DBManager.DBModule(Kesco.Lib.Web.Config.Settings.DS_document);
			EmployeeStatsReaderListener readerListner = new EmployeeStatsReaderListener();
			db.ExecuteReader(String.Format(sql_ЗапросДокументыВРаботе, кодыДокументов), readerListner);
			return readerListner.EmployeeStats;
		}

		#region SignDocument

		public static void RemoveLastSignFromDocument(int кодДокумента, int кодСотрудника)
		{

			Kesco.Lib.Web.DBManager.DBModule db = new Kesco.Lib.Web.DBManager.DBModule(Kesco.Lib.Web.Config.Settings.DS_document);
			db.ExecuteNonQuery(String.Format(sql_ЗапросУдаленияПоследнейПодписиСотрудникаУДокумента, 
				кодДокумента, 
				кодСотрудника
				), null, null);

		}

		public static void RemoveDocumentFromWork(int кодДокумента, int кодСотрудника)
		{

			Kesco.Lib.Web.DBManager.DBModule db = new Kesco.Lib.Web.DBManager.DBModule(Kesco.Lib.Web.Config.Settings.DS_document);
			db.ExecuteNonQuery(String.Format(sql_ЗапросУдаленияДокументаИзРаботы, 
					кодДокумента, 
					кодСотрудника
				), null, null);

		}

		public static void SignDocument(int кодДокумента, int кодСотрудника, int кодСотрудникаЗА, bool завершающаяПодпись)
		{

			Kesco.Lib.Web.DBManager.DBModule db = new Kesco.Lib.Web.DBManager.DBModule(Kesco.Lib.Web.Config.Settings.DS_document);
			db.ExecuteNonQuery(String.Format(sql_ЗапросПодписанияДокумента, 
					кодДокумента, 
					кодСотрудника, 
					кодСотрудникаЗА, 
					(завершающаяПодпись)?1:0),
					null, null
				);

		}

		#endregion

		#region Утилиты

		private static void AddParam(SqlCommand cmd, string name, SqlDbType type, object val)
		{
			if (!cmd.Parameters.Contains(name))
			{
				SqlParameter param = new SqlParameter(name, type);
				param.Value = val;
				cmd.Parameters.Add(param);
			}
			else
			{
				SqlParameter param = cmd.Parameters[cmd.Parameters.IndexOf(name)];
				param.SqlDbType = type;
				param.Value = val;
			}
		}

		#endregion

	}
}