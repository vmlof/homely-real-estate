const notificationSoundUrl = "/notification.mp3";

export function createNotificationSound(signal: AbortSignal) {
  let context: AudioContext | undefined;
  let sound: Promise<AudioBuffer> | undefined;

  async function activate() {
    if (signal.aborted || context?.state === "running") return;
    try {
      context ??= new AudioContext();
      await context.resume();
    } catch {
    }
  }

  window.addEventListener("pointerup", activate, { capture: true, signal });
  window.addEventListener("keydown", activate, { capture: true, signal });
  signal.addEventListener(
    "abort",
    () => {
      void context?.close().catch(() => undefined);
    },
    { once: true },
  );
  if (navigator.userActivation?.hasBeenActive) void activate();

  async function loadSound(audio: AudioContext) {
    const response = await fetch(notificationSoundUrl, { signal });
    if (!response.ok) throw new Error("Unable to load the notification sound.");
    return audio.decodeAudioData(await response.arrayBuffer());
  }

  return async function play() {
    const audio = context;
    if (signal.aborted || audio?.state !== "running") return;

    try {
      sound ??= loadSound(audio);
      const buffer = await sound;
      if (signal.aborted || audio.state !== "running") return;

      const source = audio.createBufferSource();
      source.buffer = buffer;
      source.connect(audio.destination);
      source.start();
    } catch {
      sound = undefined;
    }
  };
}
