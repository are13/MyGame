
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BiDirSceneTeleportal : TriggerEntity
{
    
    public String from;
    public String to;
    public String teleportal_point;

    public override void trigger(GameObject gameObject)
    {
        base.trigger(gameObject);
        if (SceneManager.GetActiveScene().name == from)
        {
            
            GameManager.manager.transformScene(to,teleportal_point);
        }
        else
        {
            
            GameManager.manager.transformScene(from,teleportal_point);
        }
    }
}