# Technoscope Live-Untertitel · Handbuch {#baslangic}

Windows 10 / 11 (64 Bit) · by Kamil Özgen · Technoscope

![Hauptfenster](../ekran/altyazi-de-koyu.png)

## Was macht das Programm? {#ne}

Es hört mit, was der Computer abspielt, erkennt englische oder deutsche Sprache und zeigt sie als **türkische Untertitel** in einer Leiste am unteren Bildschirmrand. Die Quelle spielt keine Rolle: Teams, Zoom, YouTube, eine Videodatei.

**Erkennung und Übersetzung laufen auf diesem Computer.** Ton und Text werden nirgendwohin gesendet. Internet ist nur nötig, um die Modelldateien einmal herunterzuladen. Programm und Modelle sind kostenlos.

> Automatische Übersetzungen enthalten Fehler. Bei wichtigen Punkten wie Zahlen, Terminen und Verträgen das Original prüfen; dafür gibt es „Originaltext auch anzeigen“.

## Schnellstart {#hizli}

1. Die exe in einen Ordner mit mindestens 10 GB freiem Speicher legen und starten.
2. **Übersetzungsqualität** wählen und **Herunterladen** drücken. Das ist nur einmal nötig und wird nach einer Unterbrechung fortgesetzt.
3. **Untertitel starten** drücken. Das Laden der Modelle dauert einen Moment, dann öffnet sich die Leiste.
4. Besprechung oder Video öffnen.

> Falls Windows vor einem „unbekannten Herausgeber“ warnt: **Weitere Informationen → Trotzdem ausführen**.

## Auf einen anderen Computer übertragen {#tasima}

Alle Dateien liegen im Ordner **Dosyalar** neben der exe. Die exe und diesen Ordner zusammen auf einen USB-Datenträger kopieren; der andere Computer braucht keinen Download. Der Datenträger muss mit exFAT oder NTFS formatiert sein (FAT32 kann keine Dateien über 4 GB speichern).

Vor der Nutzung auf einem Firmenrechner bitte die IT fragen.

## Einstellungen {#ayarlar}

| Einstellung | Bedeutung |
|---|---|
| Audioausgabe | Der Lautsprecher / das Headset, das mitgehört wird. Die Standardausgabe wechselt automatisch mit, wenn ein Headset angeschlossen wird. Nutzt Teams eine andere Ausgabe, diese wählen. Für ein einzelnes Programm z. B. **Nur Firefox** wählen; fehlt es, dort zuerst Ton abspielen (ab Windows 10 2004). |
| Audioeingang | Mikrofon oder Line-in. Mit dem runden Knopf links wählen Sie, was übersetzt wird: entweder **Audioausgabe** oder **Audioeingang**, nie beides. |
| Gesprochene Sprache | Passend zur Sprache Englisch oder Deutsch wählen; auch bei laufenden Untertiteln änderbar. Mit der falschen Sprache wird die Übersetzung unbrauchbar. |
| Übersetzungsqualität | Ausgewogen: Grafikkarte mit 8 GB. Hoch: ab 12 GB. Ohne Grafikkarte: nur CPU, mit deutlicher Verzögerung. |
| Fachbegriffe | Im Fenster **Einstellungen…**. Durch Kommas getrennte Liste; hilft beim Erkennen und beim Schreiben. `Kreuzschiene=router` schreibt router in der Übersetzung. |

## Untertitelleiste {#serit}

- Mit der Maus verschieben, am Rand in der Größe ändern; die Position wird gemerkt.
- Ist **Auf dem Bildschirm zeigen** aus, erscheint keine Leiste; die Übersetzung steht nur im Textfeld des Hauptfensters.
- Unter **Einstellungen…** lassen sich Schriftart, Größe, Stärke und Farbe für türkische Untertitel und Originaltext getrennt, die Position des Originals (oben / unten), Hintergrundfarbe und -deckkraft, Kontur, Ausrichtung und Satzanzahl einstellen. Änderungen sind sofort sichtbar; ohne laufende Untertitel erscheint ein Beispieltext.
- Bei Hintergrund-Deckkraft 0 ist nur der Text sichtbar. Dann **Textkontur** einschalten, damit er überall lesbar bleibt.
- Ist **Sperren** an, ignoriert die Maus die Leiste und Klicks gehen an das Fenster darunter. Zum Verschieben die Sperre unter **Einstellungen…** aufheben.
- **Weiß** ist die endgültige Übersetzung, **Gelb** eine Vorschau vor dem Satzende, die danach korrigiert wird (Farben änderbar). Ist **Vorschau anzeigen** aus, erscheint jeder Satz einmal, in Weiß, nach seinem Ende. Die Vorschau braucht eine NVIDIA-Grafikkarte.
- Rechtsklick: Darstellung, Schriftgröße, Originaltext, Ausblenden, Stopp.
- Beim Teilen des ganzen Bildschirms ist die Leiste sichtbar, beim Teilen eines einzelnen Fensters nicht.

## Gut zu wissen {#sinirlar}

- **Desktop-Verknüpfung** legt eine Verknüpfung an; nach einem Update öffnet sie die neue Version.
- Das Mikrofon wird nur genutzt, solange **Audioeingang** gewählt ist.
- Reden mehrere gleichzeitig, leidet die Erkennung. Sprecher werden nicht unterschieden.
- Türkische Sprache wird nicht erkannt; die gesprochene Sprache muss Englisch oder Deutsch sein.
- Ohne **Text speichern** wird nichts auf die Festplatte geschrieben. Für das Protokollieren einer Besprechung kann die Zustimmung der Teilnehmer nötig sein.

## Problemlösung {#sorun}

| Symptom | Lösung |
|---|---|
| Der Pegel bewegt sich nicht | Falsche Audioausgabe. Denselben Lautsprecher wie in den Teams-Audioeinstellungen wählen. |
| „Der Computer kommt nicht nach“ | Eine leichtere Qualität wählen und andere Programme schließen, die die Grafikkarte nutzen. |
| „Visual C++ fehlt“ | vc_redist.x64.exe von Microsoft installieren. |
| Untertitel kommen spät | **Vorschau anzeigen** einschalten; dann erscheint die Übersetzung vor dem Satzende. Ausgeschaltet wartet das Programm auf das Satzende. |
| Fachbegriffe sind falsch | Die Wörter unter **Einstellungen…** im Feld Fachbegriffe ergänzen. |
| Übersetzung ergibt keinen Sinn | Vielleicht ist die falsche **Gesprochene Sprache** gewählt. |
| Neue Version? | Oben auf **Nach Updates suchen** klicken. Nur dann geht das Programm ins Internet. |

## Open-Source-Komponenten {#lisans}

whisper.cpp und llama.cpp (MIT) · OpenAI-Whisper-Modelle (MIT) · Silero VAD (MIT) · Google Gemma 4 (Apache 2.0)
