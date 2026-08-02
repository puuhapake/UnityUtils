using UnityEngine;
using UnityEngine.Events;


public class Focusable : MonoBehaviour
{
    public bool overrideRange = false;
    public float range = 0f;

    public UnityEvent onFocusEnter;
    public UnityEvent onFocusExit;
    //public UnityEvent onFocusStay;
}
