using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UIManage : MonoBehaviour
{
    public PlayerMovement character;
    public GameObject ClimbButton;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (character.isClimb())
        {
            ClimbButton.SetActive(true);
        }
        else
        {
            ClimbButton.SetActive(false);
        }
    }
}
