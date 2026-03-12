import re
from io import StringIO

import pandas as pd
import matplotlib.pyplot as plt

# Girdi / çıktı yolları
INPUT_CSV = r"C:\Code\Unity Oyunlar\LifeSim\Assets\KeklikReport.csv"
OUTPUT_PNG = r"C:\Code\Unity Oyunlar\LifeSim\Assets\cycle_metrics.png"

# (x,y) biçimindeki sayısal değerleri "x.y" biçimine çevirir
def _normalize_parenthesized_numbers(text: str) -> str:
    # Örnek: (5,132) -> 5.132
    return re.sub(r"\(([-+]?\d+),(\d+)\)", r"\1.\2", text)

# CSV'yi satır düzeyinde okuyup normalize edelim (virgül ayırıcıyı bozabileceği için)
with open(INPUT_CSV, encoding="utf-8") as f:
    raw = f.read()
normalized = _normalize_parenthesized_numbers(raw)

# DataFrame oluştur
df = pd.read_csv(StringIO(normalized))

# Bazı kolonların sayısal olduğundan emin olalım
for col in ("AvgSpeed", "AvgRange", "CycleNo"):
    if col in df.columns:
        df[col] = pd.to_numeric(df[col], errors="coerce")

# Grafik alanı (yatay uzun)
fig, axes = plt.subplots(5, 1, figsize=(20, 15), sharex=True)

# Her metrik için çizim
metrics = [
    ("AvgSpeed", "Cycle Avg Speed"),
    ("AvgRange", "Cycle Avg Range"),
    ("MaleCount", "Cycle Male Count"),
    ("FemaleCount", "Cycle Female Count"),
    ("KeklikCount", "Cycle Keklik Count"),
]

for ax, (col, title) in zip(axes, metrics):
    if col not in df.columns:
        continue
    ax.plot(df["CycleNo"], df[col], marker="o", markersize=2, alpha=0.7)
    ax.set_title(title)
    ax.set_ylabel(col)
    ax.grid(True)

axes[-1].set_xlabel("CycleNo")

plt.tight_layout()
plt.savefig(OUTPUT_PNG, dpi=300)  # PNG olarak kaydet
plt.close()

print(f"Grafik '{OUTPUT_PNG}' olarak kaydedildi.")
