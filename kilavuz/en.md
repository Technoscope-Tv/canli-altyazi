# Technoscope Live Subtitles · User manual {#baslangic}

Windows 10 / 11 (64-bit) · by Kamil Özgen · Technoscope

![Main window](../ekran/altyazi-en-koyu.png)

## What does it do? {#ne}

It listens to the sound your computer plays, recognises the speech and shows it as **subtitles in the language you choose** in a bar on the screen. It is made mainly for English and German to Turkish; other languages can be chosen too. The source does not matter: Teams, Zoom, YouTube, a video file.

**Recognition and translation run on this computer.** Sound and text are not sent anywhere. The internet is only needed to download the model files once. The program and the models are free. If you want, an online service can do the translation: [Online translation](#internet).

> Automatic translation makes mistakes. Check the original for important points such as numbers, dates and contracts; that is what "Also show the original text" is for.

## Quick start {#hizli}

1. Put the exe in a folder with at least 10 GB of free space and run it.
2. In the **General** tab choose the **Translation quality** and press **Download**. This is needed only once and resumes if interrupted.
3. In the **Subtitles** tab choose the audio source and the languages, then press **Start subtitles**. Loading the models takes a moment, then the subtitle bar opens.
4. Open your meeting or video.

> If Windows shows an "unknown publisher" warning: **More info → Run anyway**.

## Moving to another computer {#tasima}

All files are in the **Dosyalar** folder next to the exe. Copy the exe and this folder together to a USB drive; the other computer needs no download. The drive must be exFAT or NTFS (FAT32 cannot hold files over 4 GB).

Ask your IT department before using it on a company computer.

## Subtitles tab {#ayarlar}

| Setting | Meaning |
|---|---|
| Audio output | The speaker / headset to listen to. The default setting follows when you plug in a headset. If Teams uses another output, choose that one. To listen to a single program, choose for example **Only Firefox**; if it is missing, play some sound in it first (Windows 10 2004 or later). |
| Audio input | Microphone or line-in. The round button on the left chooses what is translated: either **Audio output** or **Audio input**, never both. |
| Spoken language | The language of the speech. With the wrong language the translation is garbled. The program does not switch by itself; if it hears another language it warns you on the bar for a few seconds and in the main window. |
| Subtitle language | The language the subtitles are written in. If it is the same as the spoken language, nothing is translated and the speech is written as it is. |
| Text in the bar | **Current sentence only:** written during speech and corrected in place when the sentence ends; this is the fastest. When a new sentence starts, the previous one stays above it for a few seconds (set in the **Appearance** tab: **Keep previous sentence**). **Finished sentences only:** the translation appears once, after the sentence, so it comes later. **Finished sentences + preview:** the sentence being spoken is also shown below the finished ones. |
| Also show the original text | Adds the text in the spoken language to the translation. |

The source and the languages can be changed while subtitles are running.

### Other languages

English, German and Turkish are always in the lists. For another language choose **Other languages…** and start typing; the list narrows with every letter. The last other language you chose stays in the list.

Languages marked **untested** are known to the models but have not been tried with this program. They work, but check how good the result is.

## Appearance tab {#gorunum}

- **Translation**, **Preview** and **Original text** are set separately: font, size, bold, colour, outline, alignment. The original can be above or below the translation.
- The bar is transparent, only the text is visible. If you want a background, raise **Opacity**; it covers only the area behind the text.
- To move the bar, drag it by the text. To resize it, open this tab and pull the edge of the bar.
- Background, opacity, maximum sentences and clearing after silence apply to the whole bar.
- The **Preset** buttons change colours and background with one click.
- Changes show at once while subtitles are running.

## Saving settings {#kayit}

The program always opens with the last settings. To keep different settings for different jobs:

1. Set everything up, press **Save…** at the top right and give it a name (e.g. Teams meeting).
2. Choosing that name in the list later restores all settings.
3. If you change something, **changed** appears next to the name. **Update** writes the change to that entry.
4. The **⋯** button renames or deletes the entry.

If you close the program or choose another entry without pressing Update, the program asks. Moving the bar does not count as a change.

## General tab {#genel}

| Setting | Meaning |
|---|---|
| Translation quality | Balanced: 8 GB graphics card, also while programs like vMix run. Medium: also 8 GB, but with no other program (e.g. vMix) using the card; translates better, slower. High: 12 GB or more. No graphics card: CPU only, with a noticeable delay. |
| Model files | **Check files** tests whether the downloaded files are intact; no internet needed. If a file is damaged or missing, **Download** fetches only that one. |
| Technical terms | A comma-separated list; helps words to be both heard and written correctly. `Kreuzschiene=router` writes router in the translation. |
| Desktop | Puts a shortcut on the desktop; after an update it opens the new version. |

## Online translation {#internet}

Translation normally runs on this computer. For better results, choose **DeepL** or **Google Gemini** under **Where to translate** in the **General** tab.

1. Choose the service, click **Get a key** and create an API key with your own account.
2. Paste the key into the box and press **Test**. If a translated example appears, it works.

- **What is sent:** the text recognised on this computer and a few previous sentences. With Gemini the technical terms are sent too. The sound is not sent.
- **Do not use it for confidential meetings.** Keep separate saved settings: **On this computer** for Teams, online for YouTube. While online translation is on, the main tab shows the name of the service.
- **Cost and limits:** the free allowance of the services is limited and may change; check their pages. Google may use text sent on the free tier to improve its products.
- **Remaining quota:** shown in the same section. DeepL reports the remaining characters. Google does not report the quota to programs, so for Gemini only the number of requests this program sent today and a link to Google's own page are shown.
- **If the connection drops, a limit is reached or the quota ends**, the model on this computer takes over. That is why the model files are still needed.
- The **preview** always runs on this computer; only finished sentences are sent.
- The key is stored encrypted for your Windows account. It is not part of saved settings and does not move to another computer.

## Subtitle bar {#serit}

- Drag it with the mouse, resize it at the edges; the position is remembered. **Move to bottom** and **Move to top** place it at the edge of the screen.
- If **Show on screen** is off, the bar does not appear; the translation is only written to the text box in the main window.
- With **Only while the video is visible** on, subtitles hide when you switch to another browser tab or a window covers the video, and return with it. The tab open when you start subtitles always counts as the watched one.
- With opacity 0 only the text is visible. Keep **Outline** on then, so it stays readable on any background.
- With **Lock** on, the mouse ignores the bar and clicks go to the window below. To move the bar, turn the lock off in the Appearance tab.
- The **preview** is shown before the sentence ends (yellow by default) and is replaced by the final translation. When off, each sentence appears once, after it has ended. The preview needs an NVIDIA graphics card.
- Right-click: appearance settings, text size, original text, hide, stop.
- The bar is visible if you share your screen, but not if you share a single window.

## Follow the video {#takip}

With **Follow the video** on (Appearance tab), the bar sits below the video in your browser and moves with the window; the text grows and shrinks with the width of the video. The text size you set applies to a video 1280 pixels wide.

- Choose **Just below the video** or **Inside the video, at the bottom**. In full screen there is no room below, so the bar moves into the video.
- Inside the video the bar sits a little above the bottom so the seek bar stays free. Drag the text to move it up or down; the position is remembered. It cannot be dragged while **Lock** is on.
- YouTube and videos with the browser's own controls are found. On some sites the position of the video is not available; the bar then sits at the bottom of the window.
- The frontmost browser or video program is followed. If the audio source is a single program such as **Only Firefox**, only its window is followed.
- No screenshots are taken; the position comes from the Windows accessibility interface.
- When turned off, the bar returns to where you put it by hand.

## Browser {#video}

The **Browser…** button on the Subtitles tab opens the program's own browser. Watch YouTube there, or open a video from your computer. The program silently listens to a second copy of the video ahead of time and prepares the subtitles. The text appears **exactly when the words are spoken** and does not change afterwards.

1. Choose the spoken language and the subtitle language, then press **Browser…**.
2. Open the video on YouTube, paste its address into the address box, or type something to search for and press Enter. For a video on your computer use **File…**.
3. The video waits a few seconds and starts by itself once the subtitles are ready. It also waits briefly after you jump to another position.

- **There is no need to choose an audio output.** The sound comes straight from this browser; Firefox or any other browser is not used.
- The subtitles attach to the video by themselves. In the **Appearance** tab choose **Just below the video** or **Inside the video, at the bottom**.
- **It does not work with live streams, Teams or Zoom**, because there is nothing ahead to listen to. Start subtitles from the main window for those.
- The sound of protected sites such as Netflix may not be available.
- While the window is open it uses the internet and downloads the video twice. Recognition and translation still run on your computer.
- Closing the window also stops the subtitles.

## Word meaning {#kelime}

For language learners: with **Also show the original text** on, rest the mouse on a word of the original text. A small box shows what the word means **in that sentence** and its dictionary form (article and plural for nouns, infinitive for verbs).

- The box opens above the sentence and does not cover the translation.
- In German text, numbers are written as they are read: "elf Quadratmeter" instead of "11 Quadratmeter". To see digits, clear **German numbers in words** in the **Appearance** tab. Technical names such as "ST 2110" stay as they are.
- While the mouse is on the text, the subtitles do not change. In the program's own browser the video also pauses and continues when you move the mouse away.
- The meaning comes from the translation model on your computer, no internet needed. It can occasionally be wrong.

## Keyboard shortcuts {#kisayol}

In the **Shortcuts** tab click a box and press the keys (e.g. Ctrl + Alt + S). Shortcuts also work while you are in another program. **Delete** clears the box. If it says "Used by another program", choose other keys.

## Stream Deck {#streamdeck}

Needs Elgato's Stream Deck software (6.4 or later).

1. Press **Install the Stream Deck plugin** in the **Shortcuts** tab.
2. Confirm the installation in the Stream Deck window that opens.
3. In Stream Deck, drag the keys under **Technoscope Live Subtitles** to where you want them.

There is a key for everything above. For **Spoken Language**, **Subtitle Language** and **Saved Settings** you choose in the key's settings which one it selects. The keys show the current state. If the program is closed, the **Start** key opens it and starts the subtitles.

There are four dial actions for **Stream Deck +**: **Text Size** (turn to resize, press to hide the bar), **Spoken Language** and **Subtitle Language** (turn to change the language, press to start or stop) and **Where to Translate** (turn to choose offline, DeepL or Google Gemini; the screen shows whether it is connected, press to reconnect, and the window opens if no key has been entered). DeepL shows the characters left, Gemini the requests sent today.

The plugin talks to the program only inside this computer.

## Good to know {#sinirlar}

- The microphone is only used while **Audio input** is selected.
- Recognition suffers when several people talk at once. Speakers are not identified.
- The language is not detected automatically; you choose the spoken language.
- Nothing is written to disk unless you press **Save text**. Keeping a record of a meeting may need the participants' consent.

## Troubleshooting {#sorun}

| Symptom | Solution |
|---|---|
| The level bar does not move | Wrong audio output. Choose the same speaker as in the Teams audio settings. |
| "The computer cannot keep up" | Choose a lighter quality and close other programs using the graphics card. |
| "Visual C++ package is missing" | Install Microsoft's vc_redist.x64.exe. |
| Subtitles come late | Choose **Current sentence only** in the Subtitles tab; the translation then appears before the sentence ends. With **Finished sentences only** the program waits for the end of the sentence; long sentences are split at commas and similar places. |
| Technical words are wrong | Add them to the Technical terms box in the **General** tab. |
| Translation makes no sense | The wrong **Spoken language** may be selected. If it is right, try [online translation](#internet). |
| The program does not start subtitles, model error | Press **Check files** in the **General** tab. |
| The bar does not go below the video | Bring the browser window to the front and wait a few seconds. If the video is not found, the bar stays at the bottom of the window; you can turn off **Follow the video** and place it by hand. |
| A Stream Deck key is grey | The program is closed. Press the **Start** key or open the program. |
| Is there a new version? | Click **Check for updates** at the top. The program only looks for updates then. |

## Open-source components {#lisans}

whisper.cpp and llama.cpp (MIT) · OpenAI Whisper models (MIT) · Silero VAD (MIT) · Google Gemma 4 (Apache 2.0) · Microsoft WebView2 (BSD)

Microsoft WebView2: Copyright (C) Microsoft Corporation. All rights reserved. Redistribution and use in source and binary forms, with or without modification, are permitted provided that the following conditions are met: · Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer. · Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the documentation and/or other materials provided with the distribution. · The name of Microsoft Corporation, or the names of its contributors may not be used to endorse or promote products derived from this software without specific prior written permission. THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
