"""Tạo tiếng hiệu ứng của Squeaky Lane bằng code (tự tổng hợp, không dùng bản ghi ngoài).

Chạy ở gốc repo:  python tools/make-sfx.py
Mọi tiếng bắt đầu và kết thúc ở biên độ 0 (không bụp), đỉnh thấp, dải cao đã cắt bớt cho êm.
Số ngẫu nhiên dùng hạt giống cố định nên chạy lại ra đúng file cũ.
"""
import os
import wave

import numpy as np

SR = 44100
OUT = 'Assets/_Project/Audio/Sfx'


def clock(seconds):
    return np.arange(int(SR * seconds)) / SR


def envelope(t, attack, release):
    total = len(t) / SR
    up = np.clip(t / attack, 0, 1)
    down = np.clip((total - t) / release, 0, 1)
    return np.sin(up * np.pi / 2) * np.sin(down * np.pi / 2)


def band(x, low, high, soft=0.35):
    """Lọc dải bằng FFT, hai mép chuyển mềm."""
    spectrum = np.fft.rfft(x)
    f = np.fft.rfftfreq(len(x), 1 / SR)
    keep = np.ones_like(f)
    if low > 0:
        keep *= np.clip((f - low * (1 - soft)) / (low * soft * 2), 0, 1)
    keep *= np.clip((high * (1 + soft) - f) / (high * soft * 2), 0, 1)
    return np.fft.irfft(spectrum * keep, len(x))


def sweep(t, start, end, curve=1.0):
    total = len(t) / SR
    f = start * (end / start) ** ((t / total) ** curve)
    return np.sin(2 * np.pi * np.cumsum(f) / SR)


def finish(x, peak):
    edge = int(SR * 0.004)
    x[:edge] *= np.linspace(0, 1, edge)
    x[-edge:] *= np.linspace(1, 0, edge)
    return x / np.abs(x).max() * peak


def move():
    """Xe lăn bánh: 'vrum' ngắn, trầm, có nhịp nổ máy nhẹ."""
    t = clock(0.26)
    f = 95 + 95 * (t / t[-1]) ** 0.6
    phase = 2 * np.pi * np.cumsum(f) / SR
    tone = np.sin(phase) + 0.5 * np.sin(2 * phase) + 0.22 * np.sin(3 * phase) + 0.1 * np.sin(4 * phase)
    tone *= 1 + 0.28 * np.sin(2 * np.pi * 30 * t)
    # Đầu tiếng có thêm họa âm ngắn để loa điện thoại tái tạo được ngay khi xe lăn.
    onset = (0.55 * np.sin(5 * phase) + 0.35 * np.sin(7 * phase)) * np.exp(-t / 0.04)
    return finish(band((tone + onset) * envelope(t, 0.006, 0.13), 0, 1200), 0.55)


def washing(seconds, low, high, bubbles, seed):
    """Nước xối kèm bọt nổi lách tách."""
    rng = np.random.default_rng(seed)
    t = clock(seconds)
    hiss = band(rng.normal(0, 1, len(t)), low, high)
    hiss /= np.abs(hiss).max()
    hiss *= 1 + 0.22 * np.sin(2 * np.pi * 6.5 * t) + 0.12 * np.sin(2 * np.pi * 11 * t + 1)
    x = 0.55 * hiss * envelope(t, 0.12, 0.32)
    for i in range(bubbles):
        length = rng.uniform(0.035, 0.07)
        bt = clock(length)
        f0 = rng.uniform(320, 760)
        pop = sweep(bt, f0, f0 * 1.9) * np.sin(np.pi * bt / bt[-1]) ** 2
        start = int((0.06 + (seconds - 0.25) * (i + rng.uniform(0, 0.8)) / bubbles) * SR)
        end = min(len(x), start + len(pop))
        x[start:end] += pop[:end - start] * rng.uniform(0.35, 0.65)
    return finish(band(x, 150, 5200), 0.5)


def note(freq, seconds, decay):
    t = clock(seconds)
    x = np.sin(2 * np.pi * freq * t) + 0.22 * np.sin(2 * np.pi * freq * 2 * t) * np.exp(-t / (decay * 0.5))
    return x * np.clip(t / 0.008, 0, 1) * np.exp(-t / decay)


def melody(notes, step, tail, peak):
    length = step * (len(notes) - 1) + tail
    x = np.zeros(int(SR * length))
    for i, f in enumerate(notes):
        n = note(f, tail, tail * 0.28)
        start = int(i * step * SR)
        end = min(len(x), start + len(n))
        x[start:end] += n[:end - start]
    return finish(x, peak)


def tick():
    """Đếm ngược: tiếng gõ gỗ mềm."""
    t = clock(0.09)
    x = np.sin(2 * np.pi * 740 * t) + 0.25 * np.sin(2 * np.pi * 1480 * t) * np.exp(-t / 0.008)
    return finish(x * np.clip(t / 0.004, 0, 1) * np.exp(-t / 0.02), 0.38)


def mud():
    """Lội bùn: 'bõm' trầm."""
    rng = np.random.default_rng(5)
    t = clock(0.22)
    squelch = band(rng.normal(0, 1, len(t)), 90, 750)
    squelch /= np.abs(squelch).max()
    x = 0.55 * squelch * envelope(t, 0.015, 0.12) + sweep(t, 230, 75) * np.clip(t / 0.01, 0, 1) * np.exp(-t / 0.07)
    return finish(band(x, 0, 1100), 0.52)


def whoosh():
    """Dải 'Kỷ lục mới' lao vào: gió rít đi lên, to dần rồi dứt ở cú đập."""
    rng = np.random.default_rng(31)
    t = clock(0.3)
    air = band(rng.normal(0, 1, len(t)), 350, 3800)
    air /= np.abs(air).max()
    rise = (t / t[-1]) ** 1.6
    x = air * rise * 0.8 + 0.3 * sweep(t, 220, 900, 1.4) * rise
    return finish(x * envelope(t, 0.02, 0.05), 0.5)


def slam():
    """Cú đập: 'bụp' trầm rồi chuông ba nốt đi lên."""
    rng = np.random.default_rng(32)
    length = 0.7
    t = clock(length)
    thump = sweep(t, 190, 55, 0.35) * np.exp(-t / 0.09)
    crack = band(rng.normal(0, 1, len(t)), 600, 3000)
    crack *= np.exp(-t / 0.02) / np.abs(crack).max()
    x = thump + 0.45 * crack
    for i, f in enumerate([784.0, 987.8, 1318.5]):
        bell = note(f, 0.45, 0.14)
        start = int((0.05 + i * 0.07) * SR)
        end = min(len(x), start + len(bell))
        x[start:end] += 0.5 * bell[:end - start]
    return finish(x * np.clip(t / 0.003, 0, 1), 0.62)


# 022 — bộ tiếng nhộn hơn: còi "bíp bíp", mộc cầm, bong bóng nổ, kèn mừng, pháo giấy.

def add(x, y, at, gain=1.0):
    start = int(at * SR)
    end = min(len(x), start + len(y))
    if end > start:
        x[start:end] += gain * y[:end - start]


def horn(freq, seconds):
    """Còi xe đồ chơi: hai dao động lệch nhẹ, ít họa âm cho khỏi gắt."""
    t = clock(seconds)
    x = 0
    for detune in (1.0, 1.006):
        phase = 2 * np.pi * freq * detune * t
        x = x + np.sin(phase) + 0.36 * np.sin(3 * phase) + 0.14 * np.sin(5 * phase) + 0.25 * np.sin(2 * phase)
    return x / 3.2 * envelope(t, 0.008, 0.03)


def marimba(freq, seconds=0.22, decay=0.07):
    t = clock(seconds)
    x = np.sin(2 * np.pi * freq * t) + 0.35 * np.sin(2 * np.pi * freq * 3.9 * t) * np.exp(-t / 0.012)
    return x * np.clip(t / 0.003, 0, 1) * np.exp(-t / decay) * np.clip((t[-1] - t) / 0.02, 0, 1)


def bubble(f0, seconds=0.05):
    t = clock(seconds)
    return sweep(t, f0, f0 * 2.3, 0.7) * np.sin(np.pi * t / t[-1]) ** 2


def sparkle(seconds, seed, decay):
    rng = np.random.default_rng(seed)
    t = clock(seconds)
    x = band(rng.normal(0, 1, len(t)), 3600, 7000)
    flicker = 0.5 + 0.5 * np.sign(np.sin(2 * np.pi * 23 * t + 0.7))
    return x / np.abs(x).max() * flicker * np.clip(t / 0.02, 0, 1) * np.exp(-t / decay)


def paper_pop(seed):
    """Ống pháo giấy bật: tiếng 'bốp' khô rồi giấy lao xao."""
    rng = np.random.default_rng(seed)
    t = clock(0.35)
    burst = band(rng.normal(0, 1, len(t)), 300, 4200)
    burst /= np.abs(burst).max()
    paper = band(rng.normal(0, 1, len(t)), 1800, 6000)
    paper /= np.abs(paper).max()
    x = burst * np.exp(-t / 0.022) + 0.9 * sweep(t, 260, 70, 0.4) * np.exp(-t / 0.05)
    x += 0.22 * paper * np.clip(t / 0.05, 0, 1) * np.exp(-t / 0.12) * (0.6 + 0.4 * np.sin(2 * np.pi * 37 * t))
    return x * np.clip(t / 0.002, 0, 1) * np.clip((t[-1] - t) / 0.05, 0, 1)


def water_gate():
    """Chui hầm rửa: nước xối, bọt lách tách và giai điệu mộc cầm leo dần."""
    x = washing(1.2, 500, 3800, 30, 11)
    x = x / np.abs(x).max() * 0.55
    for i, f in enumerate([523.3, 659.3, 784.0, 987.8, 1174.7, 1568.0]):
        add(x, marimba(f, 0.26, 0.09), 0.08 + i * 0.15, 0.42)
    add(x, sparkle(0.3, 62, 0.1), 0.88, 0.14)
    return finish(x, 0.56)


def teleport():
    t = clock(0.3)
    x = sweep(t, 260, 1250, 0.6) * (0.75 + 0.25 * np.sin(2 * np.pi * 34 * t)) + 0.2 * sweep(t, 520, 2500, 0.6)
    x *= np.clip(t / 0.008, 0, 1) * np.exp(-t / 0.13)
    add(x, bubble(900, 0.06), 0.2, 0.6)
    add(x, sparkle(0.2, 63, 0.07), 0.1, 0.14)
    return finish(x, 0.52)


def noise(seconds, low, high, seed):
    t = clock(seconds)
    x = band(np.random.default_rng(seed).normal(0, 1, len(t)), low, high)
    return t, x / np.abs(x).max()


def brass(freq, seconds, decay):
    """Kèn đồng: nhiều họa âm, ba giọng lệch nhẹ, rung giọng ở nốt ngân."""
    t = clock(seconds)
    vibrato = 1 + 0.006 * np.sin(2 * np.pi * 5.5 * t) * np.clip((t - 0.25) / 0.2, 0, 1)
    x = 0
    for detune in (0.996, 1.0, 1.005):
        phase = 2 * np.pi * np.cumsum(freq * detune * vibrato) / SR
        bright = 0.55 + 0.45 * np.exp(-t / 0.18)
        voice = np.sin(phase)
        for k, a in ((2, 0.62), (3, 0.45), (4, 0.28), (5, 0.17), (6, 0.1)):
            voice = voice + a * bright * np.sin(k * phase)
        x = x + voice
    shape = np.clip(t / 0.018, 0, 1) * np.exp(-t / decay) * np.clip((t[-1] - t) / 0.08, 0, 1)
    return x / 7.0 * shape


def boom():
    """Cú nổ mở màn: trầm có họa âm (loa điện thoại vẫn nghe được) và chũm chọe."""
    t = clock(0.6)
    low = np.tanh(3.0 * sweep(t, 170, 48, 0.3)) * np.exp(-t / 0.13)
    _, crash = noise(0.6, 2500, 9000, 81)
    crash *= np.exp(-t / 0.2)
    return (low + 0.42 * crash) * np.clip(t / 0.002, 0, 1)


def firework(seed, whistle=0.22):
    """Pháo: tiếng rít vút lên rồi nổ lách tách."""
    x = np.zeros(int(SR * (whistle + 0.45)))
    t = clock(whistle)
    rise = sweep(t, 700, 2400, 0.8) * np.sin(np.pi * t / t[-1]) ** 0.6 * (t / t[-1])
    add(x, rise, 0.0, 0.35)
    add(x, paper_pop(seed), whistle, 0.85)
    add(x, sparkle(0.4, seed + 1, 0.14), whistle + 0.02, 0.35)
    return x


def victory():
    """029, thắng màn: vút lên, cú nổ, kèn 'ta ta ta TAAA', hai quả pháo khớp hai đợt pháo trên màn,
    chuông leo thang theo nhịp chữ logo; nén mềm cho dày và to mà không vỡ."""
    x = np.zeros(int(SR * 2.9))
    t, air = noise(0.16, 500, 5000, 80)
    add(x, air * (t / t[-1]) ** 2, 0.0, 0.5)
    hit = 0.15
    add(x, boom(), hit, 0.95)
    add(x, paper_pop(82), hit, 0.6)
    # G4 C5 E5 rồi hợp âm đô trưởng ngân dài.
    for f, at in ((392.0, 0.17), (523.3, 0.30), (659.3, 0.43)):
        add(x, brass(f, 0.14, 0.4), at, 0.75)
        add(x, brass(f / 2, 0.14, 0.4), at, 0.35)
    for f, g in ((523.3, 0.55), (659.3, 0.5), (784.0, 0.55), (1046.5, 0.45)):
        add(x, brass(f, 1.7, 0.95), 0.60, g)
    t = clock(1.6)
    bass = np.tanh(1.8 * np.sin(2 * np.pi * 130.8 * t)) * np.clip(t / 0.01, 0, 1) * np.exp(-t / 0.7)
    add(x, bass, 0.60, 0.5)
    add(x, boom(), 0.60, 0.6)
    add(x, firework(83), 0.45, 0.7)
    add(x, firework(85, 0.18), 1.22, 0.55)
    for i, f in enumerate([1046.5, 1174.7, 1318.5, 1568.0, 1760.0, 2093.0, 2349.3]):
        add(x, marimba(f, 0.22, 0.07), 0.72 + i * 0.08, 0.35)
    for i, f in enumerate([1568.0, 2093.0, 2637.0]):
        add(x, note(f, 0.9, 0.3), 1.36 + i * 0.06, 0.22)
    add(x, sparkle(1.4, 86, 0.5), 0.9, 0.18)
    x = x / np.abs(x).max()
    x = np.tanh(1.9 * x) / np.tanh(1.9)
    edge = int(SR * 0.25)
    x[-edge:] *= np.linspace(1, 0, edge)
    x[:200] *= np.linspace(0, 1, 200)
    return x * 0.89


def lost():
    """Hết giờ: kèn 'oe oe oeee' tụt dần, buồn cười hơn là nặng nề."""
    x = np.zeros(int(SR * 1.15))
    for i, (f, length) in enumerate([(392.0, 0.2), (370.0, 0.2), (349.2, 0.6)]):
        t = clock(length)
        wobble = 1 + 0.018 * np.sin(2 * np.pi * 7 * t) * np.clip((t - 0.12) / 0.1, 0, 1)
        phase = 2 * np.pi * np.cumsum(f * wobble * (1 - 0.06 * (t / t[-1]) ** 2)) / SR
        tone = np.sin(phase) + 0.45 * np.sin(2 * phase) + 0.2 * np.sin(3 * phase)
        add(x, tone * envelope(t, 0.025, 0.1), i * 0.24, 0.55)
    return finish(band(x, 0, 2200), 0.5)


def select():
    x = np.zeros(int(SR * 0.16))
    add(x, bubble(620, 0.05), 0.0, 0.8)
    add(x, marimba(1318.5, 0.12, 0.04), 0.035, 0.7)
    return finish(x, 0.46)


def bump():
    """Đâm tường: 'boing' đàn hồi."""
    t = clock(0.36)
    f = 190 * (1 + 0.55 * np.exp(-t / 0.12) * np.sin(2 * np.pi * 15 * t)) + 60 * np.exp(-t / 0.05)
    phase = 2 * np.pi * np.cumsum(f) / SR
    x = (np.sin(phase) + 0.3 * np.sin(2 * phase)) * np.exp(-t / 0.13)
    add(x, sweep(clock(0.07), 150, 60, 0.4) * np.exp(-clock(0.07) / 0.025), 0.0, 0.9)
    return finish(x * np.clip(t / 0.004, 0, 1) * np.clip((t[-1] - t) / 0.06, 0, 1), 0.56)


def ui_pop():
    x = np.zeros(int(SR * 0.1))
    add(x, bubble(480, 0.07), 0.005, 1.0)
    add(x, marimba(987.8, 0.07, 0.02), 0.02, 0.35)
    return finish(x, 0.42)


def undo():
    """Hoàn tác: tua ngược, ba bọt đi xuống."""
    t = clock(0.34)
    x = 0.55 * sweep(t, 950, 280, 0.8) * (0.6 + 0.4 * np.sin(2 * np.pi * 28 * t)) * envelope(t, 0.02, 0.12)
    for i, f in enumerate([760, 560, 410]):
        add(x, bubble(f, 0.05), 0.04 + i * 0.085, 0.6)
    return finish(x, 0.48)


def combo_up():
    """Ra cổng dồn dập (xe thứ hai trong cửa sổ combo): thêm ba bong bóng mỏng."""
    x = np.zeros(int(SR * 0.4))
    for i, f in enumerate([900, 1200, 1550]):
        add(x, bubble(f, 0.045), 0.1 + i * 0.05, 0.7)
    add(x, sparkle(0.25, 65, 0.08), 0.1, 0.2)
    return finish(x, 0.28)


def combo_big():
    """Chuỗi dài hơn: chùm bong bóng dày hơn."""
    x = np.zeros(int(SR * 0.6))
    for i, f in enumerate([700, 950, 1200, 1500, 1850]):
        add(x, bubble(f, 0.05), 0.08 + i * 0.05, 0.75)
    add(x, sparkle(0.4, 66, 0.14), 0.12, 0.25)
    return finish(x, 0.36)


def confetti():
    return finish(paper_pop(75), 0.6)


def coin():
    """Xu bay vào ô tiền: 'ting' ngắn hai nốt."""
    x = np.zeros(int(SR * 0.16))
    add(x, marimba(1975.5, 0.1, 0.035), 0.0, 0.8)
    add(x, marimba(2637.0, 0.12, 0.045), 0.032, 0.9)
    return finish(x, 0.4)


# 033 — xe ra cổng "leo thang bong bóng": bốn bậc bỏ lửng theo số xe đã ra trong màn, xe cuối bung hết.
# Giai điệu tự viết: Đô-Mi, Rê-Son, Mi-La, Son-Si rồi chạy lên Đô cao.
EXIT_STEPS = [(72, 76), (74, 79), (76, 81), (79, 83)]
EXIT_RUN = [79, 84, 88, 91, 96]
EXIT_CHORD = [72, 76, 79, 84, 88]


def soft_edge(t, attack=0.002, release=0.04):
    return np.clip(t / attack, 0, 1) * np.clip((t[-1] - t) / release, 0, 1)


def drop_voice(midi, long=False):
    """Giọng giọt nước: sin trượt nhanh lên đúng nốt; nốt dài thì gợn nhẹ."""
    t = clock(0.5 if long else 0.24)
    f = 440 * 2 ** ((midi - 69) / 12)
    glide = f * (1 - 0.45 * np.exp(-t / 0.018))
    phase = 2 * np.pi * np.cumsum(glide) / SR
    x = np.sin(phase) + 0.18 * np.sin(2 * phase) * np.exp(-t / 0.04)
    x *= 1 + (0.25 * np.sin(2 * np.pi * 17 * t) if long else 0)
    return x * np.exp(-t / (0.16 if long else 0.07)) * soft_edge(t)


def thump(level=1.0, low=75):
    t = clock(0.18)
    return level * np.tanh(2.0 * sweep(t, 230, low, 0.4)) * np.exp(-t / 0.045) * soft_edge(t)


def riser(seconds, seed):
    t, air = noise(seconds, 900, 6500, seed)
    rise = (t / t[-1]) ** 2
    return air * (t / t[-1]) ** 2.2 * soft_edge(t, 0.01, 0.015) + 0.4 * sweep(t, 500, 1900) * rise * soft_edge(t, 0.01, 0.015)


def confirm():
    """Cú xác nhận chung của mọi bậc: bọt 'póc'."""
    x = np.zeros(int(SR * 0.07))
    add(x, bubble(560, 0.045), 0.0, 1.0)
    t, click = noise(0.012, 2000, 6000, 3)
    add(x, click * np.exp(-t / 0.003), 0.0, 0.35)
    return x


def room(x, seconds, mix, seed):
    """Vang ngắn: nhân chập với nhiễu tắt dần."""
    t = clock(seconds)
    ir = band(np.random.default_rng(seed).normal(0, 1, len(t)), 400, 6000) * np.exp(-t / (seconds / 4))
    ir[: int(SR * 0.012)] = 0
    ir /= np.sqrt(np.sum(ir ** 2))
    size = len(x) + len(ir)
    wet = np.fft.irfft(np.fft.rfft(x, size) * np.fft.rfft(ir, size), size)
    dry = np.zeros(size)
    dry[: len(x)] = x
    y = dry + mix * wet
    keep = np.where(np.abs(y) > 0.006 * np.abs(y).max())[0][-1] + int(SR * 0.05)
    y = y[: min(keep, size)]
    fade = int(SR * 0.06)
    y[-fade:] *= np.linspace(1, 0, fade)
    return y


def loud(x, target):
    """Đưa độ to 0,4 s đầu về `target` để bậc sau luôn to hơn bậc trước; đỉnh ép mềm dưới 0,9."""
    x = x / np.abs(x).max()
    for _ in range(4):
        rms = np.sqrt(np.mean(x[: int(SR * 0.4)] ** 2))
        x = 0.9 * np.tanh(x * (target / rms) / 0.9)
    x[:90] *= np.linspace(0, 1, 90)
    x[-400:] *= np.linspace(1, 0, 400)
    return x


def exit_step(index):
    """Bậc 1–4: càng về sau càng thêm lớp (lấp lánh, cú trầm, tiếng vút)."""
    low, high = EXIT_STEPS[index]
    gap = 0.085
    x = np.zeros(int(SR * 1.1))
    add(x, confirm(), 0.0, 0.55)
    add(x, drop_voice(low), 0.02, 0.6)
    add(x, drop_voice(high, True), 0.02 + gap, 0.75)
    if index >= 1:
        add(x, sparkle(0.28 + 0.06 * index, 100 + index, 0.09), 0.02 + gap, 0.10 + 0.03 * index)
    if index >= 2:
        add(x, thump(), 0.02 + gap, 0.45 + 0.1 * (index - 2))
        add(x, drop_voice(high - 12, True), 0.02 + gap, 0.35)
    if index >= 3:
        add(x, riser(0.14, 8), 0.0, 0.3)
        add(x, drop_voice(low + 12, True), 0.02 + gap, 0.3)
    return loud(room(x, 0.3, 0.22, 11), 0.12 + 0.018 * index)


def exit_last():
    """Xe cuối của màn: chạy nốt lên đỉnh, hợp âm, mưa bong bóng, nước xối và còi 'bíp bíp'."""
    x = np.zeros(int(SR * 1.5))
    add(x, riser(0.14, 9), 0.0, 0.45)
    hit = 0.12
    add(x, confirm(), hit, 0.7)
    add(x, thump(1.0, 55), hit, 0.8)
    for i, midi in enumerate(EXIT_RUN):
        add(x, drop_voice(midi, i == len(EXIT_RUN) - 1), hit + i * 0.06, 0.45 + 0.07 * i)
    top = hit + len(EXIT_RUN) * 0.06
    for midi in EXIT_CHORD:
        add(x, drop_voice(midi, True), top, 0.3)
    add(x, thump(), top, 0.55)
    rng = np.random.default_rng(41)
    for i in range(16):
        add(x, bubble(rng.uniform(450, 1500), 0.05), top + 0.02 + i * 0.045 + rng.uniform(0, 0.02), 0.35 * (1 - i / 22))
    add(x, washing(0.7, 900, 5000, 6, 42), top, 0.45)
    for offset, length in ((0.0, 0.08), (0.12, 0.2)):
        add(x, horn(622.3, length) + horn(784.0, length), top + 0.06 + offset, 0.22)
    return loud(room(x, 0.5, 0.27, 12), 0.215)


SOUNDS = {
    'sfx_move': move(),
    'sfx_water_gate': water_gate(),
    'sfx_wash_station': washing(0.78, 700, 4000, 15, 23),
    'sfx_teleport': teleport(),
    'sfx_stuck': melody([440, 349.2], 0.15, 0.3, 0.42),
    'sfx_lost': lost(),
    'sfx_countdown': tick(),
    'sfx_mud': mud(),
    'sfx_record_whoosh': whoosh(),
    'sfx_record_slam': slam(),
    'sfx_combo_up': combo_up(),
    'sfx_combo_big': combo_big(),
    'sfx_exit_1': exit_step(0),
    'sfx_exit_2': exit_step(1),
    'sfx_exit_3': exit_step(2),
    'sfx_exit_4': exit_step(3),
    'sfx_exit_last': exit_last(),
    'sfx_won': victory(),
    'sfx_select': select(),
    'sfx_bump': bump(),
    'sfx_ui': ui_pop(),
    'sfx_undo': undo(),
    'sfx_confetti': confetti(),
    'sfx_coin': coin(),
}

if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    for name, data in SOUNDS.items():
        with wave.open('%s/%s.wav' % (OUT, name), 'wb') as w:
            w.setnchannels(1)
            w.setsampwidth(2)
            w.setframerate(SR)
            w.writeframes((np.clip(data, -1, 1) * 32767).astype(np.int16).tobytes())
        spectrum = np.abs(np.fft.rfft(data))
        centre = (spectrum * np.fft.rfftfreq(len(data), 1 / SR)).sum() / spectrum.sum()
        print('%-17s %.2fs peak %.2f start %.3f end %.3f centre %5.0f Hz' % (name, len(data) / SR, np.abs(data).max(), abs(data[0]), abs(data[-1]), centre))
