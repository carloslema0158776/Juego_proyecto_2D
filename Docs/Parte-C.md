# Parte C — Christian Guerrero

Abre `Assets/Scenes/Tunel.unity` y pulsa **Play**. Usa WASD o las flechas, sigue las marcas del suelo y gira por el extremo de cada pasillo. El cono pasa a rojo mientras te detecta. Si sales a tiempo evitas el daño. Los refugios turquesa son puntos de reaparición. Recoge el rombo dorado y entra por la puerta turquesa. La distancia mínima a paso continuo es de unos 2 minutos y 15 segundos. La práctica comienza con tres vidas.

## Para explicar el código

- **Encapsulamiento.** En `Foco` muestro `alcance`: el campo es privado y el setter de `Alcance` limita su valor entre 1 y 9. Puedo cambiar el alcance de un foco desde `MapaTunel.CrearFoco` para demostrar el efecto.
- **Herencia y polimorfismo.** `MapaTunel` guarda focos fijos y giratorios en una `List<Foco>`. `NivelTunel` llama a `ActualizarFoco` por igual para ambos. Cada subclase calcula su dirección con su propia implementación de `Direccion`.
- **Estados.** `Vigilando` pasa a `Alerta` cuando el jugador está dentro del cono y el rayo de detección no encuentra un muro. Si el jugador sale del haz vuelve a `Vigilando`. Si permanece, el nivel resta una vida.
- **Corrutina.** `Enfriar` apaga temporalmente el foco mediante `WaitForSeconds`. Los demás focos y el movimiento siguen funcionando.
- **Persistencia.** `DatosPartida` lleva escena, vidas, puntaje, segundos e identificadores de objetos. `GuardadoPartida` valida los datos, genera JSON con `JsonUtility` y escribe en `Application.persistentDataPath`. Primero escribe un temporal y después reemplaza el archivo anterior. `Continuar` lee y valida antes de restaurar y abrir la escena. Un archivo ausente, dañado o con datos inválidos devuelve un mensaje y deja disponible Jugar.

## Conexión con el proyecto del equipo

1. El GameManager persistente implementa `IEstadoPartida` sobre sus vidas, puntaje e inventario existentes. `Capturar(nivel)` crea una copia de estos datos. `Restaurar(datos)` repone los valores y actualiza el HUD con los eventos existentes. El túnel encuentra ese gestor al arrancar y lo usa para restar vidas y registrar la lente.
2. Cuando Carlos publique su interfaz, `PiezaTunel` debe implementar su firma de `IRecolectable`. La pieza ya registra `lente-del-faro` por 300 puntos a través del gestor. Desde la salida de Estación se carga `Tunel`.
3. Conecta el botón del menú a `ContinuarPartida.Continuar`, asigna el GameManager en el Inspector y vincula `Mostrar Mensaje` con el texto del menú. Para guardar desde Puente o Estación, llama a `GuardadoPartida.Guardar(gameManager.Capturar(siguienteEscena), out mensaje)` después de registrar la pieza y antes de cargar el siguiente nivel.
4. Incluye menú, niveles y escena final en el perfil de compilación. En el Inspector de `NivelTunel`, ajusta `Escena Final` y `Escena Menu` si el grupo usa nombres distintos de `Final` y `MenuPrincipal`. Para cerrar la integración, prueba Continuar después de salir del ejecutable, con archivo correcto, sin archivo y con JSON dañado. Prueba la derrota, la salida con la lente, el resumen final y la compilación Windows en un equipo sin Unity.

Gráficos del explorador y las piezas del entorno de Kenney, de los paquetes ya importados en `Assets/Arte`.

