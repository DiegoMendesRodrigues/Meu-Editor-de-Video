# Manual del usuario — Meu Editor de Vídeo

Este manual explica cómo instalar, usar y configurar Meu Editor de Vídeo. Está escrito para quien nunca ha editado vídeo. Los nombres de menús y botones son los mismos que aparecen en pantalla.

Los textos en **negrita** son nombres de menús, botones y opciones. El símbolo › separa los niveles de un menú: **Archivo › Exportar…** significa abrir el menú Archivo y elegir Exportar.

## Novedades de las versiones 1.6.0, 1.5.0 y 1.4.1

**Versión 1.6.0 (16 de diciembre de 2026): IA local para color, voz, ampliación y máscaras.** La IA local se ejecuta en su equipo y no envía nada a internet; solo el Centro de IAs, opcional, usa proveedores externos.

- **Color con IA:** **Corregir el color automáticamente**, paletas de color con un clic y **Igualar color** en la pestaña **IA local › Color**; la mejora de imagen ahora acepta también modelos Real-ESRGAN y APISR.
- **Ampliar vídeo (4×):** amplía el tramo del clip con el modelo elegido para su equipo (tarjeta gráfica o procesador), con tiempo estimado.
- **Voz:** **Mejorar la voz** y **Embellecer la voz** en tiempo real, escenarios listos calibrados por el audio del clip, reducción de ruido con IA y separación de voz y música. El audio original sigue en la línea de tiempo, en una pista silenciada.
- **Máscaras inteligentes:** el **Pincel inteligente** dibuja la máscara de un objeto con unos clics; **Seguir objeto** hace que la máscara siga al objeto en el vídeo (y se detiene sola en un corte de escena); **Usar el objeto** aplica color, desenfoque o blanco y negro solo al objeto o solo al fondo.
- **Eliminar objeto, color del objeto y capa propia:** con una máscara, **Eliminar el objeto** (MI-GAN) rellena el hueco con el fondo, **Corregir el color del objeto** corrige solo su color y **Objeto en capa propia** lo lleva a una pista superior. El seguimiento ganó **Continuar en el plano siguiente** y una estimación de tiempo más exacta.
- **Más efectos visuales:** once efectos nuevos en ocho familias (Color e imagen, Cinematográficos, Iluminación, Distorsión y glitch, Partículas y ambiente, Movimiento y cámara, Composición y Transformación visual), con 59 ajustes preestablecidos listos en las galerías de la biblioteca: **Duotone**, **Aislar color**, **Tilt-shift**, **Enfoque suave**, **Cine**, **Iluminación**, **Señal digital**, **Ambiente**, **Cámara**, **Composición** y **Estilo artístico**. Los efectos con sorteo tienen una **Semilla**, para que el resultado sea igual en el monitor y en la exportación.
- **Accesorios en el rostro:** en **Vídeo › Retocar**, el nuevo efecto **Accesorios en el rostro** fija al rostro gafas, sombreros, corona, orejas, bigote, barba, nariz de payaso y máscara (15 modelos 2D, dibujados para el programa). El accesorio sigue el rostro en el vídeo, fotograma a fotograma.
- **Zoom en la grabación de pantalla:** durante la grabación, una pulsación de **Ctrl+Alt** amplía la pantalla un 25 %, duplica el tamaño del cursor y hace que la imagen siga al ratón; otra pulsación vuelve a la normalidad. La ventana de grabación muestra las teclas de atajo antes de empezar (en Windows).
- **Tres nuevos proveedores de IA remota:** **Alibaba** (Wan 3.0, Wan 2.7 y Wan 2.6, con un gestor de regiones), **BytePlus** (Seedance 2.5, 2.0 y 1.0) y **Vidu** (Vidu Q3 Pro, Q3 Turbo y Q3 Pro Fast). Vea el **Centro de IAs remotas y en la nube**.
- **Eliminar objeto, más rápido y más seguro:** el modelo MI-GAN (unos 27 MB) rellena el fondo en la tarjeta gráfica, en unos 0,04 s por fotograma, y el programa avisa cuando el seguimiento de la máscara termina antes del final del clip. El **Asistente virtual** también se abre dentro del Centro de IA.
- El **Asistente virtual** ahora también responde sobre las IAs: proveedores, modelos, precios y comparaciones de la Central de IA y las IAs locales.
- Una línea azul separa las secciones de las pestañas de Propiedades, y las tareas largas muestran un aviso de progreso en la parte superior del panel.
- **Imagen y audio con BytePlus y Vidu:** además de vídeo, los dos proveedores generan ahora imágenes y audio desde el Centro de IAs.
- **Centro de IAs más ordenado:** oculte de las listas los modelos que no usa, siga una tarea cuando el proveedor rechaza la cancelación y vea en el simulador y en el comparador las unidades de cobro escritas por extenso.
- **El editor recuerda dónde estaba:** el panel de Propiedades, el diseño, el zoom y los textos de los formularios de IA siguen como estaban cuando vuelve del Centro de IAs.

**Versión 1.5.0 (7 de diciembre de 2026): IAs remotas y en la nube.** La gran novedad es el **Centro de IAs remotas y en la nube**, que conecta el editor con proveedores externos de inteligencia artificial (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen y Kie.ai) para generar imagen, vídeo y voz y escribir textos, con su propia clave de API. Viene desactivada, y nada sale de su equipo sin su autorización en cada envío. Vea los detalles en **Centro de IAs remotas y en la nube**, en la sección **Inteligencia artificial**.

![Catálogo de modelos, con los filtros, la lista de modelos y el formulario del modelo elegido.](imagens/es/central-catalogo.jpg)

- **Vista general, Proveedores y Catálogo de modelos:** registre la clave de cada proveedor, vea el saldo y filtre los modelos por proveedor, tipo de contenido y lo que hace el modelo.
- **Comparador de precios y Simulador de costos:** estime el costo antes de enviar nada.
- **Consentimiento en cada envío, límites de costo e Historial de consumo:** usted ve lo que se enviará, controla cuánto gasta y sigue el consumo por período y por proveedor.
- **Tareas y Visor de pruebas:** siga la generación, cancele cuando el proveedor lo permita y vea y escuche el resultado antes de decidir qué hacer con él.
- **Biblioteca de resultados:** cada resultado terminado se descarga una sola vez a la carpeta Library, con miniatura, filtros y botones para insertarlo en el proyecto.
- **IA remota en el editor:** la pestaña **IA remota** del panel de Propiedades envía solicitudes a las IAs remotas usando el clip seleccionado y sus medios, y coloca el resultado automáticamente en la biblioteca del proyecto y en la línea de tiempo.
- **Modelos de IAs locales:** el menú **Herramientas › Modelos de IAs locales** gestiona los modelos que se ejecutan en su equipo, que siguen funcionando sin internet.

**Versión 1.4.1 (4 de diciembre de 2026).**

- La descarga de los modelos de IA vuelve a intentarlo sola tras un fallo de red y explica qué hacer cuando el archivo ya no está disponible.
- La ventana de voz (subtítulos y voz) ya viene con el idioma de la interfaz e incluye francés y alemán.
- Las galerías de **Filtros**, **Efectos** y **Color** muestran miniaturas hechas con fotogramas de vídeo reales, y la pestaña **IA local** muestra el resultado de **Quitar fondo**.
- Se pueden instalar seis idiomas más desde el sitio web (italiano, indonesio, turco, tagalo, neerlandés y danés), con el manual en el mismo idioma.
- El programa funciona en Windows 11 y en Linux (Debian 12 o más reciente, Ubuntu 22.04 o más reciente), con paquetes para Debian y Ubuntu, Fedora y Arch Linux.
- Se corrigió el error al cerrar el editor, y se revisaron textos y traducciones en los seis idiomas.

## Primeros pasos

Meu Editor de Vídeo funciona en Windows 11 de 64 bits y en Linux de 64 bits (Debian 12 o posterior, Ubuntu 22.04 o posterior). En Windows, use uno de los dos archivos de instalación:

- **MeuEditorDeVideo-…-Setup.exe**: instalador completo. Recomendado para la mayoría de las personas.
- **MeuEditorDeVideo-…-x64.msi**: paquete de Windows Installer, para quien prefiere la instalación estándar de Windows.

Ejecute el archivo, siga las pantallas y, al final, abra el programa desde el menú Inicio. No hace falta instalar nada más por separado.

> Si Windows muestra el aviso "Windows protegió su PC", haga clic en "Más información" y luego en "Ejecutar de todas formas". Este aviso aparece en programas sin certificado de firma digital.

En **Linux**, instale el paquete **meu-editor-de-video_…_amd64.deb** con el comando `sudo apt install ./meu-editor-de-video_…_amd64.deb`; apt instala también las bibliotecas necesarias. Después, abra el programa desde el menú de aplicaciones o con el comando `meu-editor-de-video`. Para la narración de textos, instale también el paquete `espeak-ng`.

### Requisitos del equipo

Estos son los requisitos previstos en la especificación del producto:

- **Mínimo:** Windows 11 de 64 bits, procesador Intel Core i5 o AMD Ryzen 5, 16 GB de RAM, tarjeta gráfica compatible con Direct3D y SSD de al menos 512 GB.
- **Recomendado:** Windows 11 de 64 bits, procesador Intel Core i7 o AMD Ryzen 7, 32 GB de RAM o más, tarjeta gráfica NVIDIA RTX o AMD Radeon con 8 GB de memoria de vídeo o más y SSD NVMe de 1 TB o más.

No es obligatorio tener una tarjeta gráfica dedicada, pero hace que la vista previa, la exportación y las funciones de inteligencia artificial sean mucho más rápidas.

Linux necesita la misma memoria y el mismo almacenamiento, y las funciones de inteligencia artificial se ejecutan en el procesador.

### Al abrir el programa

![Ventana de bienvenida, que aparece la primera vez.](imagens/es/boas-vindas.jpg)

La primera vez (o si falta alguna preferencia o está vacía en las preferencias del programa), aparece la ventana **Bienvenido a Meu Editor de Vídeos**. Rellene **Nombre completo**, **Idioma del sistema**, **Tema** (Claro, Oscuro o Seguir el sistema operativo) y **Buscar nuevas actualizaciones cada mes** (Sí o No) y haga clic en **Guardar las preferencias**. Todos los campos son obligatorios y la ventana solo se cierra después de guardar. Si elige otro idioma, el programa se reinicia en él. Después puede cambiar las preferencias en **Herramientas › Configuración… › General**.

El programa se abre directamente en la pantalla de edición, con un proyecto nuevo y vacío llamado "Sin título". Si existe una copia de un proyecto que no se cerró correctamente, el programa pregunta si desea recuperarla (vea la sección Guardar, guardado automático y recuperación).

Los cinco últimos proyectos abiertos aparecen en el menú **Archivo**, entre separadores. Haga clic en uno para abrirlo. Si el archivo se movió o se eliminó, el programa avisa y lo quita de la lista.

### Crear un proyecto

![Ventana Nuevo proyecto, con la plantilla, el nombre, la carpeta y los ajustes del vídeo.](imagens/es/criar.jpg)

1. Elija **Archivo › Nuevo proyecto…**.
2. Escriba un nombre en "Nombre del proyecto".
3. Elija la carpeta donde se guardará el proyecto en "Carpeta del proyecto" (use **Examinar…** si lo desea).
4. Elija una "Plantilla de proyecto". Las plantillas ya traen la resolución, la relación de aspecto y la frecuencia de fotogramas indicadas. Hay plantillas para vídeo horizontal (Full HD, 4K y cine), vertical y cuadrado, y plantillas para plataformas como YouTube, Instagram, TikTok, WhatsApp y Facebook.
5. Si lo prefiere, ajuste manualmente la resolución, la relación de aspecto, la frecuencia de fotogramas (FPS) y el perfil de color.
6. En "Almacenamiento de los medios", elija una opción:
   - **Vincular medios (los archivos se quedan donde están)**: el proyecto guarda solo la ruta de los archivos. Es lo más ligero, pero los archivos deben seguir en el mismo lugar.
   - **Empaquetar medios en el proyecto (.med independiente)**: los medios se copian dentro del proyecto. Úselo si quiere llevar el proyecto a otro equipo.
7. Haga clic en **Crear proyecto**.

### Abrir un proyecto existente

![Menú Archivo, con Abrir… y la lista de proyectos recientes.](imagens/es/abrir-existente.jpg)

Hay tres maneras:

- Elija **Archivo › Abrir…** y seleccione el archivo .med.
- Haga clic en uno de los proyectos recientes del menú **Archivo**.
- Haga doble clic en el archivo .med en el Explorador de archivos. El programa abre el proyecto automáticamente.

## La pantalla de edición

Después de crear o abrir un proyecto, aparece la pantalla de edición. Está dividida en áreas:

![Ventana de edición: biblioteca, monitor, panel Propiedades y línea de tiempo.](imagens/es/edicao.jpg)

- **Barra superior** (arriba de la ventana): a la izquierda, los menús **Archivo**, **Editar**, **Ver**, **Proyecto**, **Herramientas** y **Ayuda** y los botones **Guardar**, **Deshacer** y **Rehacer**; en el centro, el nombre del proyecto; a la derecha, **Tema**, **Cola de renderizado**, **Exportar** y los botones para minimizar, maximizar y cerrar la ventana. Arrastre la barra para mover la ventana y haga doble clic en ella para maximizar o restaurar.
- **Biblioteca de medios** (a la izquierda): arriba están las pestañas Biblioteca de medios, Vídeos, Imágenes, Audios, Elementos gráficos, Textos, Transiciones, Efectos y Color. Pase el ratón sobre una pestaña para ver el nombre completo. Los medios importados aparecen en una cuadrícula, con miniatura y duración.
- **Vista previa** (en el centro, arriba): muestra el resultado del vídeo. Arriba están la resolución de la vista previa, el botón Proxy y el botón **Maximizar el monitor**, que hace que la vista previa cubra la biblioteca y la línea de tiempo (el panel Propiedades sigue visible; haga clic de nuevo para restaurar); abajo, la barra de posición (arrástrela para ir a cualquier punto), los botones de reproducir, pausar y avanzar fotograma a fotograma, el volumen, la captura de fotograma (guarda el fotograma actual en PNG o JPEG, a la resolución del proyecto; también en **Archivo › Exportar fotograma actual…**) y la pantalla completa.
- **Propiedades** (a la derecha): muestra la información y la configuración del elemento seleccionado. Está dividida en pestañas: **Proyecto** (resolución, frecuencia de fotogramas, duración, cantidad de medios y clips, archivo), **Medio**, **Vídeo**, **Texto**, **Composición**, **IA local**, **IA remota**, **Audio**, **Efectos**, **Color** e **Historial**. En la esquina inferior derecha, los accesos **Manual del usuario** y **Asistente virtual** abren la ayuda con un clic.
- **Línea de tiempo** (abajo): donde monta el vídeo. Cada fila horizontal es una pista. Hay una barra de herramientas justo encima.

> Cuando el nombre del proyecto aparece con la marca "● sin guardar", hay cambios que todavía no se han guardado. Use **Archivo › Guardar** o Ctrl+S.

### Contraer y abrir el panel de Propiedades

![Panel de Propiedades contraído: solo la franja de iconos de las pestañas, a la derecha.](imagens/es/painel-recolhido.jpg)

El panel de Propiedades, a la derecha, puede quedar contraído: en su lugar aparece una franja estrecha solo con los iconos de las pestañas (Proyecto, Medio, Vídeo, Texto, Composición, IA local, IA remota, Audio, Efectos, Color, Historial) y, abajo, los accesos **Manual del usuario** y **Asistente virtual**. El programa se abre así, y con el panel contraído la vista previa y la línea de tiempo ganan espacio.

- **Contraer:** con el panel abierto, haga clic en el botón **»** de su esquina superior derecha. (En el modo de diseño **Vídeo** el panel no se contrae.)
- **Abrir de nuevo:** haga clic en el botón **«** de la parte superior de la franja; el panel vuelve con el ancho que tenía.
- **Abrir directamente en una pestaña:** haga clic en el icono de la pestaña que quiere (por ejemplo, **Color**) y el panel se abre en ella. **Manual del usuario** y **Asistente virtual** abren la ayuda sin expandir el panel.

### Menús

![Menú Herramientas abierto en la barra de menús del editor.](imagens/es/menus.jpg)

- **Archivo**: nuevo proyecto, **nuevo a partir de plantilla**, abrir, importar medios, importar secuencia de imágenes, guardar, guardar como, crear copia de seguridad, exportar, cola de renderizado, exportar fotograma actual (PNG o JPEG) y los cinco proyectos recientes.
- **Editar**: deshacer y rehacer; seleccionar todo; dividir; **unir los cortes** (deshace una división: haga clic en la regla sobre el punto del corte; solo está disponible cuando los dos lados son la continuación del mismo medio, sin ajustes distintos); cortar, copiar, pegar en el cursor y duplicar; eliminar, eliminar y cerrar el hueco (solo en la pista del clip) y **eliminar y unir** (cierra el hueco en todas las pistas, manteniendo la sincronía; las pistas bloqueadas no se mueven y la operación se rechaza si un clip de otra pista ocupa parte del tramo eliminado).
- **Ver**:
  - **Modo del diseño**: **Predeterminado**; **Línea de tiempo** (la línea de tiempo ocupa todo el ancho); **Vídeo** (el monitor ocupa la mitad derecha, a toda la altura).
  - **Calidad de reproducción**: Automática, Completa, 1/2 o 1/4.
  - **Nivel de zoom del vídeo**: Ajustar (cabe en el monitor) o del 10% al 400%; por encima del tamaño del monitor aparecen barras de desplazamiento.
  - **Reproducir/Pausar**, **Detener** (vuelve al punto donde empezó la reproducción) e **Intervalo de reproducción en bucle** (repite la selección de la línea de tiempo o, sin selección, el proyecto entero).
  - **Regla**: reglas en píxeles del vídeo arriba y a la izquierda de la imagen.
- **Proyecto**: empaquetar medios en el proyecto, **reencuadrar automáticamente**, **guardar como plantilla**, **capa de ajuste**, **clip compuesto**, **pantalla dividida**, **multicámara** y localizar medios ausentes (vea [Capas de ajuste, clips compuestos, pantalla dividida y multicámara](#capas-de-ajuste-clips-compuestos-pantalla-dividida-y-multicámara)).
  - **Guardar como plantilla…** guarda una copia del proyecto guardado en sus plantillas. **Archivo › Nuevo a partir de plantilla…** elige una plantilla (suya o de un paquete), pregunta dónde guardar el proyecto nuevo y abre la copia; la plantilla queda intacta.
  - **Reencuadrar automáticamente…** cambia el formato del proyecto (9:16 para Reels, TikTok y Shorts; 1:1; 4:5; 16:9) y recoloca cada clip de vídeo e imagen para cubrir el nuevo encuadre. En **Seguir**, elija **Cara**, **Cuerpo entero** o **Centro del encuadre**. Para seguir a la persona, el programa usa el modelo de eliminación de fondo y crea fotogramas clave de posición, que puede ajustar después en la pestaña Vídeo. Los textos quedan como están. El progreso aparece en la pestaña **IA local**, y todo se deshace con un solo Ctrl+Z.
- **Herramientas**: mezclador de audio, editor de subtítulos, importar y exportar subtítulos, **texto a voz**, **analizar medios**, **grabar pantalla, webcam y micrófono**, **paquetes de contenido**, modelos de IA y configuración.
  - **Grabar pantalla, webcam y micrófono…** graba el escritorio, una webcam en una esquina de la pantalla y el sonido de un micrófono, todo a la vez, en un archivo MP4. Con más de un monitor, elija en **Pantalla a grabar** qué pantalla grabar (o todas). Después, en **Qué grabar**, elija **Pantalla completa** o **Solo una ventana**; en ese caso, elija en **Ventana a grabar** una de las ventanas abiertas en la pantalla elegida (las ventanas minimizadas no aparecen; manténgala abierta y visible durante la grabación). La webcam ocupa una décima parte del ancho de la pantalla grabada. Al hacer clic en **Grabar**, el programa se minimiza y aparece una cuenta atrás 5, 4, 3, 2, 1 en el centro de la pantalla antes de empezar a grabar. Para detener, pulse **F10** (funciona con cualquier programa en primer plano); el programa vuelve a aparecer. La grabación va a la carpeta **Grabaciones** (junto al proyecto o en Vídeos › Meu Editor de Vídeo), entra en la biblioteca (categoría Grabaciones) y, si la opción está marcada, en la línea de tiempo en el cursor. Sin la pantalla, graba solo la webcam. En Linux con Wayland, la pantalla no se puede grabar y F10 solo funciona con el programa en primer plano. **Zoom durante la grabación (Windows):** con la grabación en curso, dé una pulsación a **Ctrl+Alt** (las dos teclas juntas, sin otra tecla) para ampliar la pantalla un 25 %: el cursor duplica su tamaño, queda en el centro de la imagen ampliada y la imagen sigue al ratón. Una nueva pulsación vuelve a la normalidad. El zoom queda en el archivo grabado. Las teclas aparecen en la ventana antes de grabar y se pueden cambiar en **Configuración › Atajos**.
  - **Paquetes de contenido…** instala, exporta y elimina paquetes de pegatinas, títulos y plantillas de proyecto (archivos .medpack). Un paquete es un ZIP con las carpetas `figurinhas` (PNG, GIF, WebP, JPEG o SVG), `titulos` (.medtitle) y `modelos` (.med) y, opcionalmente, un `pacote.json` con el nombre (por ejemplo `{"nome": "Fiesta de verano"}`). Los elementos que usted guarda quedan en el paquete **Mis elementos**; use **Exportar…** para compartirlo.
  - **Texto a voz…** convierte un texto en narración con las voces instaladas en el equipo, sin internet. Escriba el texto, elija la **Voz** y la **Velocidad** y haga clic en **Generar e insertar**: el audio va a la biblioteca (categoría Narración) y se coloca en el cursor, en la primera pista de audio libre o en una pista nueva llamada Narración. Para tener más voces, instálelas en **Configuración de Windows › Hora e idioma › Voz**. En Linux, la narración usa espeak-ng (instale el paquete `espeak-ng`).
  - **Analizar medios** pone etiquetas a todos los medios de la biblioteca: tipo, orientación (horizontal, vertical, cuadrado), resolución (HD, Full HD, 4K), duración (corto, largo) y sonido. Con los modelos instalados, también **voz** o **sin voz**, el número de **escenas** y **persona** o **sin personas**. Las etiquetas aparecen al pasar el ratón sobre el medio, y el cuadro **Buscar…** de la biblioteca también busca en ellas.
- **Ayuda**: **Manual del usuario** (F1), **Asistente virtual** (Mayús+F1), **Atajos de teclado…**, **Información del sistema…**, **Abrir carpeta de registros**, **Licencias de terceros**, **Acerca de Meu Editor de Vídeo**, **Soporte técnico** (abre la página de atención en el navegador, en el idioma del programa), **Buscar actualizaciones** (consulta por internet si la versión publicada es igual a la instalada y, según sea igual o diferente, muestra "¡Tienes la versión más reciente!" o la ventana **Nueva versión disponible**, con la versión, los idiomas, los sistemas compatibles, el autor y los enlaces de descarga en Microsoft Store y en el sitio AplicativosIA.Online; al hacer clic en **Cerrar esta ventana**, se guarda la fecha de la comprobación). En **Acerca de Meu Editor de Vídeo**, el icono de LinkedIn abre el perfil del autor en el navegador. También tiene los enlaces **Visite nuestro sitio web** (el sitio del programa, en el idioma de la interfaz) y **Visite el GitHub de Meu Editor de Vídeo** (el código fuente).

El **Manual del usuario** abre este manual dentro del programa, sin internet. La lista de la izquierda lleva a cada tema y Ctrl+F busca una palabra. La ventana puede quedar abierta mientras edita.

**Atajos de teclado…** muestra los atajos en uso, incluidos los que usted cambió. **Información del sistema…** muestra la versión, Windows, el procesador, la memoria, la tarjeta gráfica, los modelos de IA y las carpetas del programa; el botón **Copiar** lo lleva todo al portapapeles, útil al pedir ayuda.

## Importar medios

Importar es traer al proyecto los archivos que va a usar, como vídeos, fotos, música y grabaciones. Los archivos originales no se modifican.

### Formatos admitidos

![Biblioteca de medios con la resolución y la frecuencia de fotogramas de cada archivo.](imagens/es/formatos.jpg)

- **Vídeo**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG y MPEG, M2TS, MTS, TS, 3GP, OGV, MXF y VOB.
- **Audio**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 y AMR.
- **Imagen**: JPG y JPEG, PNG, BMP, TIF y TIFF, WebP, TGA, JFIF y SVG.
- **GIF animado**: GIF.
- **Secuencia de imágenes**: una serie de fotos numeradas, como foto_0001.png, foto_0002.png, etc.

Los archivos de otros formatos se rechazan con el mensaje "Formato de archivo no admitido.".

### Cómo importar

![Editor con la biblioteca de medios y el botón Importar medios.](imagens/es/importar.jpg)

1. Haga clic en **Importar medios** en el panel de la biblioteca, o use **Archivo › Importar medios…** (atajo Ctrl+I).
2. Elija uno o varios archivos y confirme.
3. Siga el progreso. El mensaje "Importando 3 de 10" indica cuántos archivos se han leído.

También puede arrastrar archivos o carpetas desde el Explorador de archivos y soltarlos sobre la biblioteca de medios. Cuando el archivo está sobre el área correcta, aparece la indicación "Suelte para importar".

Para una secuencia de imágenes, use **Archivo › Importar secuencia de imágenes…**. El programa reconoce la numeración automáticamente.

Cada medio importado recibe una miniatura. Al seleccionar un medio, la pestaña **Medio** de las propiedades muestra la duración, la resolución, la frecuencia de fotogramas y otros datos del archivo.

### Organizar la biblioteca

![Menú contextual de un medio de la biblioteca.](imagens/es/organizar.jpg)

- Use el cuadro **Buscar…** para encontrar un medio por nombre, categoría o por las etiquetas creadas en **Herramientas › Analizar medios** (por ejemplo "voz", "persona" o "vertical").
- Haga clic derecho en un medio para **Cambiar nombre…**, **Definir categoría…**, **Quitar categoría**, **Añadir a la línea de tiempo** o **Quitar del proyecto**.
- Quitar un medio del proyecto no borra el archivo del equipo.

### Medios ausentes

![Aviso de medios no encontrados, con los botones Localizar… y Buscar en carpeta…](imagens/es/ausente.jpg)

Si un archivo se movió, cambió de nombre o se eliminó, el proyecto muestra el aviso "No se encontraron algunos medios del proyecto" al abrirse. El aviso también aparece en la barra de estado como "Medios ausentes", con la cantidad de medios afectados. Para resolverlo:

1. Haga clic en **Localizar…** para indicar el archivo, o en **Buscar en carpeta…** para que el programa busque en las carpetas y subcarpetas que elija.
2. Si no quiere localizarlos ahora, haga clic en **Continuar sin los medios**. Los tramos quedan marcados como ausentes y pueden localizarse después.

Puede abrir esta ventana en cualquier momento en **Proyecto › Localizar medios ausentes…**. En un proyecto descargado de internet, el programa no busca medios ni LUT que estén en otro equipo de la red, porque solo con consultar ese equipo ya le enviaría sus datos de acceso de Windows: esos medios aparecen como ausentes y esas LUT quedan desactivadas. Si confía en el origen del proyecto, localice los medios en esta ventana y active las LUT en el panel **Propiedades**.

Para evitar este problema al llevar el proyecto a otro equipo, use **Proyecto › Empaquetar medios en el proyecto…**. Copia los medios dentro del archivo del proyecto.

### Proxies (versiones ligeras para editar)

Un proxy es una copia ligera de un vídeo grande, en 540p, usada solo para que la vista previa sea más fluida. La exportación siempre usa el archivo original.

- Para crear un proxy, haga clic derecho en el vídeo de la biblioteca y elija **Generar proxy de edición (540p)**.
- Para borrar un proxy, elija **Eliminar proxy**.
- En el monitor, la opción **Usar proxies en la vista previa** activa o desactiva su uso.
- En **Herramientas › Configuración…**, puede pedir que los proxies se generen automáticamente para vídeos de más de 1080p.

## Editar en la línea de tiempo

La línea de tiempo es donde se monta el vídeo de izquierda a derecha. El **cursor** (una línea vertical) muestra el instante que se ve en la vista previa. Los trozos de medios colocados en las pistas se llaman clips.

### Colocar medios en la línea de tiempo

![Clips de vídeo, audio y texto colocados en las pistas de la línea de tiempo.](imagens/es/colocar.jpg)

- Arrastre un medio de la biblioteca a una pista.
- O seleccione el medio en la biblioteca y haga clic en **Añadir a la línea de tiempo**, en la barra de herramientas. Las imágenes y los audios entran en la posición del cursor: la imagen va a una pista de Imagen libre o, si no, a una pista de vídeo vacía; el audio va a una pista de audio libre en ese tramo. Si ninguna sirve, el programa crea una pista nueva.

### Mover, recortar y dividir

![Menú contextual de un clip, con Dividir, Velocidad… y Eliminar y cerrar el hueco.](imagens/es/mover.jpg)

- **Mover**: arrastre el clip a otro lugar de la pista o a otra pista del mismo tipo.
- **Recortar el inicio o el final**: arrastre el borde del clip para acortar o alargar el tramo usado.
- **Dividir**: coloque el cursor en el punto deseado y haga clic en **Dividir** en la barra de herramientas, o pulse S. El clip se corta en dos en ese punto.
- **Unir los cortes** (menú Editar): vuelve a unir las dos partes de un clip dividido. Coloque el cursor sobre el punto del corte; solo funciona cuando las dos partes son la continuación del mismo medio, sin ajustes distintos.
- **Eliminar**: seleccione el clip y pulse Supr. También puede usar el botón **Eliminar selección**.
- **Eliminar y cerrar el hueco**: borra el clip y desplaza los clips siguientes para llenar el vacío. Use Mayús+Supr.
- **Recortar y ampliar**: seleccione un clip de vídeo o imagen y haga clic en el botón de recorte de la barra de botones de la línea de tiempo. En la ventana que se abre, arrastre sobre el fotograma para marcar el área que debe quedar en el vídeo: arrastre dentro del área para moverla, use los tiradores de las esquinas y los bordes para cambiar el tamaño, o arrastre fuera de ella para dibujar otra. La barra de tiempo recorre el clip para elegir un fotograma de referencia. En **Proporción**, elija **Libre**, la proporción del proyecto, la original o una fija (16:9, 9:16, 1:1, 4:3, 3:4, 4:5); con proporción fija, solo las esquinas cambian el tamaño. **Tamaño** muestra el área en píxeles del vídeo. Al hacer clic en **Aplicar**, el área marcada se amplía para ocupar el fotograma, centrada; si su proporción es distinta de la del proyecto, quedan franjas. Se eliminan el giro y los keyframes de posición y escala del clip, y el tamaño del proyecto no cambia. **Restablecer** vuelve al fotograma completo. Ctrl+Z lo deshace.
- **Añadir texto simple**: el botón **T** de la barra de botones de la línea de tiempo crea un texto simple en la posición del cursor y abre la pestaña **Texto** de las propiedades para escribirlo y darle formato.
- **Herramientas de dibujo**: el botón de formas abre un menú con **Rectángulo**, **Flecha**, **Elipse**, **Triángulo**, **Línea** y **Polígono**. La forma elegida se coloca en la posición del cursor, con 5 segundos, en una pista de gráficos libre, y se abre la pestaña **Vídeo** de las propiedades para ajustar tamaño, color y contorno.
- **Copiar, cortar, pegar y duplicar**: use Ctrl+C, Ctrl+X, Ctrl+V y Ctrl+D. Al pegar, el clip va a la posición del cursor.

### Imán y edición en cascada

![Barra de herramientas de la línea de tiempo, con el ajuste magnético activado.](imagens/es/ima.jpg)

- **Imán de alineación** (tecla N): cuando está activado, el clip "se pega" a los bordes de otros clips y al cursor, lo que facilita encajar las partes sin dejar huecos. El botón está en la barra de herramientas.
- **Edición en cascada (ripple)**: cuando está activada, mover o recortar un clip empuja los clips siguientes, sin dejar huecos.

### Pistas

![Botón Añadir pista abierto, con los tipos de pista.](imagens/es/trilhas.jpg)

Las pistas son las filas horizontales de la línea de tiempo. Para añadir una pista, haga clic en el botón **Añadir pista** y elija el tipo (toda pista nueva, creada por usted o por el programa, se añade arriba, encima de todas las demás):

- **Pista de vídeo**
- **Pista de audio**
- **Pista de imagen**
- **Pista de texto**
- **Pista de subtítulos**
- **Pista de efectos**

Cada pista tiene tres botones en la cabecera de la izquierda:

- **Ocultar**: oculta la pista en la vista previa.
- **Silenciar**: silencia la pista de audio.
- **Bloquear**: impide cambios en la pista, para no tocar lo que ya está listo.

Haga clic derecho en el nombre de la pista para **Cambiar nombre de la pista…** o **Quitar pista**. Para cambiar el orden de las pistas, arrastre el nombre de una pista hacia arriba o hacia abajo (o use **Mover pista hacia arriba** y **Mover pista hacia abajo** en el mismo menú). La pista de arriba aparece delante.

### Agrupar y vincular

- **Agrupar** (Ctrl+G): une varios clips para que se muevan juntos. Use **Desagrupar** (Ctrl+Mayús+G) para separarlos.
- **Vincular audio y vídeo**: hace que el audio de un vídeo siga al vídeo. Use **Desvincular audio y vídeo** para separarlos.

### Velocidad del clip

Haga clic derecho en el clip y elija **Velocidad…** para hacerlo más rápido o más lento. En la pestaña **Vídeo** de las propiedades, la lista de velocidades va de 0,25× (cámara lenta) a 8× (acelerado).

### Activar y desactivar clips

![Clip desactivado en la línea de tiempo, atenuado y con el símbolo ⊘.](imagens/es/ativar.jpg)

Haga clic derecho en el clip y elija **Activar/desactivar clip**. Un clip desactivado sigue en la línea de tiempo (atenuado y con el símbolo ⊘), pero no se ve ni se oye en la reproducción ni en la exportación.

### Capas de ajuste, clips compuestos, pantalla dividida y multicámara

![Menú Proyecto, con capa de ajuste, clip compuesto, pantalla dividida y multicámara.](imagens/es/camadas.jpg)

- **Capa de ajuste** (**Proyecto › Añadir capa de ajuste**): crea en el cursor un clip de 5 segundos en una pista de efectos. Los efectos y la corrección de color colocados en él se aplican a **todas las pistas de abajo** durante el tiempo del clip. Seleccione la capa y añada efectos en las pestañas **Efectos** y **Color**. La opacidad de la capa dosifica el efecto y las máscaras limitan el área. Estire o mueva la capa como cualquier clip.
- **Clip compuesto** (**Proyecto › Crear clip compuesto…** o menú contextual): junta los clips seleccionados (con sus audios vinculados) en un único clip, que se mueve, se recorta y recibe efectos como uno solo. Las pistas y posiciones originales se guardan dentro de él. **Deshacer clip compuesto** devuelve los clips a la línea de tiempo, en pistas nuevas, solo con el tramo que mostraba el clip compuesto. El sonido del clip compuesto sigue la velocidad, la curva de velocidad (Time Warp) y la inversión del propio clip compuesto, como el de un clip común.
- **Pantalla dividida** (**Proyecto › Pantalla dividida**): seleccione de 2 a 4 clips de vídeo o imagen, cada uno en una pista distinta, y elija un diseño: **2 lado a lado**, **2 apilados**, **3 columnas**, **3 franjas**, **1 grande y 2 pequeños** o **4 en cuadrícula**. Cada clip (en el orden de las pistas, de arriba abajo) se amplía para cubrir su parte del encuadre y se recorta el exceso. Ajuste después la posición y el recorte en la pestaña Vídeo.
- **Multicámara** (**Proyecto › Multicámara**): ponga cada cámara en una pista de vídeo, sincronizadas (por ejemplo, con **Sincronizar por el audio**). Durante la reproducción o parado, elija **Cámara 1** a **Cámara 4** (Alt+1 a Alt+4, con el foco en la línea de tiempo) para mostrar esa cámara **a partir del cursor**: el programa corta todas las cámaras en el cursor y desactiva las demás. La cámara 1 es la pista de vídeo más alta con clip en el cursor. El audio no cambia.

### Color del clip

Para identificar clips de forma visual, seleccione uno o varios clips, haga clic derecho y elija **Color del clip**. El color se guarda en el proyecto y puede deshacerse con Ctrl+Z. Elija **Automático (por tipo)** para volver al color predeterminado (vídeo, imagen, audio o texto).

Los proyectos con colores de clip usan el formato 1.3. Las versiones anteriores del programa abren estos proyectos con un aviso e ignoran los colores.

### Marcadores

Los marcadores son recordatorios en la regla de tiempo, útiles para anotar puntos importantes, como el inicio de una frase.

- Coloque el cursor y haga clic en **Añadir marcador** o pulse M.
- Haga clic derecho en el marcador para **Cambiar nombre del marcador…** o **Quitar marcador**.

### Zoom de la línea de tiempo

Use los botones de zoom de la barra de herramientas, o los atajos:

- Acercar: Ctrl + tecla más (o + del teclado numérico)
- Alejar: Ctrl + tecla menos (o - del teclado numérico)
- Ajustar a la ventana: Mayús+Z

### Deshacer y rehacer

- **Deshacer** (Ctrl+Z) y **Rehacer** (Ctrl+Y o Ctrl+Mayús+Z) retroceden y avanzan en las últimas acciones.
- La pestaña **Historial** de las propiedades muestra la lista de acciones realizadas. Haga clic en una para volver el proyecto a ese punto.

### Navegar por el vídeo

- Espacio: reproduce o pausa.
- Flechas izquierda y derecha: retroceden o avanzan un fotograma.
- Mayús con las flechas: retroceden o avanzan un segundo.
- Arriba y abajo: van al corte anterior y al siguiente.
- Inicio y Fin: van al principio y al final.

## Efectos visuales, texto y transiciones

Para aplicar un efecto, seleccione el clip en la línea de tiempo y use las pestañas de las propiedades. También puede usar las secciones de la biblioteca, como **Efectos**, **Color** y **Transiciones**: haga doble clic en un elemento para aplicarlo en el cursor o al clip seleccionado, o use el botón **Aplicar al clip seleccionado**. Los efectos y las transiciones también sirven para imágenes, stickers y textos, y la pestaña **Color** ajusta los colores de imágenes y stickers. Al insertar un clip, el panel de propiedades se abre solo en la pestaña adecuada: **Texto** para textos, **Vídeo** para vídeos, imágenes y stickers, y **Audio** para audios.

![Biblioteca de transiciones junto al monitor y la línea de tiempo.](imagens/es/transicoes.jpg)

La sección **Efectos** de la biblioteca muestra los efectos de vídeo listos como miniaturas, separados por categoría (elija la categoría en la lista encima de las miniaturas): **Tendencias**, **Aperturas**, **Cierres**, **Amor**, **Fiesta**, **Borde**, **Resaltar**, **Distorsión**, **Fallo digital**, **Parpadeo**, **Grunge**, **Lupa**, **Luz**, **Retro**, **Temblor**, **Diapositivas**, **Pantalla dividida**, **Temporizador**, **Visor** y **Utilidades** (desenfoque, nitidez, viñeta, chroma key y los demás efectos básicos). Cada miniatura muestra el efecto aplicado a un fotograma de vídeo real; en los efectos de movimiento, como el **Temblor**, la miniatura superpone instantes cercanos para indicar el movimiento. Los efectos se animan con el tiempo del clip: las **Aperturas** revelan el vídeo al inicio del clip, los **Cierres** lo ocultan al final y el **Temporizador** sigue la duración del clip. Una vez aplicado, el efecto aparece en la pestaña **Efectos** de las propiedades, donde puede elegir el estilo, la intensidad, la velocidad, el color y otros ajustes.

La sección **Filtros** de la biblioteca (junto a **Efectos**) ofrece looks listos que cambian de una vez el color, el ambiente y el estilo del vídeo o la imagen, sin ajustar cada parámetro. Elija la categoría en la lista encima de las miniaturas: **Básico**, **Destacados**, **Monocromo**, **Estilo de vida**, **Cinematográfico**, **Retro**, **Primavera**, **Interiores**, **Nocturno** y **Creativos**. Cada miniatura muestra el filtro aplicado a un fotograma de vídeo real de una playa. Seleccione el clip y haga doble clic en el filtro (o use **Aplicar al clip seleccionado**). El filtro está hecho de efectos comunes (ajustes de color, curvas, ruedas de color, viñeta, grano, brillo suave), que aparecen en la pestaña **Efectos** de las propiedades, donde puede ajustar o quitar cada uno.

### Pestaña Vídeo

![Pestaña Vídeo de las propiedades del clip, con la transformación y el 3D.](imagens/es/aba-video.jpg)

Esta pestaña reúne la configuración de movimiento y tiempo del clip:

- **Transformación**: posición X e Y, escala, rotación y opacidad. Junto a cada valor hay un botón ◇ que crea un fotograma clave. También puede hacerlo directamente en el monitor: con el clip seleccionado en la línea de tiempo, arrástrelo dentro del vídeo para moverlo, arrastre el tirador redondo encima del cuadro para girarlo (con Mayús, de 15° en 15°) y, en imágenes, stickers, vídeos y formas, arrastre una esquina para cambiar el tamaño. Los textos solo se mueven y giran.
- **Fotogramas clave**: un fotograma clave guarda un valor en un instante concreto. Cuando hay fotogramas clave, el programa cambia el valor gradualmente entre ellos. Use **Fotograma clave anterior** y **Siguiente fotograma clave** para moverse entre ellos, e **Interpolación** para elegir la curva: Suave (entrada y salida), Lineal, Acelerando, Desacelerando o Mantener (salto).
- **3D (perspectiva)**: giro X, giro Y y profundidad, para dar sensación de profundidad al clip. El botón **Girar tarjeta 3D** hace que el clip gire como una tarjeta. No es un modelo 3D completo.
- **Animaciones listas**: efectos de movimiento listos para aplicar, como entrar por la izquierda, aparecer con zoom, Ken Burns (zoom lento), pulsar, girar, balancear, rebotar y aparecer y desaparecer.
- **Recorte**: recorta los bordes del vídeo por la izquierda, arriba, la derecha y abajo. Los controles solo ocultan los bordes; el tamaño del proyecto sigue igual. Para que el vídeo tenga realmente el tamaño recortado, haga clic en **Aplicar recorte al vídeo**: el proyecto pasa a tener el tamaño del área recortada, en píxeles del vídeo original (una grabación de 1920×1080 sin el 25% de la izquierda queda en 1440×1080), el área recortada llena el encuadre y la exportación sale con esas dimensiones. Los textos y los demás clips acompañan. El clip no puede estar girado ni tener fotogramas clave de posición o escala. Ctrl+Z lo deshace.
- **Mezcla**: modo de fusión con otras capas, como Multiplicar, Trama, Superponer, Luz suave, Sumar, Oscurecer, Aclarar y Diferencia.
- **Fundidos**: **Entrada gradual** y **Salida gradual**, de 0 a 10 segundos, para que el clip aparezca y desaparezca suavemente.
- **Velocidad**: velocidades predefinidas u otra velocidad. Por debajo de 1×, la opción **Cámara lenta suavizada** mezcla fotogramas vecinos para reducir los saltos. **Reproducir al revés** muestra el clip del final al principio, con el audio vinculado también invertido (también en el menú contextual del clip; el clip recibe el símbolo ◀ en la línea de tiempo). No se aplica a fotogramas congelados. En vídeos largos, use proxies para que la reproducción al revés sea fluida.
  - **Cámara lenta por interpolación (flujo óptico)**: por debajo de 1×, crea los fotogramas intermedios siguiendo el movimiento, lo que es más fluido que la simple mezcla. No necesita modelo, pero hace más lentas la reproducción y la exportación.
  - **Curva**: curva de velocidad (speed ramping). Elija **Montaje**, **Héroe**, **Bala**, **Salto**, **Acelerar** o **Desacelerar** para que el clip acelere y desacelere dentro de sí mismo, sin cambiar la duración ni el tramo del vídeo usado. **Constante (sin curva)** vuelve a lo normal. Para una cámara lenta que acelera y desacelera suavemente (Time Warp), elija **Lenta en el medio**, **Acelera al final** o **Pulso**, o marque **Time Warp: suavizar la curva** en cualquier curva; el gráfico de abajo es un editor de la curva: el eje horizontal es el tiempo del clip y el vertical la velocidad (de 0,1× a 10×, con la línea discontinua en 1×). Arrastre un punto para cambiar su instante y su velocidad; haga doble clic en un lugar vacío para crear un punto y doble clic en un punto (o selecciónelo y use Supr) para quitarlo, dejando siempre al menos dos puntos. Con el teclado, Tab pasa de un punto al otro y las flechas mueven el punto seleccionado (con Mayús, en pasos mayores). El texto bajo el gráfico muestra el punto seleccionado en números, y un arrastre completo vale un único Deshacer. La duración del clip en la línea de tiempo no cambia. Con curva, el audio del clip sigue la velocidad (se vuelve más agudo al acelerar y más grave al desacelerar; la opción de conservar el tono no vale con curva). Al dividir o recortar el clip, cada parte conserva el trozo correcto de la curva, sin cambiar lo que aparece en cada instante; **Unir los cortes** vuelve a unir partes de la misma curva.
  - **Desenfoque de movimiento**: estela de movimiento cuando la posición, la escala o la rotación están animadas con fotogramas clave. Al 100%, la estela cubre el intervalo de un fotograma entero.
- **Congelar fotograma**, **Repetir tramo**, **Rellenar encuadre**, **Girar 90°** y **Voltear** en horizontal y en vertical.
- **Transición de entrada**: aplica una transición entre este clip y el clip anterior de la misma pista. Para usarla, los dos clips deben estar juntos. Usted elige la transición y la **Duración de la transición**. Si no hay un clip pegado antes (una imagen, sticker o texto aislado), la transición es de entrada: empieza al inicio del clip y lo revela sobre las pistas de abajo.

- **Seguimiento de cámara**: elija **Cabeza** o **Cuerpo**, y una cámara virtual sigue esa parte de la persona. Ajuste:
  - **Corte automático (zoom)**: acerca la imagen al objetivo.
  - **Seguir el movimiento**: cuánto sigue la cámara al objetivo (al 0%, se queda en el centro).
  - **Agitar**: temblor de cámara alrededor del objetivo.
  - **Fondo desenfocado**: desenfoca todo lo que no es la persona.

  El seguimiento usa el mismo modelo de recorte de persona que la pestaña **IA local** (instálelo en **Modelos de IA** si aún no lo tiene). Sin el modelo o sin persona en el encuadre, la cámara se queda en el centro y el fondo no se desenfoca. El efecto también aparece en la lista de efectos aplicados de la pestaña **Efectos**.
- **Retocar**: retoque del rostro de la persona, fotograma a fotograma. Haga clic en **Belleza**, **Maquillaje** o **Difuminar rostros** para añadir el efecto al clip; los ajustes aparecen justo debajo.
  - **Difuminar rostros**: encuentra el rostro en cada fotograma y lo oculta con **Desenfoque**, **Pixelar** o **Franja negra**. Ajuste la **Intensidad** y el **Tamaño del área**. Funciona con un rostro por fotograma.
  - **Belleza**: **Piel · suavizar** y **Piel · aclarar**, **Líneas de expresión** y **Bolsas bajo los ojos** (suavizan esas zonas), y ajustes de forma: **Rostro · afinar**, **Ojos · agrandar**, **Nariz · afinar**, **Boca · tamaño** y **Cejas · levantar** (los valores negativos hacen lo contrario).
  - **Maquillaje**: elija un **Look** listo (Natural, Glamour, Noche o Rosado) o **Ninguno**, y ajuste cada elemento: **Pestañas**, **Sombra de ojos**, **Delineador**, **Cejas**, **Pintalabios**, **Colorete**, **Contorno**, **Iluminador**, **Color de ojos** y **Pecas**. La sombra, las cejas, el pintalabios, el colorete y el iris tienen color propio. Un elemento con valor superior al 0% usa su valor y su color; con 0%, vale lo que define el look.
  - **Accesorios en el rostro**: elija un accesorio en la galería y ajuste **Escala**, **Desplazar en horizontal**, **Desplazar en vertical**, **Girar** y **Opacidad**. Con **Seguir la inclinación de la cabeza** activado, el accesorio gira junto con el rostro. El efecto es 2D (posición, tamaño y giro en el plano) y usa el rostro más grande del fotograma; sin rostro, no aparece nada.

  El retoque usa el modelo **Face Mesh V2**, que localiza 478 puntos del rostro. Instálelo en **Herramientas › Modelos de IA › Descargar modelos…** (unos 5 MB). Si el modelo de recorte de persona está instalado, ayuda a encontrar la cabeza en el encuadre. Sin el modelo Face Mesh o sin rostro visible, el fotograma queda como está. El retoque funciona mejor con el rostro de frente y ocupando buena parte de la imagen.

Las transiciones disponibles son: Corte seco, Disolver, Fundido a negro, Zoom, Deslizar (a la izquierda, a la derecha, arriba y abajo), Empujar (a la izquierda y a la derecha), Cortinilla (a la izquierda, a la derecha, arriba y abajo), Círculo, Rombo, Reloj y Persianas.

### Efectos

![Efectos de vídeo por categoría en la biblioteca y la pestaña Efectos de las propiedades.](imagens/es/efeitos.jpg)

La pestaña **Efectos** tiene dos partes. Arriba, una cuadrícula con una miniatura de cada efecto, que muestra el resultado en un fotograma de vídeo real: haga clic en una para añadir el efecto al clip. Abajo, la lista **Efectos aplicados**, en el orden en que se procesan. Cada efecto de la lista tiene controles deslizantes para los ajustes y los botones **Subir**, **Bajar** y **Quitar efecto**. La flecha a la izquierda del nombre muestra u oculta los ajustes. Haga doble clic en un control deslizante para volver al valor predeterminado. En los ajustes de color, una franja de color bajo el control muestra el efecto del valor (por ejemplo, de azul a naranja en la temperatura).

Efectos visuales disponibles:

- **Desenfoque**, **Nitidez**, **Viñeta**, **Blanco y negro**, **Sepia**, **Negativo**, **Pixelar**, **Granulado**, **Posterizar** y **Brillo suave**.
- **Croma**: elimina un fondo verde, azul o de otro color elegido. Tiene tolerancia, suavidad de la transición, suavizado de bordes, eliminación del reflejo de color y la opción de dejar el fondo transparente o de color sólido.
- **Refinar bordes**: contrae o expande el borde de la transparencia, suaviza y limpia el color de los bordes. Úselo después del croma o de una máscara.
- **Reencuadrar 360°**: convierte un vídeo 360° (equirrectangular, con ancho igual al doble de la altura) en una vista normal. Ajuste la **Dirección**, la **Inclinación**, el **Giro** y el **Campo de visión** y elija la **Proporción de la vista** (16:9, 9:16, 1:1, 4:3 o 4:5). Cree fotogramas clave en estos valores para que la cámara virtual se mueva por el vídeo.
- **Corrección de lente**: corrige la curvatura de las líneas rectas causada por lentes gran angular y cámaras de acción (valores negativos) o por teleobjetivos (positivos). **Zoom para ocultar los bordes** amplía la imagen para quitar las esquinas vacías.
- **Reducción de ruido de vídeo**: suaviza el grano de grabaciones con poca luz. **Conservar detalles** mantiene más textura.
- **Familias de efectos listos:** en las galerías de la biblioteca, los efectos nuevos están en ocho familias: **Color e imagen**, **Cinematográficos**, **Iluminación**, **Distorsión y glitch**, **Partículas y ambiente**, **Movimiento y cámara**, **Composición** y **Transformación visual**. Cada familia tiene ajustes preestablecidos; al aplicar uno, los ajustes aparecen en la lista **Efectos aplicados** y se pueden cambiar.
- **Color e imagen:** **Duotone** (dos colores, uno en las sombras y otro en las luces altas), **Aislar color** (solo un color queda a color), **Tilt-shift** (una franja nítida y el resto desenfocado, como en una miniatura) y **Enfoque suave**.
- **Efectos con estilos** (cada uno tiene un selector de estilo y ajustes): **Cine** (grano de película, quemadura de película, anamórfico, bokeh, aberración cromática), **Iluminación** (rayos, barrido de luz, destello, pulso), **Señal digital** (ruido, interferencia, pantalla de tubo, corrupción de datos), **Ambiente** (polvo, neblina, humo, chispas, brasas, glitter, hojas), **Cámara** (desenfoque de movimiento y de zoom, dolly zoom, cámara en mano, estelas, líneas de velocidad), **Composición** (esquinas redondeadas, reflejo en el agua, marco doble) y **Estilo artístico** (dibujo animado, boceto, cómic, contorno neón, silueta, cámara térmica, holograma, rayos X, acuarela, pintura al óleo).
- Los efectos con sorteo (grano, chispas, ruido y otros) tienen el ajuste **Semilla (cambia el sorteo)**: con la misma semilla el resultado es igual en el monitor y en la exportación, y otra semilla cambia el sorteo. Estos efectos se animan solos según el tiempo del clip.
- **Visualizador de audio**: barras (normales o en espejo) o una onda que bailan con el sonido de una canción. Al añadirlo, elija la canción de la biblioteca; debe estar en la línea de tiempo. Ajuste el número de barras, la altura, el color y la opacidad. Úselo en un clip de vídeo o imagen (por ejemplo, un fondo).

En las pestañas **Efectos** y **Color**, la opción **Comparar antes/después en el monitor** muestra, a la izquierda de una línea en el monitor, el vídeo sin efectos y sin corrección de color, para comparar. Arrastre el tirador de la línea a la derecha o a la izquierda para cambiar la división.

**Animar un ajuste de efecto:** junto a cada control deslizante de efecto visual hay un botón ◇ (fotograma clave). Coloque el cursor en el instante deseado y haga clic en él: el ajuste pasa a estar animado y el botón se convierte en ◆ donde hay un fotograma clave. A partir de ahí, mover el control en otro instante crea o actualiza el fotograma clave en ese punto, y el programa cambia el valor gradualmente entre ellos (antes del primero y después del último fotograma clave vale el valor del fotograma clave más cercano). Con el ajuste animado aparecen también los botones ◀ y ▶ (ir al fotograma clave anterior o siguiente) y ✕ (eliminar toda la animación del ajuste, conservando el valor del instante actual). Al hacer clic en ◆ se elimina el fotograma clave del instante. Los fotogramas clave aparecen como rombos en la base del clip en la línea de tiempo y acompañan al clip cuando lo mueve. Al dividir el clip, cada parte conserva la animación correcta; al recortar el inicio, la animación acompaña al contenido; cambiar la velocidad no altera los tiempos de los fotogramas clave. Solo los controles deslizantes de efectos visuales se pueden animar (no los selectores de estilo, los colores, las curvas ni los efectos de audio). Un archivo guardado con animación de efectos y abierto en una versión anterior del programa pierde solo esa animación.

Las tarjetas de las opciones ya aplicadas al clip tienen el borde resaltado. Un doble clic en una tarjeta aplicada la retira: quita el efecto o, en un ajuste predefinido de color, los ajustes que creó (siempre que no los haya cambiado).

### Color

![Panel Color con los ajustes del clip seleccionado.](imagens/es/cor.jpg)

La pestaña **Color** empieza por los **Ajustes predefinidos**: Blanco y negro, Noir, Cine, Vívido, Cálido, Frío, Desvaído, Retro y Claro y luminoso. Haga clic en una miniatura, que muestra el estilo aplicado a un fotograma de vídeo real, para aplicar el estilo al clip. El ajuste entra en la lista de correcciones aplicadas como ajustes normales, que puede cambiar o quitar; **Deshacer** (Ctrl+Z) lo revierte todo de una vez.

Debajo, en **Herramientas de color** (y en la sección **Color** de la biblioteca), están las herramientas de corrección de color:

- **Ajustes de color**: exposición, brillo, contraste, saturación, temperatura, matiz (verde o magenta), tono, sombras y luces.
- **Balance de blancos**: indique el color que debería ser gris neutro y el programa corrige la dominante.
- **Curvas**: curvas de tonos del vídeo completo y por canal (rojo, verde y azul).
- **Ruedas de color**: ajuste separado de sombras, tonos medios y luces.
- **LUT 3D (.cube)**: aplica una tabla de colores en formato .cube, muy usada para dar estilo al vídeo. Elija la intensidad con el control deslizante.
- **HSL**: ajusta el tono, la saturación y la luminancia de cada gama de color (rojo, naranja, amarillo, verde, cian, azul, morado y magenta) sin tocar las demás, por ejemplo solo el azul del cielo. Los grises, el negro y el blanco no cambian.
- **HDR**: aspecto HDR, que recupera sombras y luces y refuerza los detalles. Tiene intensidad, sombras, luces, detalles e intensidad del color.
- **Visión nocturna**: mejora los vídeos grabados de noche. En **Oscura**, aclara las sombras y recupera detalles sin quemar las luces; en **Iluminada**, reduce el ruido y controla letreros y farolas muy brillantes. Tiene tipo de escena, intensidad, reducir ruido y proteger las luces altas.
- **Corregir el color automáticamente** y **Paletas de color**: en la pestaña **IA Local**, en la sección **Color**, el botón **Corregir el color automáticamente** analiza algunos fotogramas del clip y añade un efecto **Ajustes de color** con exposición, contraste, dominante de color y saturación ya corregidos (sin modelo de IA, solo en este equipo); si el color ya está equilibrado, no se cambia nada. Debajo, las **Paletas de color** (Blanco y negro, Cine, Cálido, Frío y otras) aplican un estilo con un clic. Los valores siguen siendo editables en la pestaña **Color**, y **Deshacer** (Ctrl+Z) lo revierte todo.
- **Igualar color**: iguala el color y el contraste de un clip con los de otro. Seleccione el clip y use **Igualar color con el clip anterior** en la pestaña **IA local**: el programa compara tres fotogramas de cada clip y crea el efecto, con ganancia y desplazamiento por canal. Ajuste la **Intensidad** para un término medio.


![Pestaña IA local, sección Color: Corregir el color automáticamente, paletas de color con un clic y Igualar color con el clip anterior.](imagens/es/ia-local-cor.jpg)

### Máscaras, seguimiento y estabilización

![Pestaña Composición, con máscaras, seguimiento de movimiento y estabilización.](imagens/es/mascaras.jpg)

Estas funciones están en la pestaña **Composición**. Sirven para vídeos, imágenes, textos y elementos gráficos.

- **Máscaras**: cree una forma con **+ Rectángulo**, **+ Elipse** o **+ Libre** (puntos, con Ctrl+clic en el monitor). La máscara recorta lo que se ve del clip. Puede sumar, restar o intersecar máscaras, invertir la máscara y suavizar el contorno.
- **Pincel inteligente**: en **+ Pincel inteligente**, pase el pincel sobre cualquier objeto en el monitor (una persona, un sombrero, un coche) y la IA dibuja su máscara al instante. Haga clic o arrastre para incluir; **Alt+clic** o botón derecho excluye lo que sobró. **Intro** (o **Aceptar**, en la barra sobre el monitor) crea la máscara, **Esc** cancela y **Retroceso** deshace el último punto. La máscara creada es una máscara libre normal: ajuste los puntos, el suavizado, la inversión y el fotograma clave de forma como en las demás. El fotograma usado es el del cursor, y mover el cursor cancela el pincel. Si el modelo de selección inteligente (SAM 2, unos 190 MB) aún no está instalado, la propia sección muestra el botón **Instalar el modelo de selección inteligente**. Todo se ejecuta en este equipo.
- **Seguir el objeto en el vídeo**: con una máscara libre seleccionada, en **Seguir el objeto en el vídeo** elija el **Sentido** (del cursor al final, al inicio, o clip entero) y el **Modo** (Rápido, Equilibrado o Preciso) y haga clic en **Seguir objeto**. La máscara sigue al objeto y obtiene fotogramas clave de forma. Para corregir, ajuste la forma en un fotograma y vuelva a seguir desde ahí. Con tarjeta gráfica tarda unos 0,2 s por fotograma procesado; con el procesador, unos 2 s. El seguimiento muestra el tiempo estimado antes de empezar y se detiene solo en un corte de escena (desde ahí la máscara no se modifica). Si el objeto desaparece en un corte de escena, el seguimiento se detiene ahí; **Continuar en el plano siguiente** lleva el cursor al primer fotograma del plano siguiente y activa el pincel inteligente, ya con un punto donde estaba el objeto, para que marque el objeto de nuevo y siga desde ahí. El tiempo estimado se ajusta al tiempo medido en el último seguimiento, sin contar la carga del modelo.
- **Usar el objeto**: con una máscara seleccionada, los botones **Color solo en el objeto**, **Desenfocar el fondo**, **Fondo en blanco y negro** y **Aislar el objeto** combinan la máscara (opciones Invertir y Máscara de color) con un efecto en una sola edición, y la máscara seguida sigue valiendo a lo largo del vídeo. Los efectos del clip pasan a valer solo dentro (o solo fuera) de la máscara. Tres botones más: **Corregir el color del objeto** analiza solo los píxeles del objeto (siguiendo la máscara animada) y aplica en él la corrección de color con un clic; **Objeto en capa propia** copia el objeto a una pista nueva sobre el clip, para moverlo, girarlo, ampliarlo o aplicarle efectos sin tocar el fondo; y **Eliminar el objeto** rellena el área de la máscara, en todos los fotogramas del clip, con el fondo que probablemente hay detrás (modelo MI-GAN, que se instala con el botón que aparece ahí mismo; se ejecuta en la tarjeta gráfica, unos 0,04 s por fotograma (en el procesador, unos 0,5 s), y el tiempo estimado se muestra antes de empezar; si el seguimiento de la máscara termina antes del final del clip, el programa avisa. El modelo LaMa, más lento y solo en el procesador, se sigue aceptando si ya está instalado). El vídeo nuevo sustituye al del clip, sin la máscara, y **Deshacer** vuelve al original.
- **Máscara de color (solo efectos)**: marcada, la máscara no recorta el clip; limita la corrección de color y los efectos a su área (por ejemplo, aclarar solo el rostro o desenfocar solo una matrícula). El borde suavizado de la máscara hace la transición.
- **Forma clave**: con el botón **◇ Forma clave**, la máscara cambia de forma a lo largo del tiempo.
- **Seguimiento de movimiento**: marque un objeto en el monitor, haga clic en **Seguir** y el programa sigue ese objeto. Otro clip puede entonces **Seguir** el movimiento, con la opción **Seguir**. Use **Soltar** para desactivarlo.
- **Anclar al rostro**: con un texto, imagen, forma o sticker seleccionado (en una pista por encima de un vídeo con una persona), elija el vídeo, el **punto del rostro** (centro de los ojos, ojo izquierdo o derecho, nariz, boca, frente, barbilla o mejillas; izquierdo y derecho son como los ve en la pantalla) y haga clic en **Anclar**. El programa mide el rostro una vez, en su equipo, y el elemento pasa a seguir el punto. Ajuste el **Desplazamiento X** e **Y**, la **Suavización** y marque **Seguir la escala del rostro** y **Seguir la inclinación de la cabeza** si quiere. La línea de estado muestra **Rostro encontrado** o **Sin rostro en este fotograma**: sin rostro, el elemento se queda 0,5 s en la última posición y después desaparece, y reaparece cuando vuelve el rostro. Solo se sigue el rostro principal del fotograma. **Rehacer análisis** mide de nuevo, **Soltar** lo desactiva y **Borrar análisis** también borra la medición del vídeo. Esto usa el modelo de puntos del rostro (el mismo de **Vídeo › Retocar**); sin él, el botón **Instalar el modelo de puntos del rostro** aparece en la propia pestaña. No se envía nada a la nube.
- **Estabilización**: **Analizar y estabilizar** mide el movimiento de la cámara y compensa los temblores. Ajuste la **Suavidad** y la **Ampliación** de la imagen. Use **Quitar estabilización** para deshacer.


![Pincel inteligente en el monitor: el contorno del objeto aparece al instante, con la barra Deshacer punto, Aceptar y Cancelar fuera del vídeo.](imagens/es/mascaras-pincel.jpg)

![Pestaña Composición: Usar el objeto (Color solo en el objeto, Desenfocar el fondo, Fondo en blanco y negro, Aislar el objeto) y Seguir el objeto en el vídeo, con sentido, modo y tiempo estimado.](imagens/es/mascaras-acompanhar.jpg)

![Pestaña Composición, sección Máscaras: **+ Pincel inteligente**, **+ Rectángulo**, **+ Elipse** y **+ Libre**, la máscara en la lista y los botones para editarla, crear una clave de forma y quitarla.](imagens/es/mascaras-formas.jpg)

![Pestaña Composición: combinación, seguir, invertir, máscara de color (solo efectos), contorno suave, suavizar borde, contraer/expandir y opacidad.](imagens/es/mascaras-ajustes.jpg)

![Pestaña Composición: Seguimiento de movimiento, Seguir movimiento y Estabilización.](imagens/es/rastreamento.jpg)

### Elementos gráficos y formas

![Sección Elementos gráficos de la biblioteca, con formas y pegatinas.](imagens/es/graficos.jpg)

En la sección **Elementos gráficos** de la biblioteca, haga doble clic en una forma para insertarla en el cursor. Las formas disponibles son: Rectángulo, Rectángulo redondeado, Círculo, Línea, Flecha, Estrella, Hexágono, Bocadillo y Corazón. Puede ajustar el relleno y el color del contorno en la pestaña **Composición**.

También puede importar un gráfico vectorial con el botón **Importar SVG…**.

En **Stickers** hay 14 dibujos propios del programa (estrella, corazón, llama, rayo, corona pequeña, gafas de corazón, labios, globos de diálogo y de pensamiento, flecha, signo de exclamación, brillo, nube y lágrima). Haga clic en un sticker para insertarlo en el cursor durante 4 segundos (también entra en la biblioteca, en la categoría Stickers) y use **Anclar al rostro o seguimiento…** para abrir la pestaña **Composición** con él seleccionado y fijarlo a un punto del rostro o a un seguimiento.

En **Pegatinas** aparecen las pegatinas de los paquetes instalados. El programa trae el paquete **Básico**, con 96 pegatinas: de uso común (flechas, círculo de resalte, correcto e incorrecto, bocadillos, corazón, estrella, emojis, botones Suscríbete y Me gusta, sellos como Nuevo y Oferta, entre otras), formas geométricas (círculo, cuadrado, rectángulo, triángulo, rombo, pentágono y hexágono), chinchetas de mapa con la parte superior cuadrada, redonda, hexagonal, en rombo, estrella, corazón o triángulo, y chinchetas de puntos de interés de la ciudad (aeropuerto, estaciones de autobús, tren y metro, hospital, policía, bomberos, escuela, museo, parque, restaurante, hotel, entre otros). No puede eliminarse, pero sí exportarse. Haga clic en una para insertarla en el cursor durante 3 segundos, al 40% del tamaño (ajústelo en la pestaña Vídeo), en una pista de imagen libre (o en una pista nueva llamada Pegatinas). La imagen entra también en la biblioteca, en la categoría Pegatinas.

### Textos y subtítulos

![Sección Textos de la biblioteca y la pestaña Texto del título seleccionado.](imagens/es/textos.jpg)

### Insertar textos

En la sección **Textos** de la biblioteca, haga doble clic en una plantilla para insertarla en el cursor:

- **Texto simple**: texto en negrita con sombra suave.
- **Título**: título grande en el centro, con entrada en zoom.
- **Rótulo (lower third)**: nombre y cargo en la esquina inferior izquierda, con caja y barra de resalte.
- **Créditos finales**: lista de créditos que sube por la pantalla durante el clip.
- **Subtítulo**: subtítulo en la pista de subtítulos, con caja oscura en la parte inferior del encuadre.

Seleccione el texto en la línea de tiempo para editarlo. La pestaña **Texto** de las propiedades tiene:

- **Contenido**: el texto. Pulse Intro para saltar de línea.
- **Fuente**: fuentes de Windows o fuentes añadidas al programa con **+ Fuente** (archivos .ttf u .otf).
- **Negrita**, **Cursiva** y **Subrayado**.
- **Colores** del texto, del contorno, de la caja de fondo y de la sombra. Use el formato #RRGGBB o #AARRGGBB para definir el color.
- **Alineación** y **Punto de anclaje**.
- **Animación de entrada** y **Animación de salida**: por ejemplo, fundido, deslizamiento o zoom.

La posición, la escala, la rotación y la opacidad del texto están en la pestaña **Vídeo**.

Para reutilizar un texto ya hecho (estilo, animaciones y duración), selecciónelo y use **Guardar texto seleccionado como título…** en la sección Textos (o en el menú contextual del clip). Aparece en **Títulos guardados**; elíjalo y haga clic en **Insertar título guardado** para colocarlo en el cursor. Los títulos de paquetes instalados aparecen en la misma lista.

### Subtítulos

Los subtítulos son textos con horario, organizados en la pista de subtítulos. Para trabajar con ellos:

- **Herramientas › Importar subtítulos (SRT/VTT)…**: trae un archivo de subtítulos ya hecho.
- **Herramientas › Exportar subtítulos (SRT/VTT)…**: guarda los subtítulos del proyecto como archivo SRT o VTT.
- **Herramientas › Editor de subtítulos**: abre una ventana para ver y editar todos los subtítulos. Puede añadir, quitar y editar el texto y los horarios, ir a un subtítulo concreto y desplazarlos todos a la vez, en segundos.
- **Generar subtítulos**: crea subtítulos automáticamente a partir de la voz. Vea la sección Inteligencia artificial.

Al exportar el vídeo, puede elegir entre guardar un archivo de subtítulos junto al vídeo o dibujar los subtítulos en el propio vídeo (subtítulos incrustados).

## Audio

### Mezclador de audio

Abra el mezclador en **Herramientas › Mezclador de audio** o con el botón de la barra de herramientas. Muestra una columna para cada pista de audio, con:

- **Volumen** (fader) y **panorámica** (izquierda y derecha). Haga doble clic en el fader o en la panorámica para volver al valor predeterminado.
- **M** (silencio): silencia la pista.
- **S** (solo): deja sonando solo las pistas en solo.
- Medidores de nivel, que se mueven durante la reproducción.

### Pestaña Audio del clip

![Pestaña Audio del clip, con la forma de onda, el volumen y la normalización.](imagens/es/aba-audio.jpg)

Seleccione un clip de audio, o un vídeo con sonido, y use la pestaña **Audio**:

- **Forma de onda**: en la parte superior de la pestaña aparece el audio del clip, con el cursor de la línea de tiempo en rojo. Haga clic o arrastre sobre ella para ir a otro momento del audio; el cursor de la línea de tiempo y el monitor lo siguen.
- **Volumen**: 100% es el volumen original. Con el botón ◇ crea un fotograma clave de volumen. Así puede bajar la música durante una frase, por ejemplo.
- **Entrada gradual** y **Salida gradual**: fundidos de 0 a 10 segundos, para que el sonido empiece y termine suavemente.
- **Normalizar sonoridad**: ajusta el volumen a un objetivo de sonoridad (estándar EBU R128), sin superar un pico seguro. Elija el **Objetivo de sonoridad** antes de aplicar.
- **Quitar silencios**: corta los tramos silenciosos del clip. Ajuste el **Umbral**, por debajo del cual el sonido se considera silencio, y la **Duración mínima** del silencio.
- **Ritmos**: con la música seleccionada, **Marcar ritmos** crea un marcador en cada golpe y **Cortar vídeos en los ritmos** divide los clips de vídeo e imagen que suenan con ella en cada golpe (para montajes al ritmo). Ajuste la **Sensibilidad**: más alta encuentra más golpes.
- **Atenuar bajo la voz**: con la música seleccionada, haga clic en **Atenuar bajo la voz** y el programa baja su volumen en los tramos donde hay voz en las otras pistas (narración, entrevista). Elija la **Reducción** (por defecto −12 dB) y la **Transición** (duración de la bajada y la subida). El resultado son fotogramas clave de volumen, que puede ajustar; **Quitar atenuación** borra esta animación. Con el modelo de detección de voz instalado, la detección es más precisa; sin él, el programa usa el nivel del sonido.
- **Sincronizar por el audio**: si grabó el mismo momento con dos cámaras o con una grabadora de sonido, seleccione los dos clips y haga clic en **Sincronizar**. El programa alinea los dos sonidos. El clip de la pista más alta queda quieto y el otro se mueve.
- **Mantener el tono con la velocidad**: cuando el clip se acelera o se ralentiza, la voz mantiene un tono natural.

### Efectos de audio

![Efectos de audio en la pestaña Audio, debajo de la atenuación y la sincronización.](imagens/es/efeitos-audio.jpg)

En la misma pestaña, en **Añadir efecto de audio**, están los efectos:

- **Ecualizador**: graves, medios y agudos, con corte de graves.
- **Compresor**: acerca los tramos fuertes a los débiles, con umbral, relación, ataque, liberación y ganancia de compensación.
- **Reducción de ruido**: reduce siseos y ruidos constantes, como un ventilador o el aire acondicionado. Tiene intensidad y sensibilidad.
- **Eco**: repeticiones del sonido con retardo.
- **Reverberación**: simula el sonido de una sala.
- **Teléfono / radio**: sonido de teléfono o radio antigua.
- **Distorsión**: saturación del sonido.
- **Cambiar la voz**: voces listas (**Grave**, **Aguda**, **Ardilla**, **Monstruo** y **Robot**) o, en **Personalizado**, el **Tono** en semitonos y la intensidad del **Robot**. La velocidad no cambia.

Los efectos se aplican en el orden en que aparecen en la lista **Efectos de audio aplicados**.

## Inteligencia artificial

![Pestaña IA local de las propiedades, con Fondo y personas, Escenas y Color.](imagens/es/ia.jpg)

Las funciones de inteligencia artificial descritas en esta sección se ejecutan solo en su equipo. Ningún vídeo, audio, imagen o texto se envía a internet. La IA en la nube es una función aparte, opcional y desactivada de forma predeterminada: vea **Central de IA (IA en la nube)**, el tema siguiente.

Las funciones están en la pestaña **IA local** de las propiedades, cuando selecciona un clip en la línea de tiempo. Los modelos locales se gestionan en **Herramientas › Modelos de IAs locales**. La pestaña **IA remota** (panel de Propiedades, a la derecha) es para las IAs remotas: elija un modelo de los proveedores habilitados, use el clip seleccionado en la línea de tiempo y los medios de la pestaña Biblioteca como entradas, y envíe; la solicitud pide su consentimiento.

### Modelos necesarios

Cada función usa un modelo de IA. El modelo de **Quitar fondo** viene con el programa. Los demás deben instalarse, una sola vez, con la herramienta **Descargar modelos de IA**. Cuando el modelo de una función no está instalado, el botón queda desactivado y aparece el mensaje "No disponible — instale el modelo en Herramientas › Modelos de IA.".

![Ventana Descargar modelos de IA con los modelos opcionales.](imagens/es/modelos-ia.jpg)

| Función | Modelo | Requiere instalación | Se ejecuta en |
|---|---|---|---|
| Quitar fondo | MODNet | No, viene con el programa | CPU o GPU |
| Calcular máscaras en segundo plano | MODNet | No, viene con el programa | CPU o GPU |
| Seguir persona | MODNet | No, viene con el programa | CPU o GPU |
| Generar subtítulos | Whisper large-v3 turbo | Sí, unos 550 MB | Solo CPU |
| Aislar voz | GTCRN | Sí, unos 0,5 MB | Solo CPU |
| Reducir ruido con IA | GTCRN | Sí, unos 0,5 MB | Solo CPU |
| Quitar tramos sin voz | Silero VAD 5 | Sí, unos 2,3 MB | Solo CPU |
| Detectar escenas | TransNetV2 | Sí, unos 31 MB | CPU o GPU |
| Mejorar imagen | Swin2SR ligero 2× | Sí, unos 8 MB | CPU o GPU |
| Ampliar vídeo 4× (rápido) | Real-ESRGAN general | Sí, unos 2 MB | CPU o GPU |
| Ampliar vídeo 4× (completo) | Real-ESRGAN RRDBNet | Sí, unos 64 MB | CPU o GPU (tarjeta dedicada) |
| Ampliar vídeo 4× (anime) | APISR | Sí, unos 6 MB | CPU o GPU |
| Retocar (belleza y maquillaje) y difuminar rostros | Face Mesh V2 | Sí, unos 5 MB | Solo CPU |
| Pincel inteligente y seguimiento de objeto | SAM 2.1 Tiny | Sí, unos 181 MB | CPU o GPU |
| Eliminar objeto | MI-GAN (LaMa) | Sí, unos 27 MB (LaMa: 198 MB) | CPU o GPU |
| Asistente virtual (respuestas en lenguaje natural) | Phi-4-mini-instruct | Sí, unos 3,2 GB | CPU o GPU |

La detección de escenas funciona incluso sin el modelo TransNetV2, comparando las imágenes del vídeo. En ese caso, la precisión es menor.

El reconocimiento de voz (subtítulos) usa Silero VAD para encontrar los tramos con voz. Al instalar Whisper, Silero VAD se instala junto, automáticamente.

> Los modelos de la tabla ocupan espacio en disco y también memoria al usarse. Whisper, por ejemplo, necesita unos 1,5 GB de memoria libre.

### Quitar fondo

![Pestaña Inteligencia artificial, con Eliminar fondo arriba.](imagens/es/remover-fundo.jpg)

Separa a la persona del fondo y deja el fondo transparente, o lo sustituye por otra cosa. Úselo en la pestaña **IA local**, con **Quitar fondo con IA**. La imagen sobre el botón muestra el resultado: la persona recortada, sobre el damero que indica la transparencia.

- **Nuevo fondo**: elija **Transparente**, **Color sólido**, **Desenfoque** o **Imagen o vídeo de la biblioteca**. En este último caso, elija el archivo en **Medio del fondo**.
- **Mantener**: deje a la persona (primer plano) o el fondo, para quitar a la persona.
- **Ajustes**: el umbral de la máscara, la contracción o expansión del borde, el suavizado del borde y el suavizado entre fotogramas están en la pestaña **Efectos**, en **Efectos aplicados**. El suavizado entre fotogramas reduce el temblor del borde de un fotograma a otro.

El modelo se entrenó principalmente para retratos. En escenas con objetos parecidos a personas, puede conservar partes del fondo.

Use **Calcular máscaras en segundo plano** para procesar antes el clip entero. Así la reproducción y la exportación son más rápidas. El resultado se guarda en la caché.

Use **Seguir persona con IA** para crear un seguimiento de la persona. Después, en la pestaña **Composición**, puede vincularle textos o elementos gráficos.

### Generar subtítulos

![Pestaña IA local, sección Subtítulos automáticos: el idioma del habla y el botón Generar subtítulos.](imagens/es/ia-local-legendas.jpg)

Crea subtítulos automáticamente a partir de la voz del clip.

1. Seleccione el clip y vaya a la pestaña **IA local**.
2. En **Idioma de la voz**, elija Portugués, Inglés, Español, Francés, Alemán o el idioma automático. La lista ya viene con el idioma de la interfaz seleccionado.
3. Haga clic en **Generar subtítulos con IA**.
4. Los subtítulos aparecen en la pista de subtítulos. Revíselos en el **Editor de subtítulos**.

El reconocimiento se ejecuta en el procesador y tarda unos 4 minutos para un vídeo de 10 minutos. Siga el progreso en la barra de progreso de la pestaña.

### Aislar voz y reducir ruido

![Pestaña IA local, sección Voz: silenciar el audio original, aislar la voz y reducir el ruido, con la intensidad.](imagens/es/ia-local-isolar-voz.jpg)

- **Aislar voz con IA**: separa la voz del ambiente. El programa crea dos pistas nuevas, una con la voz y otra con el ambiente.
- **Reducir ruido con IA**: reduce el ruido de fondo, con la **Intensidad de la reducción de ruido** elegida. Útil para grabaciones con siseo o zumbido.
- **Mejorar la voz**: añade a la pila del clip de audio reducción de ruido, un ecualizador (corte de graves y presencia) y un compresor, ya calibrados. Los controles **Claridad** y **Riqueza** (0 a 100) ajustan los efectos al instante, durante la reproducción. No se reescribe ningún archivo de audio y los efectos siguen siendo editables en la pestaña **Efectos**; **Quitar la mejora** los quita todos a la vez.
- **Escenarios listos**: **Vlog al aire libre** (más reducción de ruido y corte de graves, para viento y tráfico), **Entrevista en grupo** (voces más parejas, sin reverberación), **Locución en interiores** (voz plena y cálida, con reverberación corta) y **Voz con música de fondo**. Cada escenario solo elige los valores de **Claridad**, **Riqueza** y **Embellecimiento**; luego puede ajustar libremente. En **Voz con música de fondo**, el programa también busca el habla en el clip de voz (modelo de detección de voz) y baja la música que suena a la vez, en otra pista de audio, en los tramos con habla, como en **Atenuar bajo el habla**. Sin música o sin el modelo, solo se ajusta la voz y el programa lo avisa.
- **Calibración e IA en los escenarios**: con **Calibrar con el audio del clip** activado, el programa mide el sonido original (ruido de fondo, rumor de graves como viento y tráfico, tono de la voz, variación de volumen y reverberación de la sala) y ajusta **Claridad**, **Riqueza** y **Embellecimiento** a esas medidas en lugar de usar valores fijos; sin habla clara, usa los valores del escenario. Con **Reducir ruido con IA antes**, el audio pasa una vez por la reducción de ruido con IA (GTCRN), a una pista nueva (el original se silencia), y los efectos en tiempo real van al audio nuevo, sin la reducción de ruido común. En **Voz con música de fondo**, si la música está mezclada en la misma pista, el programa separa voz y ambiente con el mismo modelo, trata la voz y baja el ambiente en los tramos con habla. Esto exige el modelo de mejora de voz; **Deshacer** (Ctrl+Z) revierte cada paso.
- **Embellecer la voz**: da calidez, brillo y una reverberación corta a la voz, también en tiempo real, con el control **Embellecimiento** (0 a 100) y el botón **Quitar el embellecimiento**. La reducción de ruido por IA (GTCRN) sigue siendo un paso que procesa el tramo y se aplica una vez; la mejora y el embellecimiento son efectos en tiempo real.

Estas operaciones se hacen con el audio del clip tal como suena en la línea de tiempo. La opción **Silenciar el audio original** evita oír el sonido antiguo junto con el nuevo.


![Pestaña IA local: Voz, Mejorar la voz (escenarios listos, claridad y riqueza) y Embellecer la voz.](imagens/es/ia-local-voz.jpg)

### Quitar tramos sin voz

Encuentra los tramos sin voz y los quita del clip. Use **Pausa mínima** para definir la duración mínima de pausa que se cortará y luego haga clic en **Quitar tramos sin voz con IA**. Esta función necesita el modelo Silero VAD instalado; sin él, el botón no está disponible. Para cortar silencios sin IA, use la pestaña **Audio** (**Quitar silencios**).

### Detectar escenas

Busca los cambios de escena del vídeo y crea un marcador en cada uno.

1. Seleccione el clip y vaya a la pestaña **IA local**.
2. Ajuste la **Sensibilidad** de las escenas. Cuanto mayor, más escenas se encuentran.
3. Marque **Dividir el clip en cada escena** si quiere que el clip se corte en cada escena.
4. Haga clic en **Detectar escenas**.

### Mejorar imagen

Amplía una foto 2× reconstruyendo los detalles. Seleccione la imagen, vaya a la pestaña **IA local** y haga clic en **Mejorar imagen con IA**. El clip pasa a usar la nueva imagen. Para volver a la original, use **Deshacer**. Sin el modelo Swin2SR, la función usa uno de los modelos de ampliación de vídeo ya instalados (Real-ESRGAN o APISR): las fotos de hasta 2 megapíxeles salen 4× más grandes y las mayores salen 2×.

Amplía 4× el tramo del clip de vídeo reconstruyendo los detalles y genera un vídeo nuevo (con el audio original) que el clip pasa a usar; para volver al original, use **Deshacer**. Seleccione el clip, vaya a la pestaña **IA local**, sección **Ampliar vídeo (4×)**, elija el modelo y haga clic en **Ampliar vídeo**. La aplicación evalúa su equipo (tarjeta gráfica, memoria) e indica el modelo más adecuado, con una estimación de tiempo: **Real-ESRGAN rápido** sirve para vídeos comunes y equipos sin tarjeta dedicada; **Real-ESRGAN completo** da la mejor fidelidad en vídeos reales, pero requiere tarjeta gráfica dedicada; **APISR** es para anime y dibujos. La opción **Limitar a 4K** reduce el resultado a 3840 × 2160 cuando 4× lo superaría. El trabajo se ejecuta en este equipo, fotograma a fotograma, y se puede cancelar.


![Pestaña IA local: Ampliar vídeo (4×), con el modelo recomendado para el equipo, el tiempo estimado y el botón para instalar el modelo.](imagens/es/ia-local-ampliar.jpg)

### Cancelar un procesamiento

Mientras una función de IA se ejecuta, aparece una barra de progreso. Haga clic en **Cancelar procesamiento de IA** para interrumpirla.

### Asistente virtual

Resuelve dudas sobre el programa y sobre edición de vídeo según este manual, en el idioma del programa y sin internet. Ábralo en **Ayuda › Asistente virtual** (Mayús+F1): el panel aparece a la derecha del editor. Escriba la pregunta y pulse Intro (Mayús+Intro añade una línea); sin conversación, el panel sugiere algunas preguntas. El asistente también se abre dentro del Centro de IA, con el botón **Asistente virtual**.

![Asistente virtual respondiendo a una pregunta, con la sección del manual indicada.](imagens/es/assistente.jpg)

- Además del manual, el asistente conoce las **IAs del editor**: los proveedores, los modelos, qué hace cada uno, los precios y los parámetros de la **Central de IA**, y las **IAs locales** (qué habilita cada modelo, tamaño, licencia y uso). Pregunte, por ejemplo, "¿qué modelo genera vídeo a partir de texto y cuánto cuesta en cada proveedor?", "¿qué IA local reduce el ruido de la voz?" o "IA local o IA en la nube: ¿cuál elegir?". Las cifras vienen del catálogo en uso, con su fecha de verificación; el asistente no inventa un precio que el catálogo no trae.
- Con el modelo de lenguaje **Phi-4-mini** instalado, el asistente escribe una respuesta breve usando solo los fragmentos del manual que encontró y muestra la **Fuente en el manual**: haga clic en ella para abrir el manual en esa sección. El botón de detener interrumpe la respuesta.
- Sin el modelo, el asistente muestra las secciones del manual que tratan el tema, con un fragmento de cada una y el botón **Abrir en el manual**. El aviso en la parte superior del panel instala el modelo (unos 3,2 GB, descargados una sola vez de los orígenes oficiales) sin salir del editor; **Ahora no** oculta el aviso.
- El modelo usa la tarjeta gráfica cuando el **Dispositivo de IA** es **GPU (DirectML)** (en **Configuración › Rendimiento**) o, si no, el procesador. La primera pregunta tarda unos segundos más porque se carga el modelo; al cerrar el panel, sale de la memoria.
- **Nueva conversación** borra la conversación. Las respuestas pueden contener errores: compruébelo en la sección indicada.

## Central de IA (IA en la nube)

La **Central de IA** reúne, en un solo lugar, la IA que se ejecuta en su equipo y la IA en la nube. Ábrala en **Herramientas › Central de IA**. La IA en la nube es **opcional y viene desactivada**: mientras no la active, nada sale de su equipo, y el editor y todas las funciones de IA descritas arriba funcionan normalmente, incluso sin internet. El botón **Asistente virtual**, en el extremo derecho de la franja de pestañas del Centro, abre el asistente en un panel a la derecha, sobre el contenido; responde con base en el manual y en el catálogo de IAs.

![Vista general del Centro de IAs remotas y en la nube, con el proveedor, el gasto del mes y las acciones rápidas.](imagens/es/central-visao-geral.jpg)

El Centro tiene nueve secciones, en pestañas en la parte superior: **Vista general**, **Biblioteca**, **Proveedores**, **Catálogo de modelos**, **Comparador**, **Simulador de costos**, **Historial de consumo**, **Tareas** y **Configuración de IA**. El botón **Volver al editor** regresa a la ventana de edición. Las siguientes subsecciones explican cada parte; para el paso a paso de un ejemplo completo, vea **Ejemplo: vídeo e imagen con IA remota**.

- **Qué es la nube.** Proveedores como OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai y ElevenLabs ofrecen modelos que generan imagen, vídeo y voz o escriben textos. Para usarlos necesita una cuenta de API **del propio proveedor**, con cobro separado: las suscripciones de aplicaciones de consumo (como ChatGPT Plus o Claude Pro) no dan acceso a las API.
- **Vista general.** Muestra si la nube está activada o desactivada (**Activar o desactivar la nube**), cuántos proveedores están conectados y cuántos accesos están listos, el gasto del mes en relación con el límite y las **Acciones rápidas**: **Crear video**, **Crear imagen**, **Crear guion** y **Narración (TTS)**. El cuadro de información de la parte superior se cierra con la **✕** y no vuelve a aparecer. Mientras no se haya introducido ninguna clave de API, las acciones rápidas, el **Comparador** y el **Simulador de costos** quedan desactivados (la sugerencia "Ningún proveedor habilitado" lo explica).
- **Desactivar.** Desactive la clave general para bloquear todo, o deshabilite un proveedor. Borrar el historial local no borra lo que el proveedor haya guardado: consulte su política.

### Proveedores, catálogo, comparador y simulador

![Sección Proveedores, con la clave de API, el saldo y el estado de cada proveedor.](imagens/es/central-provedores.jpg)

En **Proveedores**, elija el proveedor, pegue la clave de API en **Pegue la clave de API** y haga clic en **Guardar clave**: el programa prueba la clave en el proveedor y activa la nube y ese proveedor (puede desactivarlos cuando quiera). La clave se guarda en el almacén de credenciales del sistema (Credential Manager en Windows, Secret Service en Linux), nunca en un archivo de configuración o de proyecto. Si el sistema no tiene almacén, la IA en la nube queda no disponible; el resto del programa no cambia. **Quitar clave** borra la clave del almacén. Cada proveedor muestra el texto **Listo para usar** con el saldo real de la cuenta cuando el proveedor informa uno (en dólares, créditos o caracteres, según el proveedor) o con el valor que todavía cabe en sus límites de costo.

Se añadieron tres proveedores: **Alibaba** (Model Studio, con los modelos Wan 3.0, Wan 2.7 y Wan 2.6), **BytePlus** (ModelArk, con Seedance 2.5, 2.0 y 1.0) y **Vidu** (Vidu Q3 Pro, Q3 Turbo y Q3 Pro Fast). **Alibaba** separa los recursos por región, y la clave de API, el modelo habilitado y la dirección deben ser de la misma región. Por eso la tarjeta de Alibaba, en **Proveedores**, tiene el gestor de regiones: elija la **Región** (Singapur, Pekín, Virginia, Tokio, Fráncfort u Hong Kong), indique el **Workspace ID** y la **Clave de API** y haga clic en **Guardar y validar**. El programa monta solo la dirección correcta de la región (usted no escribe ninguna dirección), muestra los modelos disponibles en ella, valida la conexión y guarda la clave solo en el almacén del sistema, una por región. Se puede configurar más de una región; al enviar una solicitud, elija a cuál va. Los botones **?** junto a **Región**, **Workspace ID** y **Clave de API** explican cada identificador y dónde encontrarlo en la consola del proveedor. Los precios de Vidu y BytePlus son estimaciones convertidas de las tablas oficiales y aparecen como pendientes de validación hasta que se comprueben con una clave real. Consejo sobre Alibaba: el **Workspace ID** es la primera parte del **API Host** que la consola muestra en Workspace Management (en `mi-workspace.ap-southeast-1.maas.aliyuncs.com` es `mi-workspace`); si lo prefiere, pegue el API Host completo en el campo. No use el **AccessKey ID** (empieza por `LTAI`), que es otra credencial. **BytePlus** ahora también genera **imágenes** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 y 4.0) y **audio** (Seed-Audio 1.5: texto a audio, audio o imagen de referencia y separación de pistas; en la separación, todas las pistas van a la biblioteca del proyecto). **Vidu** ahora ofrece vídeo Q4 Preview, Q3, Q2, Q1 y 2.0 (también con imágenes de referencia), **imágenes** (Q2 y Q1) y **audio** (Audio 1.0, texto a audio y efectos de sonido con tiempos). Al **Cancelar** una tarea que el proveedor no puede cancelar, la aplicación sigue haciendo el seguimiento y descarga el resultado al terminar (la tarea puede cobrarse); un segundo clic en **Cancelar** deja de esperar. **Cómo usar Vidu:** la API de Vidu es un producto aparte, cobrado por **créditos** comprados en paquetes en el sitio de la plataforma (platform.vidu.com); una suscripción al sitio o a la aplicación común de Vidu no da créditos de API. Cree la cuenta, genere la **clave de API** en la consola, compre créditos y pegue la clave en la tarjeta de Vidu, en **Proveedores**. Cada generación gasta créditos de la cuenta, y la aplicación muestra la estimación antes de enviar. Los precios de la aplicación son estimaciones pendientes de validación (1 crédito equivale a US$ 0,005 en la tabla oficial; los paquetes pueden salir más baratos por crédito). Sin créditos en la cuenta, la generación no se realiza.

![Catálogo de modelos, con los filtros, la lista de modelos y el formulario del modelo elegido.](imagens/es/central-catalogo.jpg)

El **Catálogo de modelos** muestra cada modelo una vez, con los proveedores que lo ofrecen, los precios de cada uno y las capacidades de cada acceso. Use los **Filtros** (**Proveedor**, **Tipo de contenido** y **Lo que hace el modelo**), la búsqueda **Buscar modelo, recurso o descripción…**, el filtro **Mostrar** (todos, habilitados o no habilitados) y **Ordenar por**; **Limpiar filtros** vuelve al principio. Cada modelo muestra si está **Habilitado** o **No habilitado**. Un acceso que aún no se ha validado con una clave real aparece como pendiente de validación; puede usarse en cuanto el proveedor tenga clave, pero el envío puede fallar, y el programa lo avisa antes de que dé su consentimiento. Al elegir un modelo, el formulario de al lado muestra sus campos (prompt, proporción, duración, archivos de referencia…), con el botón **?** que explica cada campo y los límites que el programa comprueba antes del envío. Para quitar un modelo de las listas de uso (**IA remota** en el editor y **Animar esta imagen**) sin borrarlo del catálogo, abra el modelo y haga clic en **Ocultar este modelo de las listas**. Para volver a verlo, elija **Ocultos** en el filtro **Mostrar** y haga clic en **Mostrar este modelo en las listas**.

![Comparador de precios, con el menor precio entre los proveedores de un mismo modelo.](imagens/es/central-comparador.jpg)

El **Comparador de precios** coloca lado a lado los proveedores que ofrecen el mismo modelo y destaca el **Menor precio**. El **Simulador de costos** estima una operación antes de enviarla: elija el modelo, la **Cantidad** (segundos de vídeo, imágenes, caracteres…) y el número de **× ejecuciones**, y vea el costo estimado, junto con el gasto del mes. En estas pantallas no se envía nada. Los valores son estimaciones; el cobro lo hace el proveedor y puede variar.

![Simulador de costos, con la estimación de una generación de vídeo.](imagens/es/central-simulador.jpg)

### Enviar una solicitud y el consentimiento

Elija el modelo en el **Catálogo de modelos**, complete el formulario y haga clic en enviar. **Consentimiento en cada envío:** antes de enviar cualquier cosa, el programa muestra una ventana con el proveedor y la dirección de destino, el modelo, los archivos y el texto que se enviarán, la finalidad, el costo estimado y lo que se sabe sobre la retención de los datos. Solo **Enviar** autoriza, y la autorización vale únicamente para ese envío: si cambian el archivo, el modelo o la finalidad, el programa vuelve a preguntar. Nunca hay envío automático ni cambio silencioso de la IA local por la de la nube.

![Ventana de consentimiento, con el proveedor, el modelo, el texto enviado y el costo estimado.](imagens/es/central-consentimento.jpg)

- **Archivos de entrada.** Algunos modelos aceptan imágenes, videos o audios de referencia. En el formulario del modelo, **Elegir archivo…** abre el selector del sistema y **De la biblioteca** muestra los medios del proyecto abierto. El programa comprueba la extensión, el tipo y el contenido (un archivo renombrado se rechaza) y muestra, en la ventana de consentimiento, solo el nombre, el tipo y el tamaño de cada archivo, nunca la carpeta. Algunos proveedores guardan el archivo enviado en su cuenta hasta que se borra: el programa lo borra cuando la tarea termina y, si en ese momento no hay conexión, lo intenta de nuevo más tarde. Mientras esté allí, el archivo ocupa espacio en su cuenta del proveedor.
- **Presupuesto.** En **Configuración de IA**, defina límites de costo por operación, por día y por mes. El programa bloquea el envío que superaría el límite y, por defecto, también el de precio desconocido (**Bloquear el envío cuando el precio sea desconocido**). El **Historial de consumo** muestra lo que se estimó y lo que informó el proveedor.

![Configuración de IA, con la clave general de la nube y los límites de costo.](imagens/es/central-configuracoes.jpg)

### Tareas, Biblioteca e Historial de consumo

La generación de vídeo e imagen suele tardar minutos. En **Tareas** sigue el estado de cada solicitud (en ejecución, completada, con fallo) y, si el proveedor lo permite, cancela. Cuando el proveedor no ofrece cancelación, el programa avisa de que solo se interrumpió el seguimiento y de que el proveedor aún puede terminar y cobrar. Si la conexión se corta durante el envío, la tarea queda como incierta y **no se reenvía sola**, para que no pague dos veces: revise el estado antes de intentarlo de nuevo. Los proveedores guardan los resultados por poco tiempo; traiga el archivo en cuanto la tarea termine. La pestaña muestra las tareas de las últimas 48 horas; las terminadas hace más tiempo salen del historial de tareas (el consumo registrado y los archivos de la Biblioteca se conservan). **Actualizar** consulta a los proveedores, **Limpiar completadas** y **Limpiar con fallos** quitan del historial las tareas terminadas o con fallo (con confirmación), y **Eliminar selección** (Supr) borra las tareas elegidas.

![Tareas en la nube, con un vídeo y una imagen completados, una tarea en ejecución y una con fallo.](imagens/es/central-tarefas.jpg)

- **Resultado.** Cada tarea completada muestra, debajo del costo, el tipo y el nombre del archivo generado. **Insertar en la línea de tareas** descarga el archivo, comprueba el tipo y el tamaño y lo coloca en el **Visor de pruebas**, junto a la lista: un monitor y una línea de tareas (la misma línea de tiempo del editor) de un proyecto temporal, solo de la página, que no toca el proyecto abierto y desaparece al salir de ella. Úselo para ver y escuchar lo que generó la IA antes de decidir. **Insertar en la línea de tiempo** importa el archivo a la biblioteca del proyecto, en la categoría **IA (nube)** (el proyecto guarda de dónde vino, pero no el texto de la solicitud), y lo coloca en el cursor, en una pista libre y desbloqueada (o en una pista nueva); **Deshacer** lo deshace. **Cancelar** y **Eliminar** quedan lado a lado, con el mismo tamaño.
- **Biblioteca.** Cuando una tarea termina, la aplicación descarga el resultado sola, una única vez, a la carpeta **Library**, dentro de la carpeta de proyectos configurada (el nombre de la carpeta es siempre este, en cualquier idioma), en una subcarpeta por proveedor, que la aplicación crea si no existen. El archivo se llama "fecha hora modelo tipo nombre recibido del proveedor", con la fecha sin barras ni dos puntos. La Biblioteca la comparten todos los proyectos. La sección **Biblioteca** (justo después de Vista general) lista los resultados con una miniatura a la izquierda, filtros de fechas, proveedor y **Tipo** (cada opción muestra cuántos resultados hay), y cada fila tiene **Eliminar** (borra el archivo del equipo), **Insertar en la línea de la biblioteca** (muestra en el visor de la Biblioteca, que tiene su propia línea, separada de la sección Tareas, sin tocar el proyecto) e **Insertar en la línea de tiempo** (importa al proyecto abierto y lo coloca al final de la secuencia).

![Biblioteca de resultados de las IAs, con las miniaturas, los filtros y los botones de cada resultado.](imagens/es/central-biblioteca.jpg)

El **Historial de consumo** lista cada operación con la fecha y la hora, el modelo, el proveedor, el tipo y el archivo, y el valor con su origen (estimado o informado por el proveedor). Elija el período en **Desde** y **Hasta** (el mes actual viene seleccionado) y el proveedor; el **Total del período** y el consumo de cada proveedor aparecen encima de la lista.

![Historial de consumo, con los filtros, el total del período y la lista de operaciones.](imagens/es/central-historico.jpg)

### IA remota en el editor

La pestaña **IA remota** del panel de Propiedades (a la derecha) envía solicitudes a las IAs remotas sin salir de la edición. Elija un modelo entre los de los proveedores habilitados, use como entrada el clip seleccionado en la línea de tiempo (el archivo completo) o medios de la pestaña Biblioteca, escriba la solicitud y envíe. El envío pide su consentimiento y aparece también en el Centro (Tareas, Historial de consumo y Biblioteca). Cuando la tarea termina, el resultado se descarga, entra solo en la biblioteca del proyecto y se coloca en la línea de tiempo, y el editor lo avisa; **Revisar en el monitor** muestra el resultado en el monitor, e **Insertar en la línea de tiempo** lo lleva al proyecto. **Deshacer** deshace la inserción.

**Animar esta imagen.** En la parte superior de la pestaña **IA remota**, la tarjeta **Animar esta imagen** convierte un clip de **imagen** de la línea de tiempo en un vídeo corto. Seleccione el clip, elija la **Modelo de IA** (solo aparecen los modelos que animan imágenes y cuyo proveedor ya tiene clave; en los proveedores por región, como Alibaba, elija también la **Región**), escriba, si quiere, cómo debe moverse la imagen, y ajuste la **Duración** y la **Resolución** dentro de los límites del modelo. La pantalla muestra el coste estimado (o **Precio no confirmado**, cuando el catálogo no trae el precio) y avisa de adónde se enviará la imagen.

- El envío solo se produce después de que confirme en el diálogo, que muestra el proveedor, el modelo, el destino, el coste estimado, la duración y la resolución, y avisa de que la imagen se enviará a la nube. Sin confirmación, nada sale del ordenador. Con la nube desactivada o sin clave, el botón queda desactivado y la pantalla indica el motivo y lleva a **Proveedores**.
- La tarea continúa aunque cierre la aplicación: al reabrirla, reaparece en **Animaciones**, donde puede **Comprobar ahora**, **Importar el vídeo** o **Descartar**. No se guarda en el proyecto ninguna clave ni dirección firmada.
- El vídeo generado entra como un **medio nuevo** de la biblioteca (con el origen registrado) y, si la opción está marcada, en la línea de tiempo justo después del clip original. La imagen original no se modifica. **Cancelar o dejar de esperar** cancela en el proveedor cuando este lo permite; cuando no lo permite, solo deja de hacer el seguimiento, y el proveedor aún puede terminar y cobrar.
- Aquí solo se pueden animar imágenes. Para animar un fotograma de un vídeo, exporte el fotograma como imagen e impórtelo.

![Pestaña IA remota de las propiedades, con un modelo de vídeo elegido y la solicitud.](imagens/es/ia-remota-editor.jpg)

### Ejemplo: vídeo e imagen con IA remota

Este ejemplo usa dos modelos de proveedores distintos. Antes de empezar, active la nube y guarde la clave de API de cada proveedor, como se describe en **Proveedores, catálogo, comparador y simulador**.

1. **Vídeo de 4 segundos con dos personas caminando por la playa (Seedance 2.0 Mini).** En el **Catálogo de modelos**, elija **Seedance 2.0 Mini** y un proveedor con clave (por ejemplo, el de menor precio en el **Comparador**). Escriba la solicitud (por ejemplo, "dos personas caminando juntas por una playa al atardecer, olas suaves, plano abierto"), elija la resolución 720p, la duración de 4 segundos y, si quiere, desactive el audio generado. Revise la estimación de costo (unos US$ 0,33 por 4 segundos en 720p) y haga clic para enviar.
2. **Imagen de un adolescente en el bosque (Nano Banana 2).** Elija **Nano Banana 2**, escriba la solicitud (por ejemplo, "retrato realista de un adolescente en un bosque verde, luz suave entre los árboles") y envíe.
3. En la ventana de consentimiento, revise el proveedor, el texto y el costo y haga clic en **Enviar**. Siga el progreso en **Tareas**: el vídeo suele tardar uno o dos minutos, y la imagen, segundos.
4. Cuando las tareas terminen, el resultado se descarga a la **Biblioteca**. Use **Insertar en la línea de tareas** para ver y escuchar antes de decidir e **Insertar en la línea de tiempo** para llevarlo al proyecto.

![Fotograma del vídeo de ejemplo generado con Seedance 2.0 Mini: dos personas caminando por la playa.](imagens/es/ia-exemplo-video.jpg)

![Imagen de ejemplo generada con Nano Banana 2: un adolescente en el bosque.](imagens/es/ia-exemplo-imagem.jpg)

## Exportar el vídeo

Exportar es generar el archivo final del vídeo. Haga clic en **Exportar** en la esquina superior derecha de la ventana, o use **Archivo › Exportar…** (atajo Ctrl+E).

### Plantillas de exportación

En la lista de la izquierda de la ventana de exportación, elija una plantilla. Cada plantilla ya trae la configuración adecuada para una plataforma:

![Ventana Exportar vídeo con las plantillas de exportación y los parámetros.](imagens/es/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- WhatsApp compartir
- Facebook Feed
- Facebook Reels
- Presentaciones
- Ordenadores y portátiles
- Exportación personalizada

Ajuste los parámetros y, si quiere, haga clic en **Guardar como nueva…** para guardar su configuración. Las plantillas propias aparecen con el sello "Mi plantilla" y pueden editarse, duplicarse o eliminarse. Las plantillas predeterminadas no pueden borrarse, pero puede usar **Restaurar predeterminada** para volver a la configuración original de una plantilla, o **Restaurar todas**.

### Parámetros

- **Formato del archivo**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) y GIF animado. No todos los formatos aceptan todos los códecs. Si la combinación no es posible, la ventana avisa.
- **Codificador**: **Automático (tarjeta gráfica si está disponible)**, **Tarjeta gráfica** o **Software (más compatible)**. El modo Software es el más seguro para archivos que deben abrirse en cualquier dispositivo.
- **Códec de vídeo**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2 o GIF. Para la mayoría de los casos, elija H.264.
- **Perfil**: Predeterminado, High, Main o Baseline del códec. Mantenga Predeterminado si no lo sabe.
- **Control de tasa**: **Tasa variable (VBR)**, **Tasa constante (CBR)** o **Calidad constante**. Con calidad constante, use valores entre 18 y 23; los números menores significan mejor calidad.
- **Tasa de bits de vídeo (kbps)**: cuanto mayor, más calidad y más tamaño de archivo. Para internet, use el valor sugerido por la plantilla.
- **Resolución**: marque **Usar la resolución del proyecto** o indique el ancho y el alto en píxeles.
- **Frecuencia de fotogramas**: **Del proyecto**, o una de las frecuencias estándar (23,976, 24, 25, 29,97, 30, 50, 59,94 y 60 FPS).
- **Códec de audio**, **Frecuencia de muestreo** (44,1 kHz, 48 kHz o 96 kHz), **Canales** (Mono, Estéreo o 5.1) y **Tasa de bits de audio (kbps)**.
- **Exportar transparencia (canal alfa)**: mantiene el fondo transparente. Úselo con ProRes 4444, QuickTime Animation, FFV1, VP9 o GIF.

### Intervalo y división del archivo

- **Intervalo**: elija **Secuencia completa** para exportar todo el proyecto, o **Intervalo personalizado** para exportar solo un tramo. Defina el **Inicio** y el **Fin**, o use **Inicio en el cursor**.
- **Dividir en archivos**: divide la exportación en partes de hasta cierta duración en segundos, o con un límite de tamaño en MB. Útil para plataformas con límite de tamaño.

### Subtítulos en la exportación

En **Subtítulos**, elija **Ninguno**, **SubRip (.srt)** o **WebVTT (.vtt)** para guardar un archivo de subtítulos junto al vídeo. Marque **Dibujar los subtítulos en el vídeo (subtítulos incrustados)** para que queden grabados en la imagen.

### Destino e inicio

1. Elija la **Carpeta de destino** y el **Nombre del archivo**.
2. Marque **Renderizar en segundo plano** si quiere seguir editando mientras se genera el vídeo.
3. Haga clic en **Exportar** para empezar.

### Cola de renderizado

Cada exportación entra en la cola de renderizado. Abra la cola con el botón **Cola de renderizado** o en **Archivo › Cola de renderizado…**. Para cada elemento, la cola muestra el estado, el progreso, la velocidad y el tiempo restante:

- **En cola**: esperando su turno.
- **Renderizando**: en curso.
- **Completada**: lista. Use **Abrir archivo exportado** o **Mostrar en la carpeta**.
- **Interrumpida**: puede continuarse con **Reanudar**. Al reanudar, el programa aprovecha los bloques ya generados.
- **Error**: el mensaje explica el motivo.
- **Cancelada**: interrumpida por el usuario.

Use **Cancelar exportación** para detener un elemento, **Quitar de la cola** para sacarlo de la lista y **Limpiar completadas** para vaciar los elementos terminados.

## Guardar, guardado automático y recuperación

![Pestaña General de la configuración, con el guardado automático.](imagens/es/salvar.jpg)

### Guardar el proyecto

- **Archivo › Guardar** (Ctrl+S): guarda los cambios en el archivo del proyecto.
- **Archivo › Guardar como…** (Ctrl+Mayús+S): guarda una copia del proyecto con otro nombre o en otra carpeta. El proyecto pasa a tener el nombre del archivo, que aparece en el título de la ventana.
- **Archivo › Crear copia de seguridad**: crea una copia de seguridad del proyecto en el momento actual. El programa guarda hasta 10 copias de cada proyecto, en la carpeta de copias de seguridad de la aplicación.

El archivo del proyecto tiene la extensión .med. El programa no modifica los archivos de medios originales.

### Guardado automático

De forma predeterminada, el programa guarda una copia de recuperación cada 5 minutos. Puede desactivar esta opción, o cambiar el intervalo, en **Herramientas › Configuración…**, pestaña **General**.

La copia de recuperación no sustituye al archivo del proyecto. Solo se ofrece cuando el programa se abre después de un cierre inesperado, como un corte de luz o un bloqueo.

### Recuperar un proyecto

Si el programa se cerró sin guardar, al abrirlo de nuevo aparece la pregunta "Recuperar proyecto":

- **Sí**: abre el proyecto con los últimos cambios.
- **No**: abre un proyecto vacío; la copia sigue guardada y se ofrece de nuevo la próxima vez.

> Se recomienda guardar manualmente con Ctrl+S a menudo, incluso con el guardado automático activado.

## Configuración y rendimiento

![Ventana Configuración, en la pestaña Caché.](imagens/es/configuracoes.jpg)

Abra la configuración en **Herramientas › Configuración…** (atajo Ctrl+,). La configuración se divide en cuatro pestañas. No se guarda nada hasta que haga clic en **Guardar**.

### Pestaña General

- **Usuario › Nombre completo**: su nombre.
- **Idioma del sistema › Idioma**: Alemán, Español, Francés, Inglés, Portugués (Brasil) o Portugués (Portugal). En la primera ejecución, el programa usa el idioma de Windows si es uno de estos; si no, el inglés. Al guardar, el programa se reinicia en el nuevo idioma: antes pregunta por los cambios sin guardar y vuelve a abrir un proyecto guardado. El manual también se abre en el idioma elegido. Para añadir otro idioma, haga clic en **Instalar un nuevo idioma**: el programa muestra los idiomas publicados en su sitio, descarga y comprueba el paquete elegido y empieza a usarlo enseguida, con el manual en el mismo idioma.
- **Tema**: **Oscuro**, **Claro** o **Igual que Windows**. También puede cambiarlo con el botón **Tema** de la barra superior.
- **Buscar actualizaciones › Comprobar mensualmente**: **Sí** (predeterminado) o **No**. La fecha de la última comprobación aparece al lado. Con **Sí**, al abrirse el programa comprueba por sí solo si hay una versión nueva cuando han pasado más de 30 días desde la última comprobación. La consulta solo envía el idioma de la interfaz y el sistema operativo; sin internet, no aparece nada.
- **Abrir el último proyecto al iniciar**.
- **Carpetas predeterminadas**: la carpeta de los proyectos y la de las exportaciones.
- **Guardado automático**: activar o desactivar la copia de recuperación y definir el intervalo.

El nombre, el idioma, el tema y la preferencia de actualizaciones se guardan en el Registro de Windows, en `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo`.

### Pestaña Rendimiento

![Pestaña Rendimiento, con el hardware detectado.](imagens/es/desempenho.jpg)

- **Hardware detectado**: muestra el procesador, la memoria, las tarjetas gráficas, los discos y si la tarjeta gráfica puede decodificar y codificar vídeo. El programa también indica las limitaciones del equipo y una recomendación de uso.
- **Vista previa**: la **Calidad predeterminada de la vista previa** puede ser **Automática**, **Completa**, **1/2 de la resolución** o **1/4 de la resolución**. En Automática, el programa elige según el equipo y el proyecto, y reduce la resolución durante la reproducción si el equipo no da abasto. La **Memoria para fotogramas de la vista previa** define cuánto espacio usar para guardar fotogramas listos.
- **Proxies**: **Usar proxies en la vista previa cuando existan** y **Generar proxies automáticamente para vídeos de más de 1080p**.
- **Aceleración**: **Usar la tarjeta gráfica para decodificar y codificar vídeo** y **Renderizar la cola de exportación en segundo plano**.
- **Inteligencia artificial**: el **Dispositivo de IA** puede ser **GPU (DirectML), con retorno a la CPU**, o **Solo CPU**. Con la opción de GPU, si la tarjeta o el controlador fallan, el modelo se carga en el procesador automáticamente. El botón **Gestionar modelos…** abre la ventana de modelos de IA.

### Pestaña Caché

La caché guarda miniaturas, formas de onda, proxies y máscaras de IA, para que no haya que recalcularlos. En esta pestaña ve cuánto espacio usa cada área, define el **Límite de la caché** en GB (4 GB por defecto) y puede usar **Aplicar el límite ahora** o **Vaciar caché**.

Cuando se supera el límite, se borran los elementos usados hace más tiempo. Los proyectos y los medios originales nunca se borran al vaciar la caché.

### Pestaña Atajos

Esta pestaña muestra todas las acciones del programa, agrupadas por categoría. Para cambiar un atajo:

1. Haga clic en el campo del atajo.
2. Pulse la nueva combinación de teclas.
3. Haga clic en **Guardar**.

Si la combinación ya la usa otra acción, el programa avisa y no deja guardar. Use **Predeterminado** en una acción para volver al atajo original, o **Restaurar todos los valores predeterminados** para deshacer todos los cambios. Los menús siempre muestran el atajo en uso.

## Atajos de teclado

Estos son los atajos predeterminados. Puede cambiarlos en **Herramientas › Configuración… › Atajos**, excepto los de la grabación de pantalla, que son fijos.

| Acción | Atajo |
|---|---|
| Nuevo proyecto | Ctrl+N |
| Abrir proyecto | Ctrl+O |
| Guardar | Ctrl+S |
| Guardar como | Ctrl+Mayús+S |
| Importar medios | Ctrl+I |
| Exportar | Ctrl+E |
| Deshacer | Ctrl+Z |
| Rehacer | Ctrl+Y o Ctrl+Mayús+Z |
| Configuración | Ctrl+, |
| Manual del usuario | F1 |
| Asistente virtual | Mayús+F1 |
| Reproducir / pausar | Espacio |
| Pantalla completa | F11 (Esc o F11 para salir) |
| Fotograma anterior | ← |
| Fotograma siguiente | → |
| Retroceder 1 segundo | Mayús+← |
| Avanzar 1 segundo | Mayús+→ |
| Ir al inicio | Inicio |
| Ir al final | Fin |
| Corte anterior | ↑ |
| Corte siguiente | ↓ |
| Dividir clip en el cursor | S o Ctrl+K |
| Eliminar | Supr o Retroceso |
| Eliminar y cerrar el hueco | Mayús+Supr |
| Copiar | Ctrl+C |
| Cortar | Ctrl+X |
| Pegar | Ctrl+V |
| Duplicar | Ctrl+D |
| Seleccionar todo | Ctrl+A |
| Agrupar | Ctrl+G |
| Desagrupar | Ctrl+Mayús+G |
| Añadir marcador | M |
| Zoom de la grabación de pantalla (activa y desactiva) | Ctrl+Alt (una pulsación) |
| Activar/desactivar imán | N |
| Acercar la línea de tiempo | Ctrl++ (tecla más) |
| Alejar la línea de tiempo | Ctrl+- (tecla menos) |
| Ajustar a la ventana | Mayús+Z |
| Multicámara: cámara 1 a 4 | Alt+1 a Alt+4 |
| Detener la grabación de pantalla | F10 |
| Cerrar la ventana de grabación (sin grabación en curso) | Esc |

## Privacidad

Meu Editor de Vídeo está hecho para funcionar en su equipo:

- Sus vídeos, fotos, audios, textos y proyectos se procesan solo en su equipo.
- Las funciones de inteligencia artificial también se ejecutan en su equipo. Ningún contenido se envía a internet, a menos que active la IA en la nube (vea abajo).
- El programa no recopila datos de uso ni envía telemetría.
- El programa no se actualiza solo: únicamente comprueba si hay una versión nueva, y usted decide si la instala.

Hay cuatro excepciones. En **Ayuda › Buscar actualizaciones** (y cada 30 días, si la opción está activada), el programa consulta su sitio web enviando solo el idioma de la interfaz y el sistema operativo. Cuando hace clic en **Instalar** en la herramienta **Descargar modelos de IA**, el programa descarga los archivos de los modelos de IA de los sitios oficiales de sus autores, que son huggingface.co y github.com. Solo se descargan los modelos elegidos y no se envía ningún dato de su proyecto. Una vez instalados, los modelos funcionan sin internet. También puede instalar paquetes de modelos ya descargados, con **Instalar paquete…**, sin usar internet. Cuando abre **Instalar un nuevo idioma** en **Configuración**, el programa lee en su sitio la lista de idiomas y descarga el paquete del idioma que elija; no se envía ningún dato suyo ni de su proyecto.

La cuarta excepción es la **IA en la nube** de la **Central de IA**, que es opcional y viene desactivada. Solo después de activarla, registrar la clave de API de un proveedor y confirmar la ventana de consentimiento, el programa envía al proveedor elegido exactamente lo que mostró esa ventana (archivos, fotogramas o texto), directamente a la dirección del proveedor, por una conexión segura. El programa no usa servidor intermediario ni guarda la clave fuera del almacén de credenciales del sistema. Lo que el proveedor haga con los datos (retención, uso) sigue sus términos y su política de privacidad, y el cobro lo hace él. Puede desactivar la IA en la nube en cualquier momento.

Para ver las licencias y los componentes de terceros usados, abra **Ayuda › Acerca de Meu Editor de Vídeo**. El texto completo de las licencias está en **Ayuda › Licencias de terceros**.

## Solución de problemas

### La función de IA está "No disponible"

El modelo de la función aún no se ha instalado. Vaya a **Herramientas › Modelos de IA…**, haga clic en **Descargar modelos…**, elija los modelos y haga clic en **Instalar**. La herramienta instala primero las dependencias, si las hay. Para la función Quitar fondo no hace falta instalar nada.

### La IA en la nube no envía o la tarea falló

Revise, en el **Centro de IAs remotas y en la nube**, si la nube y el proveedor están activados, si la clave de API se guardó (**Proveedores**, **Guardar clave**) y si no se alcanzó el límite de costo (**Configuración de IA**). En **Tareas**, la tarea con fallo muestra el motivo informado por el proveedor y una sugerencia para los casos más comunes, como cobro pendiente o clave rechazada. Sin internet, no se cobra nada y el editor sigue funcionando. Si la conexión se cortó durante el envío, la tarea queda como incierta y no se reenvía sola: revise el estado antes de intentarlo de nuevo.

### Se interrumpió la instalación de un modelo

Abra **Descargar modelos…** de nuevo y haga clic en **Instalar**. La descarga continúa donde se quedó. Si el archivo descargado está incompleto o alterado, se descarta y se descarga otra vez.

### La vista previa se traba o va lenta

- Arriba del monitor, en **Resolución de la vista previa**, elija **1/2** o **1/4**.
- Active el uso de proxies, creando proxies de los vídeos grandes con **Generar proxy de edición (540p)**.
- Cierre otros programas pesados mientras edita.
- En **Configuración › Rendimiento**, compruebe que la aceleración por tarjeta gráfica esté activada.

La exportación siempre usa la resolución original, por eso un vídeo puede trabarse en la vista previa y aun así exportarse correctamente.

### Un medio aparece como ausente

El archivo se movió, cambió de nombre o se eliminó. Use **Proyecto › Localizar medios ausentes…** para indicar la nueva ruta. Para evitarlo, use **Empaquetar medios en el proyecto** antes de mover el proyecto.

### "Formato de archivo no admitido"

El programa no lee ese formato. Convierta el archivo a un formato común, como MP4 (vídeo) o MP3 y WAV (audio), con otro programa de conversión, e impórtelo de nuevo.

### La exportación falló

- Lea el mensaje en la cola de renderizado. Indica el motivo.
- Si aparece el mensaje de códec incompatible con el formato, elija otro códec u otro formato.
- Si el error tiene que ver con la tarjeta gráfica, elija el codificador **Software (más compatible)** y exporte de nuevo.
- Si el archivo no se abre en otros dispositivos, use la plantilla **Ordenadores y portátiles** o el formato MP4 con H.264.

### Perdí cambios tras un bloqueo

Al abrir el programa, responda **Sí** a la pregunta "Recuperar proyecto". Si no aparece, busque la copia de seguridad del proyecto, que está en la carpeta de copias de seguridad de la aplicación, dentro de `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### El programa no se abre o muestra errores

Los registros de funcionamiento (logs) están en la carpeta `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. Para abrirla, use **Ayuda › Abrir carpeta de registros** (o pulse Windows + R, pegue esa ruta y pulse Intro). Al pedir ayuda, envíe el archivo de registro más reciente junto con el texto de **Ayuda › Información del sistema…**. Los registros no contienen el contenido de sus vídeos. En Linux, la carpeta es `~/.local/share/MeuEditorDeVideo/logs`.

### En Linux, la grabación de pantalla no funciona

En Linux con Wayland (el predeterminado en Ubuntu y en Debian con GNOME), el sistema no permite que otros programas capturen la pantalla: la grabación de pantalla no está disponible (con un aviso) y F10 solo funciona con el programa en primer plano. La cámara y el micrófono siguen funcionando. Para grabar la pantalla, cierre la sesión y, en la pantalla de inicio, elija la sesión **Xorg** (por ejemplo, "Ubuntu en Xorg").

### Dudas sobre la versión instalada

Abra **Ayuda › Acerca de Meu Editor de Vídeo** para ver la versión del programa, la licencia, la información de privacidad y la lista de componentes y modelos de IA usados. En la misma ventana, **Visite nuestro sitio web** abre el sitio de Meu Editor de Vídeo en su idioma y **GitHub** abre el código fuente. Para contactar con el soporte, use **Ayuda › Soporte técnico**.
