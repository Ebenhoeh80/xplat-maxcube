<p align="center"><a href="README.md">English</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a></p>

<p align="center">
  <img src="assets/branding/png/banner.png" alt="Bannière xplat-maxcube : un cadran de thermostat avec une flamme" width="1280">
</p>

<h1 align="center">xplat-maxcube</h1>

<p align="center">
  <a href="https://github.com/Ebenhoeh80/xplat-maxcube/releases"><img src="https://img.shields.io/github/v/release/Ebenhoeh80/xplat-maxcube" alt="Latest release"></a>
  <a href="https://github.com/Ebenhoeh80/xplat-maxcube/actions/workflows/ci.yml"><img src="https://github.com/Ebenhoeh80/xplat-maxcube/actions/workflows/ci.yml/badge.svg" alt="CI status"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License: MIT"></a>
</p>

<p align="center"><strong>Pilotez votre chauffage eQ-3 MAX! depuis votre propre ordinateur Windows ou Linux, via votre réseau domestique, sans compte cloud.</strong></p>

---

## Qu'est-ce que c'est ?

**xplat-maxcube** est une application de bureau gratuite pour Windows et Linux. Elle se connecte directement à votre **eQ-3 MAX! Cube** (la passerelle LAN de votre système de chauffage MAX!) sur votre réseau domestique. Elle remplace l'ancienne MAX! Local Application et ne nécessite ni Java, ni navigateur web, ni compte cloud, ni droits d'administrateur.

Elle s'adresse aux personnes disposant chez elles d'un système de chauffage MAX! qui souhaitent consulter et modifier les températures des pièces et les programmes depuis leur ordinateur.

> **Statut :** Publication communautaire pour Windows et Linux. L'application n'est pas officielle et n'est pas affiliée à eQ-3. Les archives et exécutables Windows ne sont actuellement pas signés ; voir [la politique de signature du code](#code-signing-policy).

> **Périmètre :** Application de bureau locale pour le réseau domestique. Aucun accès cloud ou distant, aucune mise à jour du micrologiciel, aucune programmation des thermostats muraux ni prise en charge d'autres plateformes. Les cas non pris en charge et les fonctions partiellement vérifiées sont indiqués ci-dessous.

## Que peut faire l'application ?

- 🌡️ **Pièces en un coup d'œil :** température cible et mesurée, position de la vanne, état des fenêtres et état des appareils
- 🔥 **Modifier températures et modes :** Auto, Permanent ou Temporary, avec ECO ou COMFORT. Chaque modification demande votre confirmation.
- 🗓️ **Programmes hebdomadaires :** jusqu'à 13 points de commutation par jour, édités sur une barre graphique journalière
- 🏠 **Administration :** pièces, appareils, boost, détartrage, vannes, fuseau horaire, NTP et réglages réseau
- Recherche votre Cube uniquement lorsque vous cliquez sur **Rechercher le Cube**
- Journal d'application facultatif, désactivé par défaut ; export uniquement sur clic
- Interface en allemand, anglais, français, italien, néerlandais, polonais et espagnol (choix dans Paramètres → Langue)

## Démarrage rapide

### Windows

1. Téléchargez le ZIP `win-x64` depuis la [dernière version](https://github.com/Ebenhoeh80/xplat-maxcube/releases/latest).
2. Décompressez-le dans le dossier de votre choix.
3. Lancez `MaxCube.UI.Desktop.exe`.
4. Cliquez sur **Rechercher le Cube** ou, si vous vous êtes déjà connecté, sur **Connecter**.

Si Windows bloque l'application, lisez [Smart App Control](#smart-app-control).

### Linux

1. Installez une fois les bibliothèques système (voir [Prérequis](#prérequis)).
2. Téléchargez le ZIP `linux-x64`, décompressez-le et rendez le programme exécutable : `chmod +x MaxCube.UI.Desktop`
3. Lancez-le avec `./MaxCube.UI.Desktop`. Pour vérifier au préalable les bibliothèques manquantes, exécutez `./MaxCube.UI.Desktop --check-linux-deps`.

### Depuis les sources

Nécessite le [SDK .NET 10](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/Ebenhoeh80/xplat-maxcube.git
cd xplat-maxcube
.\start.cmd
```

Sous Linux, lancez plutôt `bash start.sh`.

### Vérifier votre téléchargement

- Comparez la somme de contrôle SHA-256 avec `SHA256SUMS.txt` de la même version :

  ```powershell
  Get-FileHash .\xplat-maxcube-<version>-win-x64.zip -Algorithm SHA256
  ```

- Vous pouvez éventuellement vérifier l'attestation de provenance de la compilation avec la [GitHub CLI](https://cli.github.com/) :

  ```bash
  gh attestation verify xplat-maxcube-<version>-win-x64.zip --repo Ebenhoeh80/xplat-maxcube
  ```

## Prérequis

- Un **eQ-3 MAX! Cube** (passerelle LAN) sur le même réseau que votre ordinateur. L'application utilise le port TCP `62910` pour le pilotage et le port UDP `23272` pour **Rechercher le Cube**.
- **Un seul client à la fois.** Le Cube n'accepte qu'une connexion. Fermez l'application MAX! sur smartphone avant de vous connecter, sinon la connexion échoue.
- Windows 10 ou plus récent, ou Linux avec X11 ou Wayland.
- Uniquement pour Linux : installez ces bibliothèques système, qui ne sont pas incluses dans le ZIP :

  ```bash
  sudo apt-get update && sudo apt-get install -y libfontconfig1 libx11-6 libxcursor1 libxext6 libxfixes3 libxi6 libxrandr2 libice6 libsm6 libgl1 libvulkan1 xdg-utils
  ```

  `xdg-utils` n'est nécessaire que pour ouvrir des liens. Sans lui, l'application affiche le lien dans la barre d'état.
- La compilation depuis les sources nécessite le SDK .NET 10. Les ZIP de version sont autonomes et n'ont besoin de rien d'autre.

## Sécurité et confidentialité

- **Local uniquement.** L'application ne communique qu'avec votre Cube sur votre réseau domestique. Pas de cloud, pas de compte, pas de télémétrie et pas de vérification de mise à jour.
- **Pas de surprises.** L'application ne cherche pas sur le réseau au démarrage. La recherche n'a lieu que lorsque vous cliquez sur **Rechercher le Cube**. Les liens ne s'ouvrent qu'après un clic de votre part.
- **Écritures confirmées.** L'application n'envoie des modifications au Cube qu'après une nouvelle lecture et votre confirmation. Les valeurs anciennes ou hors ligne ne peuvent pas être envoyées.
- **Les journaux restent sur votre ordinateur.** Le journal est désactivé par défaut. L'export ZIP n'est créé que lorsque vous cliquez sur exporter ; il remplace les adresses IP, les numéros de série, les adresses radio ainsi que les noms de pièces et d'appareils connus par des espaces réservés. Le caviardage fonctionne par motifs : vérifiez donc le ZIP avant de le partager.
- **Aucun secret stocké.** L'application ne stocke ni mot de passe ni jeton. Ses données se trouvent dans `%LOCALAPPDATA%\MaxCube` sous Windows et dans `~/.local/share/MaxCube` sous Linux.

## Ce que l'application ne fait volontairement pas

- **Pas de cloud ni d'accès à distance.** eQ-3 a annoncé en 2020 l'arrêt du cloud MAX! au 01.07.2023. Le fonctionnement local via le Cube n'est pas affecté. La fermeture et le retrait de l'application officielle des magasins ne sont pas confirmés de manière indépendante.[^1] L'accès à distance, un compte produit, un proxy et les mises à jour automatiques de l'application sont volontairement exclus.
- **Pas de mise à jour du firmware.** La version du firmware du Cube n'est affichée qu'en lecture seule.
- **Aucune modification sans confirmation.** Rien n'est envoyé au Cube sans votre confirmation explicite.
- **Pas de programmation des thermostats muraux.** Leur réglage d'affichage peut être lu et modifié ; leurs programmes ne le peuvent pas.
- **Toutes les fonctions ne sont pas confirmées sur le matériel.** Certains effets sur les appareils radio ne sont vérifiés qu'en partie. Voir [Vérification matérielle](docs/en/HARDWARE-VERIFY.md).

## Smart App Control

Sous Windows 11, Smart App Control (SAC) bloque les programmes inconnus. Contrairement à SmartScreen, il n'offre pas d'option « Exécuter quand même ». Les versions actuelles ne sont **pas encore signées**, si bien que SAC peut bloquer l'application. Ce n'est pas un bogue de l'application.

**Notre conseil :** ne désactivez pas SAC simplement parce que cette application est bloquée. Attendez plutôt une version signée. Les détails, la manière de vérifier l'état de SAC et les sources Microsoft figurent dans [Smart App Control en détail](#smart-app-control-en-détail).

## Smart App Control en détail

**Vérifier SAC :** ouvrez *Sécurité Windows → Contrôle de l'application et du navigateur → Paramètres de Smart App Control*, ou lisez la valeur de registre `HKLM\SYSTEM\CurrentControlSet\Control\CI\Policy`, `VerifiedAndReputablePolicyState` (`0` = désactivé, `1` = activé, `2` = mode évaluation).

**Réactiver SAC :** selon la FAQ de Microsoft, les mises à jour récentes de Windows permettent de désactiver puis de réactiver SAC sans réinstallation, dans *Sécurité Windows → Contrôle de l'application et du navigateur → Paramètres de Smart App Control*. La note de problème connu de Microsoft pour KB5127648 indique qu'après la mise à jour d'octobre 2026, le commutateur peut être grisé sur les appareils où SAC était déjà désactivé. Le correctif figure dans KB5127936 (Windows 11 25H2 et 26H2, mises à jour à partir du 28 octobre 2026) et KB5132061 (24H2, mises à jour à partir du 10 novembre 2026). Installez d'abord la mise à jour actuelle.

**Pourquoi SAC peut rester désactivé :** la FAQ cite les appareils gérés (organisation ou mode développeur), le mode S (le désactiver, puis réinitialiser le PC) et les données de diagnostic facultatives désactivées (réinitialiser ou réinstaller avec les données de diagnostic activées).

Le comportement de Windows change avec les mises à jour ; vérifiez donc l'état actuel auprès des sources : Microsoft Support, *Smart App Control Frequently Asked Questions* (en anglais) ; Microsoft Support, *October 13, 2026—KB5127648 (OS Builds 26300.9711, 26200.9711 and 26100.9711)*, problème connu *You might be unable to turn on Smart App Control* (en anglais).

## Documentation

| Document | Utilité |
| :--- | :--- |
| [CHANGELOG.md](CHANGELOG.md) | Ce qui a changé dans chaque version |
| [Releases](https://github.com/Ebenhoeh80/xplat-maxcube/releases) | Téléchargements et sommes de contrôle |
| [Dépannage](docs/en/TROUBLESHOOTING.md) | Problèmes courants et leur signification |
| [Vérification matérielle](docs/en/HARDWARE-VERIFY.md) | Fonctions testées sur un Cube réel |
| [Sécurité](docs/en/SECURITY.md) | Détails sur la sécurité et la confidentialité |
| [Architecture](docs/en/ARCHITECTURE.md) | Structure de l'application (pour les développeurs) |
| [Développement](docs/en/DEVELOPMENT.md) | Compilation, tests et conventions |
| [Contribuer](CONTRIBUTING.md) | Comment contribuer |

## Politique de signature de code

La signature de code est **prévue, mais pas encore active**. Une demande de signature de code gratuite pour les projets open source, auprès de la SignPath Foundation, est en préparation ; son état est suivi dans [CHANGELOG.md](CHANGELOG.md). Tant qu'aucune version signée n'est publiée, toutes les archives de version et tous les exécutables sont **non signés**. Cette section sera complétée par l'origine de la signature, les rôles dans l'équipe et la politique de confidentialité dès que la signature sera active.

## Licence et contributions

Les idées et les retours sont les bienvenus dans [Discussions → Ideas](https://github.com/Ebenhoeh80/xplat-maxcube/discussions/categories/ideas). Veuillez d'abord lire [CONTRIBUTING.md](CONTRIBUTING.md). N'ajoutez pas de fonctions cloud, d'écriture de firmware ni de commandes d'écriture vers le Cube non confirmées.

L'application est publiée sous [licence MIT](LICENSE). Les artefacts décompilés et extraits de l'eQ-3 MAX! Local Application ne font pas partie de ce dépôt et restent soumis à leurs conditions de licence d'origine.

## Soutien

Je développe et maintiens ce projet pendant mon temps libre et je prends moi-même en charge les frais courants : mon temps, l'électricité, les outils et le matériel informatique.

Le sponsoring est volontaire et n'achète ni support, ni fonctionnalités, ni délais de réponse. Chaque contribution, même modeste, aide. Merci !

- [GitHub Sponsors](https://github.com/sponsors/Ebenhoeh80)
- [PayPal](https://www.paypal.com/pool/9p84qTHCFr?sr=wccr)
- [Buy Me a Coffee](https://buymeacoffee.com/daneben)

**Auteur :** Ebenhoeh80 · **Projet :** <https://github.com/Ebenhoeh80/xplat-maxcube>

[^1]: Communiqué de presse d'eQ-3, 01.07.2020 (Leer) : « Vom smarten Heizen zum smarten Wohnen », <https://www.eq-3.de/presse/detail/vom-smarten-heizen-zum-smarten-wohnen-jetzt-g%C3%BCnstig-von-max-auf-homematic-ip-umsteigen.html>
