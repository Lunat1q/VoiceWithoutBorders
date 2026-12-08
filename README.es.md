# <img src="VoiceWithoutBorders/Assets/app.png" width="48" align="top" alt=""> Voice Without Borders

[English](README.md) · [العربية](README.ar.md) · [中文](README.zh-Hans.md) · [Français](README.fr.md) · [Русский](README.ru.md) · **Español**

Comparte un micrófono y el sonido del sistema entre dos PC con Windows de la misma red. Como *Mouse Without Borders*, pero para el audio: conecta unos auriculares a un equipo y úsalos en los dos.

Cada equipo puede **enviar** su micrófono y/o lo que esté reproduciendo, y **reproducir** lo que envía el otro en cualquier dispositivo de salida.

La aplicación habla los seis idiomas de la ONU: inglés, árabe, chino (simplificado), francés, ruso y español. Sigue el idioma de presentación de Windows; elige otro en la pestaña *General* (se aplica en el próximo inicio).

**Si te gustan mis aplicaciones, te agradecería un café: [Buy me a coffee](https://ko-fi.com/lunatiq)**

**[Guía de instalación](docs/install.md)** · **[Preguntas frecuentes](docs/faq.md)** · **[Privacidad](docs/privacy.md)** (en inglés)

<img src="docs/screenshots/stream-tab.png" width="420" alt="Pestaña Transmisión: conectado, enviando, 3 ms de ida y vuelta"> <img src="docs/screenshots/overlay.png" alt="Superposición con los flujos de micrófono y sonido">

## Configuración típica: unos auriculares, dos equipos

Los auriculares están conectados al **PC de escritorio**. También quieres hablar y escuchar en el **portátil**.

| | PC de escritorio (auriculares aquí) | Portátil |
|---|---|---|
| Mi micrófono | Micrófono de los auriculares | Desactivado |
| Sonido que suena en | Desactivado | Altavoces (el dispositivo donde suenan las aplicaciones) |
| Su micrófono pasa a ser | Desactivado | **CABLE Output** (micrófono virtual) |
| Reproducir su sonido en | Auriculares | Desactivado |

En el portátil, las aplicaciones (Teams, Discord, Zoom…) usan entonces **CABLE Output** como micrófono: lleva el micrófono de los auriculares del PC de escritorio. En la configuración de sonido de Windows, haz que **CABLE Output** sea el dispositivo de grabación *predeterminado* y el de *comunicaciones predeterminado*, para que las aplicaciones que usan simplemente "predeterminado" también lo elijan.

El micrófono del portátil no se mezcla: Windows nunca combina micrófonos y cada aplicación graba desde una sola entrada. Solo el micrófono de los auriculares llega a la llamada, aunque estés justo al lado del portátil.

### ¿Por qué un cable virtual?

Una aplicación no puede meter audio en un micrófono: en Windows solo los controladores pueden crear micrófonos. Un cable de audio virtual gratuito como [VB-CABLE](https://vb-audio.com/Cable/) añade un par de dispositivos: todo lo que se reproduce en **CABLE Input** sale por el micrófono **CABLE Output**.

*Su micrófono pasa a ser* solo muestra esos micrófonos virtuales, con el nombre que ven las aplicaciones. La aplicación reproduce el micrófono recibido en el lado de reproducción correspondiente por ti, así que no se puede elegir por error un micrófono real ni unos altavoces.

VB-CABLE no viene incluido (su licencia no permite redistribuirlo); instálalo desde el enlace de arriba o desde la aplicación.

Lo mismo vale para un equipo sin tarjeta de sonido (un servidor, una VM): no tiene dónde reproducir hasta que se instale un cable virtual. La aplicación muestra un aviso cuando no encuentra dispositivos de reproducción.

### Evita los bucles de realimentación

- No envíes el sonido de un dispositivo en el que también reproduces el sonido recibido: se devolvería al instante.
- No reproduzcas el micrófono recibido en tus altavoces mientras envías su sonido.

## Primeros pasos

1. Descarga `VoiceWithoutBorders-Setup-<version>.exe` desde [Releases](https://github.com/Lunat1q/VoiceWithoutBorders/releases/latest) en los dos PC y ejecútalo. Se instala solo para tu cuenta (sin derechos de administrador, en `%LOCALAPPDATA%\Programs`) y ofrece las nuevas versiones dentro de la aplicación: **Actualizar ahora** la cierra, la instala y la vuelve a abrir (transmitiendo de nuevo si lo estaba). No hace falta instalar .NET (Windows 11 de 64 bits, o Windows 10 versión 2004 o posterior). No está firmada, así que SmartScreen puede avisar la primera vez: **Más información → Ejecutar de todas formas**.
   ¿Prefieres no instalar nada? `VoiceWithoutBorders-<version>-win-x64.zip` contiene el mismo exe único. También recibe la oferta de actualización, que instala la versión normal.
   O instálala desde [Microsoft Store](https://apps.microsoft.com/detail/9N2SNBSMG43V): firmada por la Store, así que sin aviso de SmartScreen, y la Store la mantiene actualizada.
2. Inicia Voice Without Borders en los dos PC.
3. En cada PC escribe el nombre o la dirección IP del **otro** equipo y el mismo **puerto UDP** (por defecto `15300`). El primer PC genera una **clave compartida** aleatoria: escribe esa misma clave en el otro PC (o pulsa **Nueva** para crear otra). Con la aplicación abierta en ambos, el mismo puerto y la misma clave, **Buscar** junto al nombre del equipo busca el otro PC en tu red y rellena su dirección IP.
4. Elige los dispositivos y pulsa **Iniciar** en los dos.
5. Permite la aplicación en el Firewall de Windows cuando lo pida. Por defecto el aviso solo permite redes **privadas**: si Windows marca tu red como *Pública* (Configuración → Red e Internet → tu conexión → Tipo de perfil de red), cámbiala a *Privada*, o el audio entrante quedará bloqueado.

La pestaña *Transmisión* muestra la dirección a la que se resolvió el nombre y el estado de la conexión:

- **● Conectado** (verde): la aplicación del otro equipo responde. Las dos aplicaciones intercambian una pequeña señal cada segundo, así que funciona antes de que circule audio.
- **● Esperando** (ámbar): todavía no se ha recibido nada. Inicia la aplicación en el otro equipo con el mismo puerto y la misma clave, y revisa el firewall.
- **● Clave distinta** (rojo): llegan paquetes pero se rechazan; las claves compartidas (o las versiones de la aplicación) no coinciden.
- **Enviando / Recibiendo** se encienden cuando de verdad circuló audio en el último segundo.
- **Latencia:** la ida y vuelta de la red (medida con las señales) y, para cada flujo que se reproduce aquí, el retraso estimado entre la captura en el otro equipo y los altavoces de este: búfer de captura + la mitad de la ida y vuelta + búfer de fluctuación + tarjeta de sonido. Verde por debajo de 150 ms, ámbar hasta 300 ms, rojo por encima. Aparece un aviso cuando hay que saltar audio para ponerse al día, lo que suele indicar un Wi-Fi saturado: sube la *latencia máxima* o usa un cable.

Si la dirección es incorrecta (un nombre de equipo que se resuelve a una VPN o a un adaptador virtual), escribe la dirección IP en lugar del nombre.

La **latencia máxima** limita el búfer de fluctuación (200 ms por defecto). Más bajo es más ágil; súbela si oyes chasquidos en Wi-Fi.

**Inicio** (pestaña Conexión): *Iniciar con Windows* abre la aplicación en el área de notificación al iniciar sesión; *Después, conectarse automáticamente* también empieza a transmitir con la configuración guardada, reintentando durante un minuto mientras la red se activa.

## Durante la transmisión

La ventana tiene siete pestañas: **Transmisión** (estado, Iniciar/Detener, controles en vivo), **Conexión** (otro equipo, clave compartida, latencia), **Dispositivos** (qué enviar, dónde reproducir), **Audio** (volumen, puerta de ruido), **Atajos**, **Superposición** y **General** (idioma, notificaciones).

- **Volumen** (pestaña Audio, funciona durante la transmisión): a qué volumen suenan aquí el micrófono y el sonido del otro equipo, de 0 a 200 %. Por encima del 100 % amplifica un micrófono bajo.
- **Puerta de ruido** (pestaña Audio): envía silencio mientras tu micrófono esté por debajo del umbral, para que el teclado, el ventilador y el ruido de la habitación no lleguen al otro equipo. Sube el umbral hasta que el ruido de fondo ya no mueva las barras del micrófono en la superposición.

- **Área de notificación:** al minimizar, la ventana se oculta en el área de notificación. Haz doble clic en el icono para recuperarla; clic derecho para Iniciar/Detener, las opciones de abajo y Salir. Abrir la aplicación otra vez muestra la que ya está en marcha en lugar de una segunda copia. Durante la transmisión, un punto en el icono indica la conexión (verde conectado, ámbar esperando, rojo clave distinta), y aparece una notificación cuando la conexión se establece, se cae o vuelve mientras no estás usando la ventana.
- **Suspensión e hibernación:** cuando el otro equipo vuelve a responder tras quedarse en silencio (o este se despierta), la transmisión vuelve a abrir sus dispositivos y busca de nuevo el otro equipo, así que el audio continúa sin Detener/Iniciar.
- **Dispositivos desconectados:** cuando un dispositivo en uso se detiene (unos auriculares desconectados, un dispositivo deshabilitado), la transmisión lo cierra todo e intenta volver a abrirlo durante un minuto, así que al volver a conectarlo el audio continúa. Después de eso, pulsa Iniciar.
- **Superposición:** una pequeña pastilla muestra cada flujo activo (↑ enviado, ↓ recibido) con barras que siguen el nivel del audio. Los clics la atraviesan y nunca toma el foco. Marca *Desbloquear para moverla* para arrastrarla a cualquier sitio (sigue visible mientras está desbloqueada); desmárcalo para fijarla. *Restablecer posición* la devuelve arriba en el centro. La pestaña *Superposición* también ajusta su aspecto: indicadores en fila o en columna, tamaño (75–200 %), opacidad del fondo (0 % deja solo los iconos y las barras) y *Ocultar en silencio*, que la desvanece tras 5 segundos sin sonido y la recupera con sonido, al cambiar el silencio o si se pierde la conexión.
- **Atajos** (funcionan desde cualquier aplicación): por defecto **Ctrl+Alt+M** activa o desactiva el flujo del micrófono y **Ctrl+Alt+S** el del sonido; *Iniciar/detener la transmisión* no tiene atajo por defecto. Cámbialos en la pestaña *Atajos*: haz clic en un cuadro, pulsa la nueva combinación, Retroceso la quita. La pestaña avisa cuando una combinación ya la usa otra aplicación. Un flujo desactivado ni se envía ni se reproduce en este equipo; la superposición lo muestra tachado.
- **Pulsar para hablar** (pestaña Atajos, sin atajo por defecto): una vez definido, tu micrófono solo se envía mientras mantienes pulsado el atajo, y la superposición lo muestra silenciado el resto del tiempo. El micrófono del otro equipo sigue sonando. Una tecla de función como F13 funciona sola; las letras necesitan Ctrl, Alt o Win.

## Cómo funciona

- El audio se captura con WASAPI (captura de bucle invertido para el sonido del sistema) y Windows lo convierte a PCM estéreo de 16 bits a 48 kHz.
- Se envían fragmentos de 5 ms por UDP. Los paquetes perdidos se saltan en lugar de retransmitirse.
- Cada lado envía además una señal cifrada cada segundo. Aparte de mostrar que la conexión funciona, enviar primero hace que el Firewall de Windows acepte los paquetes del otro equipo como respuestas, así que el audio no espera a que el otro lado hable primero.
- El receptor almacena hasta la *latencia máxima* y reproduce en el dispositivo elegido. Cuando la deriva del reloj llena el búfer, salta hacia delante.
- El ancho de banda es de unos 1,6 Mbit/s por flujo activo (sin comprimir).

## Seguridad

- Cada paquete se cifra y autentica con **AES-256-GCM**. La clave se deriva de la clave compartida con PBKDF2-SHA256 (210 000 iteraciones).
- Se descartan los paquetes que no superan la autenticación, los duplicados, los que llegan tarde y las copias reflejadas de tus propios paquetes.
- La clave compartida se guarda cifrada con DPAPI de Windows en tu cuenta de usuario (`%AppData%\VoiceWithoutBorders\settings.json`).
- No hay negociación. Solo se reproducen los paquetes creados con la clave compartida.
- *Buscar* difunde una solicitud en el puerto configurado; solo un equipo con la misma clave puede leerla, y solo una solicitud así recibe respuesta (su nombre de equipo). Mientras no transmite, la aplicación mantiene el puerto abierto para estas solicitudes, para que otros equipos puedan encontrarla.
- Limitación conocida: alguien de tu red que grabe el tráfico podría reproducirte el audio de una sesión *anterior*. Usa una clave robusta y mantén el puerto fuera de Internet.
- Pensada para una red local de confianza. No redirijas el puerto en tu router.

## Compilar desde el código fuente

Requiere el [SDK de .NET 10](https://dotnet.microsoft.com/download) en Windows.

```powershell
dotnet build VoiceWithoutBorders.slnx
dotnet test VoiceWithoutBorders.slnx
dotnet run --project VoiceWithoutBorders
```

## Limitaciones e ideas

- Solo dos equipos.
- Audio sin comprimir. Opus reduciría el ancho de banda unas 20 veces.

## Tecnologías

.NET 10 · WPF (tema Fluent) · [NAudio](https://github.com/naudio/NAudio) · CommunityToolkit.Mvvm · Microsoft.Extensions.Hosting · xUnit, FluentAssertions, Moq

## Licencia

Copyright (C) 2026 Lunat1q

Voice Without Borders es software libre: puedes redistribuirlo y/o modificarlo según los términos de la [Licencia Pública General de GNU](LICENSE) publicada por la Free Software Foundation, ya sea la versión 3 de la licencia o (a tu elección) cualquier versión posterior.

Se distribuye con la esperanza de que sea útil, pero SIN NINGUNA GARANTÍA; ni siquiera la garantía implícita de COMERCIABILIDAD o IDONEIDAD PARA UN PROPÓSITO PARTICULAR. Consulta la [LICENCIA](LICENSE) para más detalles. Solo el texto en inglés de la licencia es vinculante.

Las bibliotecas de terceros mantienen sus propias licencias (NAudio, CommunityToolkit.Mvvm y Microsoft.Extensions son MIT). VB-CABLE es un producto independiente de VB-Audio y no está incluido.
