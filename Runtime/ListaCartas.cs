using System.Collections.Generic;
using Bounds.Cartas;
using UnityEngine;

namespace Bounds.Construccion {

	public class ListaCartas : MonoBehaviour {

		public CartaGenerador cartaGenerador;

		public void SetDatos(List<int> cartas) {
			for (int i = 0; i < 10; i++) {
				GameObject carta = transform.GetChild(i).gameObject;
				carta.SetActive(true);
				carta.GetComponent<CartaImagenID>().generador = cartaGenerador;
			}

			for (int i = 0; i < 10; i++) {
				GameObject carta = transform.GetChild(i).gameObject;
				carta.GetComponent<CartaImagenID>().MostrarCartaID(cartas[i]);
			}
		}

	}

}