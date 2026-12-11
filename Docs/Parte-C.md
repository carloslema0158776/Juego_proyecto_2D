# Túnel de vigilancia · Christian Guerrero

## Cómo jugar

En el menú **Aventura**, elige **Túnel**. Usa WASD o las flechas. Recorre los siete pasillos en zigzag y cruza por el extremo abierto de cada uno. Un haz rojo avisa que te está viendo. Si sales a tiempo, conservas la vida. Si te detecta, pierdes una vida y vuelves al último refugio turquesa. Al perder la última aparece la derrota.

Las 28 monedas son opcionales y valen 10 puntos cada una. La lente dorada del último pasillo vale 300 puntos y abre el portal turquesa que lleva al faro. Un recorrido con todas las monedas añade 580 puntos al puntaje con el que entraste.

## Qué mostrar en una defensa de 3 a 5 minutos

| En Unity o en el código | Cómo explicarlo |
| --- | --- |
| Entra en un haz y sal cuando se ponga rojo. Abre **Foco.cs**. | La propiedad `Alcance` usa un campo privado con `[SerializeField]`. Su setter usa `Mathf.Clamp` para mantener el valor entre 1 y 9. |
| Compara **FocoFijo.cs** y **FocoGiratorio.cs**. | Ambos heredan de `Foco` y sobrescriben `Direccion`. El nivel los recorre como una lista de focos. Cada objeto calcula su dirección según su clase. |
| Permanece en un haz. Muestra el `switch` de **Foco.cs**. | El foco pasa de Vigilando a Alerta. Si transcurre el tiempo de aviso, se pierde una vida. La corrutina `Enfriar` espera con `yield return` antes de volver a vigilar. El jugador sigue moviéndose durante la espera. |
| Recoge la lente. Abre **PiezaTunel.cs**. | Comparte el contrato `IRecolectable` con la pieza de Estación. La interfaz pide identificador, nombre y puntos. El túnel comprueba el identificador antes de añadirla al estado común. |
| Activa un refugio, recoge una moneda, cierra el juego y pulsa **Continuar**. | `NivelTunel` pide una copia del estado con `Capturar`. Añade el número de refugio. `GuardadoPartida` valida los datos y escribe el JSON. Al cargar se restauran vidas, puntos, tiempo, objetos y refugio. La moneda ya recogida queda oculta. |
| Muestra **GuardadoPartida.cs**, métodos `Guardar`, `Cargar` y `Continuar`. | Primero escribe un archivo temporal y luego reemplaza el anterior. Un archivo ausente o dañado produce un mensaje en el menú. Solo se restaura el estado y se cambia de escena cuando los datos son válidos. |

**Cambio corto para practicar en vivo.** En el Inspector de un foco, alarga el tiempo de alerta y entra otra vez en el haz. Antes de jugar, predice qué cambia y qué se conserva. El jugador debería disponer de más tiempo para escapar y seguir perdiendo una sola vida si permanece dentro.

## Integración con el equipo

El Túnel lee y modifica vidas, puntos y objetos mediante `IEstadoPartida`. Si se abre directamente desde Unity, utiliza el gestor de demostración para que se pueda jugar y llegar a `Final`. El gestor definitivo de Nicolás puede implementar el mismo contrato. Al copiar un `DatosPartida` restaurado debe conservar también `refugioTunel`. Los guardados anteriores comienzan en el primer refugio del nivel. Al perder la última vida puedes volver al menú e iniciar otra partida, o continuar el último guardado con vidas.

Gráficos del explorador y del entorno de Kenney. Los tonos del ambiente, las pisadas, los motores y las monedas se generan en `AudioFaro`.
