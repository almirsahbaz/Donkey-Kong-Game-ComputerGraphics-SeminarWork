
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlueBarell : MonoBehaviour {

	// Use this for initialization

	Animator myAnimator;
	Rigidbody2D myRigidbody;

	void Start () 
	{

		myAnimator = GetComponent<Animator> ();

		myRigidbody = GetComponent<Rigidbody2D> ();
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		//Debug.Log ("Other colliders....");

		if (otherCollider.gameObject.name=="Sprat1") 
		{
			//Debug.Log ("Colide with ladders...");
			myRigidbody.isKinematic = true;

		}
		if (otherCollider.gameObject.name == "OilBarell") 
		{
			Destroy (gameObject);
		}
	}
}
