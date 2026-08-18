import re

with open('Tweaks/TweakRegistry.cs', 'r', encoding='utf-8') as f:
    content = f.read()

# Step 1: Remove all $([Environment]::NewLine) artifacts
content = content.replace(');$([Environment]::NewLine)', ');\n')

# Step 2: Clean up any remaining artifacts
lines = content.split('\n')
cleaned_lines = []
for line in lines:
    # Remove any $([Environment]::NewLine) that might still be there
    line = re.sub(r'\$\(\[Environment\]::NewLine\)\s*', '', line)
    cleaned_lines.append(line)

content = '\n'.join(cleaned_lines)

with open('Tweaks/TweakRegistry.cs', 'w', encoding='utf-8') as f:
    f.write(content)

print("Removed all corrupt artifacts")
