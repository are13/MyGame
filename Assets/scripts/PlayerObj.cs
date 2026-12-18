

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerObj : MonoBehaviour
{

    public static PlayerObj Instance;
    public Player player;
    public Camera playerCam;

    void Awake()
    {

        if (Instance == null)
        {

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {

            Destroy(this.gameObject);
            return;
        }

        gameObject.SetActive(false);
    }

    public void respawn()
    {


        player.gameObject.SetActive(true);
        player.restart();

    }

    public void starts(bool b)
    {

        player.gameObject.SetActive(b);
        playerCam.transform.parent.gameObject.SetActive(b);
    }
}