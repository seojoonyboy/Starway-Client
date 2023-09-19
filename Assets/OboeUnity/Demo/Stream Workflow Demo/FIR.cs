using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FIR
{ 
    private readonly double[] h;
    private readonly double[] history;
    private int ptr = 0;

    public FIR(double[] h)
    {
        this.h = h; 
        history = new double[h.Length];
        ptr = 0;
    }
    public double Next(double x)
    {
        double result = 0;
        history[ptr] = x; 
        for(int i = 0; i < h.Length; ++i)
        {
            result += h[i] * history[(i + ptr + 1) % h.Length];
        }
        ptr = (ptr + 1) % h.Length;
        return result;
    }
}
