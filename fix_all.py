import re

with open('Tweaks/TweakRegistry.cs', 'r') as f:
    content = f.read()

# Fix 1: Replace all instances of );$([Environment]::NewLine) with );
content = content.replace(');$([Environment]::NewLine)', ');')

# Fix 2: Replace multiple spaces that resulted from cleanup
content = re.sub(r'\);\s+return TweakResult\.Successful', 
                 lambda m: ');\n                return TweakResult.Successful',
                 content)

# Fix 3: Add return statements to RestoreAction blocks that don't have them
# Find patterns like: RestoreAction = () => { ... Logger.Write(...); }
# and add return statement before the closing }

def fix_restore_actions(match):
    full_match = match.group(0)
    if 'return TweakResult' in full_match:
        return full_match  # Already has return
    else:
        # Add return before the closing }
        return full_match.rstrip() + '\n                return TweakResult.Successful("Tweak restored successfully.");'

# Find RestoreAction blocks that don't return
pattern = r'RestoreAction = \(\) =>\s*\{[^}]*?Logger\.Write\([^)]*\);'
content = re.sub(pattern, lambda m: m.group(0) + '\n                return TweakResult.Successful("Tweak restored successfully.");' if 'return TweakResult' not in m.group(0) else m.group(0), content)

# Better approach: Find all RestoreAction blocks and ensure they end with a return
lines = content.split('\n')
i = 0
while i < len(lines):
    if 'RestoreAction = () =>' in lines[i]:
        # Find the closing }
        j = i + 1
        has_return = False
        while j < len(lines):
            if 'return TweakResult' in lines[j]:
                has_return = True
                break
            if lines[j].strip() == '}' and not has_return:
                # This is the closing brace and no return found - add it
                lines.insert(j, '                return TweakResult.Successful("Tweak restored successfully.");')
                has_return = True
                break
            j += 1
        if has_return:
            i = j + 1
        else:
            i += 1
    else:
        i += 1

content = '\n'.join(lines)

# Also fix ApplyAction blocks that don't have proper return
# Similar process
lines = content.split('\n')
i = 0
while i < len(lines):
    if 'ApplyAction = () =>' in lines[i]:
        # Find the closing }
        j = i + 1
        has_return = False
        while j < len(lines):
            if 'return TweakResult' in lines[j]:
                has_return = True
                break
            if lines[j].strip() == '}' and not has_return:
                # This is the closing brace and no return found - add it
                lines.insert(j, '                return TweakResult.Successful("Tweak applied successfully.");')
                has_return = True
                break
            j += 1
        if has_return:
            i = j + 1
        else:
            i += 1
    else:
        i += 1

content = '\n'.join(lines)

with open('Tweaks/TweakRegistry.cs', 'w') as f:
    f.write(content)

print('All fixes applied')
