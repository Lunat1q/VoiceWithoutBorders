# Microsoft Store listing text

Paste-ready text for Partner Center → *Store listings*, one listing per language, each with the six slides from `publish/store-screenshots/<lang>/` in order (`pwsh tools/screenshots/render.ps1` makes them). The app package already declares these languages (`packaging/AppxManifest.xml`) and carries a one-line description for each (`packaging/Strings/<lang>/Resources.resw`).

The product name stays **Voice Without Borders** in every language.

## English (en-us)

**Short description**

Share your microphone and system sound with another PC on your network.

**Description**

Voice Without Borders shares a microphone and system sound between two Windows PCs on the same network. Plug a headset into one computer and use it on both.

• Send your microphone and/or the sound an output device is playing, and play the other PC's streams on any output device.
• Remote microphone into a virtual cable (such as VB-CABLE), so Teams, Discord or Zoom see it as a real microphone.
• Low latency: 5 ms chunks over UDP, an adjustable jitter buffer and a live latency estimate.
• Every packet encrypted and authenticated with AES-256-GCM using a key only your two PCs share. Nothing leaves your local network.
• Find the other PC with one click, global hotkeys, push to talk, noise gate, per-stream volume and a small overlay showing what is flowing.
• Starts with Windows and reconnects by itself after sleep or a lost link.
• Available in English, Arabic, Chinese (Simplified), French, Russian and Spanish.

Free and open source (GPL-3.0).

**Product features**

- Share a microphone and system sound between two PCs on your network
- Use the other PC's microphone in Teams, Discord or Zoom
- Encrypted, LAN only: no accounts, servers or cloud
- Global hotkeys, push to talk and an always-on-top overlay

**What's new in this version**

Now in six languages: English, Arabic, Chinese (Simplified), French, Russian and Spanish. The app follows the Windows display language; pick another under General > Language. Stop no longer gets cut off when a long update-check result appears.

## العربية (ar)

**الوصف المختصر**

شارك الميكروفون وصوت النظام مع كمبيوتر آخر على شبكتك.

**الوصف**

يشارك Voice Without Borders الميكروفون وصوت النظام بين جهازي كمبيوتر يعملان بنظام Windows على الشبكة نفسها. صِل سماعة رأس بكمبيوتر واحد واستخدمها على الجهازين.

• أرسل الميكروفون و/أو الصوت الذي يُشغّله جهاز إخراج، وشغّل تدفقات الكمبيوتر الآخر على أي جهاز إخراج.
• الميكروفون البعيد إلى كابل افتراضي (مثل VB-CABLE)، فتراه تطبيقات Teams وDiscord وZoom ميكروفونًا حقيقيًا.
• زمن انتقال منخفض: مقاطع 5 مللي ثانية عبر UDP، ومخزن ارتعاش قابل للضبط، وتقدير مباشر لزمن الانتقال.
• كل حزمة مشفرة وموثقة بـ AES-256-GCM بمفتاح لا يعرفه إلا جهازاك. لا يغادر شيء شبكتك المحلية.
• ابحث عن الكمبيوتر الآخر بنقرة واحدة، واختصارات عامة، واضغط للتحدث، وبوابة ضوضاء، ومستوى صوت لكل تدفق، ونافذة عائمة صغيرة تعرض ما يتدفق.
• يبدأ مع Windows ويعيد الاتصال تلقائيًا بعد السكون أو انقطاع الاتصال.
• متوفر بالإنجليزية والعربية والصينية (المبسطة) والفرنسية والروسية والإسبانية.

مجاني ومفتوح المصدر (GPL-3.0).

**ميزات المنتج**

- شارك الميكروفون وصوت النظام بين جهازي كمبيوتر على شبكتك
- استخدم ميكروفون الكمبيوتر الآخر في Teams أو Discord أو Zoom
- مشفّر وعلى الشبكة المحلية فقط: بلا حسابات أو خوادم أو سحابة
- اختصارات عامة، واضغط للتحدث، ونافذة عائمة تبقى في المقدمة

**الجديد في هذا الإصدار**

أصبح التطبيق متوفرًا بست لغات: الإنجليزية والعربية والصينية (المبسطة) والفرنسية والروسية والإسبانية. يتبع لغة عرض Windows، ويمكنك اختيار لغة أخرى من عام > اللغة.

## 中文（简体）(zh-hans)

**简短说明**

与网络中的另一台电脑共享麦克风和系统声音。

**说明**

Voice Without Borders 在同一网络中的两台 Windows 电脑之间共享麦克风和系统声音。把耳机插在一台电脑上，两台都能用。

• 发送你的麦克风和/或某个输出设备正在播放的声音，并在任意输出设备上播放另一台电脑的音频流。
• 远程麦克风送入虚拟音频线（如 VB-CABLE），Teams、Discord 或 Zoom 会把它当作真实麦克风。
• 低延迟：通过 UDP 发送 5 毫秒数据块，可调抖动缓冲，实时显示延迟估计。
• 每个数据包都使用只有你的两台电脑知道的密钥进行 AES-256-GCM 加密和认证。所有数据都不离开你的局域网。
• 一键查找另一台电脑，全局快捷键、按键通话、噪声门、每个流单独调音量，以及显示传输状态的小悬浮窗。
• 随 Windows 启动，睡眠或连接中断后自动重新连接。
• 支持英语、阿拉伯语、中文（简体）、法语、俄语和西班牙语。

免费开源（GPL-3.0）。

**产品功能**

- 在网络中的两台电脑之间共享麦克风和系统声音
- 在 Teams、Discord 或 Zoom 中使用另一台电脑的麦克风
- 加密传输，仅限局域网：无需账户、服务器或云
- 全局快捷键、按键通话和始终置顶的悬浮窗

**此版本的新增功能**

现已支持六种语言：英语、阿拉伯语、中文（简体）、法语、俄语和西班牙语。应用跟随 Windows 显示语言，也可在“常规 > 语言”中选择其他语言。

## Français (fr)

**Description courte**

Partagez votre micro et le son système avec un autre PC de votre réseau.

**Description**

Voice Without Borders partage un micro et le son système entre deux PC Windows du même réseau. Branchez un casque sur un ordinateur et utilisez-le sur les deux.

• Envoyez votre micro et/ou le son joué par un périphérique de sortie, et écoutez les flux de l'autre PC sur n'importe quelle sortie.
• Le micro distant passe par un câble virtuel (comme VB-CABLE) : Teams, Discord ou Zoom le voient comme un vrai micro.
• Faible latence : blocs de 5 ms en UDP, tampon de gigue réglable et estimation de la latence en direct.
• Chaque paquet est chiffré et authentifié en AES-256-GCM avec une clé que seuls vos deux PC partagent. Rien ne sort de votre réseau local.
• Recherche de l'autre PC en un clic, raccourcis globaux, appuyer pour parler, porte de bruit, volume par flux et une petite incrustation qui montre ce qui passe.
• Démarre avec Windows et se reconnecte seul après une mise en veille ou une coupure.
• Disponible en anglais, arabe, chinois (simplifié), français, russe et espagnol.

Gratuit et open source (GPL-3.0).

**Fonctionnalités**

- Partagez un micro et le son système entre deux PC de votre réseau
- Utilisez le micro de l'autre PC dans Teams, Discord ou Zoom
- Chiffré, réseau local uniquement : ni compte, ni serveur, ni cloud
- Raccourcis globaux, appuyer pour parler et incrustation toujours visible

**Nouveautés de cette version**

Désormais disponible en six langues : anglais, arabe, chinois (simplifié), français, russe et espagnol. L'application suit la langue d'affichage de Windows ; choisissez-en une autre dans Général > Langue.

## Русский (ru)

**Краткое описание**

Передавайте микрофон и системный звук на другой ПК в вашей сети.

**Описание**

Voice Without Borders передаёт микрофон и системный звук между двумя ПК с Windows в одной сети. Подключите гарнитуру к одному компьютеру и пользуйтесь ей на обоих.

• Отправляйте микрофон и/или звук, который играет устройство вывода, и слушайте потоки другого ПК на любом устройстве вывода.
• Удалённый микрофон идёт в виртуальный кабель (например, VB-CABLE), и Teams, Discord или Zoom видят его как настоящий микрофон.
• Низкая задержка: фрагменты по 5 мс по UDP, настраиваемый буфер джиттера и оценка задержки в реальном времени.
• Каждый пакет шифруется и проверяется AES-256-GCM ключом, который знают только ваши два ПК. Ничто не покидает локальную сеть.
• Поиск другого ПК в один щелчок, глобальные горячие клавиши, режим рации, шумовой гейт, громкость для каждого потока и маленький оверлей, показывающий, что передаётся.
• Запускается вместе с Windows и сам переподключается после сна или обрыва связи.
• Доступно на английском, арабском, китайском (упрощённом), французском, русском и испанском.

Бесплатно и с открытым исходным кодом (GPL-3.0).

**Возможности**

- Передача микрофона и системного звука между двумя ПК в вашей сети
- Микрофон другого ПК в Teams, Discord или Zoom
- Шифрование, только локальная сеть: без аккаунтов, серверов и облака
- Глобальные горячие клавиши, режим рации и оверлей поверх всех окон

**Что нового в этой версии**

Теперь на шести языках: английском, арабском, китайском (упрощённом), французском, русском и испанском. Приложение следует языку интерфейса Windows; другой язык можно выбрать в разделе «Общие > Язык».

## Español (es)

**Descripción breve**

Comparte tu micrófono y el sonido del sistema con otro PC de tu red.

**Descripción**

Voice Without Borders comparte un micrófono y el sonido del sistema entre dos PC con Windows de la misma red. Conecta unos auriculares a un equipo y úsalos en los dos.

• Envía tu micrófono y/o el sonido que reproduce un dispositivo de salida, y reproduce los flujos del otro PC en cualquier salida.
• El micrófono remoto pasa a un cable virtual (como VB-CABLE), así Teams, Discord o Zoom lo ven como un micrófono real.
• Baja latencia: fragmentos de 5 ms por UDP, búfer de fluctuación ajustable y estimación de latencia en directo.
• Cada paquete se cifra y autentica con AES-256-GCM usando una clave que solo comparten tus dos PC. Nada sale de tu red local.
• Busca el otro PC con un clic, atajos globales, pulsar para hablar, puerta de ruido, volumen por flujo y una pequeña superposición que muestra lo que circula.
• Se inicia con Windows y se vuelve a conectar solo tras la suspensión o una caída de la conexión.
• Disponible en inglés, árabe, chino (simplificado), francés, ruso y español.

Gratis y de código abierto (GPL-3.0).

**Características**

- Comparte un micrófono y el sonido del sistema entre dos PC de tu red
- Usa el micrófono del otro PC en Teams, Discord o Zoom
- Cifrado y solo en red local: sin cuentas, servidores ni nube
- Atajos globales, pulsar para hablar y una superposición siempre visible

**Novedades de esta versión**

Ya disponible en seis idiomas: inglés, árabe, chino (simplificado), francés, ruso y español. La aplicación sigue el idioma de Windows; elige otro en General > Idioma.
