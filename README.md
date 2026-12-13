# Juego 2D — Lenguajes de Programación

Reparto inicial del 9 de diciembre de 2026. Registrar con fecha cualquier cambio de responsable.

**Aventura — El faro de la quebrada.** Un explorador recupera tres piezas para encender un faro. El recorrido es Menú principal → Puente → Estación → Túnel → Escena final. Confirmar en clase que la temática sea distinta a la de los demás grupos.

## Cómo jugar

Abre `Assets/Scenes/MenuPrincipal.unity` en Unity 6000.6.8f1 y pulsa Play. En Windows, extrae todo el ZIP y abre `Aventura.exe`. Para jugar las cinco pantallas, elige **Puente**. Muévete con WASD o las flechas. En Estación, pulsa **E** junto a la bobina. En Túnel, recoge la lente dorada y entra al portal turquesa.

Pulsa **Esc** para guardar y regresar al menú. Con **Continuar** vuelves al nivel y a la posición guardados con tus vidas, puntos, objetos y tiempo. Elegir otra tarjeta reemplaza la única partida guardada.

## Reparto de los tres integrantes

| Integrante | Escena y autoría individual | Código compartido |
| --- | --- | --- |
| A — Nicolas Pazos | **Puente.** Cruzar usando plataformas móviles y recoger la primera pieza. Las caídas cuestan vidas. Derrota al agotarlas. Clases propuestas: Plataforma, PlataformaHorizontal y PlataformaVertical. Estados: Espera, Traslado y Regreso. Corrutina para la pausa entre recorridos. | **GameManager y HUD (5).** Un gestor con DontDestroyOnLoad conserva vidas, puntaje, tiempo y objetos. Emite eventos con event Action. El HUD común muestra vidas y puntaje, se suscribe en OnEnable, se desuscribe en OnDisable y muestra los valores actuales al activarse. |
| B — Carlos Lema | **Estación.** Esquivar pinchos fijos y retráctiles para recuperar la bobina. Cada contacto con pinchos activos cuesta un corazón. Derrota al agotarlos. Clases Trampa, PinchosFijos y PinchosRetractiles. Los retráctiles usan una propiedad validada, los estados Ocultos, Avisando y Activos, y una corrutina para alternar entre ellos. | **Interfaz, colecciones y LINQ (3 y 7).** Define IRecolectable. Cada autor la implementa en la clase que representa la pieza de su escena. Mantiene el inventario común con List<T> y una consulta LINQ con lambda, por ejemplo OrderBy para mostrar los objetos por nivel en el resumen final. |
| C — Christian Guerrero | **Túnel.** Avanzar entre focos de vigilancia y recoger la última pieza. Cada detección cuesta una vida y devuelve al jugador al último punto seguro. Derrota al agotarse las vidas. Clases propuestas: Foco, FocoFijo y FocoGiratorio. Estados: Vigilando, Alerta y Enfriamiento. Corrutina para gestionar el enfriamiento tras una detección. | **Guardado JSON y excepciones (8).** Guarda el nivel de reanudación, vidas, puntaje, tiempo y objetos con JsonUtility y File. Captura errores con try/catch, valida los datos cargados y permite iniciar una partida si el archivo falta o está dañado. El botón Continuar carga un guardado válido incluso tras cerrar y volver a abrir el juego. |

### Lo que cada autor debe entregar en su escena

- Una escena de **2 a 5 minutos** con instrucciones, objetivo, condición de derrota y al menos un enemigo, obstáculo u objeto interactivo programado por su autor.
- Cuatro conceptos escritos por el autor en su propia escena. **(1)** Campos privados con [SerializeField] y una propiedad con get/set validado. **(2)** Clase base propia con método virtual o abstract, dos subclases que lo sobrescriban y uso de ambas mediante el tipo base. **(4)** Un enum y un switch que controlen el comportamiento de un objeto. **(6)** Al menos una corrutina IEnumerator con yield return.
- Leer las vidas y modificar el estado por medio del GameManager común. Al ganar, registrar la pieza y los puntos, guardar el avance y usar SceneManager.LoadScene para abrir la escena siguiente. Nicolas lleva a Estación, Carlos a Túnel y Christian a la escena final.
- Un script por clase. Usar Assets/Scripts/Comun y Assets/Scripts/NOMBRE_DEL_ESTUDIANTE. Usar PascalCase en clases y métodos, camelCase en variables y una línea de comentario por clase con propósito y autor. Reutilizar la lógica compartida y escribir scripts propios.

## Trabajo de los tres

- Construir juntos el menú principal con **Jugar**, **Continuar**, **Créditos** y **Salir**. En Créditos, citar a Kenney por los gráficos utilizados de los paquetes importados y a los autores de cualquier otro recurso gráfico o de audio que se utilice.
- Construir juntos la escena final. Mostrar puntaje, tiempo y objetos leídos del estado global y ofrecer **Volver al menú**.
- Dar acceso al repositorio a los tres colaboradores. Cada integrante trabaja con su cuenta y hace commits frecuentes y descriptivos en su propia escena y en sus componentes. Usar una rama por integrante y revisar juntos la integración.
- Usar Unity con plantilla 2D y C#. El proyecto ya usa Unity 6000.6.8f1. Registrar las escenas en el perfil de compilación. Probar el recorrido completo y cada derrota sin errores de consola, el HUD entre escenas, el resumen final y Continuar con archivo válido, ausente y dañado.

## Entrega — 15 de diciembre de 2026

- **Nicolas coordina** la demo grupal de 5 minutos. Cada integrante ensaya su defensa de 3 a 5 minutos y practica explicar y modificar en vivo su escena y su código compartido.
- **Carlos coordina** el README final, los créditos y el video de 3 a 5 minutos. Mostrar el recorrido completo y recortar los tiempos muertos para incluir los tres niveles.
- **Christian coordina** la compilación para Windows en ZIP y su prueba en una computadora del laboratorio sin Unity. La consigna también permite WebGL.
- **Los tres revisan** la entrega en Blackboard: enlace al repositorio con el reparto y los tres colaboradores, ZIP ejecutable y video.

