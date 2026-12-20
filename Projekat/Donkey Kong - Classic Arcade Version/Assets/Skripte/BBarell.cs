using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BBarell : MonoBehaviour {

	// Use this for initialization

	Animator myAnimator;
	Rigidbody2D myRigidbody;

	private float barellSpeed = 2f;

	private bool isGoingRight;

	void Start () 
	{

		myAnimator = GetComponent<Animator> ();

		myRigidbody = GetComponent<Rigidbody2D> ();

		isGoingRight = false;
	}

	// Update is called once per frame
	void Update () {

		if (isGoingRight) 
		{
			MoveBarell ();
		}
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		Debug.Log ("Other colliders....");

		if (otherCollider.gameObject.name=="Sprat1") 
		{
			Debug.Log ("Colide with ladders...");
			myRigidbody.velocity = Vector2.zero;
			myRigidbody.isKinematic = true;
			myRigidbody.gravityScale = 0;

			myAnimator.SetBool ("RollBlue", true);
			isGoingRight = true;

		}
		if (otherCollider.gameObject.name == "OilBarell") 
		{
			Destroy (gameObject);
			isGoingRight = false;
		}
	}

	void MoveBarell ()
	{
		myRigidbody.velocity = new Vector2 (barellSpeed * -1, myRigidbody.velocity.y);
	}
}
