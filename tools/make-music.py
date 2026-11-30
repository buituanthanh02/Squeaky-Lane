"""Tạo nhạc nền của Squeaky Lane bằng code (tự tổng hợp, không dùng bản ghi hay giai điệu có sẵn).

Chạy ở gốc repo:  python tools/make-music.py
Một vòng 16 ô nhịp, đô trưởng, 104 BPM: mộc cầm đệm và hát giai điệu, bass tròn, lắc cát nhẹ, vài bong bóng.
Đuôi tiếng ở cuối vòng được cuộn về đầu và bộ lọc chạy tuần hoàn, nên lặp liền không bụp.
Số ngẫu nhiên dùng hạt giống cố định nên chạy lại ra đúng file cũ.
"""
import os
import runpy
import wave
from pathlib import Path

import numpy as np

ROOT = Path(__file__).resolve().parents[1]
sfx = runpy.run_path(str(ROOT / "tools/make-sfx.py"), run_name="sfx")
SR, clock, band, marimba, bubble = sfx["SR"], sfx["clock"], sfx["band"], sfx["marimba"], sfx["bubble"]
OUT = ROOT / "Assets/_Project/Audio/Music"

BPM = 104
BEAT = 60 / BPM
BARS = 16
LENGTH = int(round(BARS * 4 * BEAT * SR))


def hz(midi):
    return 440 * 2 ** ((midi - 69) / 12)


def add(x, y, beat, gain):
    """Đặt tiếng ở phách `beat`; phần thừa quá cuối vòng quay về đầu."""
    index = (int(round(beat * BEAT * SR)) + np.arange(len(y))) % len(x)
    np.add.at(x, index, gain * y)


def bass(midi, beats):
    t = clock(beats * BEAT)
    phase = 2 * np.pi * hz(midi) * t
    tone = np.sin(phase) + 0.3 * np.sin(2 * phase) + 0.08 * np.sin(3 * phase)
    return tone * np.clip(t / 0.012, 0, 1) * np.exp(-t / 0.32) * np.clip((t[-1] - t) / 0.06, 0, 1)


def pad(midi, beats):
    """Nền ấm giữ cả ô nhịp, rất nhỏ."""
    t = clock(beats * BEAT)
    f = hz(midi)
    tone = np.sin(2 * np.pi * f * t) + np.sin(2 * np.pi * f * 1.004 * t)
    return tone / 2 * np.clip(t / 0.35, 0, 1) * np.clip((t[-1] - t) / 0.35, 0, 1)


def shaker(rng, strength):
    t = clock(0.07)
    x = band(rng.normal(0, 1, len(t)), 3200, 7000)
    return strength * x / np.abs(x).max() * np.clip(t / 0.012, 0, 1) * np.exp(-t / 0.018)


def knock(rng):
    t = clock(0.08)
    x = np.sin(2 * np.pi * 420 * t) + 0.5 * band(rng.normal(0, 1, len(t)), 900, 2600)
    return x * np.clip(t / 0.003, 0, 1) * np.exp(-t / 0.014)


# Vòng hợp âm: (nốt bass gốc, ba nốt đệm). C, Am, F, G; nửa sau đổi sang C, Em, F, G.
C, AM, F, G, EM = (48, (60, 64, 67)), (45, (60, 64, 69)), (41, (60, 65, 69)), (43, (59, 62, 67)), (40, (59, 64, 67))
CHORDS = [C, AM, F, G, C, AM, F, G, C, EM, F, G, AM, EM, F, G]

# Giai điệu theo ô nhịp: (phách trong ô, nốt). Chủ yếu ngũ cung đô, chừa nhiều khoảng lặng cho đỡ mỏi tai.
MELODY = [
    [(0, 76), (1, 79), (1.5, 81), (2.5, 79)],
    [(0, 76), (1.5, 72), (2, 74), (3, 76)],
    [(0, 77), (1, 81), (2, 79), (2.5, 77)],
    [(0, 74), (1, 79), (3, 71)],
    [(0, 76), (1, 79), (1.5, 81), (2.5, 84)],
    [(0, 81), (1.5, 76), (2, 79), (3, 81)],
    [(0, 84), (0.5, 81), (1.5, 77), (2.5, 76), (3, 74)],
    [(0, 74), (1, 76), (1.5, 74), (2, 71)],
    [(0.5, 79), (1, 76), (2, 72), (3.5, 74)],
    [(0.5, 79), (1, 76), (2, 71), (3, 74)],
    [(0, 77), (0.5, 79), (1, 81), (2.5, 84)],
    [(0, 83), (1, 79), (2, 74), (3, 79)],
    [(0, 81), (1, 84), (1.5, 81), (2.5, 76)],
    [(0, 79), (1, 83), (2, 79), (3, 76)],
    [(0, 77), (1, 76), (2, 74), (3, 72)],
    [(0, 74), (2, 79), (2.5, 74), (3, 71)],
]


def loop():
    rng = np.random.default_rng(104)
    x = np.zeros(LENGTH)
    for bar, ((root, chord), notes) in enumerate(zip(CHORDS, MELODY)):
        start = bar * 4
        add(x, bass(root, 1.4), start, 0.5)
        add(x, bass(root + 7, 0.9), start + 1.5, 0.26)
        add(x, bass(root, 1.2), start + 2, 0.4)
        add(x, bass(root + 7, 0.8), start + 3.5, 0.22)
        for midi in chord:
            add(x, pad(midi - 12, 4.2), start, 0.035)
        # Đệm lệch phách kiểu đàn nhỏ: ba nốt gảy gần như cùng lúc.
        for offbeat in (0.5, 1.5, 2.5, 3.5):
            for order, midi in enumerate(chord):
                add(x, marimba(hz(midi), 0.2, 0.05), start + offbeat + order * 0.02, 0.09)
        for beat, midi in notes:
            add(x, marimba(hz(midi), 0.55, 0.16), start + beat, 0.34)
            add(x, marimba(hz(midi - 12), 0.4, 0.1), start + beat, 0.1)
        for eighth in range(8):
            add(x, shaker(rng, 1.0 if eighth % 2 else 0.55), start + eighth * 0.5, 0.045)
        for beat in (1, 3):
            add(x, knock(rng), start + beat, 0.06)
        if bar % 4 == 3:
            for i, f in enumerate((520, 690, 880)):
                add(x, bubble(f, 0.06), start + 3.25 + i * 0.25, 0.11)

    x = band(x, 60, 6500)
    return x / np.abs(x).max() * 0.6


if __name__ == "__main__":
    data = loop()
    os.makedirs(OUT, exist_ok=True)
    with wave.open(str(OUT / "music_loop.wav"), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes((np.clip(data, -1, 1) * 32767).astype(np.int16).tobytes())
    step = np.abs(np.diff(data))
    print("music_loop %.2fs peak %.2f rms %.3f; bước ở chỗ nối %.4f, bước lớn nhất %.4f"
          % (len(data) / SR, np.abs(data).max(), np.sqrt(np.mean(data ** 2)), abs(data[0] - data[-1]), step.max()))
