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
	public interface IDistributionListUserDSO 
	{
		/// <summary>
		/// Получение списка сотрудников для списка рассылки 
		/// </summary>
		/// <returns>Таблица со списком сотрудников рассылок</returns>
		DataTable GetData(int distributionListID);

	}

	public class DistributionListUserDSO : Kesco.Lib.Web.DBManager.DSO, IDistributionListUserDSO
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
			w.WriteLine( @" * FROM vwСпискиРассылкиСотрудникиВсе T0 " );
		}

		public DistributionListUserDSO() : base( Kesco.Lib.Web.DataObjectModel.Env.Docs )
		{
			ids = new IDsOption( this, "id" );
		}

		public DataTable GetData(int distributionListID)
		{

			ids.Add(distributionListID);
			ids.Enabled = true;
			DataTable dt = new DataTable();
			module.Find(GetSqlCommand().CommandText, dt);
			return dt;
		}
		

	}
}
