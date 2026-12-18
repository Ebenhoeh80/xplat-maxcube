<p align="center"><a href="README.md">English</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a></p>

<p align="center">
  <img src="assets/branding/png/banner.png" alt="Banner de xplat-maxcube: un dial de termostato con una llama" width="1280">
</p>

<h1 align="center">xplat-maxcube</h1>

<p align="center">
  <a href="https://github.com/Ebenhoeh80/xplat-maxcube/releases"><img src="https://img.shields.io/github/v/release/Ebenhoeh80/xplat-maxcube" alt="Latest release"></a>
  <a href="https://github.com/Ebenhoeh80/xplat-maxcube/actions/workflows/ci.yml"><img src="https://github.com/Ebenhoeh80/xplat-maxcube/actions/workflows/ci.yml/badge.svg" alt="CI status"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License: MIT"></a>
</p>

<p align="center"><strong>Controle su calefacción eQ-3 MAX! desde su propio ordenador con Windows o Linux, a través de su red doméstica, sin cuenta en la nube.</strong></p>

---

## ¿Qué es?

**xplat-maxcube** es una aplicación de escritorio gratuita para Windows y Linux. Se conecta directamente a su **eQ-3 MAX! Cube** (la pasarela LAN de su sistema de calefacción MAX!) en su red doméstica. Sustituye a la antigua MAX! Local Application y no necesita Java, ni navegador web, ni cuenta en la nube, ni derechos de administrador.

Está pensada para personas con un sistema de calefacción MAX! en casa que quieren ver y cambiar las temperaturas de las habitaciones y los programas desde su ordenador.

> **Estado:** Versión pública mantenida por la comunidad para Windows y Linux. La aplicación no es oficial y no está afiliada a eQ-3. Los archivos y ejecutables de Windows no están firmados actualmente; consulte [la política de firma de código](#code-signing-policy).

> **Alcance:** Aplicación de escritorio local para la red doméstica. No ofrece acceso a la nube ni remoto, actualizaciones de firmware, programación de termostatos de pared ni compatibilidad con otras plataformas. Los casos no compatibles y las funciones parcialmente verificadas se indican a continuación.

## ¿Qué puede hacer?

- 🌡️ **Habitaciones de un vistazo:** temperatura objetivo y medida, posición de la válvula, estado de las ventanas y estado de los dispositivos
- 🔥 **Cambiar temperaturas y modos:** Auto, Permanent o Temporary, con ECO o COMFORT. Cada cambio pide su confirmación.
- 🗓️ **Programas semanales:** hasta 13 puntos de cambio por día, editados en una barra gráfica diaria
- 🏠 **Administración:** habitaciones, dispositivos, boost, descalcificación, válvulas, zona horaria, NTP y ajustes de red
- Busca su Cube solo cuando hace clic en **Find Cube**
- Registro de la aplicación opcional, desactivado por defecto; la exportación solo al hacer clic
- Interfaz en alemán, inglés, francés, italiano, neerlandés, polaco y español. El idioma se elige en Ajustes → Idioma; los botones, los mensajes de error y las indicaciones están traducidos.

## Inicio rápido

### Windows

1. Descargue el ZIP `win-x64` de la [versión más reciente](https://github.com/Ebenhoeh80/xplat-maxcube/releases/latest).
2. Descomprímalo en la carpeta que quiera.
3. Ejecute `MaxCube.UI.Desktop.exe`.
4. Haga clic en **Find Cube** o, si ya se ha conectado antes, en **Connect**.

Si Windows bloquea la aplicación, lea [Smart App Control](#smart-app-control).

### Linux

1. Instale una vez las bibliotecas del sistema (véase [Requisitos](#requisitos)).
2. Descargue el ZIP `linux-x64`, descomprímalo y haga ejecutable el programa: `chmod +x MaxCube.UI.Desktop`
3. Inícielo con `./MaxCube.UI.Desktop`. Para comprobar antes las bibliotecas que falten, ejecute `./MaxCube.UI.Desktop --check-linux-deps`.

### Desde el código fuente

Requiere el [SDK de .NET 10](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/Ebenhoeh80/xplat-maxcube.git
cd xplat-maxcube
.\start.cmd
```

En Linux, ejecute `bash start.sh` en su lugar.

### Verificar la descarga

- Compare la suma de comprobación SHA-256 con `SHA256SUMS.txt` de la misma versión:

  ```powershell
  Get-FileHash .\xplat-maxcube-<version>-win-x64.zip -Algorithm SHA256
  ```

- Opcionalmente, puede verificar la atestación de procedencia de la compilación con la [GitHub CLI](https://cli.github.com/):

  ```bash
  gh attestation verify xplat-maxcube-<version>-win-x64.zip --repo Ebenhoeh80/xplat-maxcube
  ```

## Requisitos

- Un **eQ-3 MAX! Cube** (pasarela LAN) en la misma red que su ordenador. La aplicación usa el puerto TCP `62910` para el control y el puerto UDP `23272` para **Find Cube**.
- **Solo un cliente a la vez.** El Cube acepta una conexión. Cierre la aplicación MAX! del smartphone antes de conectarse; de lo contrario, la conexión fallará.
- Windows 10 o posterior, o Linux con X11 o Wayland.
- Solo en Linux: instale estas bibliotecas del sistema, que no están incluidas en el ZIP:

  ```bash
  sudo apt-get update && sudo apt-get install -y libfontconfig1 libx11-6 libxcursor1 libxext6 libxfixes3 libxi6 libxrandr2 libice6 libsm6 libgl1 libvulkan1 xdg-utils
  ```

  `xdg-utils` solo es necesario para abrir enlaces. Sin él, la aplicación muestra el enlace en la barra de estado.
- Para compilar desde el código fuente se necesita el SDK de .NET 10. Los ZIP de publicación son autónomos y no necesitan nada más.

## Seguridad y privacidad

- **Solo local.** La aplicación se comunica únicamente con su Cube en su red doméstica. Sin nube, sin cuenta, sin telemetría y sin comprobación de actualizaciones.
- **Sin sorpresas.** La aplicación no busca en la red al arrancar. La búsqueda solo se ejecuta cuando hace clic en **Find Cube**. Los enlaces solo se abren tras un clic.
- **Escrituras confirmadas.** La aplicación envía los cambios al Cube solo después de una lectura nueva y de su confirmación. No se pueden enviar valores antiguos ni valores sin conexión.
- **Los registros se quedan en su ordenador.** El registro está desactivado por defecto. La exportación ZIP solo se crea al hacer clic en exportar, y sustituye las direcciones IP, los números de serie, las direcciones de radio y los nombres conocidos de habitaciones y dispositivos por marcadores de posición. La ocultación funciona con patrones, así que revise el ZIP antes de compartirlo.
- **Sin secretos almacenados.** La aplicación no guarda contraseñas ni tokens. Sus datos están en `%LOCALAPPDATA%\MaxCube` en Windows y en `~/.local/share/MaxCube` en Linux.

## Lo que la aplicación no hace deliberadamente

- **Sin nube ni acceso remoto.** eQ-3 anunció en 2020 que la nube de MAX! se descontinuaría el 01.07.2023. El funcionamiento local a través del Cube no se ve afectado. El cierre y la retirada de la aplicación oficial de las tiendas no están confirmados de forma independiente.[^1] El acceso remoto, una cuenta de producto, un proxy y las actualizaciones automáticas de la aplicación quedan deliberadamente fuera del alcance.
- **Sin actualizaciones de firmware.** La versión de firmware del Cube se muestra solo en modo lectura.
- **Sin cambios sin confirmación.** No se envía nada al Cube sin su confirmación explícita.
- **Sin programación de termostatos de pared.** Su ajuste de pantalla se puede leer y cambiar; sus programas no.
- **No todas las funciones están confirmadas en el hardware.** Algunos efectos sobre los dispositivos de radio solo están verificados en parte. Véase [Verificación en hardware](docs/en/HARDWARE-VERIFY.md).

## Smart App Control

En Windows 11, Smart App Control (SAC) bloquea los programas desconocidos. A diferencia de SmartScreen, no ofrece la opción «Ejecutar de todos modos». Las versiones actuales **todavía no están firmadas digitalmente**, así que SAC puede bloquear la aplicación. No es un error de la aplicación.

**Nuestro consejo:** no desactive SAC solo porque esta aplicación esté bloqueada. Espere mejor a una versión firmada. Los detalles, cómo comprobar el estado de SAC y las fuentes de Microsoft están en [Smart App Control en detalle](#smart-app-control-en-detalle).

## Smart App Control en detalle

**Comprobar SAC:** abra *Seguridad de Windows → Control de aplicaciones y navegador → Configuración de Control inteligente de aplicaciones*, o lea el valor del registro `HKLM\SYSTEM\CurrentControlSet\Control\CI\Policy`, `VerifiedAndReputablePolicyState` (`0` = desactivado, `1` = activado, `2` = modo de evaluación).

**Volver a activar SAC:** según la FAQ de Microsoft, las actualizaciones recientes de Windows permiten desactivar y volver a activar SAC sin reinstalar, en *Seguridad de Windows → Control de aplicaciones y navegador → Configuración de Control inteligente de aplicaciones*. La nota de problema conocido de Microsoft para KB5127648 indica que, tras la actualización de octubre de 2026, el interruptor puede aparecer atenuado en dispositivos donde SAC ya estaba desactivado. La solución está en KB5127936 (Windows 11 25H2 y 26H2, actualizaciones desde el 28 de octubre de 2026) y KB5132061 (24H2, actualizaciones desde el 10 de noviembre de 2026). Instale primero la actualización actual.

**Por qué SAC puede seguir desactivado:** la FAQ menciona los dispositivos administrados (organización o modo de desarrollador), el modo S (desactivarlo y luego restablecer el PC) y los datos de diagnóstico opcionales desactivados (restablecer o reinstalar con los datos de diagnóstico activados).

El comportamiento de Windows cambia con las actualizaciones, así que compruebe el estado actual en las fuentes: Microsoft Support, *Smart App Control Frequently Asked Questions* (en inglés); Microsoft Support, *October 13, 2026—KB5127648 (OS Builds 26300.9711, 26200.9711 and 26100.9711)*, problema conocido *You might be unable to turn on Smart App Control* (en inglés).

## Documentación

| Documento | Para qué sirve |
| :--- | :--- |
| [CHANGELOG.md](CHANGELOG.md) | Qué ha cambiado en cada versión |
| [Releases](https://github.com/Ebenhoeh80/xplat-maxcube/releases) | Descargas y sumas de comprobación |
| [Solución de problemas](docs/en/TROUBLESHOOTING.md) | Problemas habituales y qué significan |
| [Verificación en hardware](docs/en/HARDWARE-VERIFY.md) | Qué funciones se probaron con un Cube real |
| [Seguridad](docs/en/SECURITY.md) | Detalles de seguridad y privacidad |
| [Arquitectura](docs/en/ARCHITECTURE.md) | Cómo está construida la aplicación (para desarrolladores) |
| [Desarrollo](docs/en/DEVELOPMENT.md) | Compilación, pruebas y convenciones |
| [Contribuir](CONTRIBUTING.md) | Cómo contribuir |

## Política de firma de código

La firma de código está **planificada, pero todavía no activa**. Una solicitud de firma de código gratuita para proyectos de código abierto a través de la SignPath Foundation está en preparación; su estado se registra en [CHANGELOG.md](CHANGELOG.md). Hasta que se publique una versión firmada, todos los archivos de publicación y los ejecutables están **sin firmar**. Esta sección se completará con el origen de la firma, los roles del equipo y la política de privacidad cuando la firma esté activa.

## Licencia y contribuciones

Las ideas y los comentarios son bienvenidos en [Discussions → Ideas](https://github.com/Ebenhoeh80/xplat-maxcube/discussions/categories/ideas). Lea antes [CONTRIBUTING.md](CONTRIBUTING.md). No añada funciones de nube, escritura de firmware ni comandos de escritura al Cube no confirmados.

La aplicación se publica bajo la [licencia MIT](LICENSE). Los artefactos descompilados y extraídos de la eQ-3 MAX! Local Application no forman parte de este repositorio y siguen sujetos a sus condiciones de licencia originales.

## Apoyo

Desarrollo y mantengo este proyecto en mi tiempo libre y pago yo mismo los gastos corrientes: mi tiempo, la electricidad, las herramientas y el equipo informático.

El patrocinio es voluntario y no da derecho a soporte, funciones ni tiempos de respuesta. Cada aportación, por pequeña que sea, ayuda. ¡Gracias!

- [GitHub Sponsors](https://github.com/sponsors/Ebenhoeh80)
- [PayPal](https://www.paypal.com/pool/9p84qTHCFr?sr=wccr)
- [Buy Me a Coffee](https://buymeacoffee.com/daneben)

**Autor:** Ebenhoeh80 · **Proyecto:** <https://github.com/Ebenhoeh80/xplat-maxcube>

[^1]: Comunicado de prensa de eQ-3, 01.07.2020 (Leer): «Vom smarten Heizen zum smarten Wohnen», <https://www.eq-3.de/presse/detail/vom-smarten-heizen-zum-smarten-wohnen-jetzt-g%C3%BCnstig-von-max-auf-homematic-ip-umsteigen.html>
