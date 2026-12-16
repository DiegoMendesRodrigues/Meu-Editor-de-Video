# Benutzerhandbuch — Meu Editor de Vídeo

Dieses Handbuch erklärt, wie Sie Meu Editor de Vídeo installieren, verwenden und einrichten. Es richtet sich an Menschen, die noch nie ein Video geschnitten haben. Die Namen von Menüs und Schaltflächen sind dieselben wie auf dem Bildschirm.

**Fett** gedruckte Texte sind Namen von Menüs, Schaltflächen und Optionen. Das Zeichen › trennt die Ebenen eines Menüs: **Datei › Exportieren…** bedeutet, das Menü Datei zu öffnen und Exportieren zu wählen.

## Neuerungen der Versionen 1.6.0, 1.5.0 und 1.4.1

**Version 1.6.0 (16. Dezember 2026): lokale KI für Farbe, Stimme, Vergrößerung und Masken.** Die lokale KI läuft auf Ihrem Computer und sendet nichts ins Internet; nur die optionale KI-Zentrale nutzt externe Anbieter.

- **Farbe mit KI:** **Farbe automatisch korrigieren**, Farbpaletten mit einem Klick und **Farbe angleichen** im Reiter **Lokale KI › Farbe**; die Bildverbesserung akzeptiert jetzt auch Real-ESRGAN- und APISR-Modelle.
- **Video hochskalieren (4×):** vergrößert den Clipabschnitt mit dem für Ihren Computer gewählten Modell (Grafikkarte oder Prozessor), mit geschätzter Zeit.
- **Stimme:** **Stimme verbessern** und **Stimme verschönern** in Echtzeit, fertige Szenarien nach dem Ton des Clips kalibriert, KI-Rauschreduzierung und Trennung von Stimme und Musik. Der Originalton bleibt auf der Zeitleiste, auf einer stummgeschalteten Spur.
- **Intelligente Masken:** Der **Intelligente Pinsel** zeichnet die Maske eines Objekts mit wenigen Klicks; **Objekt verfolgen** lässt die Maske dem Objekt im Video folgen (und hält an einem Szenenschnitt von selbst an); **Objekt verwenden** wendet Farbe, Unschärfe oder Schwarzweiß nur auf das Objekt oder nur auf den Hintergrund an.
- **Objekt entfernen, Objektfarbe und eigene Ebene:** Mit einer Maske füllt **Objekt entfernen** (MI-GAN) die Lücke mit dem Hintergrund, **Farbe des Objekts korrigieren** korrigiert nur dessen Farbe und **Objekt auf eigener Ebene** bringt es auf eine Spur darüber. Die Verfolgung bekam **Im nächsten Take fortfahren** und eine genauere Zeitschätzung.
- **Mehr visuelle Effekte:** elf neue Effekte in acht Familien (Farbe und Bild, Filmisch, Beleuchtung, Verzerrung und Glitch, Partikel und Ambiente, Bewegung und Kamera, Komposition und Visuelle Verwandlung), mit 59 fertigen Voreinstellungen in den Galerien der Bibliothek: **Duotone**, **Farbe isolieren**, **Tilt-Shift**, **Weichzeichner-Glanz**, **Kino**, **Beleuchtung**, **Digitales Signal**, **Ambiente**, **Kamera**, **Komposition** und **Künstlerischer Stil**. Effekte mit Zufallsverteilung haben einen **Seed**, damit das Ergebnis im Monitor und beim Export gleich ist.
- **Gesichtsaccessoires:** unter **Video › Retuschieren** befestigt der neue Effekt **Gesichtsaccessoires** Brillen, Hüte, eine Krone, Ohren, Schnurrbart, Bart, Clownsnase und Maske am Gesicht (15 2D-Modelle, für das Programm gezeichnet). Das Accessoire folgt dem Gesicht im Video, Bild für Bild.
- **Zoom bei der Bildschirmaufnahme:** Während der Aufnahme vergrößert ein Tipp auf **Ctrl+Alt** den Bildschirm um 25 %, verdoppelt die Größe des Mauszeigers und lässt das Bild der Maus folgen; ein weiterer Tipp stellt den Normalzustand wieder her. Das Aufnahmefenster zeigt die Tastenkürzel vor dem Start an (unter Windows).
- **Drei neue Anbieter für Remote-KI:** **Alibaba** (Wan 3.0, Wan 2.7 und Wan 2.6, mit einem Regionen-Manager), **BytePlus** (Seedance 2.5, 2.0 und 1.0) und **Vidu** (Vidu Q3 Pro, Q3 Turbo und Q3 Pro Fast). Siehe die **Zentrale für Remote- und Cloud-KI**.
- **Schnelleres und sichereres Objekt entfernen:** Das MI-GAN-Modell (etwa 27 MB) füllt den Hintergrund auf der Grafikkarte, in etwa 0,04 s pro Bild, und das Programm warnt, wenn die Verfolgung der Maske vor dem Ende des Clips endet. Der **Virtuelle Assistent** öffnet sich auch in der KI-Zentrale.
- Der **Virtuelle Assistent** antwortet jetzt auch zu den KI: Anbieter, Modelle, Preise und Vergleiche der KI-Zentrale sowie die lokale KI.
- Eine blaue Linie trennt die Abschnitte der Reiter von Eigenschaften, und lange Aufgaben zeigen oben im Bereich einen Fortschrittshinweis.
- **Bilder und Audio mit BytePlus und Vidu:** Neben Videos erzeugen beide Anbieter über die KI-Zentrale jetzt auch Bilder und Audio.
- **Übersichtlichere KI-Zentrale:** Blenden Sie Modelle aus, die Sie nicht verwenden, verfolgen Sie eine Aufgabe weiter, wenn der Anbieter den Abbruch ablehnt, und sehen Sie die Abrechnungseinheiten im Simulator und im Vergleich ausgeschrieben.
- **Der Editor merkt sich, wo Sie waren:** Eigenschaftenbereich, Layout, Zoom und die Texte der KI-Formulare bleiben unverändert, wenn Sie aus der KI-Zentrale zurückkehren.

**Version 1.5.0 (7. Dezember 2026): Remote- und Cloud-KI.** Die größte Neuerung ist die **Zentrale für Remote- und Cloud-KI**. Sie verbindet den Editor mit externen Anbietern künstlicher Intelligenz (OpenAI, Anthropic, fal.ai, Runware, ElevenLabs, WaveSpeedAI, Magnific, HeyGen und Kie.ai), um mit Ihrem eigenen API-Schlüssel Bilder, Videos und Stimmen zu erzeugen und Texte zu schreiben. Sie ist ausgeschaltet, und ohne Ihre Erlaubnis bei jedem Senden verlässt nichts Ihren Computer. Die Einzelheiten finden Sie unter **Zentrale für Remote- und Cloud-KI** im Abschnitt **Künstliche Intelligenz**.

![Modellkatalog, mit den Filtern, der Modellliste und dem Formular des gewählten Modells.](imagens/de/central-catalogo.jpg)

- **Übersicht, Anbieter und Modellkatalog:** Hinterlegen Sie den Schlüssel jedes Anbieters, sehen Sie das Guthaben und filtern Sie die Modelle nach Anbieter, Inhaltsart und danach, was das Modell macht.
- **Preisvergleich und Kostensimulator:** Schätzen Sie die Kosten, bevor Sie irgendetwas senden.
- **Zustimmung bei jedem Senden, Kostenlimits und Verbrauchsverlauf:** Sie sehen, was gesendet wird, kontrollieren Ihre Ausgaben und verfolgen den Verbrauch nach Zeitraum und Anbieter.
- **Aufgaben und Test-Viewer:** Verfolgen Sie die Erzeugung, brechen Sie ab, wenn der Anbieter es erlaubt, und sehen und hören Sie das Ergebnis an, bevor Sie entscheiden, was Sie damit tun.
- **Ergebnisbibliothek:** Jedes abgeschlossene Ergebnis wird nur einmal in den Ordner Library heruntergeladen, mit Miniaturbild, Filtern und Schaltflächen zum Einfügen ins Projekt.
- **Remote-KI im Editor:** Die Registerkarte **Remote-KI** des Eigenschaften-Panels sendet Anfragen an die Remote-KIs, mit dem ausgewählten Clip und Ihren Medien, und legt das Ergebnis automatisch in der Projektbibliothek und auf der Zeitleiste ab.
- **Lokale KI-Modelle:** Das Menü **Werkzeuge › Lokale KI-Modelle** verwaltet die Modelle, die auf Ihrem Computer laufen und weiterhin ohne Internet funktionieren.

**Version 1.4.1 (4. Dezember 2026).**

- Der Download der KI-Modelle versucht es nach einem Netzwerkfehler von selbst erneut und erklärt, was zu tun ist, wenn die Datei nicht mehr online ist.
- Das Sprachfenster (Untertitel und Stimme) übernimmt die Sprache der Oberfläche und enthält Französisch und Deutsch.
- Die Galerien **Filter**, **Effekte** und **Farbe** zeigen Miniaturbilder aus echten Videobildern, und die Registerkarte **Lokale KI** zeigt das Ergebnis von **Hintergrund entfernen**.
- Sechs weitere Sprachen können von der Website installiert werden (Italienisch, Indonesisch, Türkisch, Tagalog, Niederländisch und Dänisch), mit dem Handbuch in derselben Sprache.
- Das Programm läuft unter Windows 11 und Linux (Debian 12 oder neuer, Ubuntu 22.04 oder neuer), mit Paketen für Debian und Ubuntu, Fedora und Arch Linux.
- Der Fehler beim Schließen des Editors wurde behoben, und Texte und Übersetzungen in den sechs Sprachen wurden überarbeitet.

## Erste Schritte

Meu Editor de Vídeo läuft unter Windows 11 (64 Bit) und unter Linux (64 Bit; Debian 12 oder neuer, Ubuntu 22.04 oder neuer). Verwenden Sie unter Windows eine der beiden Installationsdateien:

- **MeuEditorDeVideo-…-Setup.exe**: vollständiges Installationsprogramm. Für die meisten Personen empfohlen.
- **MeuEditorDeVideo-…-x64.msi**: Windows-Installer-Paket für alle, die die Standardinstallation von Windows bevorzugen.

Führen Sie die Datei aus, folgen Sie den Bildschirmen und öffnen Sie das Programm zum Schluss über das Startmenü. Es muss nichts weiter separat installiert werden.

> Wenn Windows die Warnung „Der Computer wurde durch Windows geschützt“ anzeigt, klicken Sie auf „Weitere Informationen“ und dann auf „Trotzdem ausführen“. Diese Warnung erscheint bei Programmen ohne digitales Signaturzertifikat.

Unter **Linux** installieren Sie das Paket **meu-editor-de-video_…_amd64.deb** mit dem Befehl `sudo apt install ./meu-editor-de-video_…_amd64.deb`; apt installiert die benötigten Bibliotheken mit. Öffnen Sie das Programm danach über das Anwendungsmenü oder mit dem Befehl `meu-editor-de-video`. Für die Sprachausgabe von Texten installieren Sie zusätzlich das Paket `espeak-ng`.

### Systemanforderungen

Dies sind die in der Produktspezifikation vorgesehenen Anforderungen:

- **Minimum:** Windows 11 (64 Bit), Prozessor Intel Core i5 oder AMD Ryzen 5, 16 GB RAM, Direct3D-kompatible Grafikkarte und SSD mit mindestens 512 GB.
- **Empfohlen:** Windows 11 (64 Bit), Prozessor Intel Core i7 oder AMD Ryzen 7, 32 GB RAM oder mehr, Grafikkarte NVIDIA RTX oder AMD Radeon mit 8 GB Grafikspeicher oder mehr und NVMe-SSD mit 1 TB oder mehr.

Eine dedizierte Grafikkarte ist nicht zwingend erforderlich, macht aber Vorschau, Export und die Funktionen der künstlichen Intelligenz deutlich schneller.

Unter Linux gelten dieselben Anforderungen an Arbeitsspeicher und Speicherplatz, und die Funktionen der künstlichen Intelligenz laufen auf dem Prozessor.

### Beim Öffnen des Programms

![Willkommensfenster, das beim ersten Start erscheint.](imagens/de/boas-vindas.jpg)

Beim ersten Start (oder wenn eine Einstellung in den Einstellungen des Programms fehlt oder leer ist) erscheint das Fenster **Willkommen bei Meu Editor de Vídeos**. Füllen Sie **Vollständiger Name**, **Systemsprache**, **Design** (Hell, Dunkel oder Wie das Betriebssystem) und **Monatlich nach neuen Updates suchen** (Ja oder Nein) aus und klicken Sie auf **Einstellungen speichern**. Alle Felder sind Pflichtfelder, und das Fenster schließt sich erst nach dem Speichern. Wenn Sie eine andere Sprache wählen, startet das Programm darin neu. Später können Sie die Einstellungen unter **Werkzeuge › Einstellungen… › Allgemein** ändern.

Das Programm öffnet sich direkt im Bearbeitungsbildschirm, mit einem neuen, leeren Projekt namens „Unbenannt“. Wenn es eine Kopie eines Projekts gibt, das nicht ordnungsgemäß geschlossen wurde, fragt das Programm, ob Sie sie wiederherstellen möchten (siehe Abschnitt Speichern, automatisches Speichern und Wiederherstellung).

Die fünf zuletzt geöffneten Projekte erscheinen im Menü **Datei** zwischen Trennlinien. Klicken Sie auf eines, um es zu öffnen. Wenn die Datei verschoben oder gelöscht wurde, weist das Programm darauf hin und entfernt sie aus der Liste.

### Ein Projekt erstellen

![Fenster Neues Projekt mit Vorlage, Name, Ordner und Videoeinstellungen.](imagens/de/criar.jpg)

1. Wählen Sie **Datei › Neues Projekt…**.
2. Geben Sie unter „Projektname“ einen Namen ein.
3. Wählen Sie unter „Projektordner“ den Ordner, in dem das Projekt gespeichert wird (verwenden Sie bei Bedarf **Durchsuchen…**).
4. Wählen Sie eine „Projektvorlage“. Die Vorlagen bringen bereits die empfohlene Auflösung, das Seitenverhältnis und die Bildrate mit. Es gibt Vorlagen für horizontale Videos (Full HD, 4K und Kino), vertikale und quadratische Videos sowie Vorlagen für Plattformen wie YouTube, Instagram, TikTok, WhatsApp und Facebook.
5. Wenn Sie möchten, passen Sie Auflösung, Seitenverhältnis, Bildrate (FPS) und Farbprofil manuell an.
6. Wählen Sie unter „Speicherung der Medien“ eine Option:
   - **Medien verknüpfen (Dateien bleiben, wo sie sind)**: Das Projekt speichert nur den Pfad der Dateien. Das ist am leichtesten, aber die Dateien müssen am selben Ort bleiben.
   - **Medien ins Projekt einpacken (eigenständige .med)**: Die Medien werden in das Projekt kopiert. Verwenden Sie dies, wenn Sie das Projekt auf einen anderen Computer mitnehmen möchten.
7. Klicken Sie auf **Projekt erstellen**.

### Ein vorhandenes Projekt öffnen

![Menü Datei mit Öffnen… und der Liste der zuletzt verwendeten Projekte.](imagens/de/abrir-existente.jpg)

Es gibt drei Möglichkeiten:

- Wählen Sie **Datei › Öffnen…** und wählen Sie die .med-Datei aus.
- Klicken Sie auf eines der zuletzt verwendeten Projekte im Menü **Datei**.
- Doppelklicken Sie im Datei-Explorer auf die .med-Datei. Das Programm öffnet das Projekt automatisch.

## Der Bearbeitungsbildschirm

Nachdem Sie ein Projekt erstellt oder geöffnet haben, erscheint der Bearbeitungsbildschirm. Er ist in Bereiche aufgeteilt:

![Bearbeitungsfenster: Bibliothek, Monitor, Eigenschaften-Bereich und Zeitleiste.](imagens/de/edicao.jpg)

- **Obere Leiste** (oben im Fenster): links die Menüs **Datei**, **Bearbeiten**, **Ansicht**, **Projekt**, **Werkzeuge** und **Hilfe** sowie die Schaltflächen **Speichern**, **Rückgängig** und **Wiederholen**; in der Mitte der Projektname; rechts **Design**, **Render-Warteschlange**, **Exportieren** und die Schaltflächen zum Minimieren, Maximieren und Schließen des Fensters. Ziehen Sie die Leiste, um das Fenster zu verschieben, und doppelklicken Sie darauf, um es zu maximieren oder wiederherzustellen.
- **Medienbibliothek** (links): Oben befinden sich die Registerkarten Medienbibliothek, Videos, Bilder, Audio, Grafikelemente, Texte, Übergänge, Effekte und Farbe. Bewegen Sie die Maus über eine Registerkarte, um den vollständigen Namen zu sehen. Importierte Medien erscheinen in einem Raster mit Miniaturbild und Dauer.
- **Vorschau** (Mitte oben): zeigt das Ergebnis des Videos. Oben befinden sich die Vorschauauflösung, die Schaltfläche Proxy und die Schaltfläche **Monitor maximieren**, mit der die Vorschau Bibliothek und Zeitleiste überdeckt (das Eigenschaftenfeld bleibt sichtbar; klicken Sie erneut, um wiederherzustellen); unten die Positionsleiste (ziehen, um zu einer beliebigen Stelle zu springen), die Schaltflächen für Wiedergabe, Pause und Einzelbild, die Lautstärke, die Bildaufnahme (speichert das aktuelle Bild als PNG oder JPEG in Projektauflösung; auch unter **Datei › Aktuelles Bild exportieren…**) und der Vollbildmodus.
- **Eigenschaften** (rechts): zeigt die Informationen und Einstellungen des ausgewählten Elements. Sie sind in Registerkarten aufgeteilt: **Projekt** (Auflösung, Bildrate, Dauer, Anzahl der Medien und Clips, Datei), **Medium**, **Video**, **Text**, **Komposition**, **Lokale KI**, **Remote-KI**, **Audio**, **Effekte**, **Farbe** und **Verlauf**. Unten rechts öffnen die Verknüpfungen **Benutzerhandbuch** und **Virtueller Assistent** die Hilfe mit einem Klick.
- **Zeitleiste** (unten): Hier setzen Sie das Video zusammen. Jede horizontale Zeile ist eine Spur. Direkt darüber befindet sich eine Symbolleiste.

> Wenn der Projektname die Markierung „● nicht gespeichert“ trägt, gibt es Änderungen, die noch nicht gespeichert wurden. Verwenden Sie **Datei › Speichern** oder Strg+S.

### Das Eigenschaften-Panel einklappen und öffnen

![Eingeklapptes Eigenschaften-Panel: nur die Leiste mit den Symbolen der Registerkarten, rechts.](imagens/de/painel-recolhido.jpg)

Das Eigenschaften-Panel rechts kann eingeklappt bleiben: An seiner Stelle erscheint eine schmale Leiste nur mit den Symbolen der Registerkarten (Projekt, Medium, Video, Text, Komposition, Lokale KI, Remote-KI, Audio, Effekte, Farbe, Verlauf) und unten den Verknüpfungen **Benutzerhandbuch** und **Virtueller Assistent**. Das Programm startet so, und bei eingeklapptem Panel gewinnen Vorschau und Zeitleiste Platz.

- **Einklappen:** Klicken Sie bei geöffnetem Panel oben rechts auf die Schaltfläche **»**. (Im Layoutmodus **Video** lässt sich das Panel nicht einklappen.)
- **Wieder öffnen:** Klicken Sie oben in der Leiste auf die Schaltfläche **«**; das Panel erscheint wieder in seiner früheren Breite.
- **Direkt auf einer Registerkarte öffnen:** Klicken Sie auf das Symbol der gewünschten Registerkarte (zum Beispiel **Farbe**), und das Panel öffnet sich darauf. **Benutzerhandbuch** und **Virtueller Assistent** öffnen die Hilfe, ohne das Panel zu erweitern.

### Menüs

![Geöffnetes Menü Werkzeuge in der Menüleiste des Editors.](imagens/de/menus.jpg)

- **Datei**: neues Projekt, **neu aus Vorlage**, öffnen, Medien importieren, Bildsequenz importieren, speichern, speichern unter, Sicherungskopie erstellen, exportieren, Render-Warteschlange, aktuelles Bild exportieren (PNG oder JPEG) und die fünf zuletzt verwendeten Projekte.
- **Bearbeiten**: Rückgängig und Wiederholen; alles auswählen; teilen; **Schnitte zusammenfügen** (macht eine Teilung rückgängig: Klicken Sie auf das Lineal über der Schnittstelle; nur verfügbar, wenn beide Seiten die Fortsetzung desselben Mediums ohne unterschiedliche Einstellungen sind); ausschneiden, kopieren, an der Abspielposition einfügen und duplizieren; löschen, löschen und Lücke schließen (nur auf der Spur des Clips) und **löschen und zusammenfügen** (schließt die Lücke auf allen Spuren und hält sie synchron; gesperrte Spuren bewegen sich nicht, und der Vorgang wird abgelehnt, wenn ein Clip einer anderen Spur einen Teil des entfernten Abschnitts belegt).
- **Ansicht**:
  - **Layoutmodus**: **Standard**; **Zeitleiste** (die Zeitleiste nimmt die volle Breite ein); **Video** (der Monitor nimmt die rechte Hälfte in voller Höhe ein).
  - **Wiedergabequalität**: Automatisch, Voll, 1/2 oder 1/4.
  - **Zoomstufe des Videos**: Anpassen (passt in den Monitor) oder 10 % bis 400 %; oberhalb der Monitorgröße erscheinen Bildlaufleisten.
  - **Wiedergabe/Pause**, **Stopp** (springt zu der Stelle zurück, an der die Wiedergabe begann) und **Bereich für Schleifenwiedergabe** (wiederholt die Auswahl der Zeitleiste oder, ohne Auswahl, das ganze Projekt).
  - **Lineal**: Lineale in Videopixeln oben und links vom Bild.
- **Projekt**: Medien ins Projekt einpacken, **automatisch neu ausrichten**, **als Vorlage speichern**, **Einstellungsebene**, **verschachtelter Clip**, **geteilter Bildschirm**, **Multikamera** und fehlende Medien suchen (siehe [Einstellungsebenen, verschachtelte Clips, geteilter Bildschirm und Multikamera](#einstellungsebenen-verschachtelte-clips-geteilter-bildschirm-und-multikamera)).
  - **Als Vorlage speichern…** legt eine Kopie des gespeicherten Projekts in Ihren Vorlagen ab. **Datei › Neu aus Vorlage…** wählt eine Vorlage (Ihre eigene oder aus einem Paket), fragt, wo das neue Projekt gespeichert werden soll, und öffnet die Kopie; die Vorlage bleibt unverändert.
  - **Automatisch neu ausrichten…** ändert das Format des Projekts (9:16 für Reels, TikTok und Shorts; 1:1; 4:5; 16:9) und positioniert jeden Video- und Bildclip neu, sodass er das neue Bild ausfüllt. Wählen Sie unter **Verfolgen** **Gesicht**, **Ganzer Körper** oder **Bildmitte**. Um die Person zu verfolgen, verwendet das Programm das Modell zur Hintergrundentfernung und erstellt Positions-Keyframes, die Sie später auf der Registerkarte Video anpassen können. Texte bleiben unverändert. Der Fortschritt erscheint auf der Registerkarte **Lokale KI**, und alles lässt sich mit einem einzigen Strg+Z rückgängig machen.
- **Werkzeuge**: Audiomixer, Untertitel-Editor, Untertitel importieren und exportieren, **Text zu Sprache**, **Medien analysieren**, **Bildschirm, Webcam und Mikrofon aufnehmen**, **Inhaltspakete**, KI-Modelle und Einstellungen.
  - **Bildschirm, Webcam und Mikrofon aufnehmen…** nimmt den Desktop, eine Webcam in einer Bildschirmecke und den Ton eines Mikrofons gleichzeitig in eine MP4-Datei auf. Bei mehreren Monitoren wählen Sie unter **Aufzunehmender Bildschirm**, welcher Bildschirm aufgenommen wird (oder alle). Wählen Sie dann unter **Was aufnehmen** entweder **Ganzer Bildschirm** oder **Nur ein Fenster**; im zweiten Fall wählen Sie unter **Aufzunehmendes Fenster** eines der auf dem gewählten Bildschirm geöffneten Fenster (minimierte Fenster werden nicht angezeigt; lassen Sie es während der Aufnahme geöffnet und sichtbar). Die Webcam nimmt ein Zehntel der Breite des aufgenommenen Bildschirms ein. Wenn Sie auf **Aufnehmen** klicken, wird das Programm minimiert, und vor dem Start der Aufnahme erscheint in der Bildschirmmitte ein Countdown 5, 4, 3, 2, 1. Zum Beenden drücken Sie **F10** (funktioniert mit jedem Programm im Vordergrund); das Programm erscheint wieder. Die Aufnahme landet im Ordner **Aufnahmen** (neben dem Projekt oder unter Videos › Meu Editor de Vídeo), in der Bibliothek (Kategorie Aufnahmen) und, wenn die Option aktiviert ist, an der Abspielposition in der Zeitleiste. Ohne Bildschirm wird nur die Webcam aufgenommen. Unter Linux mit Wayland kann der Bildschirm nicht aufgenommen werden, und F10 funktioniert nur, wenn das Programm im Vordergrund ist. **Zoom während der Aufnahme (Windows):** Tippen Sie bei laufender Aufnahme einmal auf **Ctrl+Alt** (beide Tasten zusammen, ohne weitere Taste), um den Bildschirm um 25 % zu vergrößern: Der Mauszeiger wird doppelt so groß, bleibt in der Mitte des vergrößerten Bildes und das Bild folgt der Maus. Ein weiterer Tipp stellt den Normalzustand wieder her. Der Zoom wird in die aufgenommene Datei übernommen. Die Tasten werden vor der Aufnahme im Fenster angezeigt und können unter **Einstellungen › Tastenkürzel** geändert werden.
  - **Inhaltspakete…** installiert, exportiert und entfernt Pakete mit Stickern, Titeln und Projektvorlagen (.medpack-Dateien). Ein Paket ist ein ZIP mit den Ordnern `figurinhas` (PNG, GIF, WebP, JPEG oder SVG), `titulos` (.medtitle) und `modelos` (.med) und optional einer `pacote.json` mit dem Namen (zum Beispiel `{"nome": "Sommerfest"}`). Elemente, die Sie selbst speichern, landen im Paket **Meine Elemente**; verwenden Sie **Exportieren…**, um es zu teilen.
  - **Text zu Sprache…** verwandelt einen Text mit den auf dem Computer installierten Stimmen in eine Sprachaufnahme, ohne Internet. Geben Sie den Text ein, wählen Sie **Stimme** und **Geschwindigkeit** und klicken Sie auf **Erzeugen und einfügen**: Das Audio kommt in die Bibliothek (Kategorie Sprecher) und wird an der Abspielposition eingefügt, auf der ersten freien Audiospur oder auf einer neuen Spur namens Sprecher. Für weitere Stimmen installieren Sie diese unter **Windows-Einstellungen › Zeit und Sprache › Spracherkennung**. Unter Linux verwendet die Sprachausgabe espeak-ng (installieren Sie das Paket `espeak-ng`).
  - **Medien analysieren** versieht alle Medien der Bibliothek mit Schlagwörtern: Typ, Ausrichtung (horizontal, vertikal, quadratisch), Auflösung (HD, Full HD, 4K), Dauer (kurz, lang) und Ton. Mit installierten Modellen außerdem **Sprache** oder **ohne Sprache**, die Anzahl der **Szenen** und **Person** oder **ohne Personen**. Die Schlagwörter erscheinen, wenn Sie die Maus über das Medium bewegen, und das Feld **Suchen…** der Bibliothek durchsucht sie ebenfalls.
- **Hilfe**: **Benutzerhandbuch** (F1), **Virtueller Assistent** (Umschalt+F1), **Tastenkombinationen…**, **Systeminformationen…**, **Protokollordner öffnen**, **Lizenzen von Drittanbietern**, **Über Meu Editor de Vídeo**, **Technischer Support** (öffnet die Support-Seite im Browser, in der Sprache des Programms), **Nach Updates suchen** (fragt über das Internet ab, ob die veröffentlichte Version der installierten entspricht, und zeigt je nachdem, ob sie gleich oder verschieden ist, „Sie haben die neueste Version!“ oder das Fenster **Neue Version verfügbar** mit Version, Sprachen, unterstützten Systemen, Autor und den Download-Links im Microsoft Store und auf der Website AplicativosIA.Online; ein Klick auf **Dieses Fenster schließen** speichert das Datum der Prüfung). In **Über Meu Editor de Vídeo** öffnet das LinkedIn-Symbol das Profil des Autors im Browser. Dort finden Sie auch die Links **Besuchen Sie unsere Website** (die Website des Programms in der Sprache der Oberfläche) und **Meu Editor de Vídeo auf GitHub besuchen** (der Quellcode).

Das **Benutzerhandbuch** öffnet dieses Handbuch im Programm, ohne Internet. Die Liste links führt zu jedem Thema, und Strg+F sucht nach einem Wort. Das Fenster kann während der Bearbeitung geöffnet bleiben.

**Tastenkombinationen…** zeigt die verwendeten Tastenkombinationen, auch die von Ihnen geänderten. **Systeminformationen…** zeigt Version, Windows, Prozessor, Arbeitsspeicher, Grafikkarte, KI-Modelle und die Programmordner; die Schaltfläche **Kopieren** legt alles in die Zwischenablage, nützlich, wenn Sie um Hilfe bitten.

## Medien importieren

Importieren heißt, die Dateien ins Projekt zu holen, die Sie verwenden möchten, etwa Videos, Fotos, Musik und Aufnahmen. Die Originaldateien werden nicht verändert.

### Unterstützte Formate

![Medienbibliothek mit Auflösung und Bildrate jeder Datei.](imagens/de/formatos.jpg)

- **Video**: MP4, M4V, MOV, MKV, WebM, AVI, WMV, FLV, MPG und MPEG, M2TS, MTS, TS, 3GP, OGV, MXF und VOB.
- **Audio**: MP3, WAV, AAC, M4A, FLAC, OGG, OGA, Opus, WMA, AIFF, AIF, AC3 und AMR.
- **Bild**: JPG und JPEG, PNG, BMP, TIF und TIFF, WebP, TGA, JFIF und SVG.
- **Animiertes GIF**: GIF.
- **Bildsequenz**: eine Reihe nummerierter Fotos, etwa foto_0001.png, foto_0002.png und so weiter.

Dateien in anderen Formaten werden mit der Meldung „Nicht unterstütztes Dateiformat.“ abgelehnt.

### So importieren Sie

![Editor mit der Medienbibliothek und der Schaltfläche Medien importieren.](imagens/de/importar.jpg)

1. Klicken Sie im Bibliotheksbereich auf **Medien importieren** oder verwenden Sie **Datei › Medien importieren…** (Tastenkombination Strg+I).
2. Wählen Sie eine oder mehrere Dateien aus und bestätigen Sie.
3. Verfolgen Sie den Fortschritt. Die Meldung „3 von 10 werden importiert“ zeigt, wie viele Dateien bereits gelesen wurden.

Sie können auch Dateien oder Ordner aus dem Datei-Explorer ziehen und auf der Medienbibliothek ablegen. Wenn sich die Datei über dem richtigen Bereich befindet, erscheint der Hinweis „Zum Importieren ablegen“.

Für eine Bildsequenz verwenden Sie **Datei › Bildsequenz importieren…**. Das Programm erkennt die Nummerierung automatisch.

Jedes importierte Medium erhält ein Miniaturbild. Wenn Sie ein Medium auswählen, zeigt die Registerkarte **Medium** der Eigenschaften Dauer, Auflösung, Bildrate und weitere Daten der Datei.

### Die Bibliothek organisieren

![Kontextmenü eines Mediums in der Bibliothek.](imagens/de/organizar.jpg)

- Verwenden Sie das Feld **Suchen…**, um ein Medium nach Name, Kategorie oder den unter **Werkzeuge › Medien analysieren** erstellten Schlagwörtern zu finden (zum Beispiel „Sprache“, „Person“ oder „vertikal“).
- Klicken Sie mit der rechten Maustaste auf ein Medium, um **Umbenennen…**, **Kategorie festlegen…**, **Kategorie entfernen**, **Zur Zeitleiste hinzufügen** oder **Aus dem Projekt entfernen** auszuwählen.
- Das Entfernen eines Mediums aus dem Projekt löscht die Datei nicht vom Computer.

### Fehlende Medien

![Hinweis auf fehlende Medien mit den Schaltflächen Suchen… und In Ordner suchen…](imagens/de/ausente.jpg)

Wenn eine Datei verschoben, umbenannt oder gelöscht wurde, zeigt das Projekt beim Öffnen die Warnung „Einige Medien des Projekts wurden nicht gefunden“. Die Warnung erscheint auch in der Statusleiste als „Fehlende Medien“, mit der Anzahl der betroffenen Medien. So beheben Sie das:

1. Klicken Sie auf **Suchen…**, um die Datei anzugeben, oder auf **In Ordner suchen…**, damit das Programm in den von Ihnen gewählten Ordnern und Unterordnern sucht.
2. Wenn Sie sie jetzt nicht suchen möchten, klicken Sie auf **Ohne die Medien fortfahren**. Die Abschnitte werden als fehlend markiert und können später gesucht werden.

Sie können dieses Fenster jederzeit über **Projekt › Fehlende Medien suchen…** öffnen. In einem aus dem Internet heruntergeladenen Projekt sucht das Programm keine Medien und LUTs auf einem anderen Computer im Netzwerk, denn schon die Anfrage an diesen Computer würde ihm Ihre Windows-Anmeldedaten senden: Solche Medien erscheinen als fehlend, und solche LUTs werden deaktiviert. Wenn Sie der Herkunft des Projekts vertrauen, suchen Sie die Medien in diesem Fenster und aktivieren Sie die LUTs im Bereich **Eigenschaften** wieder.

Um dieses Problem beim Mitnehmen des Projekts auf einen anderen Computer zu vermeiden, verwenden Sie **Projekt › Medien ins Projekt einpacken…**. Damit werden die Medien in die Projektdatei kopiert.

### Proxys (leichte Versionen zum Bearbeiten)

Ein Proxy ist eine leichte Kopie eines großen Videos in 540p, die nur dazu dient, die Vorschau flüssiger zu machen. Der Export verwendet immer die Originaldatei.

- Um einen Proxy zu erstellen, klicken Sie mit der rechten Maustaste auf das Video in der Bibliothek und wählen **Bearbeitungsproxy erzeugen (540p)**.
- Um einen Proxy zu löschen, wählen Sie **Proxy löschen**.
- Im Monitor schaltet die Option **Proxys in der Vorschau verwenden** die Verwendung der Proxys ein oder aus.
- Unter **Werkzeuge › Einstellungen…** können Sie festlegen, dass Proxys für Videos über 1080p automatisch erzeugt werden.

## Bearbeiten in der Zeitleiste

In der Zeitleiste wird das Video von links nach rechts zusammengesetzt. Die **Abspielposition** (eine senkrechte Linie) zeigt den Zeitpunkt, der in der Vorschau zu sehen ist. Die Medienstücke auf den Spuren heißen Clips.

### Medien in die Zeitleiste einfügen

![Video-, Audio- und Textclips auf den Spuren der Zeitleiste.](imagens/de/colocar.jpg)

- Ziehen Sie ein Medium aus der Bibliothek auf eine Spur.
- Oder wählen Sie das Medium in der Bibliothek aus und klicken Sie in der Symbolleiste auf **Zur Zeitleiste hinzufügen**. Bilder und Audio werden an der Abspielposition eingefügt: Ein Bild kommt auf eine freie Bildspur, sonst auf eine leere Videospur; Audio kommt auf eine an dieser Stelle freie Audiospur. Passt keine, legt das Programm eine neue Spur an.

### Verschieben, trimmen und teilen

![Kontextmenü eines Clips mit Teilen, Geschwindigkeit… und Löschen und Lücke schließen.](imagens/de/mover.jpg)

- **Verschieben**: Ziehen Sie den Clip an eine andere Stelle der Spur oder auf eine andere Spur desselben Typs.
- **Anfang oder Ende trimmen**: Ziehen Sie den Rand des Clips, um den verwendeten Abschnitt zu kürzen oder zu verlängern.
- **Teilen**: Setzen Sie die Abspielposition an die gewünschte Stelle und klicken Sie in der Symbolleiste auf **Teilen** oder drücken Sie S. Der Clip wird an dieser Stelle in zwei Teile geschnitten.
- **Schnitte zusammenfügen** (Menü Bearbeiten): fügt die beiden Teile eines geteilten Clips wieder zusammen. Setzen Sie die Abspielposition auf die Schnittstelle; das funktioniert nur, wenn beide Teile die Fortsetzung desselben Mediums ohne unterschiedliche Einstellungen sind.
- **Löschen**: Wählen Sie den Clip aus und drücken Sie Entf. Sie können auch die Schaltfläche **Auswahl löschen** verwenden.
- **Löschen und Lücke schließen**: löscht den Clip und zieht die folgenden Clips nach, um die Lücke zu füllen. Verwenden Sie Umschalt+Entf.
- **Zuschneiden und vergrößern**: Wählen Sie einen Video- oder Bildclip aus und klicken Sie auf die Zuschneiden-Schaltfläche in der Schaltflächenleiste der Zeitleiste. Ziehen Sie im sich öffnenden Fenster im Bild, um den Bereich zu markieren, der im Video bleiben soll: Ziehen Sie innerhalb des Bereichs, um ihn zu verschieben, nutzen Sie die Griffe an Ecken und Kanten, um die Größe zu ändern, oder ziehen Sie außerhalb, um einen neuen zu zeichnen. Mit der Zeitleiste im Fenster wählen Sie ein Referenzbild im Clip. Unter **Seitenverhältnis** wählen Sie **Frei**, das Verhältnis des Projekts, das ursprüngliche oder ein festes (16:9, 9:16, 1:1, 4:3, 3:4, 4:5); bei festem Verhältnis ändern nur die Ecken die Größe. **Größe** zeigt den Bereich in Videopixeln. Wenn Sie auf **Anwenden** klicken, wird der markierte Bereich vergrößert, bis er das Bild füllt, zentriert; weicht sein Verhältnis vom Projekt ab, bleiben Balken. Drehung sowie Positions- und Skalierungs-Keyframes des Clips werden entfernt, die Projektgröße ändert sich nicht. **Zurücksetzen** kehrt zum ganzen Bild zurück. Strg+Z macht es rückgängig.
- **Einfachen Text hinzufügen**: Die Schaltfläche **T** in der Schaltflächenleiste der Zeitleiste erstellt an der Abspielposition einen einfachen Text und öffnet den Eigenschaften-Reiter **Text**, damit Sie ihn eingeben und formatieren können.
- **Zeichenwerkzeuge**: Die Formen-Schaltfläche öffnet ein Menü mit **Rechteck**, **Pfeil**, **Ellipse**, **Dreieck**, **Linie** und **Polygon**. Die gewählte Form wird an der Abspielposition für 5 Sekunden auf einer freien Grafikspur eingefügt, und der Eigenschaften-Reiter **Video** öffnet sich, um Größe, Farbe und Kontur anzupassen.
- **Kopieren, ausschneiden, einfügen und duplizieren**: Verwenden Sie Strg+C, Strg+X, Strg+V und Strg+D. Beim Einfügen landet der Clip an der Abspielposition.

### Magnet und Ripple-Bearbeitung

![Werkzeugleiste der Zeitleiste mit eingeschaltetem Magnetfang.](imagens/de/ima.jpg)

- **Ausrichtungsmagnet** (Taste N): Wenn er aktiviert ist, „rastet“ der Clip an den Rändern anderer Clips und an der Abspielposition ein, sodass sich Teile leicht ohne Lücken aneinanderfügen lassen. Die Schaltfläche befindet sich in der Symbolleiste.
- **Ripple-Bearbeitung**: Wenn sie aktiviert ist, schiebt das Verschieben oder Trimmen eines Clips die folgenden Clips mit, ohne Lücken zu hinterlassen.

### Spuren

![Geöffnete Schaltfläche Spur hinzufügen mit den Spurtypen.](imagens/de/trilhas.jpg)

Spuren sind die horizontalen Zeilen der Zeitleiste. Um eine Spur hinzuzufügen, klicken Sie auf die Schaltfläche **Spur hinzufügen** und wählen den Typ (jede neue Spur, ob von Ihnen oder vom Programm angelegt, wird ganz oben über allen anderen Spuren eingefügt):

- **Videospur**
- **Audiospur**
- **Bildspur**
- **Textspur**
- **Untertitelspur**
- **Effektspur**

Jede Spur hat im Kopf links drei Schaltflächen:

- **Ausblenden**: blendet die Spur in der Vorschau aus.
- **Stumm**: schaltet die Audiospur stumm.
- **Sperren**: verhindert Änderungen an der Spur, damit Fertiges nicht verändert wird.

Klicken Sie mit der rechten Maustaste auf den Spurnamen, um **Spur umbenennen…** oder **Spur entfernen** zu wählen. Um die Reihenfolge der Spuren zu ändern, ziehen Sie den Namen einer Spur nach oben oder unten (oder verwenden Sie **Spur nach oben verschieben** und **Spur nach unten verschieben** im selben Menü). Die oberste Spur erscheint vorne.

### Gruppieren und verknüpfen

- **Gruppieren** (Strg+G): fasst mehrere Clips zusammen, damit sie sich gemeinsam bewegen. Verwenden Sie **Gruppierung aufheben** (Strg+Umschalt+G), um sie zu trennen.
- **Audio und Video verknüpfen**: lässt den Ton eines Videos dem Video folgen. Verwenden Sie **Verknüpfung von Audio und Video aufheben**, um sie zu trennen.

### Clipgeschwindigkeit

Klicken Sie mit der rechten Maustaste auf den Clip und wählen Sie **Geschwindigkeit…**, um ihn schneller oder langsamer zu machen. Auf der Registerkarte **Video** der Eigenschaften reicht die Liste der Geschwindigkeiten von 0,25× (Zeitlupe) bis 8× (Zeitraffer).

### Clips aktivieren und deaktivieren

![Deaktivierter Clip in der Zeitleiste, abgeblendet und mit dem Symbol ⊘.](imagens/de/ativar.jpg)

Klicken Sie mit der rechten Maustaste auf den Clip und wählen Sie **Clip aktivieren/deaktivieren**. Ein deaktivierter Clip bleibt in der Zeitleiste (abgeblendet und mit dem Symbol ⊘), ist aber bei Wiedergabe und Export weder zu sehen noch zu hören.

### Einstellungsebenen, verschachtelte Clips, geteilter Bildschirm und Multikamera

![Menü Projekt mit Einstellungsebene, verschachteltem Clip, geteiltem Bildschirm und Multicam.](imagens/de/camadas.jpg)

- **Einstellungsebene** (**Projekt › Einstellungsebene hinzufügen**): erstellt an der Abspielposition einen 5-Sekunden-Clip auf einer Effektspur. Die darauf angewendeten Effekte und Farbkorrekturen gelten für **alle darunterliegenden Spuren**, solange der Clip dauert. Wählen Sie die Ebene aus und fügen Sie auf den Registerkarten **Effekte** und **Farbe** Effekte hinzu. Die Deckkraft der Ebene dosiert den Effekt, und Masken begrenzen den Bereich. Dehnen oder verschieben Sie die Ebene wie jeden Clip.
- **Verschachtelter Clip** (**Projekt › Verschachtelten Clip erstellen…** oder Kontextmenü): fasst die ausgewählten Clips (mit ihrem verknüpften Audio) zu einem einzigen Clip zusammen, der sich als Ganzes verschieben, schneiden und mit Effekten versehen lässt. Die ursprünglichen Spuren und Positionen bleiben darin erhalten. **Verschachtelten Clip auflösen** bringt die Clips zurück in die Zeitleiste, auf neue Spuren, nur mit dem Abschnitt, den der verschachtelte Clip zeigte. Der Ton des verschachtelten Clips folgt der Geschwindigkeit, der Geschwindigkeitskurve (Time Warp) und der Umkehrung des verschachtelten Clips selbst, wie der Ton eines gewöhnlichen Clips.
- **Geteilter Bildschirm** (**Projekt › Geteilter Bildschirm**): Wählen Sie 2 bis 4 Video- oder Bildclips aus, jeden auf einer anderen Spur, und wählen Sie ein Layout: **2 nebeneinander**, **2 übereinander**, **3 Spalten**, **3 Streifen**, **1 groß und 2 klein** oder **4 im Raster**. Jeder Clip (in der Reihenfolge der Spuren, von oben nach unten) wird vergrößert, um seinen Teil des Bildes auszufüllen, und der Überstand wird beschnitten. Passen Sie Position und Zuschnitt anschließend auf der Registerkarte Video an.
- **Multikamera** (**Projekt › Multikamera**): Legen Sie jede Kamera auf eine Videospur, synchronisiert (zum Beispiel mit **Über Audio synchronisieren**). Während der Wiedergabe oder im Stillstand wählen Sie **Kamera 1** bis **Kamera 4** (Alt+1 bis Alt+4, mit dem Fokus auf der Zeitleiste), um diese Kamera **ab der Abspielposition** zu zeigen: Das Programm schneidet alle Kameras an der Abspielposition und deaktiviert die anderen. Kamera 1 ist die oberste Videospur mit einem Clip an der Abspielposition. Der Ton ändert sich nicht.

### Clipfarbe

Um Clips optisch zu kennzeichnen, wählen Sie einen oder mehrere Clips aus, klicken mit der rechten Maustaste und wählen **Clipfarbe**. Die Farbe wird im Projekt gespeichert und kann mit Strg+Z rückgängig gemacht werden. Wählen Sie **Automatisch (nach Typ)**, um zur Standardfarbe zurückzukehren (Video, Bild, Audio oder Text).

Projekte mit Clipfarben verwenden das Format 1.3. Frühere Versionen des Programms öffnen diese Projekte mit einer Warnung und ignorieren die Farben.

### Marker

Marker sind Merkzeichen im Zeitlineal, nützlich, um wichtige Stellen zu notieren, etwa den Beginn eines Redebeitrags.

- Setzen Sie die Abspielposition und klicken Sie auf **Marker hinzufügen** oder drücken Sie M.
- Klicken Sie mit der rechten Maustaste auf den Marker, um **Marker umbenennen…** oder **Marker entfernen** zu wählen.

### Zeitleisten-Zoom

Verwenden Sie die Zoom-Schaltflächen in der Symbolleiste oder die Tastenkombinationen:

- Vergrößern: Strg + Plustaste (oder + auf dem Ziffernblock)
- Verkleinern: Strg + Minustaste (oder - auf dem Ziffernblock)
- An Fenster anpassen: Umschalt+Z

### Rückgängig und Wiederholen

- **Rückgängig** (Strg+Z) und **Wiederholen** (Strg+Y oder Strg+Umschalt+Z) gehen durch die letzten Aktionen zurück und vor.
- Die Registerkarte **Verlauf** in den Eigenschaften zeigt die Liste der ausgeführten Aktionen. Klicken Sie auf eine, um das Projekt auf diesen Stand zurückzusetzen.

### Im Video navigieren

- Leertaste: Wiedergabe oder Pause.
- Pfeiltasten links und rechts: ein Bild zurück oder vor.
- Umschalt mit den Pfeiltasten: eine Sekunde zurück oder vor.
- Auf und ab: zum vorherigen und zum nächsten Schnitt.
- Pos1 und Ende: zum Anfang und zum Ende.

## Visuelle Effekte, Text und Übergänge

Um einen Effekt anzuwenden, wählen Sie den Clip in der Zeitleiste aus und verwenden die Registerkarten der Eigenschaften. Sie können auch die Bereiche der Bibliothek wie **Effekte**, **Farbe** und **Übergänge** verwenden: Doppelklicken Sie auf ein Element, um es an der Abspielposition oder auf den ausgewählten Clip anzuwenden, oder verwenden Sie die Schaltfläche **Auf ausgewählten Clip anwenden**. Effekte und Übergänge gelten auch für Bilder, Sticker und Texte, und die Registerkarte **Farbe** passt die Farben von Bildern und Stickern an. Wenn Sie einen Clip einfügen, öffnet sich der Eigenschaftenbereich von selbst auf der passenden Registerkarte: **Text** für Texte, **Video** für Videos, Bilder und Sticker und **Audio** für Audio.

![Übergangsbibliothek neben Monitor und Zeitleiste.](imagens/de/transicoes.jpg)

Der Bereich **Effekte** der Bibliothek zeigt fertige Videoeffekte als Miniaturen, nach Kategorien geordnet (wählen Sie die Kategorie in der Liste über den Miniaturen): **Trends**, **Intros**, **Outros**, **Liebe**, **Party**, **Rahmen**, **Hervorheben**, **Verzerrung**, **Glitch**, **Flackern**, **Grunge**, **Lupe**, **Licht**, **Retro**, **Wackeln**, **Dias**, **Geteilter Bildschirm**, **Timer**, **Sucher** und **Werkzeuge** (Weichzeichnen, Schärfen, Vignette, Chroma Key und die übrigen Grundeffekte). Jede Miniatur zeigt den Effekt, angewendet auf ein echtes Videobild; bei Bewegungseffekten wie **Wackeln** überlagert die Miniatur benachbarte Zeitpunkte, um die Bewegung anzudeuten. Die Effekte werden über die Zeit des Clips animiert: **Intros** blenden das Video am Clipanfang ein, **Outros** blenden es am Ende aus und der **Timer** folgt der Cliplänge. Nach dem Anwenden erscheint der Effekt auf der Registerkarte **Effekte** der Eigenschaften, wo Sie Stil, Intensität, Geschwindigkeit, Farbe und weitere Einstellungen wählen.

Der Bereich **Filter** der Bibliothek (neben **Effekte**) bietet fertige Looks, die Farbe, Stimmung und Stil eines Videos oder Bildes auf einmal ändern, ohne jede Einstellung einzeln anzupassen. Wählen Sie die Kategorie in der Liste über den Miniaturen: **Einfach**, **Empfohlen**, **Monochrom**, **Lifestyle**, **Filmisch**, **Retro**, **Frühling**, **Innenräume**, **Nacht** und **Kreativ**. Jede Miniatur zeigt den Filter, angewendet auf ein echtes Videobild eines Strands. Wählen Sie den Clip aus und doppelklicken Sie auf den Filter (oder verwenden Sie **Auf ausgewählten Clip anwenden**). Ein Filter besteht aus normalen Effekten (Farbanpassungen, Kurven, Farbräder, Vignette, Körnung, weiches Leuchten), die auf der Registerkarte **Effekte** der Eigenschaften erscheinen, wo Sie jeden einzeln anpassen oder entfernen können.

### Registerkarte Video

![Registerkarte Video der Clip-Eigenschaften mit Transformation und 3D.](imagens/de/aba-video.jpg)

Diese Registerkarte bündelt die Bewegungs- und Zeiteinstellungen des Clips:

- **Transformation**: Position X und Y, Skalierung, Drehung und Deckkraft. Neben jedem Wert gibt es eine Schaltfläche ◇, die einen Keyframe erstellt. Das geht auch direkt im Monitor: Wählen Sie den Clip in der Zeitleiste aus, ziehen Sie ihn im Video, um ihn zu verschieben, ziehen Sie den runden Griff über dem Rahmen, um ihn zu drehen (mit Umschalt in 15°-Schritten), und ziehen Sie bei Bildern, Stickern, Videos und Formen eine Ecke, um die Größe zu ändern. Texte lassen sich nur verschieben und drehen.
- **Keyframes**: Ein Keyframe speichert einen Wert zu einem bestimmten Zeitpunkt. Wenn es Keyframes gibt, ändert das Programm den Wert zwischen ihnen allmählich. Verwenden Sie **Vorheriger Keyframe** und **Nächster Keyframe**, um zwischen ihnen zu wechseln, und **Interpolation**, um die Kurve zu wählen: Weich (Ein- und Auslauf), Linear, Beschleunigen, Abbremsen oder Halten (Sprung).
- **3D (Perspektive)**: Drehung X, Drehung Y und Tiefe, um dem Clip Tiefe zu verleihen. Die Schaltfläche **3D-Kartendrehung** lässt den Clip wie eine Karte umdrehen. Es ist kein vollständiges 3D-Modell.
- **Fertige Animationen**: sofort anwendbare Bewegungseffekte wie von links hereinkommen, mit Zoom erscheinen, Ken Burns (langsamer Zoom), pulsieren, drehen, schwanken, hüpfen sowie ein- und ausblenden.
- **Zuschnitt**: schneidet die Ränder des Videos links, oben, rechts und unten ab. Die Regler blenden die Ränder nur aus; die Projektgröße bleibt gleich. Damit das Video tatsächlich die zugeschnittene Größe erhält, klicken Sie auf **Zuschnitt auf das Video anwenden**: Das Projekt erhält die Größe des zugeschnittenen Bereichs in Pixeln des Originalvideos (eine 1920×1080-Aufnahme ohne 25 % links wird zu 1440×1080), der zugeschnittene Bereich füllt das Bild, und der Export erfolgt in diesen Abmessungen. Texte und andere Clips passen sich an. Der Clip darf nicht gedreht sein und keine Positions- oder Skalierungs-Keyframes haben. Strg+Z macht es rückgängig.
- **Mischen**: Mischmodus mit anderen Ebenen, etwa Multiplizieren, Negativ multiplizieren, Ineinanderkopieren, Weiches Licht, Addieren, Abdunkeln, Aufhellen und Differenz.
- **Blenden**: **Einblenden** und **Ausblenden**, von 0 bis 10 Sekunden, damit der Clip sanft erscheint und verschwindet.
- **Geschwindigkeit**: vordefinierte Geschwindigkeiten oder eine andere Geschwindigkeit. Unter 1× mischt die Option **Geglättete Zeitlupe** benachbarte Bilder, um Sprünge zu verringern. **Rückwärts abspielen** zeigt den Clip vom Ende zum Anfang, auch mit umgekehrtem verknüpftem Ton (auch im Kontextmenü des Clips; der Clip erhält in der Zeitleiste das Symbol ◀). Gilt nicht für Standbilder. Verwenden Sie bei langen Videos Proxys, damit die Rückwärtswiedergabe flüssig bleibt.
  - **Zeitlupe durch Interpolation (optischer Fluss)**: erzeugt unter 1× die Zwischenbilder entlang der Bewegung, was flüssiger ist als das einfache Mischen. Es wird kein Modell benötigt, aber Wiedergabe und Export werden langsamer.
  - **Kurve**: Geschwindigkeitskurve (Speed Ramping). Wählen Sie **Montage**, **Held**, **Kugel**, **Sprung**, **Beschleunigen** oder **Verlangsamen**, damit der Clip in sich beschleunigt und verlangsamt, ohne die Dauer oder den verwendeten Abschnitt des Videos zu ändern. **Konstant (ohne Kurve)** stellt den Normalzustand wieder her. Für eine Zeitlupe, die sanft beschleunigt und verlangsamt (Time Warp), wählen Sie **Langsam in der Mitte**, **Beschleunigt am Ende** oder **Puls**, oder aktivieren Sie **Time Warp: Kurve glätten** bei einer beliebigen Kurve; die Grafik darunter ist ein Editor der Kurve: Die horizontale Achse ist die Zeit des Clips und die vertikale die Geschwindigkeit (von 0,1× bis 10×, mit der gestrichelten Linie bei 1×). Ziehen Sie einen Punkt, um seinen Zeitpunkt und seine Geschwindigkeit zu ändern; doppelklicken Sie auf eine leere Stelle, um einen Punkt zu erstellen, und doppelklicken Sie auf einen Punkt (oder wählen Sie ihn aus und drücken Sie Entf), um ihn zu entfernen, wobei immer mindestens zwei Punkte bleiben. Mit der Tastatur wechselt Tab von einem Punkt zum anderen, und die Pfeiltasten bewegen den ausgewählten Punkt (mit Umschalt in größeren Schritten). Der Text unter der Grafik zeigt den ausgewählten Punkt in Zahlen, und ein ganzes Ziehen zählt als ein einziges Rückgängigmachen. Die Dauer des Clips in der Timeline ändert sich nicht. Mit Kurve folgt der Ton des Clips der Geschwindigkeit (höher beim Beschleunigen und tiefer beim Verlangsamen; die Option zum Beibehalten der Tonhöhe gilt mit Kurve nicht). Beim Teilen oder Kürzen des Clips behält jeder Teil das richtige Stück der Kurve, ohne zu ändern, was in jedem Moment zu sehen ist; **Schnitte zusammenführen** fügt Teile derselben Kurve wieder zusammen.
  - **Bewegungsunschärfe**: Bewegungsspur, wenn Position, Skalierung oder Drehung mit Keyframes animiert sind. Bei 100 % deckt die Spur die Dauer eines ganzen Bildes ab.
- **Standbild**, **Abschnitt wiederholen**, **Bild füllen**, **Um 90° drehen** und **Spiegeln** horizontal und vertikal.
- **Eingangsübergang**: wendet einen Übergang zwischen diesem Clip und dem vorherigen Clip auf derselben Spur an. Dazu müssen die beiden Clips aneinanderstoßen. Sie wählen den Übergang und die **Übergangsdauer**. Liegt davor kein angrenzender Clip (ein einzelnes Bild, ein Sticker oder ein Text), ist der Übergang ein Einstieg: Er beginnt am Anfang des Clips und blendet ihn über den Spuren darunter ein.

- **Kameraverfolgung**: Wählen Sie **Kopf** oder **Körper**, und eine virtuelle Kamera folgt diesem Teil der Person. Einstellungen:
  - **Automatischer Schnitt (Zoom)**: rückt das Bild näher an das Ziel.
  - **Bewegung folgen**: wie stark die Kamera dem Ziel folgt (bei 0 % bleibt sie in der Mitte).
  - **Wackeln**: Kamerawackeln um das Ziel herum.
  - **Unscharfer Hintergrund**: macht alles unscharf, was nicht die Person ist.

  Die Verfolgung verwendet dasselbe Personen-Freistellungsmodell wie die Registerkarte **Lokale KI** (installieren Sie es unter **KI-Modelle**, falls noch nicht vorhanden). Ohne das Modell oder ohne Person im Bild bleibt die Kamera in der Mitte und der Hintergrund wird nicht unscharf. Der Effekt erscheint auch in der Liste der angewendeten Effekte auf der Registerkarte **Effekte**.
- **Retuschieren**: Retusche des Gesichts der Person, Bild für Bild. Klicken Sie auf **Schönheit**, **Make-up** oder **Gesichter unkenntlich machen**, um den Effekt zum Clip hinzuzufügen; die Einstellungen erscheinen direkt darunter.
  - **Gesichter unkenntlich machen**: findet das Gesicht in jedem Bild und verdeckt es mit **Weichzeichnen**, **Verpixeln** oder **Schwarzer Balken**. Stellen Sie **Intensität** und **Bereichsgröße** ein. Funktioniert mit einem Gesicht pro Bild.
  - **Schönheit**: **Haut · glätten** und **Haut · aufhellen**, **Mimikfalten** und **Tränensäcke** (glätten diese Bereiche) sowie Formanpassungen: **Gesicht · schmaler**, **Augen · vergrößern**, **Nase · schmaler**, **Mund · Größe** und **Augenbrauen · anheben** (negative Werte bewirken das Gegenteil).
  - **Make-up**: Wählen Sie einen fertigen **Look** (Natürlich, Glamour, Abend oder Rosé) oder **Keiner**, und stellen Sie jedes Element ein: **Wimpern**, **Lidschatten**, **Eyeliner**, **Augenbrauen**, **Lippenstift**, **Rouge**, **Kontur**, **Highlights**, **Augenfarbe** und **Sommersprossen**. Lidschatten, Augenbrauen, Lippenstift, Rouge und Iris haben eine eigene Farbe. Ein Element mit einem Wert über 0 % verwendet seinen eigenen Wert und seine Farbe; bei 0 % gilt die Einstellung des Looks.
  - **Gesichtsaccessoires**: Wählen Sie ein Accessoire in der Galerie und passen Sie **Skalierung**, **Horizontal verschieben**, **Vertikal verschieben**, **Drehen** und **Deckkraft** an. Bei aktivierter Option **Kopfneigung folgen** dreht sich das Accessoire mit dem Gesicht. Der Effekt ist 2D (Position, Größe und Drehung in der Ebene) und verwendet das größte Gesicht im Bild; ohne Gesicht erscheint nichts.

  Die Retusche verwendet das Modell **Face Mesh V2**, das 478 Punkte des Gesichts erkennt. Installieren Sie es unter **Werkzeuge › KI-Modelle › Modelle herunterladen…** (etwa 5 MB). Ist das Personen-Freistellungsmodell installiert, hilft es, den Kopf im Bild zu finden. Ohne das Face-Mesh-Modell oder ohne sichtbares Gesicht bleibt das Bild unverändert. Die Retusche funktioniert am besten mit frontalem Gesicht, das einen guten Teil des Bildes einnimmt.

Die verfügbaren Übergänge sind: Harter Schnitt, Überblenden, Abblenden und Aufblenden, Zoom, Schieben (nach links, rechts, oben und unten), Drücken (nach links und rechts), Wischen (nach links, rechts, oben und unten), Kreis, Raute, Uhr und Jalousien.

### Effekte

![Videoeffekte nach Kategorie in der Bibliothek und die Registerkarte Effekte der Eigenschaften.](imagens/de/efeitos.jpg)

Die Registerkarte **Effekte** hat zwei Teile. Oben ein Raster mit einem Miniaturbild jedes Effekts, das das Ergebnis an einem echten Videobild zeigt: Klicken Sie auf eines, um den Effekt zum Clip hinzuzufügen. Unten die Liste **Angewendete Effekte**, in der Reihenfolge, in der die Effekte verarbeitet werden. Jeder Effekt der Liste hat Schieberegler für seine Einstellungen sowie die Schaltflächen **Nach oben**, **Nach unten** und **Effekt entfernen**. Der Pfeil links neben dem Namen blendet die Einstellungen ein oder aus. Doppelklicken Sie auf einen Schieberegler, um zum Standardwert zurückzukehren. Bei Farbeinstellungen zeigt ein farbiger Streifen unter dem Regler die Wirkung des Werts (zum Beispiel Blau bis Orange bei der Temperatur).

Verfügbare visuelle Effekte:

- **Weichzeichnen**, **Schärfen**, **Vignette**, **Schwarzweiß**, **Sepia**, **Negativ**, **Verpixeln**, **Körnung**, **Tontrennung** und **Weiches Leuchten**.
- **Chroma-Key**: entfernt einen grünen, blauen oder anders gewählten Hintergrund. Mit Toleranz, Weichheit des Übergangs, Kantenglättung, Entfernung des Farbüberstrahlens und der Option, den Hintergrund transparent oder einfarbig zu machen.
- **Kanten verfeinern**: zieht den Rand der Transparenz zusammen oder dehnt ihn aus, glättet ihn und bereinigt die Kantenfarbe. Verwenden Sie dies nach dem Chroma-Key oder einer Maske.
- **360°-Neuausrichtung**: verwandelt ein 360°-Video (equirektangular, Breite gleich der doppelten Höhe) in eine normale Ansicht. Stellen Sie **Richtung**, **Neigung**, **Rollen** und **Sichtfeld** ein und wählen Sie das **Seitenverhältnis der Ansicht** (16:9, 9:16, 1:1, 4:3 oder 4:5). Erstellen Sie Keyframes auf diesen Werten, damit sich die virtuelle Kamera durch das Video bewegt.
- **Objektivkorrektur**: korrigiert die Krümmung gerader Linien durch Weitwinkelobjektive und Actionkameras (negative Werte) oder durch Teleobjektive (positive). **Zoom zum Ausblenden der Ränder** vergrößert das Bild, um die leeren Ecken zu entfernen.
- **Video-Rauschunterdrückung**: glättet das Rauschen von Aufnahmen bei wenig Licht. **Details erhalten** bewahrt mehr Struktur.
- **Familien fertiger Effekte:** In den Galerien der Bibliothek sind die neuen Effekte in acht Familien geordnet: **Farbe und Bild**, **Filmisch**, **Beleuchtung**, **Verzerrung und Glitch**, **Partikel und Ambiente**, **Bewegung und Kamera**, **Komposition** und **Visuelle Verwandlung**. Jede Familie hat Voreinstellungen; beim Anwenden erscheinen die Einstellungen in der Liste **Angewendete Effekte** und können geändert werden.
- **Farbe und Bild:** **Duotone** (zwei Farben, eine in den Schatten und eine in den Lichtern), **Farbe isolieren** (nur eine Farbe bleibt farbig), **Tilt-Shift** (ein scharfer Streifen und der Rest unscharf, wie bei einer Miniatur) und **Weichzeichner-Glanz**.
- **Effekte mit Stilen** (jeder hat eine Stilauswahl und Einstellungen): **Kino** (Filmkorn, Filmbrand, Anamorph, Bokeh, chromatische Aberration), **Beleuchtung** (Strahlen, Lichtdurchlauf, Blitz, Puls), **Digitales Signal** (Rauschen, Interferenz, Röhrenbildschirm, Datenkorruption), **Ambiente** (Staub, Nebel, Rauch, Funken, Glut, Glitzer, Blätter), **Kamera** (Bewegungs- und Zoom-Unschärfe, Dolly-Zoom, Handkamera, Spuren, Geschwindigkeitslinien), **Komposition** (abgerundete Ecken, Wasserspiegelung, Doppelrahmen) und **Künstlerischer Stil** (Zeichentrick, Skizze, Comic, Neonkontur, Silhouette, Wärmebildkamera, Hologramm, Röntgen, Aquarell, Ölgemälde).
- Effekte mit Zufallsverteilung (Korn, Funken, Rauschen und andere) haben die Einstellung **Seed (ändert die Zufallsverteilung)**: Mit demselben Seed ist das Ergebnis im Monitor und beim Export gleich, ein anderer Seed ändert die Verteilung. Diese Effekte animieren sich von selbst entsprechend der Zeit des Clips.
- **Audio-Visualizer**: Balken (normal oder gespiegelt) oder eine Welle, die zum Klang eines Musikstücks tanzen. Wählen Sie beim Hinzufügen das Musikstück aus der Bibliothek; es muss in der Zeitleiste liegen. Stellen Sie Anzahl der Balken, Höhe, Farbe und Deckkraft ein. Verwenden Sie ihn auf einem Video- oder Bildclip (zum Beispiel einem Hintergrund).

Auf den Registerkarten **Effekte** und **Farbe** zeigt die Option **Vorher/Nachher im Monitor vergleichen** links einer Linie im Monitor das Video ohne Effekte und ohne Farbkorrektur zum Vergleich. Ziehen Sie den Griff der Linie nach rechts oder links, um die Teilung zu verändern.

**Eine Effekteinstellung animieren:** Neben jedem Schieberegler eines visuellen Effekts befindet sich eine ◇-Schaltfläche (Keyframe). Setzen Sie den Cursor auf den gewünschten Zeitpunkt und klicken Sie darauf: Die Einstellung wird animiert, und die Schaltfläche wird dort zu ◆, wo ein Keyframe liegt. Von da an erstellt oder aktualisiert das Bewegen des Reglers zu einem anderen Zeitpunkt den Keyframe an dieser Stelle, und das Programm ändert den Wert schrittweise zwischen ihnen (vor dem ersten und nach dem letzten Keyframe gilt der Wert des nächstgelegenen Keyframes). Bei animierter Einstellung erscheinen außerdem die Schaltflächen ◀ und ▶ (zum vorherigen oder nächsten Keyframe springen) und ✕ (die gesamte Animation der Einstellung entfernen und den Wert des aktuellen Zeitpunkts beibehalten). Ein Klick auf ◆ entfernt den Keyframe des Zeitpunkts. Die Keyframes erscheinen als Rauten am unteren Rand des Clips in der Zeitleiste und folgen dem Clip, wenn Sie ihn verschieben. Beim Teilen des Clips behält jeder Teil die richtige Animation; beim Kürzen des Anfangs folgt die Animation dem Inhalt; eine Änderung der Geschwindigkeit verändert die Keyframe-Zeiten nicht. Nur Schieberegler visueller Effekte können animiert werden (keine Stilauswahl, Farben, Kurven oder Audioeffekte). Eine mit Effektanimation gespeicherte Datei, die in einer früheren Version des Programms geöffnet wird, verliert nur diese Animation.

Die Karten der bereits auf den Clip angewendeten Optionen haben einen hervorgehobenen Rand. Ein Doppelklick auf eine angewendete Karte nimmt die Option zurück: Er entfernt den Effekt oder, bei einer Farbvoreinstellung, die von ihr erstellten Anpassungen (sofern Sie sie nicht geändert haben).

### Farbe

![Farbbereich mit den Einstellungen des ausgewählten Clips.](imagens/de/cor.jpg)

Die Registerkarte **Farbe** beginnt mit den **Voreinstellungen**: Schwarzweiß, Noir, Kino, Lebendig, Warm, Kühl, Verblasst, Retro und Hell und luftig. Klicken Sie auf ein Miniaturbild, das den Stil an einem echten Videobild zeigt, um den Stil auf den Clip anzuwenden. Die Voreinstellung erscheint in der Liste der angewendeten Korrekturen als normale Anpassungen, die Sie ändern oder entfernen können; **Rückgängig** (Strg+Z) macht alles auf einmal rückgängig.

Darunter, unter **Farbwerkzeuge** (und im Bereich **Farbe** der Bibliothek), befinden sich die Werkzeuge zur Farbkorrektur:

- **Farbanpassungen**: Belichtung, Helligkeit, Kontrast, Sättigung, Temperatur, Tönung (Grün oder Magenta), Farbton, Tiefen und Lichter.
- **Weißabgleich**: Geben Sie die Farbe an, die neutralgrau sein sollte, und das Programm korrigiert den Farbstich.
- **Kurven**: Tonwertkurven des ganzen Videos und pro Kanal (Rot, Grün und Blau).
- **Farbräder**: getrennte Anpassung von Tiefen, Mitteltönen und Lichtern.
- **3D-LUT (.cube)**: wendet eine Farbtabelle im .cube-Format an, die oft verwendet wird, um einem Video einen Stil zu geben. Wählen Sie die Intensität mit dem Schieberegler.
- **HSL**: passt Farbton, Sättigung und Luminanz jedes Farbbereichs (Rot, Orange, Gelb, Grün, Cyan, Blau, Violett und Magenta) an, ohne die anderen zu verändern, zum Beispiel nur das Blau des Himmels. Grautöne, Schwarz und Weiß ändern sich nicht.
- **HDR**: HDR-Look, der Tiefen und Lichter zurückholt und Details verstärkt. Mit Intensität, Tiefen, Lichtern, Details und Dynamik.
- **Nachtsicht**: verbessert nachts aufgenommene Videos. Bei **Dunkel** werden Schatten aufgehellt und Details wiederhergestellt, ohne Lichter auszubrennen; bei **Gut beleuchtet** werden Rauschen und sehr helle Leuchtschilder und Laternen reduziert. Mit Szenentyp, Intensität, Rauschen reduzieren und Lichter schützen.
- **Farbe automatisch korrigieren** und **Farbpaletten**: Auf der Registerkarte **Lokale KI** im Abschnitt **Farbe** analysiert die Schaltfläche **Farbe automatisch korrigieren** einige Bilder des Clips und fügt einen Effekt **Farbanpassungen** mit bereits korrigierter Belichtung, Kontrast, Farbstich und Sättigung hinzu (ohne KI-Modell, nur auf diesem Computer); ist die Farbe bereits ausgewogen, ändert sich nichts. Darunter wenden die **Farbpaletten** (Schwarzweiß, Kino, Warm, Kalt und weitere) mit einem Klick einen Stil an. Die Werte bleiben auf der Registerkarte **Farbe** bearbeitbar, und **Rückgängig** (Strg+Z) macht alles rückgängig.
- **Farbe angleichen**: gleicht Farbe und Kontrast eines Clips an die eines anderen an. Wählen Sie den Clip aus und verwenden Sie auf der Registerkarte **Lokale KI** die Option **Farbe an vorherigen Clip angleichen**: Das Programm vergleicht drei Bilder jedes Clips und erstellt den Effekt mit Verstärkung und Versatz pro Kanal. Stellen Sie die **Intensität** für einen Mittelweg ein.


![Reiter Lokale KI, Abschnitt Farbe: Farbe automatisch korrigieren, Farbpaletten mit einem Klick und Farbe an vorherigen Clip angleichen.](imagens/de/ia-local-cor.jpg)

### Masken, Verfolgung und Stabilisierung

![Registerkarte Komposition mit Masken, Bewegungs-Tracking und Stabilisierung.](imagens/de/mascaras.jpg)

Diese Funktionen befinden sich auf der Registerkarte **Komposition**. Sie funktionieren für Videos, Bilder, Texte und Grafikelemente.

- **Masken**: Erstellen Sie eine Form mit **+ Rechteck**, **+ Ellipse** oder **+ Frei** (Punkte, mit Strg+Klick im Monitor). Die Maske beschneidet, was vom Clip sichtbar ist. Sie können Masken addieren, subtrahieren oder schneiden, die Maske umkehren und die Kontur weichzeichnen.
- **Intelligenter Pinsel**: Streichen Sie unter **+ Intelligenter Pinsel** im Monitor mit dem Pinsel über ein beliebiges Objekt (eine Person, einen Hut, ein Auto), und die KI zeichnet sofort dessen Maske. Klicken oder ziehen schließt ein; **Alt+Klick** oder Rechtsklick schließt Überflüssiges aus. **Eingabe** (oder **Übernehmen** in der Leiste über dem Monitor) erstellt die Maske, **Esc** bricht ab und **Rücktaste** macht den letzten Punkt rückgängig. Die erstellte Maske ist eine gewöhnliche freie Maske: Passen Sie Punkte, Weichzeichnung, Umkehrung und Formschlüssel wie bei den anderen an. Verwendet wird das Bild am Cursor; ein Bewegen des Cursors bricht den Pinsel ab. Ist das Modell für die intelligente Auswahl (SAM 2, etwa 190 MB) noch nicht installiert, zeigt der Abschnitt selbst die Schaltfläche **Modell für die intelligente Auswahl installieren**. Alles läuft auf diesem Computer.
- **Objekt im Video verfolgen**: Wählen Sie bei ausgewählter freier Maske unter **Objekt im Video verfolgen** die **Richtung** (Cursor bis Ende, bis Anfang oder ganzer Clip) und den **Modus** (Schnell, Ausgewogen oder Genau) und klicken Sie auf **Objekt verfolgen**. Die Maske folgt dem Objekt und erhält Formschlüssel. Zum Korrigieren die Form in einem Bild anpassen und von dort erneut verfolgen. Mit Grafikkarte dauert es etwa 0,2 s pro verarbeitetem Bild, mit dem Prozessor etwa 2 s. Die Verfolgung zeigt vor dem Start die geschätzte Zeit und hält an einem Szenenschnitt von selbst an (ab dort wird die Maske nicht verändert). Verschwindet das Objekt an einem Szenenschnitt, hält die Verfolgung dort an; **Im nächsten Take fortfahren** setzt den Cursor auf das erste Bild des nächsten Takes und schaltet den intelligenten Pinsel ein, schon mit einem Punkt dort, wo das Objekt war, damit Sie das Objekt neu markieren und von dort verfolgen. Die geschätzte Zeit passt sich der bei der letzten Verfolgung gemessenen Zeit an, ohne das Laden des Modells.
- **Objekt verwenden**: Bei ausgewählter Maske verbinden die Schaltflächen **Farbe nur auf dem Objekt**, **Hintergrund weichzeichnen**, **Hintergrund in Schwarzweiß** und **Objekt freistellen** die Maske (Optionen Umkehren und Farbmaske) mit einem Effekt in einem einzigen Bearbeitungsschritt, und die verfolgte Maske gilt weiter im ganzen Video. Die Effekte des Clips gelten dann nur innerhalb (oder nur außerhalb) der Maske. Drei weitere Schaltflächen: **Farbe des Objekts korrigieren** analysiert nur die Pixel des Objekts (der animierten Maske folgend) und wendet die Farbkorrektur mit einem Klick darauf an; **Objekt auf eigener Ebene** kopiert das Objekt auf eine neue Spur über dem Clip, damit Sie es verschieben, drehen, vergrößern oder mit Effekten versehen können, ohne den Hintergrund anzutasten; und **Objekt entfernen** füllt den Maskenbereich in allen Bildern des Clips mit dem Hintergrund, der vermutlich dahinter liegt (MI-GAN-Modell, das über die Schaltfläche an Ort und Stelle installiert wird; es läuft auf der Grafikkarte, etwa 0,04 s pro Bild (auf dem Prozessor etwa 0,5 s), und die geschätzte Zeit wird vor dem Start angezeigt; endet die Verfolgung der Maske vor dem Ende des Clips, warnt das Programm. Das langsamere LaMa-Modell, nur auf dem Prozessor, wird weiter akzeptiert, wenn es schon installiert ist). Das neue Video ersetzt das des Clips, ohne die Maske, und **Rückgängig** kehrt zum Original zurück.
- **Farbmaske (nur Effekte)**: Wenn aktiviert, beschneidet die Maske den Clip nicht; sie begrenzt Farbkorrektur und Effekte auf ihren Bereich (zum Beispiel nur das Gesicht aufhellen oder nur ein Nummernschild unscharf machen). Der weiche Rand der Maske bildet den Übergang.
- **Formschlüssel**: Mit der Schaltfläche **◇ Formschlüssel** ändert die Maske im Lauf der Zeit ihre Form.
- **Bewegungsverfolgung**: Markieren Sie ein Objekt im Monitor, klicken Sie auf **Verfolgen**, und das Programm folgt diesem Objekt. Ein anderer Clip kann dann mit der Option **Folgen** der Bewegung **folgen**. Verwenden Sie **Lösen**, um es auszuschalten.
- **Am Gesicht verankern**: Wählen Sie bei ausgewähltem Text, Bild, Form oder Sticker (auf einer Spur über einem Video mit einer Person) das Video, den **Gesichtspunkt** (Augenmitte, linkes oder rechtes Auge, Nase, Mund, Stirn, Kinn oder Wangen; links und rechts so, wie Sie es auf dem Bildschirm sehen) und klicken Sie auf **Verankern**. Das Programm misst das Gesicht einmal auf Ihrem Computer, und das Element folgt dem Punkt. Passen Sie den **X-Versatz** und **Y-Versatz** sowie die **Glättung** an und aktivieren Sie bei Bedarf **Der Größe des Gesichts folgen** und **Der Neigung des Kopfes folgen**. Die Statuszeile zeigt **Gesicht gefunden** oder **Kein Gesicht in diesem Bild**: Ohne Gesicht bleibt das Element 0,5 s an der letzten Position und verschwindet dann, und es erscheint wieder, wenn das Gesicht zurückkehrt. Es wird nur das Hauptgesicht im Bild verfolgt. **Analyse wiederholen** misst erneut, **Lösen** schaltet aus und **Analyse löschen** löscht auch die Messung des Videos. Dies verwendet das Modell für Gesichtspunkte (dasselbe wie bei **Video › Retuschieren**); ohne es erscheint die Schaltfläche **Modell für Gesichtspunkte installieren** direkt im Tab. Es wird nichts in die Cloud gesendet.
- **Stabilisierung**: **Analysieren und stabilisieren** misst die Kamerabewegung und gleicht Wackeln aus. Stellen Sie **Glättung** und **Vergrößerung** des Bildes ein. Verwenden Sie **Stabilisierung entfernen**, um es rückgängig zu machen.


![Intelligenter Pinsel im Monitor: Die Kontur des Objekts erscheint sofort, mit der Leiste Punkt rückgängig, Übernehmen und Abbrechen unter dem Video.](imagens/de/mascaras-pincel.jpg)

![Reiter Komposition: Objekt verwenden (Farbe nur auf dem Objekt, Hintergrund weichzeichnen, Hintergrund in Schwarzweiß, Objekt freistellen) und Objekt im Video verfolgen, mit Richtung, Modus und geschätzter Zeit.](imagens/de/mascaras-acompanhar.jpg)

![Registerkarte Komposition, Abschnitt Masken: **+ Intelligenter Pinsel**, **+ Rechteck**, **+ Ellipse** und **+ Frei**, die Maske in der Liste und die Schaltflächen zum Bearbeiten, für Formschlüssel und zum Entfernen.](imagens/de/mascaras-formas.jpg)

![Registerkarte Komposition: Mischmodus, Folgen, Umkehren, Farbmaske (nur Effekte), weiche Kontur, Rand weichzeichnen, Verkleinern/Erweitern und Deckkraft.](imagens/de/mascaras-ajustes.jpg)

![Registerkarte Komposition: Bewegungsverfolgung, Bewegung folgen und Stabilisierung.](imagens/de/rastreamento.jpg)

### Grafikelemente und Formen

![Bereich Grafikelemente der Bibliothek mit Formen und Stickern.](imagens/de/graficos.jpg)

Doppelklicken Sie im Bereich **Grafikelemente** der Bibliothek auf eine Form, um sie an der Abspielposition einzufügen. Verfügbare Formen sind: Rechteck, Abgerundetes Rechteck, Kreis, Linie, Pfeil, Stern, Sechseck, Sprechblase und Herz. Füllung und Konturfarbe stellen Sie auf der Registerkarte **Komposition** ein.

Sie können auch über die Schaltfläche **SVG importieren…** eine Vektorgrafik importieren.

Unter **Stickers** gibt es 14 eigene Zeichnungen des Programms (Stern, Herz, Flamme, Blitz, kleine Krone, Herzbrille, Lippen, Sprech- und Gedankenblasen, Pfeil, Ausrufezeichen, Glitzer, Wolke und Träne). Klicken Sie auf einen Sticker, um ihn für 4 Sekunden am Cursor einzufügen (er kommt auch in die Bibliothek, in die Kategorie Stickers), und verwenden Sie **Am Gesicht oder Tracking verankern…**, um den Tab **Komposition** mit ihm ausgewählt zu öffnen und ihn an einem Gesichtspunkt oder einem Tracking zu befestigen.

Unter **Sticker** erscheinen die Sticker der installierten Pakete. Das Programm wird mit dem Paket **Basis** mit 96 Stickern ausgeliefert: häufig verwendete (Pfeile, Hervorhebungskreis, richtig und falsch, Sprechblasen, Herz, Stern, Emojis, Schaltflächen Abonnieren und Gefällt mir, Siegel wie Neu und Angebot und andere), geometrische Formen (Kreis, Quadrat, Rechteck, Dreieck, Raute, Fünfeck und Sechseck), Kartenpins mit quadratischem, rundem, sechseckigem, rautenförmigem, Stern-, Herz- oder Dreieckskopf sowie Pins für Orte in der Stadt (Flughafen, Bus-, Bahn- und U-Bahn-Station, Krankenhaus, Polizei, Feuerwehr, Schule, Museum, Park, Restaurant, Hotel und andere). Es kann nicht entfernt, aber exportiert werden. Klicken Sie auf einen, um ihn 3 Sekunden lang mit 40 % Größe (auf der Registerkarte Video anpassbar) an der Abspielposition auf einer freien Bildspur (oder einer neuen Spur namens Sticker) einzufügen. Das Bild kommt auch in die Bibliothek, in die Kategorie Sticker.

### Texte und Untertitel

![Bereich Texte der Bibliothek und die Registerkarte Text des ausgewählten Titels.](imagens/de/textos.jpg)

### Texte einfügen

Doppelklicken Sie im Bereich **Texte** der Bibliothek auf eine Vorlage, um sie an der Abspielposition einzufügen:

- **Einfacher Text**: fetter Text mit weichem Schatten.
- **Titel**: großer Titel in der Mitte mit Zoom-Einstieg.
- **Bauchbinde (Lower Third)**: Name und Funktion unten links, mit Kasten und Akzentbalken.
- **Abspann**: Liste von Mitwirkenden, die während des Clips über den Bildschirm nach oben läuft.
- **Untertitel**: Untertitel auf der Untertitelspur, mit dunklem Kasten am unteren Bildrand.

Wählen Sie den Text in der Zeitleiste aus, um ihn zu bearbeiten. Die Registerkarte **Text** der Eigenschaften enthält:

- **Inhalt**: der Text. Drücken Sie die Eingabetaste für einen Zeilenumbruch.
- **Schriftart**: Windows-Schriftarten oder mit **+ Schriftart** zum Programm hinzugefügte Schriftarten (.ttf- oder .otf-Dateien).
- **Fett**, **Kursiv** und **Unterstrichen**.
- **Farben** von Text, Kontur, Hintergrundkasten und Schatten. Verwenden Sie das Format #RRGGBB oder #AARRGGBB, um die Farbe festzulegen.
- **Ausrichtung** und **Ankerpunkt**.
- **Eingangsanimation** und **Ausgangsanimation**: zum Beispiel Blende, Schieben oder Zoom.

Position, Skalierung, Drehung und Deckkraft des Texts befinden sich auf der Registerkarte **Video**.

Um einen fertigen Text (Stil, Animationen und Dauer) wiederzuverwenden, wählen Sie ihn aus und verwenden Sie im Bereich Texte (oder im Kontextmenü des Clips) **Ausgewählten Text als Titel speichern…**. Er erscheint unter **Gespeicherte Titel**; wählen Sie ihn aus und klicken Sie auf **Gespeicherten Titel einfügen**, um ihn an der Abspielposition einzufügen. Titel aus installierten Paketen erscheinen in derselben Liste.

### Untertitel

Untertitel sind Texte mit Zeitangaben, die auf der Untertitelspur angeordnet sind. So arbeiten Sie mit ihnen:

- **Werkzeuge › Untertitel importieren (SRT/VTT)…**: holt eine fertige Untertiteldatei herein.
- **Werkzeuge › Untertitel exportieren (SRT/VTT)…**: speichert die Untertitel des Projekts als SRT- oder VTT-Datei.
- **Werkzeuge › Untertitel-Editor**: öffnet ein Fenster, um alle Untertitel zu sehen und zu bearbeiten. Sie können Text und Zeiten hinzufügen, entfernen und bearbeiten, zu einem bestimmten Untertitel springen und alle auf einmal um Sekunden verschieben.
- **Untertitel erzeugen**: erstellt Untertitel automatisch aus der Sprache. Siehe Abschnitt Künstliche Intelligenz.

Beim Exportieren des Videos können Sie wählen, ob eine Untertiteldatei neben dem Video gespeichert oder die Untertitel direkt ins Video gezeichnet werden (eingebrannte Untertitel).

## Audio

### Audiomixer

Öffnen Sie den Mixer unter **Werkzeuge › Audiomixer** oder über die Schaltfläche in der Symbolleiste. Er zeigt für jede Audiospur eine Spalte mit:

- **Lautstärke** (Fader) und **Panorama** (links und rechts). Doppelklicken Sie auf den Fader oder das Panorama, um zum Standard zurückzukehren.
- **M** (stumm): schaltet die Spur stumm.
- **S** (Solo): lässt nur die Solo-Spuren spielen.
- Pegelanzeigen, die sich während der Wiedergabe bewegen.

### Registerkarte Audio des Clips

![Registerkarte Audio des Clips mit Wellenform, Lautstärke und Normalisierung.](imagens/de/aba-audio.jpg)

Wählen Sie einen Audioclip oder ein Video mit Ton aus und verwenden Sie die Registerkarte **Audio**:

- **Wellenform**: Oben im Reiter wird das Audio des Clips angezeigt, mit der Abspielposition der Zeitleiste in Rot. Klicken oder ziehen Sie darauf, um zu einer anderen Stelle im Audio zu springen; Abspielposition und Monitor folgen.
- **Lautstärke**: 100 % ist die Originallautstärke. Mit der Schaltfläche ◇ erstellen Sie einen Lautstärke-Keyframe. So können Sie zum Beispiel die Musik während eines Redebeitrags absenken.
- **Einblenden** und **Ausblenden**: Blenden von 0 bis 10 Sekunden, damit der Ton sanft beginnt und endet.
- **Lautheit normalisieren**: passt die Lautstärke an ein Lautheitsziel an (Norm EBU R128), ohne einen sicheren Spitzenpegel zu überschreiten. Wählen Sie das **Lautheitsziel** vor dem Anwenden.
- **Stille entfernen**: schneidet die stillen Abschnitte des Clips heraus. Stellen Sie den **Schwellenwert** ein, unterhalb dessen Ton als Stille gilt, sowie die **Mindestdauer** der Stille.
- **Beats**: Wenn die Musik ausgewählt ist, erstellt **Beats markieren** einen Marker auf jedem Beat, und **Videos an Beats schneiden** teilt die Video- und Bildclips, die gleichzeitig laufen, an jedem Beat (für rhythmische Montagen). Stellen Sie die **Empfindlichkeit** ein: höher findet mehr Beats.
- **Unter Sprache absenken**: Wenn die Musik ausgewählt ist, klicken Sie auf **Unter Sprache absenken**, und das Programm senkt ihre Lautstärke an Stellen, an denen auf den anderen Spuren gesprochen wird (Sprecher, Interview). Wählen Sie die **Absenkung** (Standard −12 dB) und den **Übergang** (Dauer des Absenkens und Anhebens). Das Ergebnis sind Lautstärke-Keyframes, die Sie anpassen können; **Absenkung entfernen** löscht diese Animation. Mit installiertem Spracherkennungsmodell ist die Erkennung genauer; ohne es verwendet das Programm den Tonpegel.
- **Über Audio synchronisieren**: Wenn Sie denselben Moment mit zwei Kameras oder einem Tonrekorder aufgenommen haben, wählen Sie beide Clips aus und klicken auf **Synchronisieren**. Das Programm richtet die beiden Töne aneinander aus. Der Clip auf der höheren Spur bleibt stehen, der andere wird verschoben.
- **Tonhöhe bei Geschwindigkeit beibehalten**: Wenn der Clip beschleunigt oder verlangsamt wird, behält die Stimme eine natürliche Tonhöhe.

### Audioeffekte

![Audioeffekte auf der Registerkarte Audio, unter Absenkung und Synchronisierung.](imagens/de/efeitos-audio.jpg)

Auf derselben Registerkarte finden Sie unter **Audioeffekt hinzufügen** die Effekte:

- **Equalizer**: Bässe, Mitten und Höhen, mit Tiefenfilter.
- **Kompressor**: gleicht laute und leise Passagen an, mit Schwellenwert, Verhältnis, Attack, Release und Ausgleichsverstärkung.
- **Rauschunterdrückung**: verringert Rauschen und gleichmäßige Geräusche wie Lüfter oder Klimaanlage. Mit Intensität und Empfindlichkeit.
- **Echo**: verzögerte Wiederholungen des Tons.
- **Hall**: simuliert den Klang eines Raums.
- **Telefon / Radio**: Klang eines Telefons oder alten Radios.
- **Verzerrung**: Sättigung des Tons.
- **Stimme ändern**: fertige Stimmen (**Tief**, **Hoch**, **Streifenhörnchen**, **Monster** und **Roboter**) oder unter **Benutzerdefiniert** die **Tonhöhe** in Halbtönen und die Intensität des **Roboters**. Die Geschwindigkeit ändert sich nicht.

Die Effekte werden in der Reihenfolge angewendet, in der sie in der Liste **Angewendete Audioeffekte** erscheinen.

## Künstliche Intelligenz

![Registerkarte Lokale KI der Eigenschaften, mit Hintergrund und Personen, Szenen und Farbe.](imagens/de/ia.jpg)

Die Funktionen der künstlichen Intelligenz, die in diesem Abschnitt beschrieben sind, laufen ausschließlich auf Ihrem Computer. Weder Video noch Audio, Bild oder Text wird ins Internet gesendet. Die Cloud-KI ist eine eigene, optionale Funktion, die standardmäßig ausgeschaltet ist: Siehe **KI-Zentrale (Cloud-KI)**, das nächste Thema.

Die Funktionen befinden sich auf der Registerkarte **Lokale KI** der Eigenschaften, wenn Sie einen Clip in der Zeitleiste auswählen. Die lokalen Modelle werden unter **Werkzeuge › Lokale KI-Modelle** verwaltet. Die Registerkarte **Remote-KI** (Eigenschaften-Panel, rechts) ist für die Remote-KIs: Wählen Sie ein Modell der aktivierten Anbieter, verwenden Sie den in der Zeitleiste ausgewählten Clip und die Medien der Registerkarte Bibliothek als Eingaben und senden Sie; die Anfrage fragt nach Ihrer Zustimmung.

### Benötigte Modelle

Jede Funktion verwendet ein KI-Modell. Das Modell für **Hintergrund entfernen** wird mit dem Programm geliefert. Die übrigen müssen einmalig mit dem Werkzeug **KI-Modelle herunterladen** installiert werden. Wenn das Modell einer Funktion nicht installiert ist, ist die Schaltfläche deaktiviert und die Meldung „Nicht verfügbar — installieren Sie das Modell unter Werkzeuge › KI-Modelle.“ erscheint.

![Fenster KI-Modelle herunterladen mit den optionalen Modellen.](imagens/de/modelos-ia.jpg)

| Funktion | Modell | Installation nötig | Läuft auf |
|---|---|---|---|
| Hintergrund entfernen | MODNet | Nein, im Programm enthalten | CPU oder GPU |
| Masken im Hintergrund berechnen | MODNet | Nein, im Programm enthalten | CPU oder GPU |
| Person verfolgen | MODNet | Nein, im Programm enthalten | CPU oder GPU |
| Untertitel erzeugen | Whisper large-v3 turbo | Ja, etwa 550 MB | Nur CPU |
| Stimme isolieren | GTCRN | Ja, etwa 0,5 MB | Nur CPU |
| Rauschen mit KI reduzieren | GTCRN | Ja, etwa 0,5 MB | Nur CPU |
| Abschnitte ohne Sprache entfernen | Silero VAD 5 | Ja, etwa 2,3 MB | Nur CPU |
| Szenen erkennen | TransNetV2 | Ja, etwa 31 MB | CPU oder GPU |
| Bild verbessern | Swin2SR leicht 2× | Ja, etwa 8 MB | CPU oder GPU |
| Video 4× hochskalieren (schnell) | Real-ESRGAN allgemein | Ja, etwa 2 MB | CPU oder GPU |
| Video 4× hochskalieren (vollständig) | Real-ESRGAN RRDBNet | Ja, etwa 64 MB | CPU oder GPU (dedizierte Karte) |
| Video 4× hochskalieren (Anime) | APISR | Ja, etwa 6 MB | CPU oder GPU |
| Retuschieren (Schönheit und Make-up) und Gesichter unkenntlich machen | Face Mesh V2 | Ja, etwa 5 MB | Nur CPU |
| Intelligenter Pinsel und Objektverfolgung | SAM 2.1 Tiny | Ja, etwa 181 MB | CPU oder GPU |
| Objekt entfernen | MI-GAN (LaMa) | Ja, etwa 27 MB (LaMa: 198 MB) | CPU oder GPU |
| Virtueller Assistent (Antworten in natürlicher Sprache) | Phi-4-mini-instruct | Ja, etwa 3,2 GB | CPU oder GPU |

Die Szenenerkennung funktioniert auch ohne das Modell TransNetV2, indem die Bilder des Videos verglichen werden. In diesem Fall ist die Genauigkeit geringer.

Die Spracherkennung (Untertitel) verwendet Silero VAD, um die Abschnitte mit Sprache zu finden. Wenn Sie Whisper installieren, wird Silero VAD automatisch mitinstalliert.

> Die Modelle der Tabelle belegen Speicherplatz auf der Festplatte und bei der Nutzung auch Arbeitsspeicher. Whisper zum Beispiel benötigt etwa 1,5 GB freien Arbeitsspeicher.

### Hintergrund entfernen

![Registerkarte Künstliche Intelligenz mit Hintergrund entfernen oben.](imagens/de/remover-fundo.jpg)

Trennt die Person vom Hintergrund und macht den Hintergrund transparent oder ersetzt ihn durch etwas anderes. Verwenden Sie auf der Registerkarte **Lokale KI** die Option **Hintergrund mit KI entfernen**. Das Bild über der Schaltfläche zeigt das Ergebnis: die freigestellte Person auf dem Schachbrettmuster, das die Transparenz anzeigt.

- **Neuer Hintergrund**: Wählen Sie **Transparent**, **Volltonfarbe**, **Weichzeichnen** oder **Bild oder Video aus der Bibliothek**. Im letzten Fall wählen Sie die Datei unter **Hintergrundmedium**.
- **Beibehalten**: Behalten Sie die Person (Vordergrund) oder den Hintergrund, um die Person zu entfernen.
- **Einstellungen**: Maskenschwelle, Zusammenziehen oder Ausdehnen des Randes, Randglättung und Glättung zwischen Bildern befinden sich auf der Registerkarte **Effekte** unter **Angewendete Effekte**. Die Glättung zwischen Bildern verringert das Flackern des Randes von Bild zu Bild.

Das Modell wurde hauptsächlich für Porträts trainiert. In Szenen mit personenähnlichen Objekten kann es Teile des Hintergrunds behalten.

Verwenden Sie **Masken im Hintergrund berechnen**, um den ganzen Clip vorab zu verarbeiten. So werden Wiedergabe und Export schneller. Das Ergebnis wird im Cache gespeichert.

Verwenden Sie **Person mit KI verfolgen**, um eine Verfolgung der Person zu erstellen. Anschließend können Sie auf der Registerkarte **Komposition** Texte oder Grafikelemente daran binden.

### Untertitel erzeugen

![Registerkarte Lokale KI, Abschnitt Automatische Untertitel: die Sprache der Rede und die Schaltfläche Untertitel erzeugen.](imagens/de/ia-local-legendas.jpg)

Erstellt Untertitel automatisch aus der Sprache des Clips.

1. Wählen Sie den Clip aus und gehen Sie zur Registerkarte **Lokale KI**.
2. Wählen Sie unter **Sprache der Aufnahme** Portugiesisch, Englisch, Spanisch, Französisch, Deutsch oder die automatische Sprache. Die Liste hat die Sprache der Oberfläche bereits ausgewählt.
3. Klicken Sie auf **Untertitel mit KI erzeugen**.
4. Die Untertitel erscheinen auf der Untertitelspur. Überprüfen Sie sie im **Untertitel-Editor**.

Die Erkennung läuft auf dem Prozessor und dauert für ein 10-minütiges Video etwa 4 Minuten. Verfolgen Sie den Fortschritt in der Fortschrittsleiste der Registerkarte.

### Stimme isolieren und Rauschen reduzieren

![Registerkarte Lokale KI, Abschnitt Stimme: Originalton stummschalten, Stimme isolieren und Rauschen reduzieren, mit der Intensität.](imagens/de/ia-local-isolar-voz.jpg)

- **Stimme mit KI isolieren**: trennt die Stimme von der Umgebung. Das Programm erstellt zwei neue Spuren, eine mit der Stimme und eine mit der Umgebung.
- **Rauschen mit KI reduzieren**: verringert das Hintergrundrauschen mit der gewählten **Stärke der Rauschunterdrückung**. Nützlich für Aufnahmen mit Rauschen oder Brummen.
- **Stimme verbessern**: fügt dem Effektstapel des Audioclips Rauschminderung, einen Equalizer (Bassabsenkung und Präsenz) und einen Kompressor hinzu, bereits abgestimmt. Die Regler **Klarheit** und **Fülle** (0 bis 100) passen die Effekte sofort während der Wiedergabe an. Es wird keine Audiodatei neu geschrieben, und die Effekte bleiben auf der Registerkarte **Effekte** bearbeitbar; **Verbesserung entfernen** nimmt alle auf einmal heraus.
- **Fertige Szenarien**: **Outdoor-Vlog** (mehr Rauschminderung und Bassabsenkung, für Wind und Verkehr), **Gruppeninterview** (ausgeglichenere Stimmen, kein Hall), **Sprecher in Innenräumen** (volle, warme Stimme mit kurzem Hall) und **Stimme mit Hintergrundmusik**. Jedes Szenario wählt nur die Werte für **Klarheit**, **Fülle** und **Verschönerung**; danach passen Sie frei an. Bei **Stimme mit Hintergrundmusik** sucht das Programm außerdem Sprache im Stimmclip (Modell zur Spracherkennung) und senkt die gleichzeitig laufende Musik auf einer anderen Audiospur in den Sprechabschnitten ab, wie bei **Unter Sprache absenken**. Ohne Musik oder ohne das Modell wird nur die Stimme angepasst, und das Programm weist darauf hin.
- **Kalibrierung und KI in den Szenarien**: Bei eingeschaltetem **Nach dem Audio des Clips kalibrieren** misst das Programm den Originalton (Hintergrundrauschen, Basspoltern wie Wind und Verkehr, Klang der Stimme, Lautstärkeschwankung und Raumhall) und stellt **Klarheit**, **Fülle** und **Verschönerung** darauf ein, statt feste Werte zu verwenden; ohne klare Sprache gelten die Werte des Szenarios. Mit **Zuerst Rauschen mit KI reduzieren** läuft das Audio einmal durch die KI-Rauschminderung (GTCRN) auf eine neue Spur (das Original wird stummgeschaltet), und die Echtzeiteffekte gehen auf das neue Audio, ohne die gewöhnliche Rauschminderung. Bei **Stimme mit Hintergrundmusik** trennt das Programm, wenn die Musik auf derselben Spur gemischt ist, Stimme und Umgebung mit demselben Modell, bearbeitet die Stimme und senkt die Umgebung in den Sprechabschnitten ab. Das erfordert das Modell zur Stimmverbesserung; **Rückgängig** (Strg+Z) macht jeden Schritt rückgängig.
- **Stimme verschönern**: gibt der Stimme Wärme, Brillanz und einen kurzen Hall, ebenfalls in Echtzeit, mit dem Regler **Verschönerung** (0 bis 100) und der Schaltfläche **Verschönerung entfernen**. Die KI-Rauschminderung (GTCRN) bleibt ein Schritt, der den Abschnitt verarbeitet und einmal angewendet wird; Verbesserung und Verschönerung sind Echtzeiteffekte.

Diese Vorgänge verwenden den Ton des Clips so, wie er in der Zeitleiste klingt. Die Option **Originalton stummschalten** verhindert, dass der alte Ton zusammen mit dem neuen zu hören ist.


![Reiter Lokale KI: Stimme, Stimme verbessern (fertige Szenarien, Klarheit und Fülle) und Stimme verschönern.](imagens/de/ia-local-voz.jpg)

### Abschnitte ohne Sprache entfernen

Findet die Abschnitte ohne Sprache und entfernt sie aus dem Clip. Legen Sie mit **Mindestpause** die Mindestdauer einer Pause fest, die geschnitten wird, und klicken Sie dann auf **Abschnitte ohne Sprache mit KI entfernen**. Diese Funktion benötigt das installierte Modell Silero VAD; ohne es ist die Schaltfläche nicht verfügbar. Um Stille ohne KI zu schneiden, verwenden Sie die Registerkarte **Audio** (**Stille entfernen**).

### Szenen erkennen

Sucht nach Szenenwechseln im Video und erstellt an jedem einen Marker.

1. Wählen Sie den Clip aus und gehen Sie zur Registerkarte **Lokale KI**.
2. Stellen Sie die **Empfindlichkeit** der Szenen ein. Je höher, desto mehr Szenen werden gefunden.
3. Aktivieren Sie **Clip an jeder Szene teilen**, wenn der Clip an jeder Szene geschnitten werden soll.
4. Klicken Sie auf **Szenen erkennen**.

### Bild verbessern

Vergrößert ein Foto um 2× und rekonstruiert dabei Details. Wählen Sie das Bild aus, gehen Sie zur Registerkarte **Lokale KI** und klicken Sie auf **Bild mit KI verbessern**. Der Clip verwendet nun das neue Bild. Um zum Original zurückzukehren, verwenden Sie **Rückgängig**. Ohne das Modell Swin2SR nutzt die Funktion eines der bereits installierten Video-Vergrößerungsmodelle (Real-ESRGAN oder APISR): Fotos bis 2 Megapixel werden 4× größer, größere 2×.

Vergrößert den Abschnitt des Videoclips um 4× und rekonstruiert dabei Details; es entsteht ein neues Video (mit dem Originalton), das der Clip anschließend verwendet; um zum Original zurückzukehren, verwenden Sie **Rückgängig**. Wählen Sie den Clip aus, gehen Sie zur Registerkarte **Lokale KI**, Abschnitt **Video hochskalieren (4×)**, wählen Sie das Modell und klicken Sie auf **Video hochskalieren**. Die Anwendung prüft Ihren Computer (Grafikkarte, Speicher) und empfiehlt das passende Modell samt Zeitschätzung: **Real-ESRGAN schnell** eignet sich für normale Videos und Computer ohne dedizierte Karte; **Real-ESRGAN vollständig** bietet die beste Treue bei echten Videos, erfordert aber eine dedizierte Grafikkarte; **APISR** ist für Anime und Zeichentrick. Die Option **Auf 4K begrenzen** reduziert das Ergebnis auf 3840 × 2160, wenn 4× darüber läge. Die Arbeit läuft auf diesem Computer, Bild für Bild, und kann abgebrochen werden.


![Reiter Lokale KI: Video hochskalieren (4×), mit dem für den Computer empfohlenen Modell, der geschätzten Zeit und der Schaltfläche zum Installieren des Modells.](imagens/de/ia-local-ampliar.jpg)

### Eine Verarbeitung abbrechen

Während eine KI-Funktion läuft, erscheint eine Fortschrittsleiste. Klicken Sie auf **KI-Verarbeitung abbrechen**, um sie zu unterbrechen.

### Virtueller Assistent

Beantwortet Fragen zum Programm und zur Videobearbeitung anhand dieses Handbuchs, in der Sprache des Programms und ohne Internet. Öffnen Sie ihn über **Hilfe › Virtueller Assistent** (Umschalt+F1): Der Bereich erscheint rechts im Editor. Geben Sie die Frage ein und drücken Sie die Eingabetaste (Umschalt+Eingabe fügt eine Zeile ein); ohne Unterhaltung schlägt der Bereich einige Fragen vor. Der Assistent öffnet sich auch in der KI-Zentrale, über die Schaltfläche **Virtueller Assistent**.

![Virtueller Assistent beantwortet eine Frage und nennt den Abschnitt des Handbuchs.](imagens/de/assistente.jpg)

- Zusätzlich zum Handbuch kennt der Assistent die **KI des Editors**: die Anbieter, Modelle, was jedes kann, Preise und Parameter der **KI-Zentrale** sowie die **lokale KI** (was jedes Modell ermöglicht, Größe, Lizenz und Nutzung). Fragen Sie zum Beispiel „Welches Modell erzeugt Video aus Text und was kostet es bei jedem Anbieter?“, „Welche lokale KI reduziert Stimmrauschen?“ oder „Lokale KI oder Cloud-KI: was wählen?“. Die Zahlen stammen aus dem verwendeten Katalog mit Prüfdatum; der Assistent erfindet keinen Preis, den der Katalog nicht enthält.
- Mit installiertem Sprachmodell **Phi-4-mini** schreibt der Assistent eine kurze Antwort, die nur die gefundenen Handbuchauszüge verwendet, und zeigt die **Quelle im Handbuch**: Ein Klick darauf öffnet das Handbuch an dieser Stelle. Die Stopp-Schaltfläche bricht die Antwort ab.
- Ohne das Modell zeigt der Assistent die Abschnitte des Handbuchs zum Thema, jeweils mit einem Auszug und der Schaltfläche **Im Handbuch öffnen**. Der Hinweis oben im Bereich installiert das Modell (etwa 3,2 GB, einmalig von den offiziellen Quellen heruntergeladen), ohne den Editor zu verlassen; **Jetzt nicht** blendet den Hinweis aus.
- Das Modell nutzt die Grafikkarte, wenn das **KI-Gerät** auf **GPU (DirectML)** steht (unter **Einstellungen › Leistung**), sonst den Prozessor. Die erste Frage dauert einige Sekunden länger, weil das Modell geladen wird; beim Schließen des Bereichs wird es aus dem Speicher entfernt.
- **Neue Unterhaltung** löscht die Unterhaltung. Antworten können Fehler enthalten: Prüfen Sie sie im angegebenen Abschnitt.

## KI-Zentrale (Cloud-KI)

Die **KI-Zentrale** vereint an einem Ort die KI, die auf Ihrem Computer läuft, und die Cloud-KI. Öffnen Sie sie unter **Werkzeuge › KI-Zentrale**. Die Cloud-KI ist **optional und ausgeschaltet**: Solange Sie sie nicht einschalten, verlässt nichts Ihren Computer, und der Editor sowie alle oben beschriebenen KI-Funktionen arbeiten normal, auch ohne Internet. Die Schaltfläche **Virtueller Assistent** am rechten Ende der Registerleiste der Zentrale öffnet den Assistenten in einem Panel rechts, über dem Inhalt; er antwortet anhand des Handbuchs und des KI-Katalogs.

![Übersicht der Zentrale für Remote- und Cloud-KI, mit Anbieter, Monatsausgaben und Schnellaktionen.](imagens/de/central-visao-geral.jpg)

Die Zentrale hat neun Bereiche, als Registerkarten oben: **Übersicht**, **Bibliothek**, **Anbieter**, **Modellkatalog**, **Vergleich**, **Kostensimulator**, **Verbrauchsverlauf**, **Aufgaben** und **KI-Einstellungen**. Die Schaltfläche **Zurück zum Editor** führt zurück zum Bearbeitungsfenster. Die nächsten Unterabschnitte erklären jeden Teil; eine vollständige Schritt-für-Schritt-Anleitung finden Sie unter **Beispiel: Video und Bild mit Remote-KI**.

- **Was die Cloud ist.** Anbieter wie OpenAI, Anthropic, fal.ai, Runware, WaveSpeedAI, Magnific, HeyGen, Kie.ai und ElevenLabs bieten Modelle an, die Bilder, Videos und Stimmen erzeugen oder Texte schreiben. Dafür brauchen Sie ein API-Konto **beim Anbieter selbst**, mit getrennter Abrechnung: Abonnements von Verbraucher-Apps (wie ChatGPT Plus oder Claude Pro) geben keinen Zugang zu den APIs.
- **Übersicht.** Zeigt, ob die Cloud ein- oder ausgeschaltet ist (**Cloud ein- oder ausschalten**), wie viele Anbieter verbunden und wie viele Zugänge bereit sind, die Monatsausgaben im Verhältnis zum Limit und die **Schnellaktionen**: **Video erstellen**, **Bild erstellen**, **Drehbuch erstellen** und **Sprachausgabe (TTS)**. Das Infofeld oben schließt mit dem **✕** und erscheint nicht wieder. Solange kein API-Schlüssel eingegeben wurde, sind die Schnellaktionen, der **Vergleich** und der **Kostensimulator** deaktiviert (der Hinweis „Kein Anbieter aktiviert“ erklärt das).
- **Ausschalten.** Schalten Sie den globalen Schalter aus, um alles zu sperren, oder deaktivieren Sie einen Anbieter. Das Löschen des lokalen Verlaufs löscht nicht, was der Anbieter gespeichert hat: Lesen Sie dessen Richtlinie.

### Anbieter, Katalog, Vergleich und Simulator

![Bereich Anbieter, mit API-Schlüssel, Guthaben und Status jedes Anbieters.](imagens/de/central-provedores.jpg)

Wählen Sie unter **Anbieter** den Anbieter, fügen Sie den API-Schlüssel bei **API-Schlüssel einfügen** ein und klicken Sie auf **Schlüssel speichern**: Das Programm testet den Schlüssel beim Anbieter und schaltet die Cloud und diesen Anbieter ein (Sie können beide jederzeit ausschalten). Der Schlüssel wird im Anmeldeinformations-Tresor des Systems gespeichert (Credential Manager unter Windows, Secret Service unter Linux), niemals in einer Konfigurations- oder Projektdatei. Hat das System keinen Tresor, ist die Cloud-KI nicht verfügbar; am übrigen Programm ändert sich nichts. **Schlüssel entfernen** löscht den Schlüssel aus dem Tresor. Jeder Anbieter zeigt den Text **Einsatzbereit** mit dem echten Guthaben des Kontos, wenn der Anbieter eines meldet (je nach Anbieter in Dollar, Credits oder Zeichen), oder mit dem Betrag, der noch in Ihre Kostenlimits passt.

Drei Anbieter wurden hinzugefügt: **Alibaba** (Model Studio, mit den Modellen Wan 3.0, Wan 2.7 und Wan 2.6), **BytePlus** (ModelArk, mit Seedance 2.5, 2.0 und 1.0) und **Vidu** (Vidu Q3 Pro, Q3 Turbo und Q3 Pro Fast). **Alibaba** trennt die Ressourcen nach Region, und API-Schlüssel, aktiviertes Modell und Adresse müssen aus derselben Region stammen. Deshalb hat die Alibaba-Karte unter **Anbieter** den Regionen-Manager: Wählen Sie die **Region** (Singapur, Peking, Virginia, Tokio, Frankfurt oder Hongkong), geben Sie die **Workspace ID** und den **API-Schlüssel** ein und klicken Sie auf **Speichern und validieren**. Das Programm bildet die richtige Adresse der Region selbst (Sie geben keine Adresse ein), zeigt die dort verfügbaren Modelle an, validiert die Verbindung und speichert den Schlüssel nur im Systemtresor, einen pro Region. Es lassen sich mehrere Regionen konfigurieren; wählen Sie beim Senden einer Anfrage, an welche sie geht. Die **?**-Schaltflächen neben **Region**, **Workspace ID** und **API-Schlüssel** erklären jede Kennung und wo man sie in der Konsole des Anbieters findet. Die Preise von Vidu und BytePlus sind aus den offiziellen Tabellen umgerechnete Schätzwerte und erscheinen als ausstehende Validierung, bis sie mit einem echten Schlüssel geprüft wurden. Alibaba-Tipp: Die **Workspace ID** ist der erste Teil des **API Host**, den die Konsole unter Workspace Management anzeigt (bei `mein-workspace.ap-southeast-1.maas.aliyuncs.com` ist es `mein-workspace`); Sie können auch den gesamten API Host in das Feld einfügen. Verwenden Sie nicht die **AccessKey ID** (sie beginnt mit `LTAI`), das ist ein anderer Zugangsdatensatz. **BytePlus** erzeugt jetzt auch **Bilder** (Seedream 5.5, 5.0 Pro, 5.0 Flash, 5.0 Lite, 4.5 und 4.0) und **Audio** (Seed-Audio 1.5: Text zu Audio, Audio- oder Bildreferenz und Spurtrennung; bei der Trennung landen alle Spuren in der Projektbibliothek). **Vidu** bietet jetzt Video Q4 Preview, Q3, Q2, Q1 und 2.0 (auch mit Referenzbildern), **Bilder** (Q2 und Q1) und **Audio** (Audio 1.0, Text zu Audio und zeitgesteuerte Soundeffekte). Wenn Sie eine Aufgabe **abbrechen**, die der Anbieter nicht abbrechen kann, verfolgt die App sie weiter und lädt das Ergebnis nach Abschluss herunter (die Aufgabe kann berechnet werden); ein zweiter Klick auf **Abbrechen** beendet das Warten. **Vidu verwenden:** Die Vidu-API ist ein eigenes Produkt, abgerechnet in **Credits**, die in Paketen auf der Website der Plattform (platform.vidu.com) gekauft werden; ein Abo der normalen Vidu-Website oder -App gibt keine API-Credits. Legen Sie das Konto an, erzeugen Sie den **API-Schlüssel** in der Konsole, kaufen Sie Credits und fügen Sie den Schlüssel in der Vidu-Karte unter **Anbieter** ein. Jede Erzeugung verbraucht Credits des Kontos, und die App zeigt die Schätzung vor dem Senden. Die Preise der App sind noch nicht validierte Schätzungen (1 Credit entspricht 0,005 US$ in der offiziellen Tabelle; Pakete können pro Credit günstiger sein). Ohne Credits auf dem Konto wird nicht erzeugt.

![Modellkatalog, mit den Filtern, der Modellliste und dem Formular des gewählten Modells.](imagens/de/central-catalogo.jpg)

Der **Modellkatalog** zeigt jedes Modell einmal, mit den Anbietern, die es anbieten, deren Preisen und den Fähigkeiten jedes Zugangs. Verwenden Sie die **Filter** (**Anbieter**, **Inhaltsart** und **Was das Modell macht**), die Suche **Modell, Fähigkeit oder Beschreibung suchen…**, den Filter **Anzeigen** (alle, aktivierte oder nicht aktivierte) und **Sortieren nach**; **Filter zurücksetzen** stellt den Anfangszustand wieder her. Jedes Modell zeigt, ob es **Aktiviert** oder **Nicht aktiviert** ist. Ein Zugang, der noch nicht mit einem echten Schlüssel geprüft wurde, erscheint als „wartet auf Prüfung“; er kann verwendet werden, sobald der Anbieter einen Schlüssel hat, aber das Senden kann fehlschlagen, und das Programm weist Sie darauf hin, bevor Sie zustimmen. Wenn Sie ein Modell wählen, zeigt das Formular daneben seine Felder (Prompt, Seitenverhältnis, Dauer, Referenzdateien …), mit der Schaltfläche **?**, die jedes Feld und die Grenzen erklärt, die das Programm vor dem Senden prüft. Um ein Modell aus den Auswahllisten (**Remote-KI** im Editor und **Dieses Bild animieren**) zu nehmen, ohne es aus dem Katalog zu löschen, öffnen Sie das Modell und klicken Sie auf **Dieses Modell in den Listen ausblenden**. Um es wieder zu sehen, wählen Sie im Filter **Anzeigen** den Eintrag **Ausgeblendet** und klicken Sie auf **Dieses Modell in den Listen anzeigen**.

![Preisvergleich, mit dem niedrigsten Preis unter den Anbietern desselben Modells.](imagens/de/central-comparador.jpg)

Der **Preisvergleich** stellt die Anbieter, die dasselbe Modell anbieten, nebeneinander und hebt den **Niedrigster Preis** hervor. Der **Kostensimulator** schätzt einen Vorgang, bevor Sie senden: Wählen Sie das Modell, die **Menge** (Sekunden Video, Bilder, Zeichen …) und die Anzahl der **× Ausführungen**, und sehen Sie die geschätzten Kosten zusammen mit den Monatsausgaben. In diesen Bildschirmen wird nichts gesendet. Die Werte sind Schätzungen; abgerechnet wird vom Anbieter, und die Beträge können abweichen.

![Kostensimulator, mit der Schätzung einer Videoerzeugung.](imagens/de/central-simulador.jpg)

### Eine Anfrage senden und die Zustimmung

Wählen Sie das Modell im **Modellkatalog**, füllen Sie das Formular aus und klicken Sie auf Senden. **Zustimmung bei jedem Senden:** Bevor irgendetwas gesendet wird, zeigt das Programm ein Fenster mit dem Anbieter und der Zieladresse, dem Modell, den Dateien und dem Text, die gesendet werden, dem Zweck, den geschätzten Kosten und dem, was über die Aufbewahrung der Daten bekannt ist. Nur **Senden** erlaubt es, und die Erlaubnis gilt nur für dieses eine Senden: Ändern sich Datei, Modell oder Zweck, fragt das Programm erneut. Es gibt nie ein automatisches Senden und nie einen stillen Wechsel von der lokalen KI zur Cloud.

![Zustimmungsfenster, mit Anbieter, Modell, gesendetem Text und geschätzten Kosten.](imagens/de/central-consentimento.jpg)

- **Eingabedateien.** Einige Modelle akzeptieren Bilder, Videos oder Audiodateien als Referenz. Im Formular des Modells öffnet **Datei auswählen…** den Dateiauswahldialog des Systems, und **Aus der Bibliothek** listet die Medien des geöffneten Projekts auf. Das Programm prüft Erweiterung, Typ und Inhalt (eine umbenannte Datei wird abgelehnt) und zeigt im Zustimmungsfenster nur Name, Typ und Größe jeder Datei, niemals den Ordner. Einige Anbieter bewahren die gesendete Datei in Ihrem Konto auf, bis sie gelöscht wird: Das Programm löscht sie, wenn der Vorgang beendet ist, und versucht es später erneut, falls in diesem Moment keine Verbindung besteht. Solange die Datei dort liegt, belegt sie Speicherplatz in Ihrem Konto beim Anbieter.
- **Budget.** Legen Sie unter **KI-Einstellungen** Kostengrenzen pro Vorgang, pro Tag und pro Monat fest. Das Programm blockiert eine Übermittlung, die die Grenze überschreiten würde, und standardmäßig auch eine mit unbekanntem Preis (**Übermittlung blockieren, wenn der Preis unbekannt ist**). Der **Verbrauchsverlauf** zeigt, was geschätzt wurde und was der Anbieter gemeldet hat.

![KI-Einstellungen, mit dem globalen Cloud-Schalter und den Kostenlimits.](imagens/de/central-configuracoes.jpg)

### Aufgaben, Bibliothek und Verbrauchsverlauf

Die Erzeugung von Videos und Bildern dauert meist Minuten. Unter **Aufgaben** verfolgen Sie den Status jeder Anfrage (läuft, abgeschlossen, fehlgeschlagen) und brechen sie ab, wenn der Anbieter es erlaubt. Bietet der Anbieter kein Abbrechen an, weist das Programm darauf hin, dass nur die Verfolgung beendet wurde und der Anbieter noch abschließen und abrechnen kann. Bricht die Verbindung mitten im Senden ab, bleibt die Aufgabe als unsicher markiert und **wird nicht von selbst erneut gesendet**, damit Sie nicht zweimal bezahlen: Prüfen Sie den Status, bevor Sie es erneut versuchen. Die Anbieter bewahren die Ergebnisse nur kurz auf; holen Sie die Datei, sobald die Aufgabe beendet ist. Der Bereich zeigt die Aufgaben der letzten 48 Stunden; ältere beendete Aufgaben verschwinden aus dem Aufgabenverlauf (der erfasste Verbrauch und die Dateien der Bibliothek bleiben). **Aktualisieren** fragt die Anbieter ab, **Abgeschlossene entfernen** und **Fehlgeschlagene entfernen** nehmen die beendeten oder fehlgeschlagenen Aufgaben aus dem Verlauf (mit Bestätigung), und **Auswahl löschen** (Entf) löscht die gewählten Aufgaben.

![Cloud-Aufgaben, mit einem abgeschlossenen Video und Bild, einer laufenden und einer fehlgeschlagenen Aufgabe.](imagens/de/central-tarefas.jpg)

- **Ergebnis.** Jede abgeschlossene Aufgabe zeigt unter den Kosten die Art und den Namen der erzeugten Datei. **In Aufgabenzeile einfügen** lädt die Datei herunter, prüft Typ und Größe und legt sie in den **Test-Viewer** neben der Liste: ein Monitor und eine Aufgabenzeile (dieselbe Zeitleiste wie im Editor) eines temporären Projekts, nur für diese Seite, das das geöffnete Projekt nicht berührt und beim Verlassen der Seite verschwindet. Verwenden Sie ihn, um zu sehen und zu hören, was die KI erzeugt hat, bevor Sie entscheiden. **Auf der Zeitleiste einfügen** importiert die Datei in die Projektbibliothek, in die Kategorie **KI (Cloud)** (das Projekt merkt sich, woher sie stammt, aber nicht den Text der Anfrage), und legt sie am Cursor auf einer freien, nicht gesperrten Spur ab (oder auf einer neuen Spur); **Rückgängig** macht das rückgängig. **Abbrechen** und **Löschen** stehen nebeneinander, in gleicher Größe.
- **Bibliothek.** Wenn eine Aufgabe abgeschlossen ist, lädt die Anwendung das Ergebnis von selbst, nur einmal, in den Ordner **Library** im eingestellten Projektordner herunter (der Ordnername ist immer dieser, in jeder Sprache), in einen Unterordner je Anbieter, den die Anwendung anlegt, falls er nicht existiert. Die Datei heißt „Datum Uhrzeit Modell Typ vom Anbieter erhaltener Name“, mit dem Datum ohne Schrägstriche und Doppelpunkte. Die Bibliothek wird von allen Projekten gemeinsam genutzt. Der Bereich **Bibliothek** (direkt nach der Übersicht) listet die Ergebnisse mit einem Miniaturbild links, Filtern für Datum, Anbieter und **Typ** (jede Option zeigt, wie viele Ergebnisse es gibt), und jede Zeile hat **Löschen** (löscht die Datei vom Computer), **In die Bibliothekszeile einfügen** (zeigt im Viewer der Bibliothek, der eine eigene Zeile hat, getrennt vom Bereich Aufgaben, ohne das Projekt zu berühren) und **Auf der Zeitleiste einfügen** (importiert ins geöffnete Projekt und legt am Ende der Sequenz ab).

![Ergebnisbibliothek der KIs, mit den Miniaturbildern, den Filtern und den Schaltflächen jedes Ergebnisses.](imagens/de/central-biblioteca.jpg)

Der **Verbrauchsverlauf** listet jeden Vorgang mit Datum und Uhrzeit, Modell, Anbieter, Typ und Datei sowie dem Betrag mit seiner Herkunft (geschätzt oder vom Anbieter gemeldet). Wählen Sie den Zeitraum unter **Von** und **Bis** (der aktuelle Monat ist vorgewählt) und den Anbieter; die **Summe im Zeitraum** und der Verbrauch jedes Anbieters erscheinen über der Liste.

![Verbrauchsverlauf, mit den Filtern, der Summe im Zeitraum und der Liste der Vorgänge.](imagens/de/central-historico.jpg)

### Remote-KI im Editor

Die Registerkarte **Remote-KI** des Eigenschaften-Panels (rechts) sendet Anfragen an die Remote-KIs, ohne die Bearbeitung zu verlassen. Wählen Sie ein Modell unter denen der aktivierten Anbieter, verwenden Sie als Eingabe den auf der Zeitleiste gewählten Clip (die ganze Datei) oder Medien der Registerkarte Bibliothek, schreiben Sie die Anfrage und senden Sie. Das Senden verlangt Ihre Zustimmung und erscheint auch in der Zentrale (Aufgaben, Verbrauchsverlauf und Bibliothek). Wenn die Aufgabe abgeschlossen ist, wird das Ergebnis heruntergeladen, gelangt von selbst in die Projektbibliothek und wird auf der Zeitleiste abgelegt, und der Editor meldet das; **Im Monitor prüfen** zeigt das Ergebnis im Monitor, und **Auf der Zeitleiste einfügen** übernimmt es ins Projekt. **Rückgängig** macht das Einfügen rückgängig.

**Dieses Bild animieren.** Oben im Tab **Remote-KI** verwandelt die Karte **Dieses Bild animieren** einen **Bild**clip der Zeitleiste in ein kurzes Video. Wählen Sie den Clip aus, wählen Sie die **KI-Modell** (es erscheinen nur Modelle, die Bilder animieren und deren Anbieter bereits einen Schlüssel hat; bei Anbietern nach Region, wie Alibaba, wählen Sie auch die **Region**), schreiben Sie, wenn Sie möchten, wie sich das Bild bewegen soll, und stellen Sie **Dauer** und **Auflösung** innerhalb der Grenzen des Modells ein. Der Bildschirm zeigt die geschätzten Kosten (oder **Preis nicht bestätigt**, wenn der Katalog keinen Preis enthält) und weist darauf hin, wohin das Bild gesendet wird.

- Das Senden erfolgt erst, nachdem Sie im Dialog bestätigt haben, der Anbieter, Modell, Ziel, geschätzte Kosten, Dauer und Auflösung zeigt und darauf hinweist, dass das Bild in die Cloud gesendet wird. Ohne Bestätigung verlässt nichts den Computer. Bei ausgeschalteter Cloud oder ohne Schlüssel ist die Schaltfläche deaktiviert, und der Bildschirm nennt den Grund und führt zu **Anbieter**.
- Die Aufgabe läuft weiter, auch wenn Sie die Anwendung schließen: Beim erneuten Öffnen erscheint sie wieder unter **Animationen**, wo Sie **Jetzt prüfen**, **Video importieren** oder **Verwerfen** können. Weder Schlüssel noch signierte Adresse werden im Projekt gespeichert.
- Das erzeugte Video kommt als **neues Medium** in die Bibliothek (mit vermerkter Herkunft) und, wenn die Option aktiviert ist, direkt nach dem Originalclip auf die Zeitleiste. Das Originalbild bleibt unverändert. **Abbrechen oder nicht mehr warten** bricht beim Anbieter ab, wenn dieser es erlaubt; andernfalls wird nur die Verfolgung beendet, und der Anbieter kann trotzdem abschließen und berechnen.
- Hier lassen sich nur Bilder animieren. Um ein Einzelbild eines Videos zu animieren, exportieren Sie es als Bild und importieren Sie es.

![Registerkarte Remote-KI der Eigenschaften, mit einem gewählten Videomodell und der Anfrage.](imagens/de/ia-remota-editor.jpg)

### Beispiel: Video und Bild mit Remote-KI

Dieses Beispiel verwendet zwei Modelle verschiedener Anbieter. Schalten Sie vor dem Start die Cloud ein und speichern Sie den API-Schlüssel jedes Anbieters, wie unter **Anbieter, Katalog, Vergleich und Simulator** beschrieben.

1. **4-Sekunden-Video mit zwei Personen, die am Strand gehen (Seedance 2.0 Mini).** Wählen Sie im **Modellkatalog** das **Seedance 2.0 Mini** und einen Anbieter mit Schlüssel (zum Beispiel den mit dem niedrigsten Preis im **Vergleich**). Schreiben Sie die Anfrage (zum Beispiel „zwei Personen gehen gemeinsam an einem Strand bei Sonnenuntergang, sanfte Wellen, Totale“), wählen Sie die Auflösung 720p, die Dauer von 4 Sekunden und schalten Sie, wenn Sie möchten, den erzeugten Ton aus. Prüfen Sie die Kostenschätzung (etwa 0,33 US-Dollar für 4 Sekunden in 720p) und klicken Sie zum Senden.
2. **Bild eines Jugendlichen im Wald (Nano Banana 2).** Wählen Sie das **Nano Banana 2**, schreiben Sie die Anfrage (zum Beispiel „realistisches Porträt eines Jugendlichen in einem grünen Wald, weiches Licht zwischen den Bäumen“) und senden Sie.
3. Prüfen Sie im Zustimmungsfenster Anbieter, Text und Kosten und klicken Sie auf **Senden**. Verfolgen Sie es unter **Aufgaben**: Das Video braucht meist ein bis zwei Minuten, das Bild Sekunden.
4. Wenn die Aufgaben beendet sind, wird das Ergebnis in die **Bibliothek** heruntergeladen. Verwenden Sie **In Aufgabenzeile einfügen**, um vor der Entscheidung zu sehen und zu hören, und **Auf der Zeitleiste einfügen**, um es ins Projekt zu übernehmen.

![Bild aus dem mit Seedance 2.0 Mini erzeugten Beispielvideo: zwei Personen gehen am Strand.](imagens/de/ia-exemplo-video.jpg)

![Mit Nano Banana 2 erzeugtes Beispielbild: ein Jugendlicher im Wald.](imagens/de/ia-exemplo-imagem.jpg)

## Das Video exportieren

Exportieren heißt, die endgültige Videodatei zu erzeugen. Klicken Sie oben rechts im Fenster auf **Exportieren** oder verwenden Sie **Datei › Exportieren…** (Tastenkombination Strg+E).

### Exportvorlagen

Wählen Sie in der Liste links im Exportfenster eine Vorlage. Jede Vorlage enthält bereits die passenden Einstellungen für eine Plattform:

![Fenster Video exportieren mit den Exportvorlagen und Einstellungen.](imagens/de/exportacao.jpg)

- YouTube
- YouTube Shorts
- Instagram Feed
- Instagram Reels
- TikTok
- WhatsApp Status
- WhatsApp-Teilen
- Facebook Feed
- Facebook Reels
- Präsentationen
- Computer und Notebooks
- Benutzerdefinierter Export

Passen Sie die Parameter an und klicken Sie, wenn Sie möchten, auf **Als neu speichern…**, um Ihre Einstellungen zu behalten. Eigene Vorlagen tragen das Abzeichen „Meine Vorlage“ und können bearbeitet, dupliziert oder gelöscht werden. Standardvorlagen können nicht gelöscht werden, aber Sie können mit **Standard wiederherstellen** die ursprünglichen Einstellungen einer Vorlage zurückholen oder **Alle wiederherstellen** verwenden.

### Parameter

- **Dateiformat**: MP4, MOV (QuickTime), MKV, WebM, AVI, MPEG-2 (.mpg) und animiertes GIF. Nicht jedes Format akzeptiert jeden Codec. Wenn die Kombination nicht möglich ist, weist das Fenster darauf hin.
- **Encoder**: **Automatisch (Grafikkarte, wenn verfügbar)**, **Grafikkarte** oder **Software (am kompatibelsten)**. Der Software-Modus ist am sichersten für Dateien, die auf jedem Gerät abspielbar sein müssen.
- **Videocodec**: H.264 (AVC), H.265 (HEVC), AV1, VP9, Apple ProRes, FFV1, QuickTime Animation, Motion JPEG, MPEG-2 oder GIF. Wählen Sie in den meisten Fällen H.264.
- **Profil**: Standard, High, Main oder Baseline des Codecs. Behalten Sie Standard bei, wenn Sie unsicher sind.
- **Ratensteuerung**: **Variable Bitrate (VBR)**, **Konstante Bitrate (CBR)** oder **Konstante Qualität**. Verwenden Sie bei konstanter Qualität Werte zwischen 18 und 23; kleinere Zahlen bedeuten bessere Qualität.
- **Videobitrate (kbps)**: je höher, desto besser die Qualität und desto größer die Datei. Verwenden Sie für das Internet den von der Vorlage vorgeschlagenen Wert.
- **Auflösung**: Aktivieren Sie **Projektauflösung verwenden** oder geben Sie Breite und Höhe in Pixeln an.
- **Bildrate**: **Vom Projekt** oder eine der Standardraten (23,976, 24, 25, 29,97, 30, 50, 59,94 und 60 FPS).
- **Audiocodec**, **Abtastrate** (44,1 kHz, 48 kHz oder 96 kHz), **Kanäle** (Mono, Stereo oder 5.1) und **Audiobitrate (kbps)**.
- **Transparenz exportieren (Alphakanal)**: behält den transparenten Hintergrund bei. Verwenden Sie dies mit ProRes 4444, QuickTime Animation, FFV1, VP9 oder GIF.

### Bereich und Aufteilung der Datei

- **Bereich**: Wählen Sie **Gesamte Sequenz**, um das ganze Projekt zu exportieren, oder **Benutzerdefinierter Bereich**, um nur einen Abschnitt zu exportieren. Legen Sie **Anfang** und **Ende** fest oder verwenden Sie **Anfang an der Abspielposition**.
- **In Dateien aufteilen**: teilt den Export in Teile bis zu einer bestimmten Dauer in Sekunden oder mit einer Größenbegrenzung in MB. Nützlich für Plattformen mit Größenbeschränkung.

### Untertitel beim Export

Wählen Sie unter **Untertitel** **Keine**, **SubRip (.srt)** oder **WebVTT (.vtt)**, um eine Untertiteldatei neben dem Video zu speichern. Aktivieren Sie **Untertitel ins Video zeichnen (eingebrannte Untertitel)**, damit die Untertitel ins Bild geschrieben werden.

### Ziel und Start

1. Wählen Sie den **Zielordner** und den **Dateinamen**.
2. Aktivieren Sie **Im Hintergrund rendern**, wenn Sie weiterarbeiten möchten, während das Video erzeugt wird.
3. Klicken Sie auf **Exportieren**, um zu starten.

### Render-Warteschlange

Jeder Export kommt in die Render-Warteschlange. Öffnen Sie die Warteschlange mit der Schaltfläche **Render-Warteschlange** oder über **Datei › Render-Warteschlange…**. Für jedes Element zeigt die Warteschlange Status, Fortschritt, Geschwindigkeit und verbleibende Zeit:

- **In Warteschlange**: wartet, bis es an der Reihe ist.
- **Wird gerendert**: läuft.
- **Abgeschlossen**: fertig. Verwenden Sie **Exportierte Datei öffnen** oder **Im Ordner anzeigen**.
- **Unterbrochen**: kann mit **Fortsetzen** weitergeführt werden. Beim Fortsetzen verwendet das Programm die bereits erzeugten Blöcke wieder.
- **Fehlgeschlagen**: Die Meldung erklärt den Grund.
- **Abgebrochen**: vom Benutzer unterbrochen.

Verwenden Sie **Export abbrechen**, um ein Element anzuhalten, **Aus der Warteschlange entfernen**, um es aus der Liste zu nehmen, und **Abgeschlossene löschen**, um fertige Elemente zu entfernen.

## Speichern, automatisches Speichern und Wiederherstellung

![Registerkarte Allgemein der Einstellungen mit dem automatischen Speichern.](imagens/de/salvar.jpg)

### Das Projekt speichern

- **Datei › Speichern** (Strg+S): schreibt die Änderungen in die Projektdatei.
- **Datei › Speichern unter…** (Strg+Umschalt+S): schreibt eine Kopie des Projekts unter einem anderen Namen oder in einen anderen Ordner. Das Projekt erhält den Namen der Datei, der im Fenstertitel erscheint.
- **Datei › Sicherungskopie erstellen**: erstellt eine Sicherungskopie des Projekts zum aktuellen Zeitpunkt. Das Programm behält bis zu 10 Kopien jedes Projekts im Sicherungsordner der Anwendung.

Die Projektdatei hat die Endung .med. Das Programm verändert die Original-Mediendateien nicht.

### Automatisches Speichern

Standardmäßig speichert das Programm alle 5 Minuten eine Wiederherstellungskopie. Sie können diese Option ausschalten oder das Intervall ändern, unter **Werkzeuge › Einstellungen…**, Registerkarte **Allgemein**.

Die Wiederherstellungskopie ersetzt nicht die Projektdatei. Sie wird nur angeboten, wenn das Programm nach einem unerwarteten Beenden geöffnet wird, etwa nach einem Stromausfall oder Absturz.

### Ein Projekt wiederherstellen

Wenn das Programm ohne Speichern geschlossen wurde, erscheint beim erneuten Öffnen die Frage „Projekt wiederherstellen“:

- **Ja**: öffnet das Projekt mit den letzten Änderungen.
- **Nein**: öffnet ein leeres Projekt; die Kopie bleibt gespeichert und wird beim nächsten Mal erneut angeboten.

> Es wird empfohlen, häufig manuell mit Strg+S zu speichern, auch wenn das automatische Speichern aktiviert ist.

## Einstellungen und Leistung

![Fenster Einstellungen auf der Registerkarte Cache.](imagens/de/configuracoes.jpg)

Öffnen Sie die Einstellungen unter **Werkzeuge › Einstellungen…** (Tastenkombination Strg+,). Die Einstellungen sind auf vier Registerkarten verteilt. Nichts wird gespeichert, bevor Sie auf **Speichern** klicken.

### Registerkarte Allgemein

- **Benutzer › Vollständiger Name**: Ihr Name.
- **Systemsprache › Sprache**: Deutsch, Spanisch, Französisch, Englisch, Portugiesisch (Brasilien) oder Portugiesisch (Portugal). Beim ersten Start verwendet das Programm die Windows-Sprache, wenn sie eine dieser ist, sonst Englisch. Beim Speichern wird das Programm in der neuen Sprache neu gestartet: Ungespeicherte Änderungen werden vorher abgefragt, und ein gespeichertes Projekt wird wieder geöffnet. Das Handbuch öffnet sich ebenfalls in der gewählten Sprache. Um eine weitere Sprache hinzuzufügen, klicken Sie auf **Neue Sprache installieren**: Das Programm zeigt die auf seiner Website veröffentlichten Sprachen an, lädt das gewählte Paket herunter, prüft es und verwendet die Sprache sofort, auch das Handbuch.
- **Design**: **Dunkel**, **Hell** oder **Wie Windows**. Sie können auch über die Schaltfläche **Design** in der oberen Leiste umschalten.
- **Nach Updates suchen › Monatlich prüfen**: **Ja** (Standard) oder **Nein**. Das Datum der letzten Prüfung erscheint daneben. Mit **Ja** prüft das Programm beim Öffnen selbst, ob es eine neue Version gibt, wenn seit der letzten Prüfung mehr als 30 Tage vergangen sind. Die Anfrage sendet nur die Sprache der Oberfläche und das Betriebssystem; ohne Internet erscheint nichts.
- **Beim Start das letzte Projekt öffnen**.
- **Standardordner**: der Ordner für Projekte und der Ordner für Exporte.
- **Automatisches Speichern**: die Wiederherstellungskopie ein- oder ausschalten und das Intervall festlegen.

Name, Sprache, Design und Update-Einstellung werden in der Windows-Registrierung unter `HKEY_CURRENT_USER\Software\Meu Editor de Vídeo` gespeichert.

### Registerkarte Leistung

![Registerkarte Leistung mit der erkannten Hardware.](imagens/de/desempenho.jpg)

- **Erkannte Hardware**: zeigt Prozessor, Arbeitsspeicher, Grafikkarten, Laufwerke und ob die Grafikkarte Video dekodieren und kodieren kann. Das Programm zeigt außerdem die Grenzen des Computers und eine Nutzungsempfehlung.
- **Vorschau**: Die **Standardqualität der Vorschau** kann **Automatisch**, **Voll**, **1/2 der Auflösung** oder **1/4 der Auflösung** sein. Bei Automatisch wählt das Programm je nach Computer und Projekt und senkt die Auflösung während der Wiedergabe, wenn der Computer nicht mithält. **Speicher für Vorschaubilder** legt fest, wie viel Platz zum Speichern fertiger Bilder verwendet wird.
- **Proxys**: **Proxys in der Vorschau verwenden, wenn vorhanden** und **Proxys für Videos über 1080p automatisch erzeugen**.
- **Beschleunigung**: **Grafikkarte zum Dekodieren und Kodieren von Video verwenden** und **Export-Warteschlange im Hintergrund rendern**.
- **Künstliche Intelligenz**: Das **KI-Gerät** kann **GPU (DirectML), mit Rückfall auf die CPU**, oder **Nur CPU** sein. Bei der GPU-Option wird das Modell automatisch auf dem Prozessor geladen, wenn die Karte oder der Treiber versagt. Die Schaltfläche **Modelle verwalten…** öffnet das Fenster der KI-Modelle.

### Registerkarte Cache

Der Cache speichert Miniaturbilder, Wellenformen, Proxys und KI-Masken, damit sie nicht neu berechnet werden müssen. Auf dieser Registerkarte sehen Sie, wie viel Platz jeder Bereich belegt, legen das **Cache-Limit** in GB fest (Standard 4 GB) und können **Limit jetzt anwenden** oder **Cache leeren** verwenden.

Wenn das Limit überschritten wird, werden die am längsten nicht genutzten Elemente gelöscht. Projekte und Originalmedien werden beim Leeren des Caches nie gelöscht.

### Registerkarte Tastenkombinationen

Diese Registerkarte zeigt alle Aktionen des Programms, nach Kategorien gruppiert. So ändern Sie eine Tastenkombination:

1. Klicken Sie in das Feld der Tastenkombination.
2. Drücken Sie die neue Tastenkombination.
3. Klicken Sie auf **Speichern**.

Wenn die Kombination bereits von einer anderen Aktion verwendet wird, weist das Programm darauf hin und lässt das Speichern nicht zu. Verwenden Sie **Standard** bei einer Aktion, um zur ursprünglichen Tastenkombination zurückzukehren, oder **Alle Standards wiederherstellen**, um alle Änderungen rückgängig zu machen. Die Menüs zeigen immer die verwendete Tastenkombination.

## Tastenkombinationen

Dies sind die Standard-Tastenkombinationen. Sie können sie unter **Werkzeuge › Einstellungen… › Tastenkombinationen** ändern, außer denen der Bildschirmaufnahme, die fest vorgegeben sind.

| Aktion | Tastenkombination |
|---|---|
| Neues Projekt | Strg+N |
| Projekt öffnen | Strg+O |
| Speichern | Strg+S |
| Speichern unter | Strg+Umschalt+S |
| Medien importieren | Strg+I |
| Exportieren | Strg+E |
| Rückgängig | Strg+Z |
| Wiederholen | Strg+Y oder Strg+Umschalt+Z |
| Einstellungen | Strg+, |
| Benutzerhandbuch | F1 |
| Virtueller Assistent | Umschalt+F1 |
| Wiedergabe / Pause | Leertaste |
| Vollbild | F11 (Esc oder F11 zum Beenden) |
| Vorheriges Bild | ← |
| Nächstes Bild | → |
| 1 Sekunde zurück | Umschalt+← |
| 1 Sekunde vor | Umschalt+→ |
| Zum Anfang | Pos1 |
| Zum Ende | Ende |
| Vorheriger Schnitt | ↑ |
| Nächster Schnitt | ↓ |
| Clip an der Abspielposition teilen | S oder Strg+K |
| Löschen | Entf oder Rücktaste |
| Löschen und Lücke schließen | Umschalt+Entf |
| Kopieren | Strg+C |
| Ausschneiden | Strg+X |
| Einfügen | Strg+V |
| Duplizieren | Strg+D |
| Alles auswählen | Strg+A |
| Gruppieren | Strg+G |
| Gruppierung aufheben | Strg+Umschalt+G |
| Marker hinzufügen | M |
| Zoom der Bildschirmaufnahme (ein- und ausschalten) | Ctrl+Alt (ein Tipp) |
| Magnet ein/aus | N |
| Zeitleiste vergrößern | Strg++ (Plustaste) |
| Zeitleiste verkleinern | Strg+- (Minustaste) |
| An Fenster anpassen | Umschalt+Z |
| Multikamera: Kamera 1 bis 4 | Alt+1 bis Alt+4 |
| Bildschirmaufnahme beenden | F10 |
| Aufnahmefenster schließen (wenn keine Aufnahme läuft) | Esc |

## Datenschutz

Meu Editor de Vídeo wurde dafür gemacht, auf Ihrem Computer zu arbeiten:

- Ihre Videos, Fotos, Audiodateien, Texte und Projekte werden ausschließlich auf Ihrem Computer verarbeitet.
- Auch die Funktionen der künstlichen Intelligenz laufen auf Ihrem Computer. Es werden keine Inhalte ins Internet gesendet, es sei denn, Sie schalten die Cloud-KI ein (siehe unten).
- Das Programm sammelt keine Nutzungsdaten und sendet keine Telemetrie.
- Das Programm aktualisiert sich nicht selbst: Es prüft nur, ob es eine neue Version gibt, und Sie entscheiden, ob Sie sie installieren.

Es gibt vier Ausnahmen. Unter **Hilfe › Nach Updates suchen** (und alle 30 Tage, wenn die Option eingeschaltet ist) fragt das Programm seine Website ab und sendet dabei nur die Sprache der Oberfläche und das Betriebssystem. Wenn Sie im Werkzeug **KI-Modelle herunterladen** auf **Installieren** klicken, lädt das Programm die Dateien der KI-Modelle von den offiziellen Seiten ihrer Autoren herunter, nämlich huggingface.co und github.com. Nur die gewählten Modelle werden heruntergeladen, und es werden keine Daten Ihres Projekts gesendet. Nach der Installation funktionieren die Modelle ohne Internet. Sie können auch bereits heruntergeladene Modellpakete mit **Paket installieren…** ohne Internet installieren. Wenn Sie in den **Einstellungen** **Neue Sprache installieren** öffnen, liest das Programm die Sprachliste von seiner Website und lädt das Paket der gewählten Sprache herunter; es werden keine Daten von Ihnen oder Ihrem Projekt gesendet.

Die vierte Ausnahme ist die **Cloud-KI** der **KI-Zentrale**, die optional ist und ausgeschaltet bleibt. Erst wenn Sie sie einschalten, den API-Schlüssel eines Anbieters hinterlegen und das Zustimmungsfenster bestätigen, sendet das Programm an den gewählten Anbieter genau das, was dieses Fenster gezeigt hat (Dateien, Einzelbilder oder Text), direkt an die Adresse des Anbieters über eine sichere Verbindung. Das Programm nutzt keinen Vermittlungsserver und bewahrt den Schlüssel nicht außerhalb des Anmeldeinformations-Tresors des Systems auf. Was der Anbieter mit den Daten macht (Aufbewahrung, Nutzung), richtet sich nach seinen Bedingungen und seiner Datenschutzerklärung, und die Abrechnung erfolgt durch ihn. Sie können die Cloud-KI jederzeit ausschalten.

Um die Lizenzen und die verwendeten Komponenten von Drittanbietern zu sehen, öffnen Sie **Hilfe › Über Meu Editor de Vídeo**. Der vollständige Text der Lizenzen befindet sich unter **Hilfe › Lizenzen von Drittanbietern**.

## Fehlerbehebung

### Die KI-Funktion ist „Nicht verfügbar“

Das Modell der Funktion wurde noch nicht installiert. Gehen Sie zu **Werkzeuge › KI-Modelle…**, klicken Sie auf **Modelle herunterladen…**, wählen Sie die Modelle aus und klicken Sie auf **Installieren**. Das Werkzeug installiert zuerst die Abhängigkeiten, falls vorhanden. Für die Funktion Hintergrund entfernen ist keine Installation nötig.

### Die Cloud-KI sendet nicht oder die Aufgabe ist fehlgeschlagen

Prüfen Sie in der **Zentrale für Remote- und Cloud-KI**, ob die Cloud und der Anbieter eingeschaltet sind, ob der API-Schlüssel gespeichert wurde (**Anbieter**, **Schlüssel speichern**) und ob das Kostenlimit nicht erreicht wurde (**KI-Einstellungen**). Unter **Aufgaben** zeigt die fehlgeschlagene Aufgabe den vom Anbieter genannten Grund und einen Hinweis für die häufigsten Fälle, etwa offene Zahlung oder abgelehnter Schlüssel. Ohne Internet wird nichts berechnet, und der Editor funktioniert weiter. Ist die Verbindung mitten im Senden abgebrochen, bleibt die Aufgabe als unsicher markiert und wird nicht von selbst erneut gesendet: Prüfen Sie den Status, bevor Sie es erneut versuchen.

### Die Installation eines Modells wurde unterbrochen

Öffnen Sie erneut **Modelle herunterladen…** und klicken Sie auf **Installieren**. Der Download wird dort fortgesetzt, wo er aufgehört hat. Ist die heruntergeladene Datei unvollständig oder verändert, wird sie verworfen und erneut heruntergeladen.

### Die Vorschau ruckelt oder ist langsam

- Wählen Sie oben im Monitor unter **Vorschauauflösung** **1/2** oder **1/4**.
- Verwenden Sie Proxys, indem Sie für große Videos mit **Bearbeitungsproxy erzeugen (540p)** Proxys erstellen.
- Schließen Sie andere ressourcenintensive Programme während der Bearbeitung.
- Prüfen Sie unter **Einstellungen › Leistung**, ob die Grafikkartenbeschleunigung aktiviert ist.

Der Export verwendet immer die Originalauflösung, daher kann ein Video in der Vorschau ruckeln und trotzdem korrekt exportiert werden.

### Ein Medium wird als fehlend angezeigt

Die Datei wurde verschoben, umbenannt oder gelöscht. Verwenden Sie **Projekt › Fehlende Medien suchen…**, um den neuen Pfad anzugeben. Um das zu vermeiden, verwenden Sie **Medien ins Projekt einpacken**, bevor Sie das Projekt verschieben.

### „Nicht unterstütztes Dateiformat“

Das Programm kann dieses Format nicht lesen. Konvertieren Sie die Datei mit einem anderen Konvertierungsprogramm in ein gängiges Format wie MP4 (Video) oder MP3 und WAV (Audio) und importieren Sie sie erneut.

### Der Export ist fehlgeschlagen

- Lesen Sie die Meldung in der Render-Warteschlange. Sie nennt den Grund.
- Wenn die Meldung einen mit dem Format inkompatiblen Codec nennt, wählen Sie einen anderen Codec oder ein anderes Format.
- Wenn der Fehler die Grafikkarte betrifft, wählen Sie den Encoder **Software (am kompatibelsten)** und exportieren Sie erneut.
- Wenn sich die Datei auf anderen Geräten nicht öffnen lässt, verwenden Sie die Vorlage **Computer und Notebooks** oder das Format MP4 mit H.264.

### Ich habe nach einem Absturz Änderungen verloren

Beantworten Sie beim Öffnen des Programms die Frage „Projekt wiederherstellen“ mit **Ja**. Wenn sie nicht erscheint, suchen Sie die Sicherungskopie des Projekts im Sicherungsordner der Anwendung unter `%LOCALAPPDATA%\MeuEditorDeVideo\backups`.

### Das Programm öffnet sich nicht oder zeigt Fehler

Die Betriebsprotokolle (Logs) befinden sich im Ordner `%LOCALAPPDATA%\MeuEditorDeVideo\logs`. Um ihn zu öffnen, verwenden Sie **Hilfe › Protokollordner öffnen** (oder drücken Sie Windows + R, fügen Sie diesen Pfad ein und drücken Sie die Eingabetaste). Wenn Sie um Hilfe bitten, senden Sie die neueste Protokolldatei zusammen mit dem Text aus **Hilfe › Systeminformationen…**. Die Protokolle enthalten nicht den Inhalt Ihrer Videos. Unter Linux ist der Ordner `~/.local/share/MeuEditorDeVideo/logs`.

### Unter Linux funktioniert die Bildschirmaufnahme nicht

Unter Linux mit Wayland (Standard bei Ubuntu und bei Debian mit GNOME) erlaubt das System anderen Programmen nicht, den Bildschirm aufzunehmen: die Bildschirmaufnahme ist nicht verfügbar (mit einem Hinweis), und F10 funktioniert nur, wenn das Programm im Vordergrund ist. Kamera und Mikrofon funktionieren weiterhin. Um den Bildschirm aufzunehmen, melden Sie sich ab und wählen auf dem Anmeldebildschirm die **Xorg**-Sitzung (zum Beispiel „Ubuntu auf Xorg“).

### Fragen zur installierten Version

Öffnen Sie **Hilfe › Über Meu Editor de Vídeo**, um die Programmversion, die Lizenz, die Datenschutzinformationen und die Liste der verwendeten Komponenten und KI-Modelle zu sehen. Im selben Fenster öffnet **Besuchen Sie unsere Website** die Website von Meu Editor de Vídeo in Ihrer Sprache und **GitHub** den Quellcode. Um den Support zu kontaktieren, verwenden Sie **Hilfe › Technischer Support**.
