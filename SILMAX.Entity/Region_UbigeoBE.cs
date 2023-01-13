using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class Region_UbigeoBE
	{

		public Region_UbigeoBE()
		{
		}

		#region "Atributos"

		private string regic_vIdRegion;
		private string ubigc_vIdUbigeo;

		#endregion"Atributos"

		#region "Propiedades"

		public string Regic_vIdRegion
		{
			get
			{
				return this.regic_vIdRegion;
			}
			set
			{
				this.regic_vIdRegion=value;
			}
		}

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

		#endregion "Propiedades"

	}

}
