# Manuel de l'utilisateur — Meu Editor de Vídeo

Ce manuel explique comment installer, utiliser et configurer Meu Editor de Vídeo. Il est écrit pour les personnes qui n'ont jamais fait de montage vidéo. Les noms des menus et des boutons sont ceux qui apparaissent à l'écran.

Les textes en **gras** sont des noms de menus, de boutons et d'options. Le symbole › sépare les niveaux d'un menu : **Fichier › Exporter…** signifie ouvrir le menu Fichier et choisir Exporter.

## Nouveautés des versions 1.6.0, 1.5.0 et 1.4.1

**Version 1.6.0 (16 décembre 2026) : IA locale pour la couleur, la voix, l'agrandissement et les masques.** L'IA locale s'exécute sur votre ordinateur et n'envoie rien sur internet ; seul le Centre des IA, facultatif, utilise des fournisseurs externes.

- **Couleur avec l'IA :** **Corriger la couleur automatiquement**, palettes de couleurs en un clic et **Faire correspondre la couleur** dans l'onglet **IA locale › Couleur** ; l'amélioration d'image accepte aussi les modèles Real-ESRGAN et APISR.
- **Agrandir la vidéo (4×) :** agrandit l'extrait du clip avec le modèle choisi pour votre ordinateur (carte graphique ou processeur), avec une durée estimée.
- **Voix :** **Améliorer la voix** et **Embellir la voix** en temps réel, scénarios prêts calibrés d'après l'audio du clip, réduction du bruit par IA et séparation de la voix et de la musique. L'audio d'origine reste sur la timeline, sur une piste en sourdine.
- **Masques intelligents :** le **Pinceau intelligent** dessine le masque d'un objet en quelques clics ; **Suivre l'objet** fait suivre l'objet par le masque dans la vidéo (et s'arrête tout seul à une coupe de scène) ; **Utiliser l'objet** applique couleur, flou ou noir et blanc uniquement à l'objet ou uniquement à l'arrière-plan.
- **Supprimer l'objet, couleur de l'objet et calque propre :** avec un masque, **Supprimer l'objet** (MI-GAN) remplit le vide avec l'arrière-plan, **Corriger la couleur de l'objet** corrige uniquement sa couleur et **Objet sur son propre calque** l'emmène sur une piste au-dessus. Le suivi gagne **Continuer dans le plan suivant** et une estimation de durée plus précise.
- **Plus d'effets visuels :** onze nouveaux effets en huit familles (Couleur et image, Cinématographiques, Éclairage, Distorsion et glitch, Particules et ambiance, Mouvement et caméra, Composition et Transformation visuelle), avec 59 préréglages prêts dans les galeries de la bibliothèque : **Duotone**, **Isoler la couleur**, **Tilt-shift**, **Flou doux**, **Cinéma**, **Éclairage**, **Signal numérique**, **Ambiance**, **Caméra**, **Composition** et **Style artistique**. Les effets avec tirage aléatoire ont une **Seed**, pour que le résultat soit identique dans le moniteur et à l'exportation.
- **Accessoires sur le visage :** dans **Vidéo › Retoucher**, le nouvel effet **Accessoires sur le visage** fixe au visage des lunettes, des chapeaux, une couronne, des oreilles, une moustache, une barbe, un nez de clown et un masque (15 modèles 2D, dessinés pour le programme). L’accessoire suit le visage dans la vidéo, image par image.
- **Zoom dans l'enregistrement d'écran :** pendant l'enregistrement, un appui sur **Ctrl+Alt** zoome l'écran de 25 %, double la taille du curseur et fait suivre la souris par l'image ; un nouvel appui revient à la normale. La fenêtre d'enregistrement affiche les raccourcis clavier avant le début (sous Windows).
- **Trois nouveaux fournisseurs d'IA distante :** **Alibaba** (Wan 3.0, Wan 2.7 et Wan 2.6, avec un gestionnaire de régions), **BytePlus** (Seedance 2.5, 2.0 et 1.0) et **Vidu** (Vidu Q3 Pro, Q3 Turbo et Q3 Pro Fast). Voir le **Centre des IA distantes et dans le cloud**.
- **Supprimer l'objet, plus rapide et plus sûr :** le modèle MI-GAN (environ 27 Mo) remplit l'arrière-plan sur la carte graphique, en environ 0,04 s par image, et le programme prévient quand le suivi du masque se termine avant la fin du clip. L'**Assistant virtuel** s'ouvre aussi dans le Centre d'IA.
- L'**Assistant virtuel** répond désormais aussi sur les IA : fournisseurs, modèles, prix et comparaisons du Centre d'IA, et IA locales.
- Un trait bleu sépare les sections des onglets Propriétés, et les tâches longues affichent un avis d'avancement en haut du panneau.
- **Images et audio avec BytePlus et Vidu :** en plus de la vidéo, ces deux fournisseurs génèrent désormais des images et de l'audio depuis le Centre des IA.
- **Un Centre des IA mieux rangé :** masquez des listes les modèles que vous n'utilisez pas, continuez à suivre une tâche quand le fournisseur refuse l'annulation et voyez les unités de facturation écrites en toutes lettres dans le simulateur et le comparateur.
- **L'éditeur se souvient d'où vous en étiez :** le panneau Propriétés, la disposition, le zoom et les textes des formulaires d'IA restent tels quels quand vous revenez du Centre des IA.

**Version 1.5.0 (7 décembre 2026) : IA distantes et dans le cloud.** La grande nouveauté est le **Centre des IA distantes et dans le cloud**, qui connecte l'éditeur à des fournisseurs externes d'intelligence artificielle (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen et Kie.ai) pour générer des images, des vidéos et des voix et rédiger des textes, avec votre propre clé d'API. Il est désactivé par défaut, et rien ne quitte votre ordinateur sans votre autorisation à chaque envoi. Voir les détails dans **Centre des IA distantes et dans le cloud**, à la section **Intelligence artificielle**.

![Catalogue de modèles, avec les filtres, la liste des modèles et le formulaire du modèle choisi.](imagens/fr/central-catalogo.jpg)

- **Vue d'ensemble, Fournisseurs et Catalogue de modèles :** enregistrez la clé de chaque fournisseur, consultez le solde et filtrez les modèles par fournisseur, type de contenu et ce que fait le modèle.
- **Comparateur de prix et Simulateur de coûts :** estimez le coût avant d'envoyer quoi que ce soit.
- **Consentement à chaque envoi, limites de coût et Historique de consommation :** vous voyez ce qui sera envoyé, vous contrôlez combien vous dépensez et vous suivez la consommation par période et par fournisseur.
- **Tâches et Visualiseur de tests :** suivez la génération, annulez quand le fournisseur le permet, et regardez et écoutez le résultat avant de décider ce que vous en faites.
- **Bibliothèque de résultats :** chaque résultat terminé est téléchargé une seule fois dans le dossier Library, avec une miniature, des filtres et des boutons pour l'insérer dans le projet.
- **IA distante dans l'éditeur :** l'onglet **IA distante** du panneau Propriétés envoie des demandes aux IA distantes à partir du clip sélectionné et de vos médias, et place automatiquement le résultat dans la bibliothèque du projet et dans la timeline.
- **Modèles d'IA locales :** le menu **Outils › Modèles d'IA locales** gère les modèles qui s'exécutent sur votre ordinateur et qui continuent de fonctionner sans internet.

**Version 1.4.1 (4 décembre 2026).**

- Le téléchargement des modèles d'IA réessaie automatiquement après un échec réseau et explique quoi faire lorsque le fichier n'est plus disponible.
- La fenêtre de parole (sous-titres et voix) s'ouvre déjà dans la langue de l'interface et inclut le français et l'allemand.
- Les galeries **Filtres**, **Effets** et **Couleur** affichent des miniatures réalisées avec des images de vidéos réelles, et l'onglet **IA locale** montre le résultat de **Supprimer l'arrière-plan**.
- Six autres langues peuvent être installées depuis le site (italien, indonésien, turc, tagalog, néerlandais et danois), avec le manuel dans la même langue.
- Le programme fonctionne sous Windows 11 et Linux (Debian 12 ou plus récent, Ubuntu 22.04 ou plus récent), avec des paquets pour Debian et Ubuntu, Fedora et Arch Linux.
- Correction de l'erreur à la fermeture de l'éditeur, et textes et traductions révisés dans les six langues.

## Premiers pas

Meu Editor de Vídeo fonctionne sous Windows 11 64 bits et sous Linux 64 bits (Debian 12 ou plus récent, Ubuntu 22.04 ou plus récent). Sous Windows, utilisez l'un des deux fichiers d'installation :

- **MeuEditorDeVideo-…-Setup.exe** : installateur complet. Recommandé pour la plupart des personnes.
- **MeuEditorDeVideo-…-x64.msi** : paquet Windows Installer, pour ceux qui préfèrent l'installation standard de Windows.

Exécutez le fichier, suivez les écrans et, à la fin, ouvrez le programme depuis le menu Démarrer. Rien d'autre n'est à installer séparément.

> Si Windows affiche l'avertissement « Windows a protégé votre ordinateur », cliquez sur « Informations complémentaires » puis sur « Exécuter quand même ». Cet avertissement apparaît pour les programmes sans certificat de signature numérique.

Sous **Linux**, installez le paquet **meu-editor-de-video_…_amd64.deb** avec la commande `sudo apt install ./meu-editor-de-video_…_amd64.deb` ; apt installe aussi les bibliothèques nécessaires. Ouvrez ensuite le programme depuis le menu des applications ou avec la commande `meu-editor-de-video`. Pour la narration de textes, installez aussi le paquet `espeak-ng`.

### Configuration requise

Voici la configuration prévue dans la spécification du produit :

- **Minimum :** Windows 11 64 bits, processeur Intel Core i5 ou AMD Ryzen 5, 16 Go de RAM, carte graphique compatible Direct3D et SSD d'au moins 512 Go.
- **Recommandé :** Windows 11 64 bits, processeur Intel Core i7 ou AMD Ryzen 7, 32 Go de RAM ou plus, carte graphique NVIDIA RTX ou AMD Radeon avec 8 Go de mémoire vidéo ou plus et SSD NVMe de 1 To ou plus.

Une carte graphique dédiée n'est pas obligatoire, mais elle rend l'aperçu, l'exportation et les fonctions d'intelligence artificielle bien plus rapides.

Linux demande la même mémoire et le même stockage, et les fonctions d'intelligence artificielle s'exécutent sur le processeur.

### À l'ouverture du programme

![Fenêtre de bienvenue, affichée la première fois.](imagens/fr/boas-vindas.jpg)

La première fois (ou si une préférence manque ou est vide dans les préférences du programme), la fenêtre **Bienvenue dans Meu Editor de Vídeos** apparaît. Renseignez **Nom complet**, **Langue du système**, **Thème** (Clair, Sombre ou Suivre le système d'exploitation) et **Rechercher les mises à jour chaque mois** (Oui ou Non), puis cliquez sur **Enregistrer les préférences**. Tous les champs sont obligatoires et la fenêtre ne se ferme qu'après l'enregistrement. Si vous choisissez une autre langue, le programme redémarre dans celle-ci. Vous pouvez ensuite modifier ces préférences dans **Outils › Paramètres… › Général**.

Le programme s'ouvre directement sur l'écran de montage, avec un projet nouveau et vide appelé « Sans titre ». S'il existe une copie d'un projet qui n'a pas été fermé correctement, le programme demande si vous voulez la récupérer (voir la section Enregistrement, enregistrement automatique et récupération).

Les cinq derniers projets ouverts apparaissent dans le menu **Fichier**, entre des séparateurs. Cliquez sur l'un d'eux pour l'ouvrir. Si le fichier a été déplacé ou supprimé, le programme vous prévient et le retire de la liste.

### Créer un projet

![Fenêtre Nouveau projet, avec le modèle, le nom, le dossier et les réglages vidéo.](imagens/fr/criar.jpg)

1. Choisissez **Fichier › Nouveau projet…**.
2. Saisissez un nom dans « Nom du projet ».
3. Choisissez le dossier où le projet sera enregistré dans « Dossier du projet » (utilisez **Parcourir…** si vous le souhaitez).
4. Choisissez un « Modèle de projet ». Les modèles définissent déjà la résolution, le format et la fréquence d'images conseillés. Il existe des modèles pour la vidéo horizontale (Full HD, 4K et cinéma), verticale et carrée, et des modèles pour des plateformes comme YouTube, Instagram, TikTok, WhatsApp et Facebook.
5. Si vous préférez, réglez manuellement la résolution, le format, la fréquence d'images (FPS) et le profil de couleur.
6. Dans « Stockage des médias », choisissez une option :
   - **Lier les médias (les fichiers restent où ils sont)** : le projet n'enregistre que le chemin des fichiers. C'est le plus léger, mais les fichiers doivent rester au même endroit.
   - **Intégrer les médias au projet (.med autonome)** : les médias sont copiés dans le projet. Utilisez cette option pour emporter le projet sur un autre ordinateur.
7. Cliquez sur **Créer le projet**.

### Ouvrir un projet existant

![Menu Fichier, avec Ouvrir… et la liste des projets récents.](imagens/fr/abrir-existente.jpg)

Il y a trois façons :

- Choisissez **Fichier › Ouvrir…** et sélectionnez le fichier .med.
- Cliquez sur l'un des projets récents du menu **Fichier**.
- Double-cliquez sur le fichier .med dans l'Explorateur de fichiers. Le programme ouvre le projet automatiquement.

## L'écran de montage

Après la création ou l'ouverture d'un projet, l'écran de montage apparaît. Il est divisé en zones :

![Fenêtre de montage : bibliothèque, moniteur, panneau Propriétés et timeline.](imagens/fr/edicao.jpg)

- **Barre supérieure** (en haut de la fenêtre) : à gauche, les menus **Fichier**, **Édition**, **Affichage**, **Projet**, **Outils** et **Aide** et les boutons **Enregistrer**, **Annuler** et **Rétablir** ; au centre, le nom du projet ; à droite, **Thème**, **File de rendu**, **Exporter** et les boutons pour réduire, agrandir et fermer la fenêtre. Faites glisser la barre pour déplacer la fenêtre et double-cliquez dessus pour l'agrandir ou la restaurer.
- **Bibliothèque de médias** (à gauche) : en haut se trouvent les onglets Bibliothèque de médias, Vidéos, Images, Audios, Éléments graphiques, Textes, Transitions, Effets et Couleur. Survolez un onglet pour voir son nom complet. Les médias importés apparaissent en grille, avec miniature et durée.
- **Aperçu** (au centre, en haut) : montre le résultat de la vidéo. En haut se trouvent la résolution de l'aperçu, le bouton Proxy et le bouton **Agrandir le moniteur**, qui fait couvrir la bibliothèque et la timeline par l'aperçu (le panneau Propriétés reste visible ; cliquez de nouveau pour restaurer) ; en bas, la barre de position (faites-la glisser pour aller à n'importe quel point), les boutons lecture, pause et image par image, le volume, la capture d'image (enregistre l'image actuelle en PNG ou JPEG, à la résolution du projet ; aussi dans **Fichier › Exporter l'image actuelle…**) et le plein écran.
- **Propriétés** (à droite) : montre les informations et les réglages de l'élément sélectionné. Elles sont réparties en onglets : **Projet** (résolution, fréquence d'images, durée, nombre de médias et de clips, fichier), **Média**, **Vidéo**, **Texte**, **Composition**, **IA locale**, **IA distante**, **Audio**, **Effets**, **Couleur** et **Historique**. Dans le coin inférieur droit, les raccourcis **Manuel d'utilisation** et **Assistant virtuel** ouvrent l'aide en un clic.
- **Timeline** (en bas) : là où vous montez la vidéo. Chaque ligne horizontale est une piste. Une barre d'outils se trouve juste au-dessus.

> Quand le nom du projet porte la marque « ● non enregistré », il y a des modifications qui n'ont pas encore été enregistrées. Utilisez **Fichier › Enregistrer** ou Ctrl+S.

### Réduire et rouvrir le panneau Propriétés

![Panneau Propriétés réduit : seulement la bande d'icônes des onglets, à droite.](imagens/fr/painel-recolhido.jpg)

Le panneau Propriétés, à droite, peut rester réduit : à sa place apparaît une bande étroite avec seulement les icônes des onglets (Projet, Média, Vidéo, Texte, Composition, IA locale, IA distante, Audio, Effets, Couleur, Historique) et, en bas, les raccourcis **Manuel d'utilisation** et **Assistant virtuel**. Le programme s'ouvre ainsi, et avec le panneau réduit l'aperçu et la timeline gagnent de la place.

- **Réduire :** panneau ouvert, cliquez sur le bouton **»** en haut à droite. (En mode de disposition **Vidéo**, le panneau ne se réduit pas.)
- **Rouvrir :** cliquez sur le bouton **«** en haut de la bande ; le panneau revient avec sa largeur précédente.
- **Ouvrir directement sur un onglet :** cliquez sur l'icône de l'onglet voulu (par exemple **Couleur**) et le panneau s'ouvre dessus. **Manuel d'utilisation** et **Assistant virtuel** ouvrent l'aide sans déployer le panneau.

### Menus

![Menu Outils ouvert dans la barre de menus de l'éditeur.](imagens/fr/menus.jpg)

- **Fichier** : nouveau projet, **nouveau à partir d'un modèle**, ouvrir, importer des médias, importer une séquence d'images, enregistrer, enregistrer sous, créer une sauvegarde, exporter, file de rendu, exporter l'image actuelle (PNG ou JPEG) et les cinq projets récents.
- **Édition** : annuler et rétablir ; tout sélectionner ; scinder ; **joindre les coupes** (annule une scission : cliquez sur la règle au-dessus du point de coupe ; disponible seulement quand les deux côtés sont la suite du même média, sans réglages différents) ; couper, copier, coller à la tête de lecture et dupliquer ; supprimer, supprimer et combler l'espace (seulement sur la piste du clip) et **supprimer et joindre** (comble l'espace sur toutes les pistes, en gardant la synchronisation ; les pistes verrouillées ne bougent pas et l'opération est refusée si un clip d'une autre piste occupe une partie du passage supprimé).
- **Affichage** :
  - **Mode de disposition** : **Par défaut** ; **Timeline** (la timeline occupe toute la largeur) ; **Vidéo** (le moniteur occupe la moitié droite, sur toute la hauteur).
  - **Qualité de lecture** : Automatique, Complète, 1/2 ou 1/4.
  - **Niveau de zoom de la vidéo** : Ajuster (tient dans le moniteur) ou de 10 % à 400 % ; au-delà de la taille du moniteur, des barres de défilement apparaissent.
  - **Lecture/Pause**, **Arrêter** (revient au point où la lecture a commencé) et **Intervalle de lecture en boucle** (répète la sélection de la timeline ou, sans sélection, le projet entier).
  - **Règle** : règles en pixels de la vidéo en haut et à gauche de l'image.
- **Projet** : intégrer les médias au projet, **recadrage automatique**, **enregistrer comme modèle**, **calque de réglage**, **clip composé**, **écran partagé**, **multicaméra** et localiser les médias manquants (voir [Calques de réglage, clips composés, écran partagé et multicaméra](#calques-de-réglage-clips-composés-écran-partagé-et-multicaméra)).
  - **Enregistrer comme modèle…** garde une copie du projet enregistré dans vos modèles. **Fichier › Nouveau à partir d'un modèle…** choisit un modèle (le vôtre ou celui d'un pack), demande où enregistrer le nouveau projet et ouvre la copie ; le modèle reste intact.
  - **Recadrage automatique…** change le format du projet (9:16 pour Reels, TikTok et Shorts ; 1:1 ; 4:5 ; 16:9) et repositionne chaque clip vidéo et image pour couvrir le nouveau cadre. Dans **Suivre**, choisissez **Visage**, **Corps entier** ou **Centre du cadre**. Pour suivre la personne, le programme utilise le modèle de suppression d'arrière-plan et crée des images clés de position, que vous pouvez ajuster ensuite dans l'onglet Vidéo. Les textes restent tels quels. La progression apparaît dans l'onglet **IA locale**, et tout s'annule avec un seul Ctrl+Z.
- **Outils** : mélangeur audio, éditeur de sous-titres, importer et exporter des sous-titres, **synthèse vocale**, **analyser les médias**, **enregistrer l'écran, la webcam et le micro**, **packs de contenu**, modèles d'IA et paramètres.
  - **Enregistrer l'écran, la webcam et le micro…** enregistre le bureau, une webcam dans un coin de l'écran et le son d'un microphone, le tout en même temps, dans un fichier MP4. Avec plus d'un moniteur, choisissez dans **Écran à enregistrer** quel écran enregistrer (ou tous). Ensuite, dans **Que filmer**, choisissez **Écran entier** ou **Une seule fenêtre** ; dans ce cas, choisissez dans **Fenêtre à filmer** l'une des fenêtres ouvertes sur l'écran choisi (les fenêtres réduites n'apparaissent pas ; gardez-la ouverte et visible pendant l'enregistrement). La webcam occupe un dixième de la largeur de l'écran enregistré. Quand vous cliquez sur **Enregistrer**, le programme est réduit et un compte à rebours 5, 4, 3, 2, 1 apparaît au centre de l'écran avant le début de l'enregistrement. Pour arrêter, appuyez sur **F10** (fonctionne avec n'importe quel programme au premier plan) ; le programme réapparaît. L'enregistrement va dans le dossier **Enregistrements** (à côté du projet ou dans Vidéos › Meu Editor de Vídeo), entre dans la bibliothèque (catégorie Enregistrements) et, si l'option est cochée, dans la timeline à la tête de lecture. Sans l'écran, seule la webcam est enregistrée. Sous Linux avec Wayland, l'écran ne peut pas être enregistré et F10 ne fonctionne qu'avec le programme au premier plan. **Zoom pendant l'enregistrement (Windows) :** pendant l'enregistrement, appuyez une fois sur **Ctrl+Alt** (les deux touches ensemble, sans autre touche) pour zoomer l'écran de 25 % : le curseur double de taille, reste au centre de l'image agrandie et l'image suit la souris. Un nouvel appui revient à la normale. Le zoom est enregistré dans le fichier. Les touches s'affichent dans la fenêtre avant l'enregistrement et peuvent être modifiées dans **Paramètres › Raccourcis**.
  - **Packs de contenu…** installe, exporte et supprime des packs d'autocollants, de titres et de modèles de projet (fichiers .medpack). Un pack est un ZIP avec les dossiers `figurinhas` (PNG, GIF, WebP, JPEG ou SVG), `titulos` (.medtitle) et `modelos` (.med) et, en option, un `pacote.json` avec le nom (par exemple `{"nome": "Fête d'été"}`). Les éléments que vous enregistrez vous-même vont dans le pack **Mes éléments** ; utilisez **Exporter…** pour le partager.
  - **Synthèse vocale…** transforme un texte en narration avec les voix installées sur l'ordinateur, sans internet. Saisissez le texte, choisissez la **Voix** et la **Vitesse** et cliquez sur **Générer et insérer** : l'audio va dans la bibliothèque (catégorie Narration) et est placé à la tête de lecture, sur la première piste audio libre ou sur une nouvelle piste appelée Narration. Pour avoir plus de voix, installez-les dans **Paramètres Windows › Heure et langue › Voix**. Sur Linux, la narration utilise espeak-ng (installez le paquet `espeak-ng`).
  - **Analyser les médias** étiquette tous les médias de la bibliothèque : type, orientation (horizontale, verticale, carrée), résolution (HD, Full HD, 4K), durée (court, long) et son. Avec les modèles installés, aussi **parole** ou **sans parole**, le nombre de **scènes** et **personne** ou **sans personnes**. Les étiquettes apparaissent au survol du média et la zone **Rechercher…** de la bibliothèque cherche aussi dedans.
- **Aide** : **Manuel de l'utilisateur** (F1), **Assistant virtuel** (Maj+F1), **Raccourcis clavier…**, **Informations système…**, **Ouvrir le dossier des journaux**, **Licences tierces**, **À propos de Meu Editor de Vídeo**, **Support technique** (ouvre la page d'assistance dans le navigateur, dans la langue du programme), **Rechercher des mises à jour** (demande par internet si la version publiée est identique à celle installée et, selon qu'elle est identique ou différente, affiche « Vous avez la version la plus récente ! » ou la fenêtre **Nouvelle version disponible**, avec la version, les langues, les systèmes pris en charge, l'auteur et les liens de téléchargement sur le Microsoft Store et sur le site AplicativosIA.Online ; un clic sur **Fermer cette fenêtre** enregistre la date de la vérification). Dans **À propos de Meu Editor de Vídeo**, l'icône LinkedIn ouvre le profil de l'auteur dans le navigateur. Elle contient aussi les liens **Visitez notre site web** (le site du programme, dans la langue de l'interface) et **Visitez le GitHub de Meu Editor de Vídeo** (le code source).

Le **Manuel de l'utilisateur** ouvre ce manuel dans le programme, sans internet. La liste de gauche mène à chaque sujet et Ctrl+F recherche un mot. La fenêtre peut rester ouverte pendant le montage.

**Raccourcis clavier…** affiche les raccourcis utilisés, y compris ceux que vous avez modifiés. **Informations système…** affiche la version, Windows, le processeur, la mémoire, la carte graphique, les modèles d'IA et les dossiers du programme ; le bouton **Copier** met le tout dans le presse-papiers, utile pour demander de l'aide.

## Importer des médias

Importer, c'est apporter au projet les fichiers que vous allez utiliser, comme des vidéos, des photos, de la musique et des enregistrements. Les fichiers originaux ne sont pas modifiés.

### Formats pris en charge

![Médiathèque avec la résolution et la fréquence d'images de chaque fichier.](imagens/fr/formatos.jpg)

- **Vidéo** : MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG et MPEG, M2TS, MTS, TS, 3GP, OGV, MXF et VOB.
- **Audio** : MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 et AMR.
- **Image** : JPG et JPEG, PNG, BMP, TIF et TIFF, WebP, TGA, JFIF et SVG.
- **GIF animé** : GIF.
- **Séquence d'images** : une série de photos numérotées, comme photo_0001.png, photo_0002.png, etc.

Les fichiers d'autres formats sont refusés, avec le message « Format de fichier non pris en charge. ».

### Comment importer

![Éditeur avec la médiathèque et le bouton Importer des médias.](imagens/fr/importar.jpg)

1. Cliquez sur **Importer des médias** dans le panneau de la bibliothèque, ou utilisez **Fichier › Importer des médias…** (raccourci Ctrl+I).
2. Choisissez un ou plusieurs fichiers et confirmez.
3. Suivez la progression. Le message « Importation 3 sur 10 » indique combien de fichiers ont été lus.

Vous pouvez aussi faire glisser des fichiers ou des dossiers depuis l'Explorateur de fichiers et les déposer sur la bibliothèque de médias. Quand le fichier est au-dessus de la bonne zone, l'indication « Déposez pour importer » apparaît.

Pour une séquence d'images, utilisez **Fichier › Importer une séquence d'images…**. Le programme reconnaît la numérotation automatiquement.

Chaque média importé reçoit une miniature. Quand vous sélectionnez un média, l'onglet **Média** des propriétés affiche la durée, la résolution, la fréquence d'images et d'autres données du fichier.

### Organiser la bibliothèque

![Menu contextuel d'un média de la bibliothèque.](imagens/fr/organizar.jpg)

- Utilisez la zone **Rechercher…** pour trouver un média par son nom, sa catégorie ou les étiquettes créées dans **Outils › Analyser les médias** (par exemple « parole », « personne » ou « verticale »).
- Faites un clic droit sur un média pour **Renommer…**, **Définir la catégorie…**, **Retirer la catégorie**, **Ajouter à la timeline** ou **Retirer du projet**.
- Retirer un média du projet ne supprime pas le fichier de l'ordinateur.

### Médias manquants

![Avertissement de médias introuvables, avec les boutons Localiser… et Chercher dans un dossier…](imagens/fr/ausente.jpg)

Si un fichier a été déplacé, renommé ou supprimé, le projet affiche l'avertissement « Certains médias du projet sont introuvables » à l'ouverture. L'avertissement apparaît aussi dans la barre d'état sous la forme « Médias manquants », avec le nombre de médias concernés. Pour résoudre le problème :

1. Cliquez sur **Localiser…** pour indiquer le fichier, ou sur **Rechercher dans un dossier…** pour que le programme cherche dans les dossiers et sous-dossiers que vous choisissez.
2. Si vous ne voulez pas les localiser maintenant, cliquez sur **Continuer sans les médias**. Les passages restent marqués comme manquants et pourront être localisés plus tard.

Vous pouvez ouvrir cette fenêtre à tout moment dans **Projet › Localiser les médias manquants…**. Dans un projet téléchargé depuis Internet, le logiciel ne recherche pas les médias ni les LUT situés sur un autre ordinateur du réseau, car le simple fait de contacter cet ordinateur lui enverrait vos informations de connexion Windows : ces médias apparaissent comme manquants et ces LUT sont désactivées. Si vous faites confiance à l'origine du projet, localisez les médias dans cette fenêtre et réactivez les LUT dans le panneau **Propriétés**.

Pour éviter ce problème en emportant le projet sur un autre ordinateur, utilisez **Projet › Intégrer les médias au projet…**. Les médias sont copiés dans le fichier du projet.

### Proxies (versions légères pour le montage)

Un proxy est une copie légère d'une grosse vidéo, en 540p, utilisée seulement pour rendre l'aperçu plus fluide. L'exportation utilise toujours le fichier original.

- Pour créer un proxy, faites un clic droit sur la vidéo dans la bibliothèque et choisissez **Générer un proxy de montage (540p)**.
- Pour supprimer un proxy, choisissez **Supprimer le proxy**.
- Dans le moniteur, l'option **Utiliser les proxies dans l'aperçu** active ou désactive leur utilisation.
- Dans **Outils › Paramètres…**, vous pouvez demander la génération automatique des proxies pour les vidéos au-delà de 1080p.

## Monter dans la timeline

La timeline est l'endroit où la vidéo est montée de gauche à droite. La **tête de lecture** (une ligne verticale) indique l'instant visible dans l'aperçu. Les morceaux de médias placés sur les pistes s'appellent des clips.

### Placer des médias dans la timeline

![Clips vidéo, audio et texte placés sur les pistes de la timeline.](imagens/fr/colocar.jpg)

- Faites glisser un média de la bibliothèque vers une piste.
- Ou sélectionnez le média dans la bibliothèque et cliquez sur **Ajouter à la timeline** dans la barre d'outils. Les images et l'audio sont insérés à la position du curseur : l'image va sur une piste Image libre, sinon sur une piste vidéo vide ; l'audio va sur une piste audio libre à cet endroit. Si aucune ne convient, le programme crée une nouvelle piste.

### Déplacer, rogner et scinder

![Menu contextuel d'un clip, avec Couper, Vitesse… et Supprimer et combler l'espace.](imagens/fr/mover.jpg)

- **Déplacer** : faites glisser le clip à un autre endroit de la piste ou sur une autre piste du même type.
- **Rogner le début ou la fin** : faites glisser le bord du clip pour raccourcir ou allonger le passage utilisé.
- **Scinder** : placez la tête de lecture au point voulu et cliquez sur **Scinder** dans la barre d'outils, ou appuyez sur S. Le clip est coupé en deux à cet endroit.
- **Joindre les coupes** (menu Édition) : réunit les deux parties d'un clip scindé. Placez la tête de lecture sur le point de coupe ; cela ne fonctionne que si les deux parties sont la suite du même média, sans réglages différents.
- **Supprimer** : sélectionnez le clip et appuyez sur Suppr. Vous pouvez aussi utiliser le bouton **Supprimer la sélection**.
- **Supprimer et combler l'espace** : supprime le clip et ramène les clips suivants pour combler le vide. Utilisez Maj+Suppr.
- **Recadrer et agrandir** : sélectionnez un clip vidéo ou image et cliquez sur le bouton de recadrage dans la barre de boutons de la timeline. Dans la fenêtre qui s'ouvre, faites glisser sur l'image pour marquer la zone qui doit rester dans la vidéo : faites glisser à l'intérieur de la zone pour la déplacer, utilisez les poignées des coins et des bords pour la redimensionner, ou faites glisser en dehors pour en tracer une autre. La barre de temps parcourt le clip pour choisir une image de référence. Dans **Format**, choisissez **Libre**, le format du projet, le format d'origine ou un format fixe (16:9, 9:16, 1:1, 4:3, 3:4, 4:5) ; avec un format fixe, seuls les coins redimensionnent. **Taille** indique la zone en pixels de la vidéo. Quand vous cliquez sur **Appliquer**, la zone marquée est agrandie pour remplir l'image, centrée ; si son format diffère de celui du projet, des bandes restent. La rotation et les images clés de position et d'échelle du clip sont supprimées, et la taille du projet ne change pas. **Réinitialiser** revient à l'image entière. Ctrl+Z annule.
- **Ajouter un texte simple** : le bouton **T** de la barre de boutons de la timeline crée un texte simple à la position du curseur et ouvre l'onglet **Texte** des propriétés pour le saisir et le mettre en forme.
- **Outils de dessin** : le bouton des formes ouvre un menu avec **Rectangle**, **Flèche**, **Ellipse**, **Triangle**, **Ligne** et **Polygone**. La forme choisie est placée à la position du curseur, pour 5 secondes, sur une piste graphique libre, et l'onglet **Vidéo** des propriétés s'ouvre pour régler la taille, la couleur et le contour.
- **Copier, couper, coller et dupliquer** : utilisez Ctrl+C, Ctrl+X, Ctrl+V et Ctrl+D. Au collage, le clip va à la position de la tête de lecture.

### Aimant et montage en cascade

![Barre d'outils de la timeline, avec le magnétisme activé.](imagens/fr/ima.jpg)

- **Aimant d'alignement** (touche N) : activé, le clip « colle » aux bords des autres clips et à la tête de lecture, ce qui facilite l'assemblage sans laisser d'espaces. Le bouton se trouve dans la barre d'outils.
- **Montage en cascade (ripple)** : activé, déplacer ou rogner un clip pousse les clips suivants, sans laisser de trous.

### Pistes

![Bouton Ajouter une piste ouvert, avec les types de piste.](imagens/fr/trilhas.jpg)

Les pistes sont les lignes horizontales de la timeline. Pour ajouter une piste, cliquez sur le bouton **Ajouter une piste** et choisissez le type (toute nouvelle piste, créée par vous ou par le programme, est ajoutée en haut, au-dessus de toutes les autres) :

- **Piste vidéo**
- **Piste audio**
- **Piste d'image**
- **Piste de texte**
- **Piste de sous-titres**
- **Piste d'effets**

Chaque piste a trois boutons dans son en-tête, à gauche :

- **Masquer** : cache la piste dans l'aperçu.
- **Muet** : coupe le son de la piste audio.
- **Verrouiller** : empêche les modifications de la piste, pour ne pas toucher à ce qui est terminé.

Faites un clic droit sur le nom de la piste pour **Renommer la piste…** ou **Supprimer la piste**. Pour changer l'ordre des pistes, faites glisser le nom d'une piste vers le haut ou vers le bas (ou utilisez **Monter la piste** et **Descendre la piste** dans le même menu). La piste du haut apparaît devant.

### Grouper et lier

- **Grouper** (Ctrl+G) : réunit plusieurs clips pour qu'ils se déplacent ensemble. Utilisez **Dissocier** (Ctrl+Maj+G) pour les séparer.
- **Lier l'audio et la vidéo** : fait suivre la vidéo par son audio. Utilisez **Délier l'audio et la vidéo** pour les séparer.

### Vitesse du clip

Faites un clic droit sur le clip et choisissez **Vitesse…** pour l'accélérer ou le ralentir. Dans l'onglet **Vidéo** des propriétés, la liste des vitesses va de 0,25× (ralenti) à 8× (accéléré).

### Activer et désactiver des clips

![Clip désactivé sur la timeline, estompé et marqué du symbole ⊘.](imagens/fr/ativar.jpg)

Faites un clic droit sur le clip et choisissez **Activer/désactiver le clip**. Un clip désactivé reste dans la timeline (estompé et marqué du symbole ⊘), mais il n'est ni vu ni entendu à la lecture et à l'exportation.

### Calques de réglage, clips composés, écran partagé et multicaméra

![Menu Projet, avec calque de réglage, clip composé, écran partagé et multicaméra.](imagens/fr/camadas.jpg)

- **Calque de réglage** (**Projet › Ajouter un calque de réglage**) : crée à la tête de lecture un clip de 5 secondes sur une piste d'effets. Les effets et la correction colorimétrique placés dessus s'appliquent à **toutes les pistes en dessous**, pendant la durée du clip. Sélectionnez le calque et ajoutez des effets dans les onglets **Effets** et **Couleur**. L'opacité du calque dose l'effet et les masques limitent la zone. Étirez ou déplacez le calque comme n'importe quel clip.
- **Clip composé** (**Projet › Créer un clip composé…** ou menu contextuel) : réunit les clips sélectionnés (avec leurs audios liés) en un seul clip, qui se déplace, se rogne et reçoit des effets comme un tout. Les pistes et positions d'origine sont conservées à l'intérieur. **Défaire le clip composé** remet les clips dans la timeline, sur de nouvelles pistes, avec seulement le passage que montrait le clip composé. Le son du clip composé suit la vitesse, la courbe de vitesse (Time Warp) et l'inversion du clip composé lui-même, comme celui d'un clip ordinaire.
- **Écran partagé** (**Projet › Écran partagé**) : sélectionnez de 2 à 4 clips vidéo ou image, chacun sur une piste différente, et choisissez une disposition : **2 côte à côte**, **2 superposés**, **3 colonnes**, **3 bandes**, **1 grand et 2 petits** ou **4 en grille**. Chaque clip (dans l'ordre des pistes, de haut en bas) est agrandi pour couvrir sa partie du cadre et rogné au-delà. Ajustez ensuite la position et le recadrage dans l'onglet Vidéo.
- **Multicaméra** (**Projet › Multicaméra**) : placez chaque caméra sur une piste vidéo, synchronisées (par exemple avec **Synchroniser par l'audio**). Pendant la lecture ou à l'arrêt, choisissez **Caméra 1** à **Caméra 4** (Alt+1 à Alt+4, avec le focus sur la timeline) pour afficher cette caméra **à partir de la tête de lecture** : le programme coupe toutes les caméras à la tête de lecture et désactive les autres. La caméra 1 est la piste vidéo la plus haute avec un clip à la tête de lecture. L'audio ne change pas.

### Couleur du clip

Pour repérer les clips visuellement, sélectionnez un ou plusieurs clips, faites un clic droit et choisissez **Couleur du clip**. La couleur est enregistrée dans le projet et peut être annulée avec Ctrl+Z. Choisissez **Automatique (selon le type)** pour revenir à la couleur par défaut (vidéo, image, audio ou texte).

Les projets avec des couleurs de clip utilisent le format 1.3. Les versions antérieures du programme ouvrent ces projets avec un avertissement et ignorent les couleurs.

### Marqueurs

Les marqueurs sont des repères sur la règle temporelle, utiles pour noter des points importants, comme le début d'une prise de parole.

- Placez la tête de lecture et cliquez sur **Ajouter un marqueur** ou appuyez sur M.
- Faites un clic droit sur le marqueur pour **Renommer le marqueur…** ou **Supprimer le marqueur**.

### Zoom de la timeline

Utilisez les boutons de zoom de la barre d'outils, ou les raccourcis :

- Zoom avant : Ctrl + touche plus (ou + du pavé numérique)
- Zoom arrière : Ctrl + touche moins (ou - du pavé numérique)
- Ajuster à la fenêtre : Maj+Z

### Annuler et rétablir

- **Annuler** (Ctrl+Z) et **Rétablir** (Ctrl+Y ou Ctrl+Maj+Z) reculent et avancent dans les dernières actions.
- L'onglet **Historique** des propriétés affiche la liste des actions effectuées. Cliquez sur l'une d'elles pour ramener le projet à ce point.

### Naviguer dans la vidéo

- Espace : lit ou met en pause.
- Flèches gauche et droite : reculent ou avancent d'une image.
- Maj avec les flèches : reculent ou avancent d'une seconde.
- Haut et bas : vont à la coupe précédente et à la suivante.
- Début et Fin : vont au début et à la fin.

## Effets visuels, texte et transitions

Pour appliquer un effet, sélectionnez le clip dans la timeline et utilisez les onglets des propriétés. Vous pouvez aussi utiliser les sections de la bibliothèque, comme **Effets**, **Couleur** et **Transitions** : double-cliquez sur un élément pour l'appliquer à la tête de lecture ou au clip sélectionné, ou utilisez le bouton **Appliquer au clip sélectionné**. Les effets et les transitions s'appliquent aussi aux images, aux stickers et aux textes, et l'onglet **Couleur** règle les couleurs des images et des stickers. Quand vous insérez un clip, le panneau des propriétés s'ouvre tout seul sur le bon onglet : **Texte** pour les textes, **Vidéo** pour les vidéos, images et stickers, et **Audio** pour l'audio.

![Bibliothèque de transitions à côté du moniteur et de la timeline.](imagens/fr/transicoes.jpg)

La section **Effets** de la bibliothèque présente des effets vidéo prêts à l'emploi sous forme de vignettes, classés par catégorie (choisissez la catégorie dans la liste au-dessus des vignettes) : **Tendances**, **Ouvertures**, **Fins**, **Amour**, **Fête**, **Bordure**, **Mise en valeur**, **Distorsion**, **Glitch**, **Scintillement**, **Grunge**, **Loupe**, **Lumière**, **Rétro**, **Tremblement**, **Diapositives**, **Écran partagé**, **Minuteur**, **Viseur** et **Utilitaires** (flou, netteté, vignettage, chroma key et les autres effets de base). Chaque vignette montre l'effet appliqué à une image vidéo réelle ; pour les effets de mouvement, comme le **Tremblement**, la vignette superpose des instants voisins pour suggérer le mouvement. Les effets sont animés selon le temps du clip : les **Ouvertures** révèlent la vidéo au début du clip, les **Fins** la masquent à la fin et le **Minuteur** suit la durée du clip. Une fois appliqué, l'effet apparaît dans l'onglet **Effets** des propriétés, où vous choisissez le style, l'intensité, la vitesse, la couleur et les autres réglages.

La section **Filtres** de la bibliothèque (à côté d'**Effets**) propose des looks prêts à l'emploi qui changent d'un coup la couleur, l'ambiance et le style d'une vidéo ou d'une image, sans régler chaque paramètre. Choisissez la catégorie dans la liste au-dessus des vignettes : **Basique**, **À la une**, **Monochrome**, **Style de vie**, **Cinématique**, **Rétro**, **Printemps**, **Intérieur**, **Nuit** et **Créatifs**. Chaque vignette montre le filtre appliqué à une image vidéo réelle d'une plage. Sélectionnez le clip et double-cliquez sur le filtre (ou utilisez **Appliquer au clip sélectionné**). Un filtre est composé d'effets ordinaires (réglages de couleur, courbes, roues chromatiques, vignettage, grain, lueur douce), qui apparaissent dans l'onglet **Effets** des propriétés, où vous pouvez régler ou supprimer chacun d'eux.

### Onglet Vidéo

![Onglet Vidéo des propriétés du clip, avec la transformation et la 3D.](imagens/fr/aba-video.jpg)

Cet onglet regroupe les réglages de mouvement et de temps du clip :

- **Transformation** : position X et Y, échelle, rotation et opacité. À côté de chaque valeur se trouve un bouton ◇ qui crée une image clé. Vous pouvez aussi le faire directement dans le moniteur : avec le clip sélectionné dans la timeline, faites-le glisser dans la vidéo pour le déplacer, faites glisser la poignée ronde au-dessus du cadre pour le faire pivoter (avec Maj, par pas de 15°) et, sur les images, stickers, vidéos et formes, faites glisser un coin pour changer la taille. Les textes se déplacent et pivotent seulement.
- **Images clés** : une image clé enregistre une valeur à un instant précis. Quand il y a des images clés, le programme change la valeur progressivement entre elles. Utilisez **Image clé précédente** et **Image clé suivante** pour passer de l'une à l'autre, et **Interpolation** pour choisir la courbe : Douce (entrée et sortie), Linéaire, Accélération, Décélération ou Maintien (saut).
- **3D (perspective)** : rotation X, rotation Y et profondeur, pour donner une impression de profondeur au clip. Le bouton **Retournement de carte 3D** fait tourner le clip comme une carte. Ce n'est pas un modèle 3D complet.
- **Animations prêtes** : effets de mouvement prêts à appliquer, comme entrer par la gauche, apparaître avec zoom, Ken Burns (zoom lent), pulser, tourner, se balancer, rebondir et apparaître et disparaître.
- **Recadrage** : coupe les bords de la vidéo à gauche, en haut, à droite et en bas. Les commandes ne font que masquer les bords ; la taille du projet reste la même. Pour que la vidéo prenne vraiment la taille recadrée, cliquez sur **Appliquer le recadrage à la vidéo** : le projet prend la taille de la zone recadrée, en pixels de la vidéo d'origine (un enregistrement 1920×1080 sans 25 % à gauche devient 1440×1080), la zone recadrée remplit le cadre et l'exportation sort à ces dimensions. Les textes et les autres clips suivent. Le clip ne peut pas être tourné ni avoir d'images clés de position ou d'échelle. Ctrl+Z annule.
- **Fusion** : mode de fusion avec les autres calques, comme Produit, Superposition d'écran, Incrustation, Lumière tamisée, Addition, Obscurcir, Éclaircir et Différence.
- **Fondus** : **Fondu d'entrée** et **Fondu de sortie**, de 0 à 10 secondes, pour que le clip apparaisse et disparaisse en douceur.
- **Vitesse** : vitesses prédéfinies ou autre vitesse. En dessous de 1×, l'option **Ralenti lissé** mélange les images voisines pour réduire les saccades. **Lire à l'envers** montre le clip de la fin au début, avec l'audio lié inversé lui aussi (aussi dans le menu contextuel du clip ; le clip reçoit le symbole ◀ dans la timeline). Ne s'applique pas aux images figées. Sur les longues vidéos, utilisez des proxies pour une lecture à l'envers fluide.
  - **Ralenti par interpolation (flux optique)** : en dessous de 1×, crée les images intermédiaires en suivant le mouvement, ce qui est plus fluide que le simple mélange. Aucun modèle n'est nécessaire, mais la lecture et l'exportation sont plus lentes.
  - **Courbe** : courbe de vitesse (speed ramping). Choisissez **Montage**, **Héros**, **Balle**, **Saut**, **Accélérer** ou **Ralentir** pour que le clip accélère et ralentisse en lui-même, sans changer la durée ni l'extrait de la vidéo utilisé. **Constante (sans courbe)** revient à la normale. Pour un ralenti qui accélère et ralentit en douceur (Time Warp), choisissez **Lente au milieu**, **Accélère à la fin** ou **Pulsation**, ou cochez **Time Warp : lisser la courbe** sur n'importe quelle courbe ; le graphique ci-dessous est un éditeur de la courbe : l'axe horizontal est le temps du clip et l'axe vertical la vitesse (de 0,1× à 10×, avec la ligne en pointillés à 1×). Faites glisser un point pour changer son instant et sa vitesse ; double-cliquez dans un endroit vide pour créer un point et double-cliquez sur un point (ou sélectionnez-le et utilisez Suppr) pour le supprimer, en gardant toujours au moins deux points. Au clavier, Tab passe d'un point à l'autre et les flèches déplacent le point sélectionné (avec Maj, par pas plus grands). Le texte sous le graphique montre le point sélectionné en chiffres, et un glissement complet compte pour une seule annulation. La durée du clip dans la timeline ne change pas. Avec une courbe, l'audio du clip suit la vitesse (plus aigu à l'accélération et plus grave au ralentissement ; l'option de conserver la hauteur ne s'applique pas avec une courbe). Lorsque vous divisez ou rognez le clip, chaque partie garde le bon morceau de la courbe, sans changer ce qui apparaît à chaque instant ; **Joindre les coupes** rejoint de nouveau les parties de la même courbe.
  - **Flou de mouvement** : traînée de mouvement quand la position, l'échelle ou la rotation sont animées par images clés. À 100 %, la traînée couvre l'intervalle d'une image entière.
- **Figer l'image**, **Répéter le passage**, **Remplir le cadre**, **Pivoter de 90°** et **Retourner** horizontalement et verticalement.
- **Transition d'entrée** : applique une transition entre ce clip et le clip qui le précède sur la même piste. Pour l'utiliser, les deux clips doivent se toucher. Vous choisissez la transition et la **Durée de la transition**. S'il n'y a pas de clip collé avant (image, sticker ou texte isolé), la transition est une entrée : elle commence au début du clip et le révèle sur les pistes du dessous.

- **Suivi de caméra** : choisissez **Tête** ou **Corps**, et une caméra virtuelle suit cette partie de la personne. Réglez :
  - **Coupe automatique (zoom)** : rapproche l'image de la cible.
  - **Suivre le mouvement** : dans quelle mesure la caméra suit la cible (à 0 %, elle reste au centre).
  - **Secouer** : tremblement de caméra autour de la cible.
  - **Arrière-plan flou** : floute tout ce qui n'est pas la personne.

  Le suivi utilise le même modèle de détourage de personne que l'onglet **IA locale** (installez-le dans **Modèles d'IA** si vous ne l'avez pas encore). Sans le modèle ou sans personne dans le cadre, la caméra reste au centre et l'arrière-plan n'est pas flouté. L'effet apparaît aussi dans la liste des effets appliqués de l'onglet **Effets**.
- **Retoucher** : retouche du visage de la personne, image par image. Cliquez sur **Beauté**, **Maquillage** ou **Flouter les visages** pour ajouter l'effet au clip ; les réglages apparaissent juste en dessous.
  - **Flouter les visages** : trouve le visage dans chaque image et le cache par **Flou**, **Pixelisation** ou **Bande noire**. Réglez l'**Intensité** et la **Taille de la zone**. Fonctionne avec un visage par image.
  - **Beauté** : **Peau · lisser** et **Peau · éclaircir**, **Rides d'expression** et **Poches sous les yeux** (lissent ces zones), et réglages de forme : **Visage · affiner**, **Yeux · agrandir**, **Nez · affiner**, **Bouche · taille** et **Sourcils · relever** (les valeurs négatives font l'inverse).
  - **Maquillage** : choisissez un **Look** prêt (Naturel, Glamour, Soirée ou Rosé) ou **Aucun**, et réglez chaque élément : **Cils**, **Fard à paupières**, **Eye-liner**, **Sourcils**, **Rouge à lèvres**, **Fard à joues**, **Contouring**, **Highlighter**, **Couleur des yeux** et **Taches de rousseur**. Le fard, les sourcils, le rouge à lèvres, le fard à joues et l'iris ont leur propre couleur. Un élément dont la valeur dépasse 0 % utilise sa valeur et sa couleur ; à 0 %, c'est le réglage du look qui s'applique.
  - **Accessoires sur le visage** : choisissez un accessoire dans la galerie et réglez **Échelle**, **Décaler à l’horizontale**, **Décaler à la verticale**, **Pivoter** et **Opacité**. Avec **Suivre l’inclinaison de la tête** activé, l’accessoire pivote avec le visage. L’effet est en 2D (position, taille et rotation dans le plan) et utilise le plus grand visage de l’image ; sans visage, rien n’apparaît.

  La retouche utilise le modèle **Face Mesh V2**, qui localise 478 points du visage. Installez-le dans **Outils › Modèles d'IA › Télécharger des modèles…** (environ 5 Mo). Si le modèle de détourage de personne est installé, il aide à trouver la tête dans le cadre. Sans le modèle Face Mesh ou sans visage visible, l'image reste telle quelle. La retouche fonctionne mieux avec un visage de face qui occupe une bonne partie de l'image.

Les transitions disponibles sont : Coupe franche, Fondu enchaîné, Fondu au noir, Zoom, Glissement (vers la gauche, la droite, le haut et le bas), Poussée (vers la gauche et la droite), Volet (vers la gauche, la droite, le haut et le bas), Cercle, Losange, Horloge et Stores.

### Effets

![Effets vidéo par catégorie dans la bibliothèque et l'onglet Effets des propriétés.](imagens/fr/efeitos.jpg)

L'onglet **Effets** comporte deux parties. En haut, une grille avec une miniature de chaque effet, qui montre le résultat sur une image vidéo réelle : cliquez sur l'une d'elles pour ajouter l'effet au clip. En bas, la liste **Effets appliqués**, dans l'ordre où les effets sont traités. Chaque effet de la liste a des curseurs pour ses réglages et les boutons **Monter**, **Descendre** et **Supprimer l'effet**. La flèche à gauche du nom affiche ou masque les réglages. Double-cliquez sur un curseur pour revenir à la valeur par défaut. Dans les réglages de couleur, une bande colorée sous le curseur montre l'effet de la valeur (par exemple, du bleu à l'orange pour la température).

Effets visuels disponibles :

- **Flou**, **Netteté**, **Vignette**, **Noir et blanc**, **Sépia**, **Négatif**, **Pixelisation**, **Grain**, **Postérisation** et **Lueur douce**.
- **Incrustation chroma** : supprime un fond vert, bleu ou d'une autre couleur choisie. Il comporte la tolérance, la douceur de la transition, le lissage des bords, la suppression du reflet coloré et l'option de rendre le fond transparent ou de couleur unie.
- **Affiner les bords** : contracte ou étend le bord de la transparence, l'adoucit et nettoie la couleur des bords. À utiliser après l'incrustation chroma ou un masque.
- **Recadrage 360°** : transforme une vidéo 360° (équirectangulaire, largeur égale au double de la hauteur) en vue normale. Réglez la **Direction**, l'**Inclinaison**, la **Rotation** et le **Champ de vision** et choisissez le **Format de la vue** (16:9, 9:16, 1:1, 4:3 ou 4:5). Créez des images clés sur ces valeurs pour que la caméra virtuelle se déplace dans la vidéo.
- **Correction d'objectif** : corrige la courbure des lignes droites causée par les objectifs grand-angle et les caméras d'action (valeurs négatives) ou par les téléobjectifs (positives). **Zoom pour masquer les bords** agrandit l'image pour supprimer les coins vides.
- **Réduction du bruit vidéo** : adoucit le grain des enregistrements en faible lumière. **Préserver les détails** garde plus de texture.
- **Familles d'effets prêts à l'emploi :** dans les galeries de la bibliothèque, les nouveaux effets sont répartis en huit familles : **Couleur et image**, **Cinématographiques**, **Éclairage**, **Distorsion et glitch**, **Particules et ambiance**, **Mouvement et caméra**, **Composition** et **Transformation visuelle**. Chaque famille a des préréglages ; en en appliquant un, les réglages apparaissent dans la liste **Effets appliqués** et peuvent être modifiés.
- **Couleur et image :** **Duotone** (deux couleurs, l'une dans les ombres et l'autre dans les hautes lumières), **Isoler la couleur** (une seule couleur reste en couleur), **Tilt-shift** (une bande nette et le reste flou, comme dans une miniature) et **Flou doux**.
- **Effets avec styles** (chacun a un sélecteur de style et des réglages) : **Cinéma** (grain de film, brûlure de pellicule, anamorphique, bokeh, aberration chromatique), **Éclairage** (rayons, balayage de lumière, flash, pulsation), **Signal numérique** (bruit, interférence, écran cathodique, corruption de données), **Ambiance** (poussière, brume, fumée, étincelles, braises, paillettes, feuilles), **Caméra** (flou de mouvement et de zoom, dolly zoom, caméra à l'épaule, traînées, lignes de vitesse), **Composition** (coins arrondis, reflet dans l'eau, double cadre) et **Style artistique** (dessin animé, croquis, bande dessinée, contour néon, silhouette, caméra thermique, hologramme, rayons X, aquarelle, peinture à l'huile).
- Les effets avec tirage aléatoire (grain, étincelles, bruit et autres) ont le réglage **Seed (modifie le tirage)** : avec la même seed, le résultat est identique dans le moniteur et à l'exportation, et une autre seed change le tirage. Ces effets s'animent d'eux-mêmes selon le temps du clip.
- **Visualiseur audio** : barres (normales ou en miroir) ou une onde qui dansent sur le son d'une musique. À l'ajout, choisissez la musique dans la bibliothèque ; elle doit être dans la timeline. Réglez le nombre de barres, la hauteur, la couleur et l'opacité. À utiliser sur un clip vidéo ou image (par exemple un fond).

Dans les onglets **Effets** et **Couleur**, l'option **Comparer avant/après dans le moniteur** montre, à gauche d'une ligne dans le moniteur, la vidéo sans effets et sans correction colorimétrique, pour comparer. Faites glisser la poignée de la ligne vers la droite ou la gauche pour changer la séparation.

**Animer un réglage d'effet :** à côté de chaque curseur d'effet visuel se trouve un bouton ◇ (image clé). Placez la tête de lecture à l'instant voulu et cliquez dessus : le réglage devient animé et le bouton se transforme en ◆ là où il y a une image clé. Dès lors, déplacer le curseur à un autre instant crée ou met à jour l'image clé à cet endroit, et le programme fait varier la valeur progressivement entre elles (avant la première et après la dernière image clé, la valeur de l'image clé la plus proche s'applique). Lorsque le réglage est animé, les boutons ◀ et ▶ (aller à l'image clé précédente ou suivante) apparaissent aussi, ainsi que ✕ (supprimer toute l'animation du réglage en conservant la valeur de l'instant actuel). Cliquer sur ◆ supprime l'image clé de l'instant. Les images clés apparaissent sous forme de losanges à la base du clip dans la timeline et suivent le clip lorsque vous le déplacez. Lorsque vous divisez le clip, chaque partie conserve la bonne animation ; lorsque vous rognez le début, l'animation suit le contenu ; modifier la vitesse ne change pas les temps des images clés. Seuls les curseurs d'effets visuels peuvent être animés (pas les sélecteurs de style, les couleurs, les courbes ni les effets audio). Un fichier enregistré avec une animation d'effets et ouvert dans une version antérieure du programme perd uniquement cette animation.

Les cartes des options déjà appliquées au clip ont une bordure mise en évidence. Un double-clic sur une carte appliquée la retire : il supprime l'effet ou, pour un préréglage de couleur, les réglages qu'il a créés (à condition que vous ne les ayez pas modifiés).

### Couleur

![Panneau Couleur avec les réglages du clip sélectionné.](imagens/fr/cor.jpg)

L'onglet **Couleur** commence par les **Préréglages** : Noir et blanc, Noir, Cinéma, Vif, Chaud, Froid, Délavé, Rétro et Clair et aéré. Cliquez sur une miniature, qui montre le style appliqué à une image vidéo réelle, pour appliquer le style au clip. Le préréglage entre dans la liste des corrections appliquées sous forme de réglages ordinaires, que vous pouvez modifier ou supprimer ; **Annuler** (Ctrl+Z) revient sur tout d'un coup.

En dessous, dans **Outils de couleur** (et dans la section **Couleur** de la bibliothèque), se trouvent les outils de correction colorimétrique :

- **Réglages de couleur** : exposition, luminosité, contraste, saturation, température, teinte (vert ou magenta), tonalité, ombres et hautes lumières.
- **Balance des blancs** : indiquez la couleur qui devrait être un gris neutre, et le programme corrige la dominante.
- **Courbes** : courbes de tons de toute la vidéo et par canal (rouge, vert et bleu).
- **Roues chromatiques** : réglage séparé des ombres, des tons moyens et des hautes lumières.
- **LUT 3D (.cube)** : applique une table de couleurs au format .cube, très utilisée pour donner un style à la vidéo. Choisissez l'intensité avec le curseur.
- **TSL** : règle la teinte, la saturation et la luminance de chaque plage de couleur (rouge, orange, jaune, vert, cyan, bleu, violet et magenta) sans toucher aux autres, par exemple seulement le bleu du ciel. Les gris, le noir et le blanc ne changent pas.
- **HDR** : aspect HDR, qui récupère les ombres et les hautes lumières et renforce les détails. Il comporte l'intensité, les ombres, les hautes lumières, les détails et la vibrance.
- **Vision nocturne** : améliore les vidéos tournées de nuit. En **Sombre**, elle éclaircit les ombres et restitue les détails sans brûler les lumières ; en **Éclairée**, elle réduit le bruit et maîtrise les enseignes et lampadaires très lumineux. Elle comporte le type de scène, l'intensité, la réduction du bruit et la protection des hautes lumières.
- **Corriger la couleur automatiquement** et **Palettes de couleurs** : dans l'onglet **IA locale**, section **Couleur**, le bouton **Corriger la couleur automatiquement** analyse quelques images du clip et ajoute un effet **Réglages de couleur** dont l'exposition, le contraste, la dominante de couleur et la saturation sont déjà corrigés (sans modèle d'IA, uniquement sur cet ordinateur) ; si la couleur est déjà équilibrée, rien ne change. En dessous, les **Palettes de couleurs** (Noir et blanc, Cinéma, Chaud, Froid et d'autres) appliquent un style en un clic. Les valeurs restent modifiables dans l'onglet **Couleur**, et **Annuler** (Ctrl+Z) revient en arrière.
- **Harmoniser les couleurs** : aligne la couleur et le contraste d'un clip sur ceux d'un autre. Sélectionnez le clip et utilisez **Harmoniser les couleurs avec le clip précédent** dans l'onglet **IA locale** : le programme compare trois images de chaque clip et crée l'effet, avec gain et décalage par canal. Réglez l'**Intensité** pour un compromis.


![Onglet IA locale, section Couleur : Corriger la couleur automatiquement, palettes de couleurs en un clic et Faire correspondre la couleur au clip précédent.](imagens/fr/ia-local-cor.jpg)

### Masques, suivi et stabilisation

![Onglet Composition, avec les masques, le suivi de mouvement et la stabilisation.](imagens/fr/mascaras.jpg)

Ces fonctions se trouvent dans l'onglet **Composition**. Elles marchent pour les vidéos, images, textes et éléments graphiques.

- **Masques** : créez une forme avec **+ Rectangle**, **+ Ellipse** ou **+ Libre** (points, avec Ctrl+clic dans le moniteur). Le masque découpe ce qui est visible du clip. Vous pouvez additionner, soustraire ou intersecter des masques, inverser le masque et adoucir le contour.
- **Pinceau intelligent** : avec **+ Pinceau intelligent**, passez le pinceau sur n'importe quel objet dans le moniteur (une personne, un chapeau, une voiture) et l'IA dessine son masque aussitôt. Cliquez ou faites glisser pour inclure ; **Alt+clic** ou clic droit exclut ce qui est en trop. **Entrée** (ou **Accepter**, dans la barre au-dessus du moniteur) crée le masque, **Échap** annule et **Retour arrière** annule le dernier point. Le masque créé est un masque libre ordinaire : réglez les points, l'adoucissement, l'inversion et l'image clé de forme comme pour les autres. L'image utilisée est celle du curseur, et déplacer le curseur annule le pinceau. Si le modèle de sélection intelligente (SAM 2, environ 190 Mo) n'est pas encore installé, la section elle-même affiche le bouton **Installer le modèle de sélection intelligente**. Tout fonctionne sur cet ordinateur.
- **Suivre l'objet dans la vidéo** : avec un masque libre sélectionné, sous **Suivre l'objet dans la vidéo** choisissez le **Sens** (du curseur à la fin, au début, ou clip entier) et le **Mode** (Rapide, Équilibré ou Précis) puis cliquez sur **Suivre l'objet**. Le masque suit l'objet et reçoit des images clés de forme. Pour corriger, ajustez la forme sur une image et relancez le suivi à partir de là. Avec une carte graphique, comptez environ 0,2 s par image traitée ; avec le processeur, environ 2 s. Le suivi affiche la durée estimée avant de commencer et s'arrête tout seul à une coupe de scène (à partir de là, le masque n'est pas modifié). Si l'objet disparaît lors d'une coupe de scène, le suivi s'arrête là ; **Continuer dans le plan suivant** place le curseur sur la première image du plan suivant et active le pinceau intelligent, déjà avec un point là où se trouvait l'objet, pour que vous marquiez de nouveau l'objet et suiviez à partir de là. La durée estimée s'ajuste à la durée mesurée lors du dernier suivi, sans compter le chargement du modèle.
- **Utiliser l'objet** : avec un masque sélectionné, les boutons **Couleur uniquement sur l'objet**, **Flouter l'arrière-plan**, **Arrière-plan en noir et blanc** et **Isoler l'objet** combinent le masque (options Inverser et Masque de couleur) avec un effet en une seule modification, et le masque suivi continue de s'appliquer tout au long de la vidéo. Les effets du clip ne s'appliquent alors qu'à l'intérieur (ou qu'à l'extérieur) du masque. Trois boutons de plus : **Corriger la couleur de l'objet** analyse uniquement les pixels de l'objet (en suivant le masque animé) et lui applique la correction de couleur en un clic ; **Objet sur son propre calque** copie l'objet sur une nouvelle piste au-dessus du clip, pour le déplacer, le faire pivoter, l'agrandir ou lui appliquer des effets sans toucher à l'arrière-plan ; et **Supprimer l'objet** remplit la zone du masque, sur toutes les images du clip, avec l'arrière-plan qui se trouve probablement derrière (modèle MI-GAN, installé par le bouton qui apparaît sur place ; il s'exécute sur la carte graphique, environ 0,04 s par image (sur le processeur, environ 0,5 s), et la durée estimée s'affiche avant de commencer ; si le suivi du masque se termine avant la fin du clip, le programme vous prévient. Le modèle LaMa, plus lent et seulement sur le processeur, reste accepté s'il est déjà installé). La nouvelle vidéo remplace celle du clip, sans le masque, et **Annuler** revient à l'originale.
- **Masque de couleur (effets seulement)** : coché, le masque ne découpe pas le clip ; il limite la correction colorimétrique et les effets à sa zone (par exemple, éclaircir seulement le visage ou flouter seulement une plaque). Le bord adouci du masque fait la transition.
- **Forme clé** : avec le bouton **◇ Forme clé**, le masque change de forme au fil du temps.
- **Suivi de mouvement** : marquez un objet dans le moniteur, cliquez sur **Suivre** et le programme suit cet objet. Un autre clip peut alors **Suivre** le mouvement, avec l'option **Suivre**. Utilisez **Libérer** pour le désactiver.
- **Ancrer au visage** : avec un texte, une image, une forme ou un autocollant sélectionné (sur une piste au-dessus d'une vidéo avec une personne), choisissez la vidéo, le **point du visage** (centre des yeux, œil gauche ou droit, nez, bouche, front, menton ou joues ; gauche et droite sont comme vous les voyez à l'écran) et cliquez sur **Ancrer**. Le programme mesure le visage une seule fois, sur votre ordinateur, et l'élément se met à suivre le point. Réglez le **Décalage X** et **Y**, le **Lissage** et cochez **Suivre l'échelle du visage** et **Suivre l'inclinaison de la tête** si vous le souhaitez. La ligne d'état affiche **Visage trouvé** ou **Aucun visage dans cette image** : sans visage, l'élément reste 0,5 s à la dernière position puis disparaît, et réapparaît quand le visage revient. Seul le visage principal de l'image est suivi. **Refaire l'analyse** mesure de nouveau, **Détacher** désactive et **Effacer l'analyse** efface aussi la mesure de la vidéo. Cela utilise le modèle de points du visage (le même que **Vidéo › Retoucher**) ; sans lui, le bouton **Installer le modèle de points du visage** apparaît dans l'onglet lui-même. Rien n'est envoyé vers le cloud.
- **Stabilisation** : **Analyser et stabiliser** mesure le mouvement de la caméra et compense les tremblements. Réglez la **Douceur** et l'**Agrandissement** de l'image. Utilisez **Supprimer la stabilisation** pour annuler.


![Pinceau intelligent sur le moniteur : le contour de l'objet apparaît tout de suite, avec la barre Annuler le point, Accepter et Annuler sous la vidéo.](imagens/fr/mascaras-pincel.jpg)

![Onglet Composition : Utiliser l'objet (Couleur uniquement sur l'objet, Flouter l'arrière-plan, Arrière-plan en noir et blanc, Isoler l'objet) et Suivre l'objet dans la vidéo, avec le sens, le mode et la durée estimée.](imagens/fr/mascaras-acompanhar.jpg)

![Onglet Composition, section Masques : **+ Pinceau intelligent**, **+ Rectangle**, **+ Ellipse** et **+ Libre**, le masque dans la liste et les boutons pour le modifier, créer une image-clé de forme et le supprimer.](imagens/fr/mascaras-formas.jpg)

![Onglet Composition : combinaison, suivre, inverser, masque de couleur (effets seulement), contour doux, adoucir le bord, contracter/dilater et opacité.](imagens/fr/mascaras-ajustes.jpg)

![Onglet Composition : Suivi de mouvement, Suivre le mouvement et Stabilisation.](imagens/fr/rastreamento.jpg)

### Éléments graphiques et formes

![Section Éléments graphiques de la bibliothèque, avec formes et autocollants.](imagens/fr/graficos.jpg)

Dans la section **Éléments graphiques** de la bibliothèque, double-cliquez sur une forme pour l'insérer à la tête de lecture. Les formes disponibles sont : Rectangle, Rectangle arrondi, Cercle, Ligne, Flèche, Étoile, Hexagone, Bulle de dialogue et Cœur. Vous pouvez régler le remplissage et la couleur du contour dans l'onglet **Composition**.

Vous pouvez aussi importer un graphique vectoriel avec le bouton **Importer un SVG…**.

Dans **Stickers**, il y a 14 dessins originaux du programme (étoile, cœur, flamme, éclair, petite couronne, lunettes cœur, lèvres, bulles de dialogue et de pensée, flèche, point d'exclamation, éclat, nuage et larme). Cliquez sur un sticker pour l'insérer au curseur pendant 4 secondes (il entre aussi dans la bibliothèque, dans la catégorie Stickers) et utilisez **Ancrer au visage ou au suivi…** pour ouvrir l'onglet **Composition** avec lui sélectionné et le fixer à un point du visage ou à un suivi.

**Autocollants** affiche les autocollants des packs installés. Le programme est livré avec le pack **Basique**, avec 96 autocollants : courants (flèches, cercle de mise en évidence, juste et faux, bulles de dialogue, cœur, étoile, emojis, boutons S'abonner et J'aime, badges comme Nouveau et Promo, entre autres), formes géométriques (cercle, carré, rectangle, triangle, losange, pentagone et hexagone), épingles de carte au sommet carré, rond, hexagonal, en losange, étoile, cœur ou triangle, et épingles de points d'intérêt de la ville (aéroport, gares routière et ferroviaire, métro, hôpital, police, pompiers, école, musée, parc, restaurant, hôtel, entre autres). Il ne peut pas être supprimé, mais il peut être exporté. Cliquez sur l'un d'eux pour l'insérer à la tête de lecture pendant 3 secondes, à 40 % de la taille (réglable dans l'onglet Vidéo), sur une piste d'image libre (ou sur une nouvelle piste appelée Autocollants). L'image entre aussi dans la bibliothèque, dans la catégorie Autocollants.

### Textes et sous-titres

![Section Textes de la bibliothèque et l'onglet Texte du titre sélectionné.](imagens/fr/textos.jpg)

### Insérer des textes

Dans la section **Textes** de la bibliothèque, double-cliquez sur un modèle pour l'insérer à la tête de lecture :

- **Texte simple** : texte en gras avec une ombre douce.
- **Titre** : grand titre au centre, avec une entrée en zoom.
- **Bandeau (lower third)** : nom et fonction dans le coin inférieur gauche, avec encadré et barre d'accent.
- **Générique défilant** : liste de crédits qui monte à l'écran pendant le clip.
- **Sous-titre** : sous-titre sur la piste de sous-titres, avec un encadré sombre en bas du cadre.

Sélectionnez le texte dans la timeline pour le modifier. L'onglet **Texte** des propriétés comporte :

- **Contenu** : le texte. Appuyez sur Entrée pour aller à la ligne.
- **Police** : polices de Windows ou polices ajoutées au programme avec **+ Police** (fichiers .ttf ou .otf).
- **Gras**, **Italique** et **Souligné**.
- **Couleurs** du texte, du contour, de l'encadré de fond et de l'ombre. Utilisez le format #RRGGBB ou #AARRGGBB pour définir la couleur.
- **Alignement** et **Point d'ancrage**.
- **Animation d'entrée** et **Animation de sortie** : par exemple, fondu, glissement ou zoom.

La position, l'échelle, la rotation et l'opacité du texte se trouvent dans l'onglet **Vidéo**.

Pour réutiliser un texte prêt (style, animations et durée), sélectionnez-le et utilisez **Enregistrer le texte sélectionné comme titre…** dans la section Textes (ou dans le menu contextuel du clip). Il apparaît dans **Titres enregistrés** ; choisissez-le et cliquez sur **Insérer le titre enregistré** pour le placer à la tête de lecture. Les titres des packs installés apparaissent dans la même liste.

### Sous-titres

Les sous-titres sont des textes horodatés, organisés sur la piste de sous-titres. Pour travailler avec eux :

- **Outils › Importer des sous-titres (SRT/VTT)…** : apporte un fichier de sous-titres prêt.
- **Outils › Exporter des sous-titres (SRT/VTT)…** : enregistre les sous-titres du projet en fichier SRT ou VTT.
- **Outils › Éditeur de sous-titres** : ouvre une fenêtre pour voir et modifier tous les sous-titres. Vous pouvez ajouter, supprimer et modifier le texte et les horaires, aller à un sous-titre précis et tous les décaler d'un coup, en secondes.
- **Générer des sous-titres** : crée des sous-titres automatiquement à partir de la parole. Voir la section Intelligence artificielle.

À l'exportation, vous pouvez choisir entre enregistrer un fichier de sous-titres à côté de la vidéo ou dessiner les sous-titres sur la vidéo elle-même (sous-titres incrustés).

## Audio

### Mélangeur audio

Ouvrez le mélangeur dans **Outils › Mélangeur audio** ou avec le bouton de la barre d'outils. Il affiche une colonne pour chaque piste audio, avec :

- **Volume** (fader) et **panoramique** (gauche et droite). Double-cliquez sur le fader ou le panoramique pour revenir à la valeur par défaut.
- **M** (muet) : coupe la piste.
- **S** (solo) : ne laisse jouer que les pistes en solo.
- Des vumètres, qui bougent pendant la lecture.

### Onglet Audio du clip

![Onglet Audio du clip, avec la forme d'onde, le volume et la normalisation.](imagens/fr/aba-audio.jpg)

Sélectionnez un clip audio, ou une vidéo avec du son, et utilisez l'onglet **Audio** :

- **Forme d'onde** : le haut de l'onglet montre l'audio du clip, avec le curseur de la timeline en rouge. Cliquez ou faites glisser dessus pour aller à un autre moment de l'audio ; le curseur de la timeline et le moniteur suivent.
- **Volume** : 100 % est le volume d'origine. Avec le bouton ◇, vous créez une image clé de volume. Vous pouvez ainsi baisser la musique pendant une prise de parole, par exemple.
- **Fondu d'entrée** et **Fondu de sortie** : fondus de 0 à 10 secondes, pour que le son commence et finisse en douceur.
- **Normaliser l'intensité sonore** : ajuste le volume à une cible d'intensité sonore (norme EBU R128), sans dépasser une crête sûre. Choisissez la **Cible d'intensité sonore** avant d'appliquer.
- **Supprimer les silences** : coupe les passages silencieux du clip. Réglez le **Seuil**, en dessous duquel le son est considéré comme du silence, et la **Durée minimale** du silence.
- **Battements** : avec la musique sélectionnée, **Marquer les battements** crée un marqueur sur chaque battement et **Couper les vidéos sur les battements** scinde les clips vidéo et image qui jouent avec elle à chaque battement (pour des montages rythmés). Réglez la **Sensibilité** : plus elle est élevée, plus il y a de battements trouvés.
- **Atténuer sous la parole** : avec la musique sélectionnée, cliquez sur **Atténuer sous la parole** et le programme baisse son volume là où il y a de la parole sur les autres pistes (narration, interview). Choisissez la **Réduction** (−12 dB par défaut) et la **Transition** (durée de la descente et de la remontée). Le résultat est une série d'images clés de volume, que vous pouvez ajuster ; **Supprimer l'atténuation** efface cette animation. Avec le modèle de détection de la parole installé, la détection est plus précise ; sans lui, le programme utilise le niveau sonore.
- **Synchroniser par l'audio** : si vous avez filmé le même moment avec deux caméras ou un enregistreur audio, sélectionnez les deux clips et cliquez sur **Synchroniser**. Le programme aligne les deux sons. Le clip de la piste la plus haute reste en place et l'autre est déplacé.
- **Conserver la hauteur avec la vitesse** : quand le clip est accéléré ou ralenti, la voix garde une hauteur naturelle.

### Effets audio

![Effets audio dans l'onglet Audio, sous l'atténuation et la synchronisation.](imagens/fr/efeitos-audio.jpg)

Dans le même onglet, sous **Ajouter un effet audio**, se trouvent les effets :

- **Égaliseur** : graves, médiums et aigus, avec coupe-bas.
- **Compresseur** : rapproche les passages forts des passages faibles, avec seuil, ratio, attaque, relâchement et gain de compensation.
- **Réduction du bruit** : diminue les souffles et bruits constants, comme un ventilateur ou la climatisation. Il comporte intensité et sensibilité.
- **Écho** : répétitions retardées du son.
- **Réverbération** : simule le son d'une pièce.
- **Téléphone / radio** : son de téléphone ou de vieille radio.
- **Distorsion** : saturation du son.
- **Changer la voix** : voix prêtes (**Grave**, **Aiguë**, **Écureuil**, **Monstre** et **Robot**) ou, en **Personnalisé**, la **Hauteur** en demi-tons et l'intensité du **Robot**. La vitesse ne change pas.

Les effets sont appliqués dans l'ordre où ils apparaissent dans la liste **Effets audio appliqués**.

## Intelligence artificielle

![Onglet IA locale des propriétés, avec Arrière-plan et personnes, Scènes et Couleur.](imagens/fr/ia.jpg)

Les fonctions d'intelligence artificielle décrites dans cette section s'exécutent uniquement sur votre ordinateur. Aucune vidéo, aucun audio, aucune image ni aucun texte n'est envoyé sur internet. L'IA cloud est une fonction à part, facultative et désactivée par défaut : voir **Centre d'IA (IA cloud)**, la rubrique suivante.

Les fonctions se trouvent dans l'onglet **IA locale** des propriétés, quand vous sélectionnez un clip dans la timeline. Les modèles locaux se gèrent dans **Outils › Modèles d'IA locales**. L'onglet **IA distante** (panneau Propriétés, à droite) concerne les IA distantes : choisissez un modèle parmi ceux des fournisseurs activés, utilisez le clip sélectionné dans la timeline et les médias de l'onglet Bibliothèque comme entrées, puis envoyez ; la demande requiert votre consentement.

### Modèles nécessaires

Chaque fonction utilise un modèle d'IA. Le modèle de **Supprimer l'arrière-plan** est fourni avec le programme. Les autres doivent être installés, une seule fois, avec l'outil **Télécharger des modèles d'IA**. Quand le modèle d'une fonction n'est pas installé, le bouton est désactivé et le message « Indisponible — installez le modèle dans Outils › Modèles d'IA. » apparaît.

![Fenêtre Télécharger des modèles d'IA avec les modèles optionnels.](imagens/fr/modelos-ia.jpg)

| Fonction | Modèle | Installation nécessaire | Exécution sur |
|---|---|---|---|
| Supprimer l'arrière-plan | MODNet | Non, fourni avec le programme | CPU ou GPU |
| Calculer les masques en arrière-plan | MODNet | Non, fourni avec le programme | CPU ou GPU |
| Suivre la personne | MODNet | Non, fourni avec le programme | CPU ou GPU |
| Générer des sous-titres | Whisper large-v3 turbo | Oui, environ 550 Mo | CPU seulement |
| Isoler la voix | GTCRN | Oui, environ 0,5 Mo | CPU seulement |
| Réduire le bruit par IA | GTCRN | Oui, environ 0,5 Mo | CPU seulement |
| Supprimer les passages sans parole | Silero VAD 5 | Oui, environ 2,3 Mo | CPU seulement |
| Détecter les scènes | TransNetV2 | Oui, environ 31 Mo | CPU ou GPU |
| Améliorer l'image | Swin2SR léger 2× | Oui, environ 8 Mo | CPU ou GPU |
| Agrandir la vidéo 4× (rapide) | Real-ESRGAN général | Oui, environ 2 Mo | CPU ou GPU |
| Agrandir la vidéo 4× (complet) | Real-ESRGAN RRDBNet | Oui, environ 64 Mo | CPU ou GPU (carte dédiée) |
| Agrandir la vidéo 4× (anime) | APISR | Oui, environ 6 Mo | CPU ou GPU |
| Retoucher (beauté et maquillage) et flouter les visages | Face Mesh V2 | Oui, environ 5 Mo | CPU seulement |
| Pinceau intelligent et suivi d'objet | SAM 2.1 Tiny | Oui, environ 181 Mo | CPU ou GPU |
| Supprimer l'objet | MI-GAN (LaMa) | Oui, environ 27 Mo (LaMa: 198 MB) | CPU ou GPU |
| Assistant virtuel (réponses en langage naturel) | Phi-4-mini-instruct | Oui, environ 3,2 Go | CPU ou GPU |

La détection des scènes fonctionne même sans le modèle TransNetV2, en comparant les images de la vidéo. Dans ce cas, la précision est moindre.

La reconnaissance vocale (sous-titres) utilise Silero VAD pour trouver les passages avec de la parole. Quand vous installez Whisper, Silero VAD est installé avec, automatiquement.

> Les modèles du tableau occupent de l'espace disque et aussi de la mémoire lors de leur utilisation. Whisper, par exemple, a besoin d'environ 1,5 Go de mémoire libre.

### Supprimer l'arrière-plan

![Onglet Intelligence artificielle, avec Supprimer l'arrière-plan en haut.](imagens/fr/remover-fundo.jpg)

Sépare la personne de l'arrière-plan et rend l'arrière-plan transparent, ou le remplace par autre chose. À utiliser dans l'onglet **IA locale**, avec **Supprimer l'arrière-plan par IA**. L'image au-dessus du bouton montre le résultat : la personne détourée, sur le damier qui indique la transparence.

- **Nouvel arrière-plan** : choisissez **Transparent**, **Couleur unie**, **Flou** ou **Image ou vidéo de la bibliothèque**. Dans ce dernier cas, choisissez le fichier dans **Média d'arrière-plan**.
- **Conserver** : gardez la personne (premier plan) ou l'arrière-plan, pour supprimer la personne.
- **Réglages** : le seuil du masque, la contraction ou l'extension du bord, l'adoucissement du bord et le lissage entre images se trouvent dans l'onglet **Effets**, sous **Effets appliqués**. Le lissage entre images réduit le scintillement du bord d'une image à l'autre.

Le modèle a été entraîné principalement pour les portraits. Dans les scènes avec des objets qui ressemblent à des personnes, il peut garder des parties de l'arrière-plan.

Utilisez **Calculer les masques en arrière-plan** pour traiter le clip entier à l'avance. La lecture et l'exportation sont alors plus rapides. Le résultat est conservé dans le cache.

Utilisez **Suivre la personne par IA** pour créer un suivi de la personne. Ensuite, dans l'onglet **Composition**, vous pouvez y attacher des textes ou des éléments graphiques.

### Générer des sous-titres

![Onglet IA locale, section Sous-titres automatiques : la langue parlée et le bouton Générer les sous-titres.](imagens/fr/ia-local-legendas.jpg)

Crée des sous-titres automatiquement à partir de la parole du clip.

1. Sélectionnez le clip et allez dans l'onglet **IA locale**.
2. Dans **Langue parlée**, choisissez Portugais, Anglais, Espagnol, Français, Allemand ou la langue automatique. La liste propose déjà la langue de l'interface.
3. Cliquez sur **Générer des sous-titres par IA**.
4. Les sous-titres apparaissent sur la piste de sous-titres. Relisez-les dans l'**Éditeur de sous-titres**.

La reconnaissance s'exécute sur le processeur et prend environ 4 minutes pour une vidéo de 10 minutes. Suivez l'avancement dans la barre de progression de l'onglet.

### Isoler la voix et réduire le bruit

![Onglet IA locale, section Voix : couper le son d'origine, isoler la voix et réduire le bruit, avec l'intensité.](imagens/fr/ia-local-isolar-voz.jpg)

- **Isoler la voix par IA** : sépare la voix de l'ambiance. Le programme crée deux nouvelles pistes, l'une avec la voix et l'autre avec l'ambiance.
- **Réduire le bruit par IA** : diminue le bruit de fond, avec l'**Intensité de la réduction du bruit** choisie. Utile pour les enregistrements avec souffle ou bourdonnement.
- **Améliorer la voix** : ajoute à la pile du clip audio une réduction de bruit, un égaliseur (coupure des graves et présence) et un compresseur, déjà calibrés. Les commandes **Clarté** et **Richesse** (0 à 100) règlent les effets instantanément, pendant la lecture. Aucun fichier audio n'est réécrit, et les effets restent modifiables dans l'onglet **Effets** ; **Retirer l'amélioration** les supprime tous d'un coup.
- **Scénarios prêts à l'emploi** : **Vlog en extérieur** (plus de réduction de bruit et de coupure des graves, pour le vent et la circulation), **Interview de groupe** (voix plus homogènes, sans réverbération), **Voix off en intérieur** (voix pleine et chaude, avec une courte réverbération) et **Voix avec musique de fond**. Chaque scénario choisit seulement les valeurs de **Clarté**, **Richesse** et **Embellissement** ; vous réglez ensuite librement. Avec **Voix avec musique de fond**, le programme cherche aussi la parole dans le clip de voix (modèle de détection de la parole) et baisse la musique qui joue en même temps, sur une autre piste audio, pendant les passages parlés, comme avec **Atténuer sous la parole**. Sans musique ou sans le modèle, seule la voix est réglée et le programme le signale.
- **Calibrage et IA dans les scénarios** : avec **Calibrer d'après l'audio du clip** activé, le programme mesure le son d'origine (bruit de fond, grondement des graves comme le vent et la circulation, timbre de la voix, variation de volume et réverbération de la pièce) et y adapte **Clarté**, **Richesse** et **Embellissement** au lieu d'utiliser des valeurs fixes ; sans parole claire, il utilise les valeurs du scénario. Avec **Réduire d'abord le bruit par IA**, l'audio passe une fois par la réduction de bruit par IA (GTCRN), sur une nouvelle piste (l'original est coupé), et les effets en temps réel vont sur le nouvel audio, sans la réduction de bruit ordinaire. Avec **Voix avec musique de fond**, si la musique est mélangée sur la même piste, le programme sépare voix et ambiance avec le même modèle, traite la voix et baisse l'ambiance pendant les passages parlés. Cela exige le modèle d'amélioration de la voix ; **Annuler** (Ctrl+Z) revient sur chaque étape.
- **Embellir la voix** : donne à la voix de la chaleur, de la brillance et une courte réverbération, également en temps réel, avec la commande **Embellissement** (0 à 100) et le bouton **Retirer l'embellissement**. La réduction de bruit par IA (GTCRN) reste une étape qui traite le passage et s'applique une seule fois ; l'amélioration et l'embellissement sont des effets en temps réel.

Ces opérations utilisent l'audio du clip tel qu'il sonne dans la timeline. L'option **Couper l'audio d'origine** évite d'entendre l'ancien son en même temps que le nouveau.


![Onglet IA locale : Voix, Améliorer la voix (scénarios prêts, clarté et richesse) et Embellir la voix.](imagens/fr/ia-local-voz.jpg)

### Supprimer les passages sans parole

Trouve les passages sans parole et les supprime du clip. Utilisez **Pause minimale** pour définir la durée minimale de pause qui sera coupée, puis cliquez sur **Supprimer les passages sans parole par IA**. Cette fonction nécessite le modèle Silero VAD installé ; sans lui, le bouton est indisponible. Pour couper les silences sans IA, utilisez l'onglet **Audio** (**Supprimer les silences**).

### Détecter les scènes

Cherche les changements de scène de la vidéo et crée un marqueur sur chacun.

1. Sélectionnez le clip et allez dans l'onglet **IA locale**.
2. Réglez la **Sensibilité** des scènes. Plus elle est élevée, plus il y a de scènes trouvées.
3. Cochez **Scinder le clip à chaque scène** si vous voulez que le clip soit coupé à chaque scène.
4. Cliquez sur **Détecter les scènes**.

### Améliorer l'image

Agrandit une photo 2× en reconstruisant les détails. Sélectionnez l'image, allez dans l'onglet **IA locale** et cliquez sur **Améliorer l'image par IA**. Le clip utilise désormais la nouvelle image. Pour revenir à l'original, utilisez **Annuler**. Sans le modèle Swin2SR, la fonction utilise l'un des modèles d'agrandissement vidéo déjà installés (Real-ESRGAN ou APISR) : les photos jusqu'à 2 mégapixels sont agrandies 4×, les plus grandes 2×.

Agrandit 4× la portion du clip vidéo en reconstruisant les détails, et génère une nouvelle vidéo (avec l'audio d'origine) que le clip utilise ensuite ; pour revenir à l'original, utilisez **Annuler**. Sélectionnez le clip, allez dans l'onglet **IA locale**, section **Agrandir la vidéo (4×)**, choisissez le modèle et cliquez sur **Agrandir la vidéo**. L'application évalue votre ordinateur (carte graphique, mémoire) et indique le modèle le plus adapté, avec une estimation de durée : **Real-ESRGAN rapide** convient aux vidéos courantes et aux ordinateurs sans carte dédiée ; **Real-ESRGAN complet** offre la meilleure fidélité sur les vidéos réelles mais exige une carte graphique dédiée ; **APISR** est pour l'anime et les dessins animés. L'option **Limiter à 4K** réduit le résultat à 3840 × 2160 quand 4× le dépasserait. Le travail s'effectue sur cet ordinateur, image par image, et peut être annulé.


![Onglet IA locale : Agrandir la vidéo (4×), avec le modèle recommandé pour l'ordinateur, la durée estimée et le bouton d'installation du modèle.](imagens/fr/ia-local-ampliar.jpg)

### Annuler un traitement

Pendant qu'une fonction d'IA s'exécute, une barre de progression apparaît. Cliquez sur **Annuler le traitement IA** pour l'interrompre.

### Assistant virtuel

Répond aux questions sur le logiciel et sur le montage vidéo d'après ce manuel, dans la langue du logiciel et sans internet. Ouvrez-le avec **Aide › Assistant virtuel** (Maj+F1) : le panneau apparaît à droite de l'éditeur. Tapez la question et appuyez sur Entrée (Maj+Entrée passe à la ligne) ; sans conversation, le panneau propose quelques questions. L'assistant s'ouvre aussi dans le Centre d'IA, avec le bouton **Assistant virtuel**.

![Assistant virtuel répondant à une question, avec la section du manuel indiquée.](imagens/fr/assistente.jpg)

- En plus du manuel, l'assistant connaît les **IA de l'éditeur** : les fournisseurs, les modèles, ce que fait chacun, les prix et les paramètres du **Centre d'IA**, et les **IA locales** (ce que chaque modèle active, taille, licence et usage). Demandez par exemple « quel modèle génère de la vidéo à partir de texte et combien coûte-t-il chez chaque fournisseur ? », « quelle IA locale réduit le bruit de la voix ? » ou « IA locale ou IA cloud : laquelle choisir ? ». Les chiffres viennent du catalogue en cours, avec sa date de vérification ; l'assistant n'invente pas un prix que le catalogue ne donne pas.
- Avec le modèle de langage **Phi-4-mini** installé, l'assistant rédige une réponse courte en utilisant uniquement les extraits du manuel trouvés et affiche la **Source dans le manuel** : cliquez dessus pour ouvrir le manuel à cette section. Le bouton d'arrêt interrompt la réponse.
- Sans le modèle, l'assistant affiche les sections du manuel qui traitent du sujet, avec un extrait de chacune et le bouton **Ouvrir dans le manuel**. L'avis en haut du panneau installe le modèle (environ 3,2 Go, téléchargés une seule fois depuis les sources officielles) sans quitter l'éditeur ; **Pas maintenant** masque l'avis.
- Le modèle utilise la carte graphique quand le **Périphérique d'IA** est **GPU (DirectML)** (dans **Paramètres › Performances**), sinon le processeur. La première question prend quelques secondes de plus, car le modèle est chargé ; à la fermeture du panneau, il quitte la mémoire.
- **Nouvelle conversation** efface la conversation. Les réponses peuvent contenir des erreurs : vérifiez dans la section indiquée.

## Centre d'IA (IA cloud)

Le **Centre d'IA** réunit, en un seul endroit, l'IA qui fonctionne sur votre ordinateur et l'IA cloud. Ouvrez-le par **Outils › Centre d'IA**. L'IA cloud est **facultative et désactivée** : tant que vous ne l'activez pas, rien ne sort de votre ordinateur, et l'éditeur ainsi que toutes les fonctions d'IA décrites plus haut fonctionnent normalement, même sans internet. Le bouton **Assistant virtuel**, à l'extrémité droite de la barre d'onglets du Centre, ouvre l'assistant dans un panneau à droite, au-dessus du contenu ; il répond à partir du manuel et du catalogue des IA.

![Vue d'ensemble du Centre des IA distantes et dans le cloud, avec le fournisseur, la dépense du mois et les actions rapides.](imagens/fr/central-visao-geral.jpg)

Le Centre comporte neuf sections, sous forme d'onglets en haut : **Vue d'ensemble**, **Bibliothèque**, **Fournisseurs**, **Catalogue de modèles**, **Comparateur**, **Simulateur de coûts**, **Historique de consommation**, **Tâches** et **Paramètres de l'IA**. Le bouton **Retour à l'éditeur** revient à la fenêtre de montage. Les sous-sections suivantes expliquent chaque partie ; pour le pas-à-pas d'un exemple complet, voir **Exemple : vidéo et image avec une IA distante**.

- **Ce qu'est le cloud.** Des fournisseurs comme OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai et ElevenLabs proposent des modèles qui génèrent des images, des vidéos et des voix, ou rédigent des textes. Pour les utiliser, il vous faut un compte d'API **auprès du fournisseur lui-même**, facturé séparément : les abonnements aux applications grand public (comme ChatGPT Plus ou Claude Pro) ne donnent pas accès aux API.
- **Vue d'ensemble.** Indique si le cloud est activé ou désactivé (**Activer ou désactiver le cloud**), combien de fournisseurs sont connectés et combien d'accès sont prêts, la dépense du mois par rapport à la limite et les **Actions rapides** : **Créer une vidéo**, **Créer une image**, **Créer un script** et **Narration (TTS)**. L'encadré d'information en haut se ferme avec le **✕** et ne réapparaît plus. Tant qu'aucune clé d'API n'a été saisie, les actions rapides, le **Comparateur** et le **Simulateur de coûts** restent désactivés (l'info-bulle « Aucun fournisseur activé » l'explique).
- **Désactiver.** Désactivez l'interrupteur général pour tout bloquer, ou désactivez un fournisseur. Effacer l'historique local n'efface pas ce que le fournisseur a pu conserver : consultez sa politique.

### Fournisseurs, catalogue, comparateur et simulateur

![Section Fournisseurs, avec la clé d'API, le solde et l'état de chaque fournisseur.](imagens/fr/central-provedores.jpg)

Dans **Fournisseurs**, choisissez le fournisseur, collez la clé d'API dans **Collez la clé API** et cliquez sur **Enregistrer la clé** : le programme teste la clé auprès du fournisseur, puis active le cloud et ce fournisseur (vous pouvez les désactiver quand vous voulez). La clé est conservée dans le coffre-fort des identifiants du système (Credential Manager sous Windows, Secret Service sous Linux), jamais dans un fichier de configuration ou de projet. Si le système n'a pas de coffre-fort, l'IA cloud reste indisponible ; le reste du programme ne change pas. **Supprimer la clé** efface la clé du coffre-fort. Chaque fournisseur affiche le texte **Prêt à l'emploi** avec le solde réel du compte lorsque le fournisseur en communique un (en dollars, en crédits ou en caractères, selon le fournisseur) ou le montant encore disponible dans vos limites de coût.

Trois fournisseurs ont été ajoutés : **Alibaba** (Model Studio, avec les modèles Wan 3.0, Wan 2.7 et Wan 2.6), **BytePlus** (ModelArk, avec Seedance 2.5, 2.0 et 1.0) et **Vidu** (Vidu Q3 Pro, Q3 Turbo et Q3 Pro Fast). **Alibaba** sépare les ressources par région, et la clé API, le modèle activé et l'adresse doivent appartenir à la même région. C'est pourquoi la carte d'Alibaba, dans **Fournisseurs**, comporte le gestionnaire de régions : choisissez la **Région** (Singapour, Pékin, Virginie, Tokyo, Francfort ou Hong Kong), indiquez le **Workspace ID** et la **Clé API**, puis cliquez sur **Enregistrer et valider**. Le programme construit seul la bonne adresse de la région (vous ne saisissez aucune adresse), affiche les modèles disponibles dans celle-ci, valide la connexion et enregistre la clé uniquement dans le coffre du système, une par région. Il est possible de configurer plusieurs régions ; lors de l'envoi d'une demande, choisissez celle à utiliser. Les boutons **?** à côté de **Région**, **Workspace ID** et **Clé API** expliquent chaque identifiant et où le trouver dans la console du fournisseur. Les prix de Vidu et de BytePlus sont des estimations converties à partir des grilles officielles et apparaissent comme en attente de validation jusqu'à vérification avec une vraie clé. Astuce Alibaba : le **Workspace ID** est la première partie de l'**API Host** affiché par la console dans Workspace Management (dans `mon-workspace.ap-southeast-1.maas.aliyuncs.com`, c'est `mon-workspace`) ; vous pouvez aussi coller l'API Host entier dans le champ. N'utilisez pas l'**AccessKey ID** (il commence par `LTAI`), qui est une autre information d'identification. **BytePlus** génère maintenant aussi des **images** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 et 4.0) et de l'**audio** (Seed-Audio 1.5 : texte vers audio, audio ou image de référence et séparation des pistes ; avec la séparation, toutes les pistes vont dans la bibliothèque du projet). **Vidu** propose désormais la vidéo Q4 Preview, Q3, Q2, Q1 et 2.0 (y compris avec des images de référence), des **images** (Q2 et Q1) et de l'**audio** (Audio 1.0, texte vers audio et effets sonores minutés). Quand vous **annulez** une tâche que le fournisseur ne peut pas annuler, l'application continue de la suivre et télécharge le résultat à la fin (la tâche peut être facturée) ; un second clic sur **Annuler** cesse d'attendre. **Utiliser Vidu :** l'API de Vidu est un produit à part, facturé en **crédits** achetés par packs sur le site de la plateforme (platform.vidu.com) ; un abonnement au site ou à l'application grand public de Vidu ne donne pas de crédits d'API. Créez le compte, générez la **clé d'API** dans la console, achetez des crédits et collez la clé dans la carte Vidu, sous **Fournisseurs**. Chaque génération dépense des crédits du compte, et l'application affiche l'estimation avant l'envoi. Les prix de l'application sont des estimations en attente de validation (1 crédit vaut 0,005 USD dans le tableau officiel ; les packs peuvent revenir moins cher par crédit). Sans crédits sur le compte, la génération n'est pas effectuée.

![Catalogue de modèles, avec les filtres, la liste des modèles et le formulaire du modèle choisi.](imagens/fr/central-catalogo.jpg)

Le **Catalogue de modèles** présente chaque modèle une seule fois, avec les fournisseurs qui le proposent, les prix de chacun et les capacités de chaque accès. Utilisez les **Filtres** (**Fournisseur**, **Type de contenu** et **Ce que fait le modèle**), la recherche **Rechercher un modèle, une capacité ou une description…**, le filtre **Afficher** (tous, activés ou non activés) et **Trier par** ; **Effacer les filtres** revient au début. Chaque modèle indique s'il est **Activé** ou **Non activé**. Un accès qui n'a pas encore été validé avec une vraie clé apparaît comme en attente de validation ; il peut être utilisé dès que le fournisseur a une clé, mais l'envoi peut échouer, et le programme vous en avertit avant que vous donniez votre consentement. Lorsque vous choisissez un modèle, le formulaire à côté affiche ses champs (prompt, proportion, durée, fichiers de référence…), avec le bouton **?** qui explique chaque champ et les limites que le programme vérifie avant l'envoi. Pour retirer un modèle des listes d’utilisation (**IA distante** dans l’éditeur et **Animer cette image**) sans le supprimer du catalogue, ouvrez le modèle et cliquez sur **Masquer ce modèle des listes**. Pour le revoir, choisissez **Masqués** dans le filtre **Afficher** et cliquez sur **Afficher ce modèle dans les listes**.

![Comparateur de prix, avec le prix le plus bas parmi les fournisseurs d'un même modèle.](imagens/fr/central-comparador.jpg)

Le **Comparateur de prix** met côte à côte les fournisseurs qui proposent le même modèle et met en évidence le **Prix le plus bas**. Le **Simulateur de coûts** estime une opération avant l'envoi : choisissez le modèle, la **Quantité** (secondes de vidéo, images, caractères…) et le nombre de **× exécutions**, et consultez le coût estimé, ainsi que la dépense du mois. Rien n'est envoyé depuis ces écrans. Les valeurs sont des estimations ; la facturation vient du fournisseur et peut varier.

![Simulateur de coûts, avec l'estimation d'une génération de vidéo.](imagens/fr/central-simulador.jpg)

### Envoyer une demande et le consentement

Choisissez le modèle dans le **Catalogue de modèles**, remplissez le formulaire et cliquez sur envoyer. **Consentement à chaque envoi :** avant d'envoyer quoi que ce soit, le programme affiche une fenêtre avec le fournisseur et l'adresse de destination, le modèle, les fichiers et le texte qui seront envoyés, la finalité, le coût estimé et ce que l'on sait de la conservation des données. Seul **Envoyer** autorise, et l'autorisation ne vaut que pour cet envoi : si le fichier, le modèle ou la finalité changent, le programme redemande. Il n'y a jamais d'envoi automatique ni de remplacement silencieux de l'IA locale par le cloud.

![Fenêtre de consentement, avec le fournisseur, le modèle, le texte envoyé et le coût estimé.](imagens/fr/central-consentimento.jpg)

- **Fichiers d'entrée.** Certains modèles acceptent des images, des vidéos ou des fichiers audio de référence. Dans le formulaire du modèle, **Choisir un fichier…** ouvre le sélecteur du système et **Depuis la bibliothèque** liste les médias du projet ouvert. Le programme vérifie l'extension, le type et le contenu (un fichier renommé est refusé) et n'affiche, dans la fenêtre de consentement, que le nom, le type et la taille de chaque fichier, jamais le dossier. Certains fournisseurs conservent le fichier envoyé dans votre compte jusqu'à ce qu'il soit supprimé : le programme le supprime à la fin de la tâche et, s'il n'y a pas de connexion à ce moment-là, réessaie plus tard. Tant qu'il s'y trouve, le fichier occupe l'espace de votre compte chez le fournisseur.
- **Budget.** Dans **Paramètres de l'IA**, définissez des plafonds de coût par opération, par jour et par mois. Le programme bloque l'envoi qui dépasserait un plafond et, par défaut, aussi celui dont le prix est inconnu (**Bloquer l'envoi lorsque le prix est inconnu**). L'**Historique de consommation** montre ce qui a été estimé et ce que le fournisseur a déclaré.

![Paramètres de l'IA, avec l'interrupteur général du cloud et les limites de coût.](imagens/fr/central-configuracoes.jpg)

### Tâches, Bibliothèque et Historique de consommation

La génération de vidéo et d'image prend souvent plusieurs minutes. Dans **Tâches**, vous suivez l'état de chaque demande (en cours, terminée, en échec) et, si le fournisseur le permet, vous l'annulez. Quand le fournisseur ne propose pas l'annulation, le programme indique que seul le suivi a été interrompu et que le fournisseur peut encore terminer et facturer. Si la connexion tombe en plein envoi, la tâche reste incertaine et **n'est pas renvoyée automatiquement**, pour que vous ne payiez pas deux fois : vérifiez l'état avant de réessayer. Les fournisseurs conservent les résultats peu de temps ; récupérez le fichier dès que la tâche est terminée. L'onglet affiche les tâches des dernières 48 heures ; celles terminées depuis plus longtemps quittent l'historique des tâches (la consommation enregistrée et les fichiers de la Bibliothèque restent). **Actualiser** interroge les fournisseurs, **Effacer les terminées** et **Effacer les échecs** retirent de l'historique les tâches terminées ou en échec (avec confirmation), et **Supprimer la sélection** (Suppr) supprime les tâches choisies.

![Tâches dans le cloud, avec une vidéo et une image terminées, une tâche en cours et une en échec.](imagens/fr/central-tarefas.jpg)

- **Résultat.** Chaque tâche terminée affiche, sous le coût, le type et le nom du fichier généré. **Insérer dans la ligne de tâches** télécharge le fichier, vérifie le type et la taille et le place dans le **Visualiseur de tests**, à côté de la liste : un moniteur et une ligne de tâches (la même timeline que l'éditeur) d'un projet temporaire, propre à la page, qui ne touche pas au projet ouvert et disparaît quand vous quittez la page. Utilisez-le pour voir et écouter ce que l'IA a généré avant de décider. **Insérer dans la timeline** importe le fichier dans la bibliothèque du projet, dans la catégorie **IA (cloud)** (le projet conserve son origine, mais pas le texte de la demande), et le place au curseur, sur une piste libre et déverrouillée (ou sur une nouvelle piste) ; **Annuler** annule. **Annuler** et **Supprimer** sont côte à côte, de la même taille.
- **Bibliothèque.** Lorsqu'une tâche est terminée, l'application télécharge automatiquement le résultat, une seule fois, dans le dossier **Library**, à l'intérieur du dossier de projets configuré (le nom du dossier est toujours celui-ci, quelle que soit la langue), dans un sous-dossier par fournisseur, que l'application crée s'ils n'existent pas. Le fichier s'appelle « date heure modèle type nom reçu du fournisseur », avec la date sans barres obliques ni deux-points. La Bibliothèque est partagée par tous les projets. La section **Bibliothèque** (juste après Vue d'ensemble) liste les résultats avec une miniature à gauche, des filtres de dates, de fournisseur et de **Type** (chaque option indique combien de résultats existent), et chaque ligne a **Supprimer** (efface le fichier de l'ordinateur), **Insérer dans la ligne de la bibliothèque** (affiche dans le visualiseur de la Bibliothèque, qui a sa propre ligne, distincte de la section Tâches, sans toucher au projet) et **Insérer dans la timeline** (importe dans le projet ouvert et place à la fin de la séquence).

![Bibliothèque de résultats des IA, avec les miniatures, les filtres et les boutons de chaque résultat.](imagens/fr/central-biblioteca.jpg)

L'**Historique de consommation** liste chaque opération avec la date et l'heure, le modèle, le fournisseur, le type et le fichier, et le montant avec son origine (estimé ou communiqué par le fournisseur). Choisissez la période dans **Du** et **Au** (le mois en cours est sélectionné par défaut) et le fournisseur ; le **Total de la période** et la consommation de chaque fournisseur s'affichent au-dessus de la liste.

![Historique de consommation, avec les filtres, le total de la période et la liste des opérations.](imagens/fr/central-historico.jpg)

### IA distante dans l'éditeur

L'onglet **IA distante** du panneau Propriétés (à droite) envoie des demandes aux IA distantes sans quitter le montage. Choisissez un modèle parmi ceux des fournisseurs activés, utilisez comme entrée le clip sélectionné dans la timeline (le fichier entier) ou des médias de l'onglet Bibliothèque, écrivez la demande et envoyez. L'envoi demande votre consentement et apparaît aussi dans le Centre (Tâches, Historique de consommation et Bibliothèque). Quand la tâche est terminée, le résultat est téléchargé, entre automatiquement dans la bibliothèque du projet et est placé dans la timeline, et l'éditeur vous en informe ; **Vérifier dans le moniteur** affiche le résultat dans le moniteur, et **Insérer dans la timeline** le place dans le projet. **Annuler** annule l'insertion.

**Animer cette image.** En haut de l'onglet **IA distante**, la carte **Animer cette image** transforme un clip **image** de la timeline en une courte vidéo. Sélectionnez le clip, choisissez le **Modèle d'IA** (seuls apparaissent les modèles qui animent des images et dont le fournisseur a déjà une clé ; pour les fournisseurs par région, comme Alibaba, choisissez aussi la **Région**), écrivez, si vous le souhaitez, comment l'image doit bouger, et réglez la **Durée** et la **Résolution** dans les limites du modèle. L'écran affiche le coût estimé (ou **Prix non confirmé**, quand le catalogue n'indique pas le prix) et précise où l'image sera envoyée.

- L'envoi n'a lieu qu'après votre confirmation dans la boîte de dialogue, qui affiche le fournisseur, le modèle, la destination, le coût estimé, la durée et la résolution, et prévient que l'image sera envoyée vers le cloud. Sans confirmation, rien ne quitte l'ordinateur. Avec le cloud désactivé ou sans clé, le bouton est désactivé et l'écran en indique la raison et mène à **Fournisseurs**.
- La tâche continue même si vous fermez l'application : à la réouverture, elle réapparaît dans **Animations**, où vous pouvez **Vérifier maintenant**, **Importer la vidéo** ou **Abandonner**. Aucune clé ni adresse signée n'est enregistrée dans le projet.
- La vidéo générée entre comme un **nouveau média** de la bibliothèque (avec l'origine enregistrée) et, si l'option est cochée, dans la timeline juste après le clip d'origine. L'image d'origine n'est pas modifiée. **Annuler ou ne plus attendre** annule chez le fournisseur quand il le permet ; sinon, cela arrête seulement le suivi, et le fournisseur peut encore terminer et facturer.
- Seules les images peuvent être animées ici. Pour animer une image d'une vidéo, exportez-la en tant qu'image et importez-la.

![Onglet IA distante des propriétés, avec un modèle de vidéo choisi et la demande.](imagens/fr/ia-remota-editor.jpg)

### Exemple : vidéo et image avec une IA distante

Cet exemple utilise deux modèles de fournisseurs différents. Avant de commencer, activez le cloud et enregistrez la clé d'API de chaque fournisseur, comme décrit dans **Fournisseurs, catalogue, comparateur et simulateur**.

1. **Vidéo de 4 secondes avec deux personnes qui marchent sur la plage (Seedance 2.0 Mini).** Dans le **Catalogue de modèles**, choisissez **Seedance 2.0 Mini** et un fournisseur ayant une clé (par exemple, le moins cher dans le **Comparateur**). Écrivez la demande (par exemple, « deux personnes marchant ensemble sur une plage au crépuscule, vagues douces, plan large »), choisissez la résolution 720p, la durée de 4 secondes et, si vous le souhaitez, désactivez l'audio généré. Vérifiez l'estimation du coût (environ 0,33 $US pour 4 secondes en 720p) et cliquez pour envoyer.
2. **Image d'un adolescent dans la forêt (Nano Banana 2).** Choisissez **Nano Banana 2**, écrivez la demande (par exemple, « portrait réaliste d'un adolescent dans une forêt verte, lumière douce entre les arbres ») et envoyez.
3. Dans la fenêtre de consentement, vérifiez le fournisseur, le texte et le coût et cliquez sur **Envoyer**. Suivez dans **Tâches** : la vidéo prend généralement une ou deux minutes, et l'image, quelques secondes.
4. Quand les tâches sont terminées, le résultat est téléchargé dans la **Bibliothèque**. Utilisez **Insérer dans la ligne de tâches** pour voir et écouter avant de décider et **Insérer dans la timeline** pour le placer dans le projet.

![Image de la vidéo d'exemple générée avec Seedance 2.0 Mini : deux personnes qui marchent sur la plage.](imagens/fr/ia-exemplo-video.jpg)

![Image d'exemple générée avec Nano Banana 2 : un adolescent dans la forêt.](imagens/fr/ia-exemplo-imagem.jpg)

## Exporter la vidéo

Exporter, c'est générer le fichier final de la vidéo. Cliquez sur **Exporter** dans le coin supérieur droit de la fenêtre, ou utilisez **Fichier › Exporter…** (raccourci Ctrl+E).

### Modèles d'exportation

Dans la liste à gauche de la fenêtre d'exportation, choisissez un modèle. Chaque modèle contient déjà les bons réglages pour une plateforme :

![Fenêtre Exporter la vidéo avec les modèles d'export et les réglages.](imagens/fr/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- Partage WhatsApp
- Facebook Feed
- Facebook Reels
- Présentations
- Ordinateurs et portables
- Exportation personnalisée

Réglez les paramètres et, si vous le souhaitez, cliquez sur **Enregistrer comme nouveau…** pour garder votre configuration. Vos propres modèles portent le badge « Mon modèle » et peuvent être modifiés, dupliqués ou supprimés. Les modèles par défaut ne peuvent pas être supprimés, mais vous pouvez utiliser **Restaurer par défaut** pour rétablir la configuration d'origine d'un modèle, ou **Tout restaurer**.

### Paramètres

- **Format du fichier** : MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) et GIF animé. Tous les formats n'acceptent pas tous les codecs. Si la combinaison n'est pas possible, la fenêtre vous prévient.
- **Encodeur** : **Automatique (carte graphique si disponible)**, **Carte graphique** ou **Logiciel (plus compatible)**. Le mode Logiciel est le plus sûr pour les fichiers qui doivent s'ouvrir sur n'importe quel appareil.
- **Codec vidéo** : H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2 ou GIF. Dans la plupart des cas, choisissez H.264.
- **Profil** : Par défaut, High, Main ou Baseline du codec. Gardez Par défaut si vous ne savez pas.
- **Contrôle du débit** : **Débit variable (VBR)**, **Débit constant (CBR)** ou **Qualité constante**. Avec la qualité constante, utilisez des valeurs entre 18 et 23 ; les nombres plus petits signifient une meilleure qualité.
- **Débit vidéo (kbps)** : plus il est élevé, meilleure est la qualité et plus le fichier est gros. Pour internet, utilisez la valeur suggérée par le modèle.
- **Résolution** : cochez **Utiliser la résolution du projet** ou indiquez la largeur et la hauteur en pixels.
- **Fréquence d'images** : **Du projet**, ou l'une des fréquences standard (23,976, 24, 25, 29,97, 30, 50, 59,94 et 60 FPS).
- **Codec audio**, **Fréquence d'échantillonnage** (44,1 kHz, 48 kHz ou 96 kHz), **Canaux** (Mono, Stéréo ou 5.1) et **Débit audio (kbps)**.
- **Exporter la transparence (canal alpha)** : garde le fond transparent. À utiliser avec ProRes 4444, QuickTime Animation, FFV1, VP9 ou GIF.

### Intervalle et division du fichier

- **Intervalle** : choisissez **Séquence entière** pour exporter tout le projet, ou **Intervalle personnalisé** pour n'exporter qu'un passage. Définissez le **Début** et la **Fin**, ou utilisez **Début à la tête de lecture**.
- **Diviser en fichiers** : divise l'exportation en parties d'une durée maximale en secondes, ou avec une limite de taille en Mo. Utile pour les plateformes à taille limitée.

### Sous-titres à l'exportation

Dans **Sous-titres**, choisissez **Aucun**, **SubRip (.srt)** ou **WebVTT (.vtt)** pour enregistrer un fichier de sous-titres à côté de la vidéo. Cochez **Dessiner les sous-titres sur la vidéo (sous-titres incrustés)** pour qu'ils soient gravés dans l'image.

### Destination et lancement

1. Choisissez le **Dossier de destination** et le **Nom du fichier**.
2. Cochez **Rendu en arrière-plan** si vous voulez continuer le montage pendant la génération de la vidéo.
3. Cliquez sur **Exporter** pour commencer.

### File de rendu

Chaque exportation entre dans la file de rendu. Ouvrez la file avec le bouton **File de rendu** ou dans **Fichier › File de rendu…**. Pour chaque élément, la file affiche l'état, la progression, la vitesse et le temps restant :

- **En file** : attend son tour.
- **Rendu en cours** : en cours.
- **Terminée** : prête. Utilisez **Ouvrir le fichier exporté** ou **Afficher dans le dossier**.
- **Interrompue** : peut être poursuivie avec **Reprendre**. À la reprise, le programme réutilise les blocs déjà générés.
- **Échec** : le message explique la raison.
- **Annulée** : interrompue par l'utilisateur.

Utilisez **Annuler l'exportation** pour arrêter un élément, **Retirer de la file** pour l'enlever de la liste et **Effacer les terminées** pour vider les éléments finis.

## Enregistrement, enregistrement automatique et récupération

![Onglet Général des paramètres, avec l'enregistrement automatique.](imagens/fr/salvar.jpg)

### Enregistrer le projet

- **Fichier › Enregistrer** (Ctrl+S) : écrit les modifications dans le fichier du projet.
- **Fichier › Enregistrer sous…** (Ctrl+Maj+S) : écrit une copie du projet sous un autre nom ou dans un autre dossier. Le projet prend le nom du fichier, qui apparaît dans le titre de la fenêtre.
- **Fichier › Créer une sauvegarde** : crée une sauvegarde du projet à l'instant présent. Le programme garde jusqu'à 10 copies de chaque projet, dans le dossier de sauvegardes de l'application.

Le fichier du projet a l'extension .med. Le programme ne modifie pas les fichiers des médias d'origine.

### Enregistrement automatique

Par défaut, le programme enregistre une copie de récupération toutes les 5 minutes. Vous pouvez désactiver cette option, ou changer l'intervalle, dans **Outils › Paramètres…**, onglet **Général**.

La copie de récupération ne remplace pas le fichier du projet. Elle n'est proposée que lorsque le programme est ouvert après une fermeture inattendue, comme une coupure de courant ou un plantage.

### Récupérer un projet

Si le programme a été fermé sans enregistrer, à sa réouverture la question « Récupérer le projet » apparaît :

- **Oui** : ouvre le projet avec les dernières modifications.
- **Non** : ouvre un projet vide ; la copie reste conservée et sera proposée de nouveau la prochaine fois.

> Il est recommandé d'enregistrer manuellement avec Ctrl+S souvent, même avec l'enregistrement automatique activé.

## Paramètres et performances

![Fenêtre Paramètres, sur l'onglet Cache.](imagens/fr/configuracoes.jpg)

Ouvrez les paramètres dans **Outils › Paramètres…** (raccourci Ctrl+,). Les paramètres sont répartis en quatre onglets. Rien n'est enregistré tant que vous ne cliquez pas sur **Enregistrer**.

### Onglet Général

- **Utilisateur › Nom complet** : votre nom.
- **Langue du système › Langue** : Allemand, Espagnol, Français, Anglais, Portugais (Brésil) ou Portugais (Portugal). Au premier lancement, le programme utilise la langue de Windows si c'est l'une de celles-ci, sinon l'anglais. À l'enregistrement, le programme redémarre dans la nouvelle langue : il demande d'abord quoi faire des modifications non enregistrées et rouvre un projet enregistré. Le manuel s'ouvre aussi dans la langue choisie. Pour ajouter une autre langue, cliquez sur **Installer une nouvelle langue** : le programme affiche les langues publiées sur son site, télécharge et vérifie le paquet choisi et l’utilise aussitôt, avec le manuel dans la même langue.
- **Thème** : **Sombre**, **Clair** ou **Comme Windows**. Vous pouvez aussi basculer avec le bouton **Thème** de la barre supérieure.
- **Rechercher des mises à jour › Vérifier tous les mois** : **Oui** (par défaut) ou **Non**. La date de la dernière vérification apparaît à côté. Avec **Oui**, le programme vérifie de lui-même à l'ouverture s'il existe une nouvelle version lorsque plus de 30 jours se sont écoulés depuis la dernière vérification. La requête n'envoie que la langue de l'interface et le système d'exploitation ; sans internet, rien n'apparaît.
- **Ouvrir le dernier projet au démarrage**.
- **Dossiers par défaut** : le dossier des projets et le dossier des exportations.
- **Enregistrement automatique** : activer ou désactiver la copie de récupération et définir l'intervalle.

Le nom, la langue, le thème et la préférence de mises à jour sont stockés dans le Registre de Windows, sous `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo`.

### Onglet Performances

![Onglet Performances, avec le matériel détecté.](imagens/fr/desempenho.jpg)

- **Matériel détecté** : affiche le processeur, la mémoire, les cartes graphiques, les disques et si la carte graphique peut décoder et encoder la vidéo. Le programme indique aussi les limites de l'ordinateur et une recommandation d'utilisation.
- **Aperçu** : la **Qualité d'aperçu par défaut** peut être **Automatique**, **Complète**, **1/2 de la résolution** ou **1/4 de la résolution**. En Automatique, le programme choisit selon l'ordinateur et le projet, et réduit la résolution pendant la lecture si l'ordinateur ne suit pas. La **Mémoire pour les images de l'aperçu** définit l'espace utilisé pour garder des images prêtes.
- **Proxies** : **Utiliser les proxies dans l'aperçu s'ils existent** et **Générer automatiquement des proxies pour les vidéos au-delà de 1080p**.
- **Accélération** : **Utiliser la carte graphique pour décoder et encoder la vidéo** et **Effectuer le rendu de la file d'exportation en arrière-plan**.
- **Intelligence artificielle** : le **Périphérique d'IA** peut être **GPU (DirectML), avec repli sur le processeur**, ou **Processeur uniquement**. Avec l'option GPU, si la carte ou le pilote échoue, le modèle est chargé automatiquement sur le processeur. Le bouton **Gérer les modèles…** ouvre la fenêtre des modèles d'IA.

### Onglet Cache

Le cache conserve les miniatures, les formes d'onde, les proxies et les masques d'IA, pour qu'ils n'aient pas à être recalculés. Dans cet onglet, vous voyez l'espace utilisé par chaque zone, définissez la **Limite du cache** en Go (4 Go par défaut) et pouvez utiliser **Appliquer la limite maintenant** ou **Vider le cache**.

Quand la limite est dépassée, les éléments les moins récemment utilisés sont supprimés. Les projets et les médias d'origine ne sont jamais supprimés par le nettoyage du cache.

### Onglet Raccourcis

Cet onglet affiche toutes les actions du programme, regroupées par catégorie. Pour changer un raccourci :

1. Cliquez dans le champ du raccourci.
2. Appuyez sur la nouvelle combinaison de touches.
3. Cliquez sur **Enregistrer**.

Si la combinaison est déjà utilisée par une autre action, le programme vous prévient et ne vous laisse pas enregistrer. Utilisez **Par défaut** sur une action pour revenir au raccourci d'origine, ou **Tout restaurer par défaut** pour annuler toutes les modifications. Les menus affichent toujours le raccourci utilisé.

## Raccourcis clavier

Voici les raccourcis par défaut. Vous pouvez les modifier dans **Outils › Paramètres… › Raccourcis**, sauf ceux de l'enregistrement de l'écran, qui sont fixes.

| Action | Raccourci |
|---|---|
| Nouveau projet | Ctrl+N |
| Ouvrir un projet | Ctrl+O |
| Enregistrer | Ctrl+S |
| Enregistrer sous | Ctrl+Maj+S |
| Importer des médias | Ctrl+I |
| Exporter | Ctrl+E |
| Annuler | Ctrl+Z |
| Rétablir | Ctrl+Y ou Ctrl+Maj+Z |
| Paramètres | Ctrl+, |
| Manuel de l'utilisateur | F1 |
| Assistant virtuel | Maj+F1 |
| Lecture / pause | Espace |
| Plein écran | F11 (Échap ou F11 pour quitter) |
| Image précédente | ← |
| Image suivante | → |
| Reculer d'1 seconde | Maj+← |
| Avancer d'1 seconde | Maj+→ |
| Aller au début | Début |
| Aller à la fin | Fin |
| Coupe précédente | ↑ |
| Coupe suivante | ↓ |
| Scinder le clip à la tête de lecture | S ou Ctrl+K |
| Supprimer | Suppr ou Retour arrière |
| Supprimer et combler l'espace | Maj+Suppr |
| Copier | Ctrl+C |
| Couper | Ctrl+X |
| Coller | Ctrl+V |
| Dupliquer | Ctrl+D |
| Tout sélectionner | Ctrl+A |
| Grouper | Ctrl+G |
| Dissocier | Ctrl+Maj+G |
| Ajouter un marqueur | M |
| Zoom de l'enregistrement d'écran (activer/désactiver) | Ctrl+Alt (un appui) |
| Activer/désactiver l'aimant | N |
| Zoom avant sur la timeline | Ctrl++ (touche plus) |
| Zoom arrière sur la timeline | Ctrl+- (touche moins) |
| Ajuster à la fenêtre | Maj+Z |
| Multicaméra : caméra 1 à 4 | Alt+1 à Alt+4 |
| Arrêter l'enregistrement de l'écran | F10 |
| Fermer la fenêtre d'enregistrement (hors enregistrement) | Échap |

## Confidentialité

Meu Editor de Vídeo est conçu pour fonctionner sur votre ordinateur :

- Vos vidéos, photos, audios, textes et projets sont traités uniquement sur votre ordinateur.
- Les fonctions d'intelligence artificielle s'exécutent aussi sur votre ordinateur. Aucun contenu n'est envoyé sur internet, sauf si vous activez l'IA cloud (voir ci-dessous).
- Le programme ne collecte pas de données d'utilisation et n'envoie pas de télémétrie.
- Le programme ne se met pas à jour tout seul : il vérifie seulement s'il existe une nouvelle version, et vous décidez de l'installer ou non.

Il existe quatre exceptions. Dans **Aide › Rechercher des mises à jour** (et tous les 30 jours, si l'option est activée), le programme interroge son site en envoyant uniquement la langue de l'interface et le système d'exploitation. Quand vous cliquez sur **Installer** dans l'outil **Télécharger des modèles d'IA**, le programme télécharge les fichiers des modèles d'IA depuis les sites officiels de leurs auteurs, à savoir huggingface.co et github.com. Seuls les modèles choisis sont téléchargés, et aucune donnée de votre projet n'est envoyée. Une fois installés, les modèles fonctionnent sans internet. Vous pouvez aussi installer des packs de modèles déjà téléchargés, avec **Installer un pack…**, sans utiliser internet. Lorsque vous ouvrez **Installer une nouvelle langue** dans les **Paramètres**, le programme lit sur son site la liste des langues et télécharge le paquet de la langue choisie ; aucune donnée vous concernant ni concernant votre projet n’est envoyée.

La quatrième exception est l'**IA cloud** du **Centre d'IA**, facultative et désactivée. Seulement après que vous l'avez activée, enregistré la clé d'API d'un fournisseur et confirmé la fenêtre de consentement, le programme envoie au fournisseur choisi exactement ce que cette fenêtre a montré (fichiers, images ou texte), directement à l'adresse du fournisseur, par connexion sécurisée. Le programme n'utilise pas de serveur intermédiaire et ne garde pas la clé en dehors du coffre-fort des identifiants du système. Ce que le fournisseur fait des données (conservation, utilisation) suit ses conditions et sa politique de confidentialité, et la facturation est faite par lui. Vous pouvez désactiver l'IA cloud à tout moment.

Pour voir les licences et les composants tiers utilisés, ouvrez **Aide › À propos de Meu Editor de Vídeo**. Le texte complet des licences se trouve dans **Aide › Licences tierces**.

## Résolution des problèmes

### La fonction d'IA est « Indisponible »

Le modèle de la fonction n'a pas encore été installé. Allez dans **Outils › Modèles d'IA…**, cliquez sur **Télécharger des modèles…**, choisissez les modèles et cliquez sur **Installer**. L'outil installe d'abord les dépendances, s'il y en a. Pour la fonction Supprimer l'arrière-plan, aucune installation n'est nécessaire.

### L'IA cloud n'envoie pas ou la tâche a échoué

Vérifiez, dans le **Centre des IA distantes et dans le cloud**, que le cloud et le fournisseur sont activés, que la clé d'API a été enregistrée (**Fournisseurs**, **Enregistrer la clé**) et que la limite de coût n'est pas atteinte (**Paramètres de l'IA**). Dans **Tâches**, la tâche en échec affiche le motif communiqué par le fournisseur et une piste pour les cas les plus courants, comme un paiement en attente ou une clé refusée. Sans internet, rien n'est facturé et l'éditeur continue de fonctionner. Si la connexion est tombée en plein envoi, la tâche reste incertaine et n'est pas renvoyée automatiquement : vérifiez l'état avant de réessayer.

### L'installation d'un modèle a été interrompue

Ouvrez de nouveau **Télécharger des modèles…** et cliquez sur **Installer**. Le téléchargement reprend là où il s'était arrêté. Si le fichier téléchargé est incomplet ou altéré, il est supprimé et téléchargé à nouveau.

### L'aperçu saccade ou est lent

- En haut du moniteur, dans **Résolution de l'aperçu**, choisissez **1/2** ou **1/4**.
- Activez les proxies, en créant des proxies des grosses vidéos avec **Générer un proxy de montage (540p)**.
- Fermez les autres programmes gourmands pendant le montage.
- Dans **Paramètres › Performances**, vérifiez que l'accélération par carte graphique est activée.

L'exportation utilise toujours la résolution d'origine, donc une vidéo peut saccader dans l'aperçu et quand même s'exporter correctement.

### Un média apparaît comme manquant

Le fichier a été déplacé, renommé ou supprimé. Utilisez **Projet › Localiser les médias manquants…** pour indiquer le nouveau chemin. Pour l'éviter, utilisez **Intégrer les médias au projet** avant de déplacer le projet.

### « Format de fichier non pris en charge »

Le programme ne lit pas ce format. Convertissez le fichier dans un format courant, comme MP4 (vidéo) ou MP3 et WAV (audio), avec un autre programme de conversion, puis importez-le de nouveau.

### L'exportation a échoué

- Lisez le message dans la file de rendu. Il indique la raison.
- Si le message indique un codec incompatible avec le format, choisissez un autre codec ou un autre format.
- Si l'erreur concerne la carte graphique, choisissez l'encodeur **Logiciel (plus compatible)** et exportez de nouveau.
- Si le fichier ne s'ouvre pas sur d'autres appareils, utilisez le modèle **Ordinateurs et portables** ou le format MP4 avec H.264.

### J'ai perdu des modifications après un plantage

À l'ouverture du programme, répondez **Oui** à la question « Récupérer le projet ». Si elle n'apparaît pas, cherchez la sauvegarde du projet, qui se trouve dans le dossier de sauvegardes de l'application, dans `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### Le programme ne s'ouvre pas ou affiche des erreurs

Les journaux de fonctionnement (logs) se trouvent dans le dossier `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. Pour l'ouvrir, utilisez **Aide › Ouvrir le dossier des journaux** (ou appuyez sur Windows + R, collez ce chemin et appuyez sur Entrée). Pour demander de l'aide, envoyez le fichier journal le plus récent avec le texte de **Aide › Informations système…**. Les journaux ne contiennent pas le contenu de vos vidéos. Sous Linux, le dossier est `~/.local/share/MeuEditorDeVideo/logs`.

### Sous Linux, l'enregistrement de l'écran ne fonctionne pas

Sous Linux avec Wayland (par défaut sur Ubuntu et sur Debian avec GNOME), le système ne permet pas aux autres programmes de capturer l'écran : l'enregistrement de l'écran est indisponible (avec un avis) et F10 ne fonctionne qu'avec le programme au premier plan. La caméra et le micro continuent de fonctionner. Pour enregistrer l'écran, fermez la session et, sur l'écran de connexion, choisissez la session **Xorg** (par exemple, « Ubuntu sur Xorg »).

### Questions sur la version installée

Ouvrez **Aide › À propos de Meu Editor de Vídeo** pour voir la version du programme, la licence, les informations de confidentialité et la liste des composants et modèles d'IA utilisés. Dans la même fenêtre, **Visitez notre site web** ouvre le site de Meu Editor de Vídeo dans votre langue et **GitHub** ouvre le code source. Pour contacter le support, utilisez **Aide › Support technique**.
