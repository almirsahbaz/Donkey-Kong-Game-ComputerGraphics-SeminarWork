using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowRollBarell : MonoBehaviour{

	Rigidbody2D myRigidbody;

	private bool isMove;
	private int direction = 1;
	private float speed = 0.5f;


	void Start () 
	{
		myRigidbody = GetComponent<Rigidbody2D> ();
	}

	void Update () 
	{
		
	}

	void FixedUpdate()
	{
		if (GameVariables.Instance.isGame) {
			MoveYellowBarell ();
		} else {

			Destroy (gameObject);
		}
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (otherCollider.gameObject.name != "Sprat6") 
		{
			if (otherCollider.gameObject.name.Contains ("Sprat")) 
			{
				if (!isMove) 
				{
					isMove = true;
				}
				GetRandomDirection ();
				myRigidbody.velocity = Vector2.zero;
				myRigidbody.isKinematic = true;
				myRigidbody.gravityScale = 0;

				StartCoroutine (ContinueFall (.05f));
			}
		}
	}

	private void GetRandomDirection()
	{
		int ranNum = Random.Range (0, 10);

		if (ranNum > 5) {
			direction = -1;
		} else {

			direction = 1;
		}
	}

	void MoveYellowBarell()
	{
		myRigidbody.velocity = new Vector2 (speed * direction, myRigidbody.velocity.y);
	}

	IEnumerator ContinueFall(float delay)
	{
		yield return new WaitForSeconds (delay);

		myRigidbody.isKinematic = false;
		myRigidbody.gravityScale = 1;
	}
}
