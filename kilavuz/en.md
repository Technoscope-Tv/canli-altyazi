# Technoscope Live Subtitles · User manual {#baslangic}

Windows 10 / 11 (64-bit) · by Kamil Özgen · Technoscope

![Main window](../ekran/altyazi-en-koyu.png)

## What does it do? {#ne}

It listens to the sound your computer plays, recognises English or German speech and shows it as **Turkish subtitles** in a bar at the bottom of the screen. The source does not matter: Teams, Zoom, YouTube, a video file.

**Recognition and translation run on this computer.** Sound and text are not sent anywhere. The internet is only needed to download the model files once. The program and the models are free.

> Automatic translation makes mistakes. Check the original for important points such as numbers, dates and contracts; that is what "Also show the original text" is for.

## Quick start {#hizli}

1. Put the exe in a folder with at least 10 GB of free space and run it.
2. Choose the **Translation quality** and press **Download**. This is needed only once and resumes if interrupted.
3. Press **Start subtitles**. Loading the models takes a moment, then the subtitle bar opens.
4. Open your meeting or video.

> If Windows shows an "unknown publisher" warning: **More info → Run anyway**.

## Moving to another computer {#tasima}

All files are in the **Dosyalar** folder next to the exe. Copy the exe and this folder together to a USB drive; the other computer needs no download. The drive must be exFAT or NTFS (FAT32 cannot hold files over 4 GB).

Ask your IT department before using it on a company computer.

## Settings {#ayarlar}

| Setting | Meaning |
|---|---|
| Audio output | The speaker / headset to listen to. The default setting follows when you plug in a headset. If Teams uses another output, choose that one. To listen to a single program, choose for example **Only Firefox**; if it is missing, play some sound in it first (Windows 10 2004 or later). |
| Audio input | Microphone or line-in. The round button on the left chooses what is translated: either **Audio output** or **Audio input**, never both. |
| Spoken language | Choose English or German to match the speech. You can change it while subtitles are running. With the wrong language the translation is garbled. |
| Translation quality | Balanced: 8 GB graphics card. High: 12 GB or more. No graphics card: CPU only, with a noticeable delay. |
| Technical terms | In the **Settings…** window. A comma-separated list; helps words to be both heard and written correctly. `Kreuzschiene=router` writes router in the translation. |

## Subtitle bar {#serit}

- Drag it with the mouse, resize it at the edges; the position is remembered.
- If **Show on screen** is off, the bar does not appear; the translation is only written to the text box in the main window.
- **Settings…** sets the font, size, weight and colour separately for the Turkish subtitles and the original text, whether the original is above or below, background colour and opacity, outline, alignment and number of sentences. Changes show on the bar at once; sample text is used while subtitles are not running.
- With background opacity 0 only the text is visible. Turn on **Text outline** then, so it stays readable on any background.
- With **Lock** on, the mouse ignores the bar and clicks go to the window below. To move the bar, turn the lock off in **Settings…**.
- **White** is the final translation, **yellow** is a preview shown before the sentence ends and corrected afterwards (the colours can be changed). With **Show preview** off, each sentence appears once, in white, after it has ended. The preview needs an NVIDIA graphics card.
- Right-click: appearance settings, text size, original text, hide, stop.
- The bar is visible if you share your screen, but not if you share a single window.

## Good to know {#sinirlar}

- **Create desktop shortcut** puts a shortcut on the desktop; after an update it opens the new version.
- The microphone is only used while **Audio input** is selected.
- Recognition suffers when several people talk at once. Speakers are not identified.
- Turkish speech is not recognised; the spoken language must be English or German.
- Nothing is written to disk unless you press **Save text**. Keeping a record of a meeting may need the participants' consent.

## Troubleshooting {#sorun}

| Symptom | Solution |
|---|---|
| The level bar does not move | Wrong audio output. Choose the same speaker as in the Teams audio settings. |
| "The computer cannot keep up" | Choose a lighter quality and close other programs using the graphics card. |
| "Visual C++ package is missing" | Install Microsoft's vc_redist.x64.exe. |
| Subtitles come late | Turn on **Show preview**; the translation then appears before the sentence ends. When off, the program waits for the end of the sentence. |
| Technical words are wrong | Add them to the Technical terms box under **Settings…**. |
| Translation makes no sense | The wrong **Spoken language** may be selected. |
| Is there a new version? | Click **Check for updates** at the top. The program only goes online then. |

## Open-source components {#lisans}

whisper.cpp and llama.cpp (MIT) · OpenAI Whisper models (MIT) · Silero VAD (MIT) · Google Gemma 4 (Apache 2.0)
