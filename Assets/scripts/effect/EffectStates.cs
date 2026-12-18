
using System;
using System.Collections.Generic;
using UnityEngine;

public class EffectStates : MonoBehaviour
{

    String path = "/effects";
    
    public Dictionary<string,EffectState> read = new();

    bool hasInit = false;


}