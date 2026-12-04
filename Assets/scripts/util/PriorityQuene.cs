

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

    //******changed******* 原实现在 parent<child 时交换，搭出来的是大顶堆（f 最大的先出）；改成 >0 后才是按 comparer 的小顶堆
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
            //******changed******* 原来是 < 0，即"左孩子更小才选右孩子"，方向反了；小顶堆应选优先级更高（更小）的那个孩子
            if(r < values.Count && comparer.Compare(values[l],values[r]) > 0)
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

        //******changed******* 上界应取 values.Count（实际元素数），用 Capacity 会放过越界下标并在元组赋值处抛异常
        if (i < 0 || j < 0 || i >= values.Count || j >= values.Count) return;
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

    //******changed******* 原实现先 RemoveAt(0) 再 return values[0]：单元素时取到空列表下标抛异常，且返回的不是弹出的节点；改为末元素顶到根后再删、返回 res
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