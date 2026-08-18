using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

string path = @".\Tweaks\TweakRegistry.cs";

string source = File.ReadAllText(path);

var output = new StringBuilder();

int i = 0;

while (i < source.Length)
{
    if (source.AsSpan(i).StartsWith("ApplyAction = () =>"))
    {
        int start = i;

        int braceStart = source.IndexOf('{', i);

        if (braceStart < 0)
        {
            output.Append(source[i]);
            i++;
            continue;
        }

        int depth = 0;
        int end = braceStart;

        for (int j = braceStart; j < source.Length; j++)
        {
            if (source[j] == '{')
                depth++;

            else if (source[j] == '}')
            {
                depth--;

                if (depth == 0)
                {
                    end = j;
                    break;
                }
            }
        }

        string block = source[start..(end + 1)];

        if (!block.Contains("return TweakResult"))
        {
            int insertPosition = block.LastIndexOf('}');

            block =
                block[..insertPosition] +
                Environment.NewLine +
                "                return TweakResult.Successful(\"Tweak applied successfully\");" +
                Environment.NewLine +
                block[insertPosition..];
        }

        output.Append(block);
        i = end + 1;
        continue;
    }

    if (source.AsSpan(i).StartsWith("RestoreAction = () =>"))
    {
        int start = i;

        int braceStart = source.IndexOf('{', i);

        if (braceStart < 0)
        {
            output.Append(source[i]);
            i++;
            continue;
        }

        int depth = 0;
        int end = braceStart;

        for (int j = braceStart; j < source.Length; j++)
        {
            if (source[j] == '{')
                depth++;

            else if (source[j] == '}')
            {
                depth--;

                if (depth == 0)
                {
                    end = j;
                    break;
                }
            }
        }

        string block = source[start..(end + 1)];

        if (!block.Contains("return TweakResult"))
        {
            int insertPosition = block.LastIndexOf('}');

            block =
                block[..insertPosition] +
                Environment.NewLine +
                "                return TweakResult.Successful(\"Tweak restored successfully\");" +
                Environment.NewLine +
                block[insertPosition..];
        }

        output.Append(block);
        i = end + 1;
        continue;
    }

    output.Append(source[i]);
    i++;
}

File.WriteAllText(path, output.ToString());

Console.WriteLine("TweakRegistry.cs updated successfully.");
