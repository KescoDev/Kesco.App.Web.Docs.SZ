using System;
using System.IO;
using System.Data;
using System.Web;
using Kesco.Lib.Web.DBManager;

namespace sz.Controls
{
	/// <summary>
	/// Summary description for IDistributionListDSO.
	/// </summary>
	public interface IDistributionListDSO 
	{
		string GetID( System.Data.DataRow row );
		string GetName( System.Data.DataRow row );

		/// <summary>
		/// Получение списка рассылок в виде 
		/// </summary>
		/// <returns>Таблица со списком рассылок</returns>
		DataTable GetData();

		/// <summary>
		/// Рендеринг строки с данными для выпадающего списка
		/// </summary>
		/// <param name="w">поток для вывода</param>
		/// <param name="row">исходная запись данных</param>
		void RenderCurrentItem( TextWriter w, DataRow row, ref int h );
	}

	public class DistributionListDSO : Kesco.Lib.Web.DBManager.DSO, IDistributionListDSO
	{
		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодСпискаРассылки" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код списка рассылки";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}

		private IDsOption ids;

		public IDsOption IDs
		{
			get { return ids; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( @" * FROM vwСпискиРассылкиВсе T0 " );
		}


		protected override void RenderSqlOrderByClause()
		{
			w.Write("ORDER BY T0.СписокРассылки");
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row["КодСпискаРассылки"].ToString();
		}

		public override string GetName( System.Data.DataRow row )
		{
			return row.IsNull("СписокРассылки") ? "" : row["СписокРассылки"].ToString();
		}

		public DistributionListDSO() : base( Kesco.Lib.Web.DataObjectModel.Env.Docs )
		{
			ids = new IDsOption( this, "id" );
		}

		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			module.Find(GetSqlCommand().CommandText, dt );
			return dt;
		}
		
		/// <summary>
		/// Рендеринг строки с данными для выпадающего списка
		/// </summary>
		/// <param name="w">поток для вывода</param>
		/// <param name="row">исходная запись данных</param>
		public virtual void RenderCurrentItem( System.IO.TextWriter w, DataRow row, ref int h )
		{
			w.Write(@"<td>{0}</td><td>{1}</td>", 
					HttpUtility.HtmlEncode(GetName(row)),
					HttpUtility.HtmlEncode(row["Автор"].ToString())
				);
		}


	}
}
