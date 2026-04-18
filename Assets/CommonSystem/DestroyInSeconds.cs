using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;

public class DestroyInSeconds : MonoBehaviour {

	public float timeToDestroy = 0.9f;
	// Use this for initialization
	void Start () {
	}
	
	// Update is called once per frame
	void Update () {
		
		Destroy (gameObject, timeToDestroy);
	}
}
