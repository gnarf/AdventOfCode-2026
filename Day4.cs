using NUnit.Framework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AoC2026;

class Day4 : Puzzle
{
    bool LooseCheck(int specLength, ReadOnlySpan<char> barcode)
    {
        var barcodeLength = barcode.Length;
        // for each position in the spec
        for (int position = 0; position < specLength; position++)
        {
            // start out with a ? until we read the first char
            var spec = '?';
            
            // check each char at this position when looped until we find one that fails
            for (int index = position; index < barcodeLength; index += specLength)
            {
                // if the barcode is a ? - we still okay!
                if (barcode[index] == '?') continue;
                // if we match we are fine
                if (spec != barcode[index])
                {
                    // if we don't have a spec color yet, take the color from this index in the barcode
                    if (spec == '?')
                    {
                        spec = barcode[index];
                    }
                    else
                    {
                        // found two different colors needed in this position
                        return false;
                    }
                }
            }
        }
        return true;
    }    
    
    int GetLength(string line)
    {
        for (int specLength = 1; specLength <= line.Length; specLength++)
        {
            if (LooseCheck(specLength, line))
            {
                // Console.WriteLine($"{line}:\n{subBuffer} {subBuffer.Length}");
                return specLength;
            }
        }
        return line.Length;
    }

    public override void Part1()
    {
        int total = 0;
        foreach (var line in lines)
        {
            // Console.WriteLine(line);
            total += GetLength(line);
        }
        Console.WriteLine("Total total: " + total);
    }

    public override void Part2()
    {
        var line = string.Join("", lines);
        Console.WriteLine($"{GetLength(line)} seems good for start");
    }
}