

using System;
using System.Collections.Generic;

public class PriorityQuene<Element>
{

    List<Element> values;
    private readonly IComparer<Element> comparer;

    public int size() => values.Count;
    public bool exists(Predicate<Element> predicate)
    {
        return values.Exists(predicate);
    }

    public PriorityQuene(int maxSize = 10, IComparer<Element> comparer = null)
    {

        values = new List<Element>();
        values.Capacity = maxSize;
        this.comparer = comparer ?? Comparer<Element>.Default;
    }

    public Element getFirst() => values[0];

    public void upfloat(int idx)
    {

        if (idx == 0) return;

        int par;
        while (idx > 0)
        {
            if ((idx & 1) == 0) par = (idx - 2) >> 1;
            else par = (idx - 1) >> 1;
            if (comparer.Compare(values[par], values[idx]) > 0)
            {
                swap(idx, par);
                idx = par;
            }
            else break;
        }
    }
    public void downSink(int idx)
    {
        if(idx >= values.Count) return;
        
        int l = 0;
        int r = 0;

        while(idx < values.Count)
        {
            l = 2*idx + 1;
            r = 2*idx + 2;
            int temp = l;
            if(r < values.Count && comparer.Compare(values[l],values[r]) < 0)
            {
                temp = r;
            }

            if(l < values.Count && comparer.Compare(values[idx],values[temp]) > 0)
            {
                swap(temp,idx);
                idx = temp;
            }else break;
        }

    }
    public void swap(int i, int j)
    {

        if (i < 0 || j < 0 || i >= values.Capacity || j >= values.Capacity) return;
        // var temp = values[i];
        // values[i] = values[j];
        // values[j] = temp;

        (values[i], values[j]) = (values[j], values[i]);
    }

    public void add(Element element)
    {

        values.Add(element);
        upfloat(values.Count -1);
    }

    public Element pop()
    {

        if(values.Count <= 0) return default(Element); 
        var res = getFirst();
        swap(values.Count-1,0);
        values.RemoveAt(values.Count-1);
        downSink(0);
        return res;
    }
}