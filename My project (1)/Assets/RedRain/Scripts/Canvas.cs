/*
Canvas
Version 1.0

1. just used to reference the gameObject and set the state to play again.
*/
using UnityEngine;
using System.Collections;

public class Canvas : MonoBehaviour {

	public void StartNextWave()
    {
        GameManager.Instance.SetState(GameManager.States.PLAY);
    }
}
