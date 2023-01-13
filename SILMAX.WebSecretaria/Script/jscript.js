// **************************************************************************************************
// BEGIN==INICIO. FUNCIONES Y VARIALES USADAS PARA CONFIGURAR LA GRILLA. AL HACER CLICK O AL MOVER EL RATON.
// **************************************************************************************************

		var CssClassNombreItemGrillaXgYzk37H;
		var ObjetoSelectClickAnteriorXgYzk37H;
		var CssClassNombreAnteriorItemGrillaXgYzk37H;
	
		function CambiarColorPasarMouseOver(ObjetoSelect)
		{
			ObjetoSelect.style.cursor='hand';
			if(ObjetoSelect!=ObjetoSelectClickAnteriorXgYzk37H)
			{
				CssClassNombreItemGrillaXgYzk37H=ObjetoSelect.className;
				ObjetoSelect.className="ItemGrillaPasarMouse";
			}
		}
		
		function CambiarColorPasarMouseOut(ObjetoSelect)
		{
			if(ObjetoSelect!=ObjetoSelectClickAnteriorXgYzk37H)
			{
				ObjetoSelect.className=CssClassNombreItemGrillaXgYzk37H;
			}
		}
		
		function CambiarColorPasarMouseOverPublico(ObjetoSelect)
		{
			ObjetoSelect.style.cursor='hand';
			if(ObjetoSelect!=ObjetoSelectClickAnteriorXgYzk37H)
			{
				CssClassNombreItemGrillaXgYzk37H=ObjetoSelect.className;
				ObjetoSelect.className="ItemGrillaPasarMousePublico";
			}
		}
		
		function CambiarColorPasarMouseOutPublico(ObjetoSelect)
		{
			if(ObjetoSelect!=ObjetoSelectClickAnteriorXgYzk37H)
			{
				ObjetoSelect.className=CssClassNombreItemGrillaXgYzk37H;
			}
		}
		
		function CambiarColorSeleccion(ObjetoSelect)
		{
			if(ObjetoSelectClickAnteriorXgYzk37H!=null)
			{
				if(ObjetoSelect!=ObjetoSelectClickAnteriorXgYzk37H)
				{
					ObjetoSelectClickAnteriorXgYzk37H.className=CssClassNombreAnteriorItemGrillaXgYzk37H;

					ObjetoSelectClickAnteriorXgYzk37H=ObjetoSelect;
					CssClassNombreAnteriorItemGrillaXgYzk37H=CssClassNombreItemGrillaXgYzk37H;
				}
			}
			else
			{
					ObjetoSelectClickAnteriorXgYzk37H=ObjetoSelect;
					CssClassNombreAnteriorItemGrillaXgYzk37H=CssClassNombreItemGrillaXgYzk37H;
			}
			ObjetoSelect.className="ItemGrillaHacerClick";
		}

		function CambiarColorSeleccionPublico(ObjetoSelect)
		{
			if(ObjetoSelectClickAnteriorXgYzk37H!=null)
			{
				if(ObjetoSelect!=ObjetoSelectClickAnteriorXgYzk37H)
				{
					ObjetoSelectClickAnteriorXgYzk37H.className=CssClassNombreAnteriorItemGrillaXgYzk37H;

					ObjetoSelectClickAnteriorXgYzk37H=ObjetoSelect;
					CssClassNombreAnteriorItemGrillaXgYzk37H=CssClassNombreItemGrillaXgYzk37H;
				}
			}
			else
			{
					ObjetoSelectClickAnteriorXgYzk37H=ObjetoSelect;
					CssClassNombreAnteriorItemGrillaXgYzk37H=CssClassNombreItemGrillaXgYzk37H;
			}
			ObjetoSelect.className="ItemGrillaHacerClickPublico";
		}
		

// **************************************************************************************************
// END==FIN. FUNCIONES Y VARIALES USADAS PARA CONFIGURAR LA GRILLA. AL HACER CLICK O AL MOVER EL RATON.
// **************************************************************************************************

				function MostrarDatosEnCajaTexto(ptxtObjeto,ptxtValor)
				{
					//document.forms[0].elements[ptxtObjeto].value="";
					document.forms[0].elements[ptxtObjeto].value=ptxtValor;
					return;
				}
				
				function VerificarSeleccionControl(NombreControl,Mensaje)
				{
					if(document.forms[0].elements[NombreControl].value=='') 
					{
						alert (Mensaje);
						return false;
					}
					else
					{
						return true;
					}
				}
				
				
				function ConfimarEliminarRegistro(NombreIdControl,MensajeErrorSeleccionar,MensajeConfirmacionEliminar)
				{ 
					if(document.forms[0].elements[NombreIdControl].value!= '') 
					{
						return confirm(MensajeConfirmacionEliminar);
					}
					else
					{
						alert (MensajeErrorSeleccionar);
						return false;
					}
				}
				
				function ConfigurarVentana()
				{
					if (window.location.search.indexOf("realwindow") == -1)
					{ 		
						//NewWin = window.open(window.location+"?realwindow=1", "","scrollbars=yes,status=no,toolbar=no,menubar=no,location=no,left=0,top=0, height=" + (screen.height-55) + ",width=" + screen.width + ",alwaysRaised=true,hotkeys=no,dependent=no,directories=no,resizable=false",false);
						//NewWin0 = window.open(window.location+"?realwindow=1", "","scrollbars=yes,status=no,toolbar=no,menubar=no,location=no,left=0,top=0, height=" + (screen.height-55) + ",width=" + screen.width + ",alwaysRaised=true,hotkeys=no,dependent=yes,directories=no,resizable=true",false);
						NewWin0=window.open(window.location+"?realwindow=1","","left=0,top=0, height=" + (screen.height-58) + ",width=" + screen.width + " hotkeys=no, status=no,toolbar=no,menubar=no,location=no, fullscreen=0,scrollbars=yes directories=no,resizable=false")
						window.opener="";
						window.close();
					}
				}
				
				function BloquearPostBackAlPrecionarTecla()
				{
					if (event.keyCode==13) return false;
					//|| event.keyCode==9
				}
				
				function ConfigurarPaginaWebAlCargarla()
				{
					return false;
				}
				
				function ConfigurarPaginaWebAlDescargarla()
				{
					return false;
				}
				
				function trim(argvalue)
				{
					var tmpstr = ltrim(argvalue);
					return rtrim(tmpstr);
				}

				function rtrim(argvalue) 
				{
					while (1) 
					{
						if (argvalue.substring(argvalue.length - 1, argvalue.length) != " ")
						break;
						argvalue = argvalue.substring(0, argvalue.length - 1);
					}
					return argvalue;
				}
		
				function ltrim(argvalue) 
				{
					while (1) 
					{
						if (argvalue.substring(0, 1) != " ")
						break;
						argvalue = argvalue.substring(1, argvalue.length);
					}
					return argvalue;
				}

function FechaActual ()
{
    var myDate = new Date(); 
	document.write("<span class=herramientas>")
	document.write("&nbsp;&nbsp;Lima, "); 
	document.write(myDate.getDate()); 
	var meses = new Array("Enero", "Febrero","Marzo","Abril", "Mayo","Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"); 
	var mes = meses[myDate.getMonth()]; 
	document.write(" de "); 
	document.write(mes); 
	var agno = myDate.getYear();
	document.write(" de "); 
	document.write(agno); 
	document.write("</span>")
}