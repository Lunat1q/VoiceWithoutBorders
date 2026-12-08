# <img src="VoiceWithoutBorders/Assets/app.png" width="48" align="top" alt=""> Voice Without Borders

[English](README.md) · [العربية](README.ar.md) · [中文](README.zh-Hans.md) · **Français** · [Русский](README.ru.md) · [Español](README.es.md)

Partagez un micro et le son système entre deux PC Windows du même réseau. Comme *Mouse Without Borders*, mais pour l'audio : branchez un casque sur un ordinateur et utilisez-le pour les deux.

Chaque ordinateur peut **envoyer** son micro et/ou ce qu'il lit, et **lire** ce que l'autre envoie sur n'importe quel périphérique de sortie.

L'application parle les six langues de l'ONU : anglais, arabe, chinois (simplifié), français, russe et espagnol. Elle suit la langue d'affichage de Windows ; choisissez-en une autre dans l'onglet *Général* (appliquée au prochain démarrage).

**Si mes applications vous plaisent, un café me ferait plaisir : [Buy me a coffee](https://ko-fi.com/lunatiq)**

**[Guide d'installation](docs/install.md)** · **[FAQ et dépannage](docs/faq.md)** · **[Confidentialité](docs/privacy.md)** (en anglais)

<img src="docs/screenshots/stream-tab.png" width="420" alt="Onglet Diffusion : connecté, envoi, aller-retour de 3 ms"> <img src="docs/screenshots/overlay.png" alt="Overlay montrant les flux micro et son">

## Configuration type : un casque, deux ordinateurs

Le casque est branché sur le **PC de bureau**. Vous voulez aussi parler et écouter sur le **portable**.

| | PC de bureau (casque ici) | Portable |
|---|---|---|
| Mon micro | Micro du casque | Désactivé |
| Son joué sur | Désactivé | Haut-parleurs (le périphérique où jouent les applications) |
| Son micro devient | Désactivé | **CABLE Output** (micro virtuel) |
| Lire son audio sur | Casque | Désactivé |

Sur le portable, les applications (Teams, Discord, Zoom…) utilisent alors **CABLE Output** comme micro : il transporte le micro du casque du PC de bureau. Dans les paramètres son de Windows, faites de **CABLE Output** le périphérique d'enregistrement *par défaut* et *de communication par défaut*, pour que les applications qui utilisent simplement « par défaut » le prennent aussi.

Le micro du portable n'est pas mélangé : Windows ne combine jamais les micros, et chaque application enregistre depuis une seule entrée. Seul le micro du casque arrive dans l'appel, même si vous êtes juste à côté du portable.

### Pourquoi un câble virtuel ?

Une application ne peut pas injecter du son dans un micro : seuls les pilotes peuvent créer des micros sous Windows. Un câble audio virtuel gratuit comme [VB-CABLE](https://vb-audio.com/Cable/) ajoute une paire de périphériques : tout ce qui est joué dans **CABLE Input** ressort du micro **CABLE Output**.

*Son micro devient* ne liste que ces micros virtuels, sous le nom que voient les applications. L'application joue le micro reçu dans le côté lecture correspondant à votre place, pour qu'un vrai micro ou des haut-parleurs ne puissent pas être choisis par erreur.

VB-CABLE n'est pas inclus (sa licence n'autorise pas la redistribution) ; installez-le depuis le lien ci-dessus ou depuis l'application.

Il en va de même pour un ordinateur sans carte son (un serveur, une VM) : il n'a rien sur quoi lire tant qu'un câble virtuel n'est pas installé. L'application affiche un avertissement quand elle ne trouve aucun périphérique de lecture.

### Évitez les boucles de retour

- N'envoyez pas le son d'un périphérique sur lequel vous lisez aussi le son reçu : il serait renvoyé aussitôt.
- Ne lisez pas le micro reçu sur vos haut-parleurs pendant que vous envoyez leur son.

## Pour commencer

1. Téléchargez `VoiceWithoutBorders-Setup-<version>.exe` depuis les [Releases](https://github.com/Lunat1q/VoiceWithoutBorders/releases/latest) sur les deux PC et lancez-le. Il s'installe pour votre compte uniquement (sans droits administrateur, dans `%LOCALAPPDATA%\Programs`) et propose les nouvelles versions dans l'application : **Mettre à jour** la ferme, installe et la rouvre (en diffusant à nouveau si elle diffusait). Aucune installation de .NET n'est nécessaire (Windows 11 64 bits, ou Windows 10 version 2004 ou ultérieure). Elle n'est pas signée, donc SmartScreen peut avertir la première fois : **Informations complémentaires → Exécuter quand même**.
   Vous préférez ne rien installer ? `VoiceWithoutBorders-<version>-win-x64.zip` contient le même exe unique. Il reçoit aussi la proposition de mise à jour, qui installe la version normale.
   Ou installez-la depuis le [Microsoft Store](https://apps.microsoft.com/detail/9N2SNBSMG43V) : signée par le Store, donc sans avertissement SmartScreen, et le Store la tient à jour.
2. Lancez Voice Without Borders sur les deux PC.
3. Sur chaque PC, saisissez le nom ou l'adresse IP de l'**autre** ordinateur et le même **port UDP** (par défaut `15300`). Le premier PC génère une **clé partagée** aléatoire : saisissez la même clé sur l'autre PC (ou appuyez sur **Nouvelle** pour en créer une). Avec l'application ouverte des deux côtés, même port et même clé, **Rechercher** à côté du nom de l'ordinateur cherche l'autre PC sur votre réseau et remplit son adresse IP.
4. Choisissez les périphériques, puis appuyez sur **Démarrer** des deux côtés.
5. Autorisez l'application dans le pare-feu Windows quand il le demande. L'invite n'autorise par défaut que les réseaux **privés** : si Windows considère votre réseau comme *Public* (Paramètres → Réseau et Internet → votre connexion → Type de profil réseau), passez-le en *Privé*, sinon le son entrant est bloqué.

L'onglet *Diffusion* affiche l'adresse à laquelle le nom a été résolu et l'état de la liaison :

- **● Connecté** (vert) : l'application de l'autre ordinateur répond. Les deux applications échangent un petit signal chaque seconde, donc cela fonctionne avant tout son.
- **● En attente** (orange) : rien reçu pour l'instant. Lancez l'application sur l'autre ordinateur avec le même port et la même clé, et vérifiez le pare-feu.
- **● Autre clé** (rouge) : des paquets arrivent mais sont rejetés ; les clés partagées (ou les versions de l'application) diffèrent.
- **Envoi / Réception** s'allument quand du son a vraiment circulé dans la dernière seconde.
- **Latence :** l'aller-retour réseau (mesuré avec les signaux) et, pour chaque flux lu ici, le délai estimé entre la capture sur l'autre ordinateur et les haut-parleurs de celui-ci : tampon de capture + moitié de l'aller-retour + tampon de gigue + carte son. Vert sous 150 ms, orange jusqu'à 300 ms, rouge au-delà. Un avertissement apparaît quand du son doit être sauté pour rattraper le retard, ce qui signifie généralement un Wi-Fi chargé : augmentez la *latence max.* ou utilisez un câble.

Si l'adresse est mauvaise (un nom d'ordinateur résolu vers un VPN ou une carte virtuelle), saisissez l'adresse IP au lieu du nom.

La **latence max.** plafonne le tampon de gigue (200 ms par défaut). Plus bas, c'est plus réactif ; augmentez-la si le son craque en Wi-Fi.

**Démarrage** (onglet Connexion) : *Démarrer avec Windows* lance l'application dans la zone de notification à l'ouverture de session ; *Puis se connecter automatiquement* démarre aussi la diffusion avec les réglages enregistrés, en réessayant pendant environ une minute le temps que le réseau soit prêt.

## Pendant la diffusion

La fenêtre a sept onglets : **Diffusion** (état, Démarrer/Arrêter, commandes en direct), **Connexion** (autre ordinateur, clé partagée, latence), **Périphériques** (quoi envoyer, où lire), **Audio** (volume, porte de bruit), **Raccourcis**, **Overlay** et **Général** (langue, notifications).

- **Volume** (onglet Audio, fonctionne pendant la diffusion) : le volume auquel le micro et le son de l'autre ordinateur sont lus ici, de 0 à 200 %. Au-delà de 100 %, un micro faible est amplifié.
- **Porte de bruit** (onglet Audio) : envoie du silence tant que votre micro reste sous le seuil, pour que le clavier, le ventilateur et le bruit de la pièce n'arrivent pas sur l'autre ordinateur. Montez le seuil jusqu'à ce que le bruit de fond ne fasse plus bouger les barres du micro dans l'overlay.

- **Zone de notification :** réduire la fenêtre la cache dans la zone de notification. Double-cliquez sur l'icône pour la faire revenir ; clic droit pour Démarrer/Arrêter, les options ci-dessous et Quitter. Relancer l'application fait apparaître celle qui tourne au lieu d'une deuxième copie. Pendant la diffusion, une pastille sur l'icône indique la liaison (vert connecté, orange en attente, rouge clé différente), et une notification s'affiche quand la liaison s'établit, se coupe ou revient alors que vous n'utilisez pas la fenêtre.
- **Veille et mise en veille prolongée :** quand l'autre ordinateur répond à nouveau après un silence (ou que celui-ci se réveille), la diffusion rouvre ses périphériques et recherche à nouveau l'autre ordinateur, pour que le son reprenne sans Arrêter/Démarrer.
- **Périphériques débranchés :** quand un périphérique utilisé s'arrête (un casque débranché, un périphérique désactivé), la diffusion ferme tout et essaie de le rouvrir pendant environ une minute ; rebrancher le périphérique fait donc reprendre le son. Ensuite, appuyez sur Démarrer.
- **Overlay :** une petite pastille montre chaque flux actif (↑ envoyé, ↓ reçu) avec des barres qui suivent le niveau du son. Les clics la traversent et elle ne prend jamais le focus. Cochez *Déverrouiller pour le déplacer* pour la faire glisser où vous voulez (elle reste visible tant qu'elle est déverrouillée) ; décochez pour la fixer. *Réinitialiser la position* la remet en haut au centre. L'onglet *Overlay* règle aussi son apparence : indicateurs en ligne ou en colonne, taille (75–200 %), opacité du fond (0 % ne laisse que les icônes et les barres) et *Masquer en l'absence de son*, qui la fait disparaître après 5 secondes sans son et revenir au son, à un changement de sourdine ou à une perte de connexion.
- **Raccourcis** (fonctionnent depuis n'importe quelle application) : par défaut **Ctrl+Alt+M** active/désactive le flux du micro et **Ctrl+Alt+S** celui du son ; *Démarrer/arrêter la diffusion* n'a pas de raccourci par défaut. Modifiez-les dans l'onglet *Raccourcis* : cliquez sur une case, appuyez sur la nouvelle combinaison, Retour arrière la supprime. L'onglet indique quand une combinaison est déjà prise par une autre application. Un flux désactivé n'est ni envoyé ni lu sur cet ordinateur ; l'overlay l'affiche barré.
- **Appuyer pour parler** (onglet Raccourcis, sans raccourci par défaut) : une fois défini, votre micro n'est envoyé que tant que vous maintenez le raccourci, et l'overlay l'affiche coupé le reste du temps. Le micro de l'autre ordinateur continue d'être lu. Une touche de fonction comme F13 fonctionne seule ; les lettres demandent Ctrl, Alt ou Win.

## Fonctionnement

- Le son est capturé avec WASAPI (capture en boucle pour le son système) et converti par Windows en PCM stéréo 16 bits à 48 kHz.
- Des morceaux de 5 ms sont envoyés en UDP. Les paquets perdus sont sautés plutôt que retransmis.
- Chaque côté envoie aussi un signal chiffré chaque seconde. En plus de montrer que la liaison fonctionne, envoyer en premier fait accepter par le pare-feu Windows les paquets de l'autre ordinateur comme des réponses, pour que le son n'attende pas que l'autre côté parle d'abord.
- Le récepteur met en tampon jusqu'à la *latence max.* et lit sur le périphérique choisi. Quand la dérive d'horloge remplit le tampon, il saute en avant.
- La bande passante est d'environ 1,6 Mbit/s par flux actif (non compressé).

## Sécurité

- Chaque paquet est chiffré et authentifié avec **AES-256-GCM**. La clé est dérivée de la clé partagée avec PBKDF2-SHA256 (210 000 itérations).
- Les paquets dont l'authentification échoue, les doublons, les paquets en retard et les copies renvoyées de vos propres paquets sont ignorés.
- La clé partagée est stockée chiffrée avec DPAPI de Windows sous votre compte (`%AppData%\VoiceWithoutBorders\settings.json`).
- Il n'y a pas de négociation. Seuls les paquets créés avec la clé partagée sont lus.
- *Rechercher* diffuse une requête sur le port configuré ; seul un ordinateur ayant la même clé peut la lire, et seule une telle requête reçoit une réponse (son nom d'ordinateur). Hors diffusion, l'application garde le port ouvert pour ces requêtes, afin que les autres ordinateurs puissent la trouver.
- Limite connue : quelqu'un sur votre réseau qui enregistre le trafic pourrait vous rejouer le son d'une session *antérieure*. Utilisez une clé solide et n'exposez pas le port à Internet.
- Conçu pour un réseau local de confiance. Ne redirigez pas le port sur votre routeur.

## Compiler depuis les sources

Nécessite le [SDK .NET 10](https://dotnet.microsoft.com/download) sous Windows.

```powershell
dotnet build VoiceWithoutBorders.slnx
dotnet test VoiceWithoutBorders.slnx
dotnet run --project VoiceWithoutBorders
```

## Limites et idées

- Deux ordinateurs seulement.
- Son non compressé. Opus diviserait la bande passante par environ 20.

## Technologies

.NET 10 · WPF (thème Fluent) · [NAudio](https://github.com/naudio/NAudio) · CommunityToolkit.Mvvm · Microsoft.Extensions.Hosting · xUnit, FluentAssertions, Moq

## Licence

Copyright (C) 2026 Lunat1q

Voice Without Borders est un logiciel libre : vous pouvez le redistribuer et/ou le modifier selon les termes de la [Licence publique générale GNU](LICENSE) publiée par la Free Software Foundation, version 3 de la licence ou (à votre choix) toute version ultérieure.

Il est distribué dans l'espoir qu'il sera utile, mais SANS AUCUNE GARANTIE ; sans même la garantie implicite de QUALITÉ MARCHANDE ou d'ADÉQUATION À UN USAGE PARTICULIER. Voir la [LICENCE](LICENSE) pour plus de détails. Seul le texte anglais de la licence fait foi.

Les bibliothèques tierces conservent leurs propres licences (NAudio, CommunityToolkit.Mvvm et Microsoft.Extensions sont sous MIT). VB-CABLE est un produit distinct de VB-Audio et n'est pas inclus.
