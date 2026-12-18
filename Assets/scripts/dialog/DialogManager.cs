

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class DialogManager : MonoBehaviour
{

    public TextMeshProUGUI dialogShow;
    public TextMeshProUGUI speaker;
    public UnityEvent onDialogStart;
    public UnityEvent onDialogEnd;
    public List<GameObject> gameObjectsToDisable;
    public GameObject dialogUI;
    DialogNode currentNode;
    public void startDialog(DialogContent content, String speaker)
    {


        currentNode = content.start;
        // gameObjectsToDisable.ForEach(v => v.SetActive(true));
        dialogUI.SetActive(true);
        onDialogStart?.Invoke();
        GameManager.manager.shouldFrozen(false);
        updateNext();
    }

    public void updateNext()
    {

        print(currentNode);
        if (currentNode is EndNode)
        {
            exitDialog();
            currentNode = null;
            return;
        }

        if (currentNode is DialogText dialogText)
        {

            dialogShow.text = dialogText.text;
            speaker.text = dialogText.speaker;
        }

        if (currentNode is ActionNode actionNode)
        {
            print(actionNode.actions.Count);
            foreach (var action in actionNode.actions)
            {
                action.execute(GameManager.manager.player);
            }
        }

        if (currentNode is OptionNode optionNode)
        {
            resetBgs();
        }
        bool flag = false;
        if(currentNode is ActionNode) flag = true;
        currentNode = currentNode.next; 
        if(flag) updateNext();
    }

    public void exitDialog()
    {

        dialogShow.text = "";
        speaker.text = "";
        resetBgs();
        onDialogEnd?.Invoke();
        GameManager.manager.shouldResume();
    }

    public void skip()
    {


    }

    public void resetBgs()
    {

        // gameObjectsToDisable.ForEach(v => v.SetActive(false));
        dialogUI.SetActive(false);
    }
}