using Ging1991.Persistencia.Direcciones;
using Ging1991.Core;
using Ging1991.Musica;
using Bounds.Sistema.Parametros;
using Bounds.Sistema;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using UnityEngine;
using Bounds.Construccion;
using System;
using Ging1991.Core.Interfaces;
using Bounds.Cartas;
using Bounds.Modulos.Cartas.Persistencia.Datos;
using Bounds.Modulos.Cartas.Persistencia;
using Bounds.Persistencia.proveedores;
using Ging1991.Persistencia.Lectores;
using Bounds.Sistema.Ilustradores;

namespace Bounds.Contruccion {

	public class TopControl : SingletonMonoBehaviour<ConstructorControl> {

		public ControlBounds controlBounds;
		private ParametrosGlobales parametros;
		public GestorDeSonidos gestorDeSonidos;
		public GameObject boton;
		public ServicioGetWinratio.Salida salida;
		public IProveedor<int, CartaBD> proveedorCartas;
		public CartaGenerador cartaGenerador;
		public ListaCartas listaMejores;
		public ListaCartas listaPeores;
		public ListaCartas listaImpopulares;


		void Start() {
			parametros = controlBounds.InicializarEscena("GENERAL");
			gestorDeSonidos.Inicializar(new DireccionRecursos(parametros.direccionesGeneradas["SONIDOS"]));
			IProveedor<string, Sprite> ilustradorDeCartas = new IlustradorDeCartas(
				new DireccionRecursos(parametros.direccionesGeneradas["CARTAS_RECURSO"]),
				new DireccionDinamica(parametros.direccionesGeneradas["CARTAS_DINAMICA"])
			);

			proveedorCartas = new LectorCartas(new DireccionRecursos(parametros.direccionesGeneradas["CARTAS_DATOS"]));

			cartaGenerador.Inicializar(
				ilustradorDeCartas,
				proveedorCartas,
				new ProveedorColores(
					parametros.direccionesGeneradas["COLORES"],
					TipoLector.RECURSOS
				)
			);

		}

		public async void BotonActualizar() {
			boton.SetActive(false);

			try {
				await ActualizarDatos();
			}
			catch (Exception e) {
				Debug.LogException(e);
			}
			finally {
				boton.SetActive(true);
			}
		}

		public async Task ActualizarDatos() {
			ServicioGetWinratio api = new();
			salida = await api.EjecutarServicio();
			listaMejores.SetDatos(salida.top_mejores);
			listaPeores.SetDatos(salida.top_peores);
			listaImpopulares.SetDatos(salida.top_menos_jugadas);
		}

		public void Volver() {
			SceneManager.LoadScene("CONSTRUCCION SELECCION");
		}

	}

}