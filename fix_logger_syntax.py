path = r"D:\Nova Tweaks\Tweaks\TweakRegistry.cs"
with open(path, "r", encoding="utf-8") as f:
    content = f.read()

count = content.count('"));')
fixed = content.replace('"));', '");')

with open(path, "w", encoding="utf-8") as f:
    f.write(fixed)

print(f"Fixed {count} occurrences")
