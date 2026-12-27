# Technoscope Live-Untertitel · Handbuch {#baslangic}

Windows 10 / 11 (64 Bit) · by Kamil Özgen · Technoscope

![Hauptfenster](../ekran/altyazi-de-koyu.png)

## Was macht das Programm? {#ne}

Es hört mit, was der Computer abspielt, erkennt die Sprache und zeigt sie als **Untertitel in der gewählten Sprache** in einer Leiste auf dem Bildschirm. Gedacht ist es vor allem für Englisch und Deutsch ins Türkische; andere Sprachen sind ebenfalls wählbar. Die Quelle spielt keine Rolle: Teams, Zoom, YouTube, eine Videodatei.

**Erkennung und Übersetzung laufen auf diesem Computer.** Ton und Text werden nirgendwohin gesendet. Internet ist nur nötig, um die Modelldateien einmal herunterzuladen. Programm und Modelle sind kostenlos. Auf Wunsch übersetzt ein Online-Dienst: [Online-Übersetzung](#internet).

> Automatische Übersetzungen enthalten Fehler. Bei wichtigen Punkten wie Zahlen, Terminen und Verträgen das Original prüfen; dafür gibt es „Originaltext auch anzeigen“.

## Schnellstart {#hizli}

1. Die exe in einen Ordner mit mindestens 10 GB freiem Speicher legen und starten.
2. Im Reiter **Allgemein** die **Übersetzungsqualität** wählen und **Herunterladen** drücken. Das ist nur einmal nötig und wird nach einer Unterbrechung fortgesetzt.
3. Im Reiter **Untertitel** Audioquelle und Sprachen wählen, dann **Untertitel starten** drücken. Das Laden der Modelle dauert einen Moment, dann öffnet sich die Leiste.
4. Besprechung oder Video öffnen.

> Falls Windows vor einem „unbekannten Herausgeber“ warnt: **Weitere Informationen → Trotzdem ausführen**.

## Auf einen anderen Computer übertragen {#tasima}

Alle Dateien liegen im Ordner **Dosyalar** neben der exe. Die exe und diesen Ordner zusammen auf einen USB-Datenträger kopieren; der andere Computer braucht keinen Download. Der Datenträger muss mit exFAT oder NTFS formatiert sein (FAT32 kann keine Dateien über 4 GB speichern).

Vor der Nutzung auf einem Firmenrechner bitte die IT fragen.

## Reiter Untertitel {#ayarlar}

| Einstellung | Bedeutung |
|---|---|
| Audioausgabe | Der Lautsprecher / das Headset, das mitgehört wird. Die Standardausgabe wechselt automatisch mit, wenn ein Headset angeschlossen wird. Nutzt Teams eine andere Ausgabe, diese wählen. Für ein einzelnes Programm z. B. **Nur Firefox** wählen; fehlt es, dort zuerst Ton abspielen (ab Windows 10 2004). |
| Audioeingang | Mikrofon oder Line-in. Mit dem runden Knopf links wählen Sie, was übersetzt wird: entweder **Audioausgabe** oder **Audioeingang**, nie beides. |
| Gesprochene Sprache | Die Sprache der Rede. Mit der falschen Sprache wird die Übersetzung unbrauchbar. Das Programm schaltet nicht selbst um; hört es eine andere Sprache, warnt es einige Sekunden auf der Leiste und im Hauptfenster. |
| Untertitelsprache | Die Sprache der Untertitel. Ist sie gleich der gesprochenen Sprache, wird nicht übersetzt, sondern das Gesagte direkt geschrieben. |
| Text in der Leiste | **Nur der aktuelle Satz:** erscheint beim Sprechen und wird am Satzende an gleicher Stelle korrigiert; das ist am schnellsten. Beginnt ein neuer Satz, bleibt der vorige einige Sekunden darüber stehen (Reiter **Aussehen**: **Vorigen Satz halten**). **Nur fertige Sätze:** Die Übersetzung erscheint einmal nach dem Satz, also später. **Fertige Sätze + Vorschau:** Unter den fertigen Sätzen steht auch der laufende Satz. |
| Originaltext auch anzeigen | Ergänzt die Übersetzung um den Text in der gesprochenen Sprache. |

Quelle und Sprachen lassen sich auch bei laufenden Untertiteln ändern.

### Andere Sprachen

Englisch, Deutsch und Türkisch stehen immer in den Listen. Für eine andere Sprache **Weitere Sprachen…** wählen und lostippen; mit jedem Buchstaben wird die Liste kürzer. Die zuletzt gewählte andere Sprache bleibt in der Liste.

Sprachen mit dem Zusatz **ungetestet** kennen die Modelle, sie wurden mit diesem Programm aber noch nicht ausprobiert. Sie funktionieren, die Qualität sollte man jedoch prüfen.

## Reiter Aussehen {#gorunum}

- **Übersetzung**, **Vorschau** und **Originaltext** werden getrennt eingestellt: Schriftart, Größe, fett, Farbe, Kontur, Ausrichtung. Das Original kann über oder unter der Übersetzung stehen.
- Die Leiste ist durchsichtig, sichtbar ist nur der Text. Für einen Hintergrund die **Deckkraft** erhöhen; er liegt nur hinter dem Text.
- Zum Verschieben die Leiste am Text ziehen. Zum Ändern der Größe diesen Reiter öffnen und am Rand der Leiste ziehen.
- Hintergrund, Deckkraft, Höchstzahl der Sätze und Löschen bei Stille gelten für die ganze Leiste.
- Die **Vorlagen** ändern Farben und Hintergrund mit einem Klick.
- Änderungen sind bei laufenden Untertiteln sofort sichtbar.

## Einstellungen speichern {#kayit}

Das Programm startet immer mit den letzten Einstellungen. Für verschiedene Aufgaben lassen sich eigene Einträge anlegen:

1. Alles einstellen, oben rechts **Speichern…** drücken und einen Namen vergeben (z. B. Teams-Besprechung).
2. Wird der Name später in der Liste gewählt, kommen alle Einstellungen zurück.
3. Nach einer Änderung steht **geändert** neben dem Namen. **Aktualisieren** schreibt die Änderung in den Eintrag.
4. Mit **⋯** lässt sich der Eintrag umbenennen oder löschen.

Wird das Programm geschlossen oder ein anderer Eintrag gewählt, ohne Aktualisieren zu drücken, fragt das Programm nach. Das Verschieben der Leiste zählt nicht als Änderung.

## Reiter Allgemein {#genel}

| Einstellung | Bedeutung |
|---|---|
| Übersetzungsqualität | Ausgewogen: Grafikkarte mit 8 GB, auch neben Programmen wie vMix. Mittel: ebenfalls 8 GB, aber nur, wenn kein anderes Programm (z. B. vMix) die Karte nutzt; übersetzt besser, langsamer. Hoch: ab 12 GB. Ohne Grafikkarte: nur CPU, mit deutlicher Verzögerung. |
| Modelldateien | **Dateien prüfen** testet, ob die geladenen Dateien unbeschädigt sind; dafür ist kein Internet nötig. Ist eine Datei beschädigt oder fehlt sie, lädt **Herunterladen** nur diese. |
| Fachbegriffe | Durch Kommas getrennte Liste; hilft beim Erkennen und beim Schreiben. `Kreuzschiene=router` schreibt router in der Übersetzung. |
| Desktop | Legt eine Verknüpfung an; nach einem Update öffnet sie die neue Version. |

## Online-Übersetzung {#internet}

Normalerweise wird auf diesem Computer übersetzt. Für bessere Ergebnisse im Reiter **Allgemein** unter **Wo übersetzen** **DeepL** oder **Google Gemini** wählen.

1. Den Dienst wählen, auf **Schlüssel holen** klicken und mit dem eigenen Konto einen API-Schlüssel erstellen.
2. Den Schlüssel in das Feld einfügen und **Testen** drücken. Erscheint ein übersetzter Beispielsatz, funktioniert es.

- **Was gesendet wird:** der auf diesem Computer erkannte Text und einige vorherige Sätze. Bei Gemini auch die Fachbegriffe. Der Ton wird nicht gesendet.
- **Nicht für vertrauliche Besprechungen verwenden.** Getrennte Einstellungen speichern: **Auf diesem Computer** für Teams, online für YouTube. Solange online übersetzt wird, steht der Name des Dienstes im Hauptreiter.
- **Kosten und Grenzen:** Das kostenlose Kontingent der Dienste ist begrenzt und kann sich ändern; bitte dort nachsehen. Google darf Texte aus der kostenlosen Nutzung zur Verbesserung seiner Produkte verwenden.
- **Restliches Kontingent:** steht im selben Bereich. DeepL meldet die verbleibenden Zeichen. Google meldet das Kontingent nicht an Programme; für Gemini erscheinen deshalb nur die heute von diesem Programm gesendeten Anfragen und ein Link zur Seite von Google.
- **Bei Verbindungsabbruch, erreichtem Limit oder verbrauchtem Kontingent** übernimmt das Modell auf diesem Computer. Deshalb werden die Modelldateien weiterhin gebraucht.
- Die **Vorschau** entsteht immer auf diesem Computer; nur fertige Sätze werden gesendet.
- Der Schlüssel wird für Ihr Windows-Konto verschlüsselt gespeichert. Er steht nicht in gespeicherten Einstellungen und wandert nicht auf andere Computer.

## Untertitelleiste {#serit}

- Mit der Maus verschieben, am Rand in der Größe ändern; die Position wird gemerkt. **Nach unten** und **Nach oben** setzen sie an den Bildschirmrand.
- Ist **Auf dem Bildschirm zeigen** aus, erscheint keine Leiste; die Übersetzung steht nur im Textfeld des Hauptfensters.
- Mit **Nur bei sichtbarem Video** verschwinden die Untertitel beim Wechsel in einen anderen Tab oder wenn ein Fenster das Video verdeckt, und kommen danach zurück. Der beim Start geöffnete Tab gilt immer als der angesehene.
- Bei Deckkraft 0 ist nur der Text sichtbar. Dann **Kontur** eingeschaltet lassen, damit er überall lesbar bleibt.
- Ist **Sperren** an, ignoriert die Maus die Leiste und Klicks gehen an das Fenster darunter. Zum Verschieben die Sperre im Reiter Aussehen aufheben.
- Die **Vorschau** erscheint vor dem Satzende (anfangs gelb) und wird durch die endgültige Übersetzung ersetzt. Ist sie aus, erscheint jeder Satz einmal, nach seinem Ende. Die Vorschau braucht eine NVIDIA-Grafikkarte.
- Rechtsklick: Darstellung, Schriftgröße, Originaltext, Ausblenden, Stopp.
- Beim Teilen des ganzen Bildschirms ist die Leiste sichtbar, beim Teilen eines einzelnen Fensters nicht.

## Video folgen {#takip}

Ist **Video folgen** im Reiter Aussehen an, sitzt die Leiste unter dem Video im Browser und wandert mit dem Fenster mit; die Schrift wächst und schrumpft mit der Breite des Videos. Die eingestellte Schriftgröße gilt für ein 1280 Pixel breites Video.

- Wählbar sind **Direkt unter dem Video** und **Im Video, unten**. Im Vollbild ist darunter kein Platz, dann rückt die Leiste ins Video.
- Im Video sitzt die Leiste etwas über dem unteren Rand, damit die Suchleiste frei bleibt. Zum Verschieben den Text nach oben oder unten ziehen; die Position wird gemerkt. Bei **Sperren** lässt sie sich nicht ziehen.
- YouTube und Videos mit den eigenen Bedienelementen des Browsers werden gefunden. Bei manchen Seiten ist die Position nicht verfügbar; dann sitzt die Leiste am unteren Rand des Fensters.
- Verfolgt wird der vorderste Browser oder Videoplayer. Ist die Audioquelle ein einzelnes Programm wie **Nur Firefox**, wird nur dessen Fenster verfolgt.
- Es werden keine Bildschirmfotos gemacht; die Position kommt aus der Windows-Schnittstelle für Barrierefreiheit.
- Nach dem Ausschalten kehrt die Leiste an die von Hand gewählte Stelle zurück.

## Browser {#video}

Die Schaltfläche **Browser…** im Reiter Untertitel öffnet den eigenen Browser des Programms. Dort sehen Sie YouTube oder öffnen ein Video von Ihrem Computer. Das Programm hört eine zweite Kopie des Videos lautlos im Voraus und bereitet die Untertitel vor. Der Text erscheint **genau dann, wenn gesprochen wird**, und ändert sich danach nicht mehr.

1. Gesprochene Sprache und Untertitelsprache wählen, dann **Browser…** drücken.
2. Das Video auf YouTube öffnen, seine Adresse in das Adressfeld einfügen oder einen Suchbegriff eingeben und Enter drücken. Für ein Video auf dem Computer **Datei…** verwenden.
3. Das Video wartet einige Sekunden und startet von selbst, sobald die Untertitel bereit sind. Auch nach einem Sprung wartet es kurz.

- **Eine Audioausgabe muss nicht gewählt werden.** Der Ton kommt direkt aus diesem Browser; Firefox oder ein anderer Browser wird nicht benutzt.
- Die Untertitel setzen sich von selbst ans Video. Im Reiter **Aussehen** **Direkt unter dem Video** oder **Im Video, unten** wählen.
- **Mit Livestreams, Teams und Zoom geht es nicht**, weil es dort nichts im Voraus zu hören gibt. Dafür die Untertitel im Hauptfenster starten.
- Der Ton geschützter Seiten wie Netflix ist möglicherweise nicht verfügbar.
- Solange das Fenster offen ist, wird das Internet benutzt und das Video zweimal geladen. Erkennung und Übersetzung laufen weiterhin auf Ihrem Computer.
- Beim Schließen des Fensters stoppen auch die Untertitel.

## Wortbedeutung {#kelime}

Für alle, die eine Sprache lernen: Ist **Originaltext auch anzeigen** an, die Maus auf einem Wort des Originaltexts ruhen lassen. Ein kleines Feld zeigt, was das Wort **in diesem Satz** bedeutet, und die Wörterbuchform (Artikel und Plural bei Nomen, Infinitiv bei Verben).

- Das Feld öffnet sich über dem Satz und verdeckt die Übersetzung nicht.
- Im deutschen Text stehen Zahlen so, wie man sie liest: „elf Quadratmeter“ statt „11 Quadratmeter“. Für Ziffern im Reiter **Aussehen** das Häkchen bei **Deutsche Zahlen als Wort** entfernen. Technische Namen wie „ST 2110“ bleiben unverändert.
- Solange die Maus auf dem Text steht, ändern sich die Untertitel nicht. Im eigenen Browser des Programms hält auch das Video an und läuft weiter, wenn Sie die Maus wegziehen.
- Die Bedeutung liefert das Übersetzungsmodell auf Ihrem Computer, ohne Internet. Sie kann gelegentlich falsch sein.

## Tastenkürzel {#kisayol}

Im Reiter **Tastenkürzel** in ein Feld klicken und die Tasten drücken (z. B. Strg + Alt + S). Die Kürzel wirken auch, während ein anderes Programm aktiv ist. **Entf** leert das Feld. Steht dort „Von einem anderen Programm belegt“, andere Tasten wählen.

## Stream Deck {#streamdeck}

Benötigt die Stream-Deck-Software von Elgato (ab 6.4).

1. Im Reiter **Tastenkürzel** auf **Stream-Deck-Plug-in installieren** klicken.
2. Die Installation im geöffneten Stream-Deck-Fenster bestätigen.
3. In Stream Deck die Tasten unter **Technoscope Live-Untertitel** an die gewünschte Stelle ziehen.

Für alles oben Genannte gibt es eine Taste. Bei **Gesprochene Sprache**, **Untertitelsprache** und **Gespeicherte Einstellungen** wird in den Einstellungen der Taste festgelegt, was sie auswählt. Die Tasten zeigen den aktuellen Zustand. Ist das Programm geschlossen, öffnet die **Start**-Taste es und startet die Untertitel.

Für die Drehregler des **Stream Deck +** gibt es vier Funktionen: **Text Size** (drehen ändert die Schriftgröße, drücken blendet die Leiste aus), **Spoken Language** und **Subtitle Language** (drehen wechselt die Sprache, drücken startet oder stoppt) und **Where to Translate** (drehen wählt offline, DeepL oder Google Gemini; die Anzeige zeigt, ob eine Verbindung besteht, drücken verbindet neu, und ohne Schlüssel öffnet sich das Fenster). Bei DeepL sieht man die verbleibenden Zeichen, bei Gemini die heute gesendeten Anfragen.

Das Plug-in spricht nur innerhalb dieses Computers mit dem Programm.

## Gut zu wissen {#sinirlar}

- Das Mikrofon wird nur genutzt, solange **Audioeingang** gewählt ist.
- Reden mehrere gleichzeitig, leidet die Erkennung. Sprecher werden nicht unterschieden.
- Die Sprache wird nicht automatisch erkannt; die gesprochene Sprache wählen Sie selbst.
- Ohne **Text speichern** wird nichts auf die Festplatte geschrieben. Für das Protokollieren einer Besprechung kann die Zustimmung der Teilnehmer nötig sein.

## Problemlösung {#sorun}

| Symptom | Lösung |
|---|---|
| Der Pegel bewegt sich nicht | Falsche Audioausgabe. Denselben Lautsprecher wie in den Teams-Audioeinstellungen wählen. |
| „Der Computer kommt nicht nach“ | Eine leichtere Qualität wählen und andere Programme schließen, die die Grafikkarte nutzen. |
| „Visual C++ fehlt“ | vc_redist.x64.exe von Microsoft installieren. |
| Untertitel kommen spät | Im Reiter Untertitel **Nur der aktuelle Satz** wählen; dann erscheint die Übersetzung vor dem Satzende. Bei **Nur fertige Sätze** wartet das Programm auf das Satzende; lange Sätze werden an Kommas und ähnlichen Stellen geteilt. |
| Fachbegriffe sind falsch | Die Wörter im Reiter **Allgemein** im Feld Fachbegriffe ergänzen. |
| Übersetzung ergibt keinen Sinn | Vielleicht ist die falsche **Gesprochene Sprache** gewählt. Wenn sie stimmt, die [Online-Übersetzung](#internet) versuchen. |
| Untertitel starten nicht, Modellfehler | Im Reiter **Allgemein** auf **Dateien prüfen** klicken. |
| Die Leiste geht nicht unter das Video | Das Browserfenster nach vorn holen und einige Sekunden warten. Wird das Video nicht gefunden, bleibt die Leiste am unteren Fensterrand; dann **Video folgen** ausschalten und sie von Hand platzieren. |
| Eine Stream-Deck-Taste ist grau | Das Programm ist geschlossen. **Start** drücken oder das Programm öffnen. |
| Neue Version? | Oben auf **Nach Updates suchen** klicken. Nur dann sucht das Programm nach Updates. |

## Open-Source-Komponenten {#lisans}

whisper.cpp und llama.cpp (MIT) · OpenAI-Whisper-Modelle (MIT) · Silero VAD (MIT) · Google Gemma 4 (Apache 2.0) · Microsoft WebView2 (BSD)

Microsoft WebView2: Copyright (C) Microsoft Corporation. All rights reserved. Redistribution and use in source and binary forms, with or without modification, are permitted provided that the following conditions are met: · Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer. · Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the documentation and/or other materials provided with the distribution. · The name of Microsoft Corporation, or the names of its contributors may not be used to endorse or promote products derived from this software without specific prior written permission. THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
