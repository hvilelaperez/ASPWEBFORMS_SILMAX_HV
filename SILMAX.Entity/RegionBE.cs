using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class RegionBE
	{

		public RegionBE()
		{
		}

		#region "Atributos"

		private string regic_vIdRegion;
		private string regic_vNombre_Region;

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

		public string Regic_vNombre_Region
		{
			get
			{
				return this.regic_vNombre_Region;
			}
			set
			{
				this.regic_vNombre_Region=value;
			}
		}

		#endregion "Propiedades"

	}

}
