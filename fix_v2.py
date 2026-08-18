#!/usr/bin/env python3

import re

with open('Tweaks/TweakRegistry.cs', 'r', encoding='utf-8') as f:
    lines = f.readlines()

# First pass: Remove the $([Environment]::NewLine) artifacts
for i in range(len(lines)):
    lines[i] = lines[i].replace(');$([Environment]::NewLine)', ');')
    lines[i] = re.sub(r'\$\(\[Environment\]::NewLine\)\s+', '', lines[i])

# Second pass: Fix RestoreAction blocks without return statements
i = 0
while i < len(lines):
    line = lines[i]
    
    # Check if this is a RestoreAction line
    if 'RestoreAction = () =>' in line:
        # Look ahead to find the closing brace
        j = i + 1
        found_return = False
        closing_brace_idx = -1
        
        while j < len(lines) and closing_brace_idx == -1:
            if 'return TweakResult' in lines[j]:
                found_return = True
            if lines[j].strip() == '}' and j > i + 1:  # Make sure it's the RestoreAction's closing brace
                closing_brace_idx = j
                break
            j += 1
        
        # If we found a closing brace without a return, add one
        if closing_brace_idx != -1 and not found_return:
            # Insert return statement before the closing brace
            indent = '                '  # Match the indentation
            lines.insert(closing_brace_idx, indent + 'return TweakResult.Successful("Tweak restored successfully.");\n')
    
    # Check if this is an ApplyAction line
    elif 'ApplyAction = () =>' in line:
        # Look ahead to find the closing brace and check for return
        j = i + 1
        found_return = False
        closing_brace_idx = -1
        
        while j < len(lines) and closing_brace_idx == -1:
            if 'return TweakResult' in lines[j]:
                found_return = True
            if lines[j].strip() == '}' and j > i + 1:  # Make sure it's the ApplyAction's closing brace
                closing_brace_idx = j
                break
            j += 1
        
        # If we found a closing brace without a return, add one
        if closing_brace_idx != -1 and not found_return:
            # Insert return statement before the closing brace
            indent = '                '  # Match the indentation
            lines.insert(closing_brace_idx, indent + 'return TweakResult.Successful("Tweak applied successfully.");\n')
    
    i += 1

with open('Tweaks/TweakRegistry.cs', 'w', encoding='utf-8') as f:
    f.writelines(lines)

print('File fixed successfully')
