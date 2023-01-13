using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class UbigeoBE
	{

		public UbigeoBE()
		{
		}

		#region "Atributos"

		private string ubigc_vIdUbigeo;
		private string ubigc_vNombre_Ubigeo;

		#endregion"Atributos"

		#region "Propiedades"

		public string Ubigc_vIdUbigeo
		{
			get
			{
				return this.ubigc_vIdUbigeo;
			}
			set
			{
				this.ubigc_vIdUbigeo=value;
			}
		}

		public string Ubigc_vNombre_Ubigeo
		{
			get
			{
				return this.ubigc_vNombre_Ubigeo;
			}
			set
			{
				this.ubigc_vNombre_Ubigeo=value;
			}
		}

		#endregion "Propiedades"

	}

}
