using System;
using System.Data;
using System.Data.SqlClient;
using System.EnterpriseServices;

namespace SILMAX.SQLDataLayer
{

    public sealed class Transaccion : ServicedComponent
	{
		private SqlTransaction _trans=null;
		private SqlConnection _connection=null;

        private void IniciarTransaccion(string strCadenaConeccion)
        {
            _connection = new SqlConnection(strCadenaConeccion);
            _connection.Open();
            this._trans = this._connection.BeginTransaction();
        }
		
		public Transaccion(string strCadenaConeccion)
		{
            this.IniciarTransaccion(strCadenaConeccion);
		}

        /// <summary>
        /// Inicia la transaccion usando la cadena de coneccion principal de la base de datos.
        /// </summary>
        public Transaccion()
        {
            this.IniciarTransaccion(dbCadenaConeccion.CadenaConeccionPrincipal());
        }

		public SqlTransaction Transaction
		{
			get { return this._trans; }
		}

		public SqlConnection Connection
		{
			get {return this._trans.Connection;}
		}
		
		public void Commit()
		{
			if( this._trans != null ) this._trans.Commit();
			
			this._trans = null;
			
			if( this._connection.State == ConnectionState.Open )
			{
				this._connection.Close();
			}
			if( this._connection != null )
			{
				((IDisposable)this._connection).Dispose();
				this._connection = null;
			}
		}

		public void Rollback()
		{
			if( this._trans != null ) this._trans.Rollback();

			this._trans = null;
			
			if( this._connection.State == ConnectionState.Open )
			{
				this._connection.Close();
			}
			if( this._connection != null )
			{
				((IDisposable)this._connection).Dispose();
				this._connection = null;
			}
		}
			
	}
}
