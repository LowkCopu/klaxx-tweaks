import re

with open('Tweaks/TweakRegistry.cs', 'r', encoding='utf-8') as f:
    content = f.read()

# Fix 1: Replace the corrupt pattern );$([Environment]::NewLine) with );
pattern = r'\);\$\(\[Environment\]::NewLine\)'
replacement = r');'
content = re.sub(pattern, replacement, content)

# Fix 2: Clean up any remaining isolated $([Environment]::NewLine) artifacts
content = content.replace('$([Environment]::NewLine)', '')

# Fix 3: Clean up excessive whitespace that may have been left behind
lines = content.split('\n')
clean_lines = []
for line in lines:
    # Remove excessive spaces while preserving indentation
    if line.strip():  # Non-empty line
        clean_lines.append(line)
    elif clean_lines and not clean_lines[-1].strip():  # Avoid multiple empty lines
        continue
    else:
        clean_lines.append(line)

content = '\n'.join(clean_lines)

with open('Tweaks/TweakRegistry.cs', 'w', encoding='utf-8') as f:
    f.write(content)

print('File cleaned')
