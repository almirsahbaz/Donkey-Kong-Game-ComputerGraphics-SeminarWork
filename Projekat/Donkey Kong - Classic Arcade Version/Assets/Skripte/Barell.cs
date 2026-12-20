using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Barell : MonoBehaviour {

	private Animator barelAnimator;
	private Rigidbody2D barelRb;
	private Collider2D currentFloor;
	public float barellSpeed;
	private float timeUntilFallDown = int.MaxValue;
	public int direction;
	private bool dropableBarell;
	private bool shouldMove;

	private GameObject ScorePoint;

	// Use this for initialization
	void Start () 
	{
		barelAnimator = GetComponent<Animator> ();
		barelRb = GetComponent<Rigidbody2D> ();
		barellSpeed = 3f;
		direction = 1;

		barelAnimator.SetBool ("BarelGo", true);

		ScorePoint = GameObject.Find ("BarellHitPoint");

		dropableBarell = false;

		shouldMove = true;
	}
	
	// Update is called once per frame
	void Update () 
	{
		if (GameVariables.Instance.isPause) 
		{
			return;
		}
		if (GameVariables.Instance.isGame == true) 
		{
			MoveBarell ();
		} else {

			//if (GameVariables.Instance.isWin) 
			//{
				Destroy (this.gameObject);
			//}	
			barelAnimator.SetBool ("BarelGo", false);
		}
	}

	void FixedUpdate() 
	{
		if (GameVariables.Instance.isGame == true) 
		{
			if (timeUntilFallDown != int.MaxValue)
				timeUntilFallDown -= Time.fixedDeltaTime;

			if (timeUntilFallDown <= 0) 
			{
				SetBarellDropable ();
			}
		}
	}

	void MoveBarell ()
	{
		if (shouldMove) 
		{
			barelRb.velocity = new Vector2 (barellSpeed * direction, barelRb.velocity.y);
		}
	}


	void OnCollisionEnter2D(Collision2D collision) {

		float force = 150.0f;

		if (collision.collider.gameObject.name == "ZidLijevi") {
			direction = 1;

		} else if (collision.collider.gameObject.name == "ZidDesni") {
			direction = -1;
		
		}else if (collision.collider.gameObject.name.Contains("Sprat")) 
		{
			if (shouldMove == false) 
			{
				barelAnimator.SetBool ("YBarellFall",false);
			}
			shouldMove = true;
			currentFloor = collision.collider;
			GetComponent<Rigidbody2D>().AddForce(new Vector2(force*direction, 0.0f));
		}
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (otherCollider.gameObject.name == "BarelEndPoint") 
		{
			Destroy (gameObject);

			return;
		}
		int rNum = Random.Range(0,10);
		if (otherCollider.gameObject.name.Contains("TopLadderCollider") && rNum >= 7) 
		{
			Debug.Log ("Colide with ladders...");

			dropableBarell = true;

		}
		if (otherCollider.gameObject.name == "OilBarell") 
		{
			Destroy (gameObject);
		}
	}

	void OnTriggerStay2D(Collider2D other) 
	{
		if (other.gameObject.name.Contains ("Ladder")) 
		{
			if (dropableBarell) 
			{
				if (other.gameObject.transform.position.x <= barelRb.transform.position.x) 
				{
					shouldMove = false;
					timeUntilFallDown = 0.03f;
				}
			}
		}
	}

	void SetBarellDropable()
	{
		barelRb.velocity = Vector2.zero;
		barelAnimator.SetBool ("YBarellFall",true);
		Physics2D.IgnoreCollision(currentFloor, this.gameObject.GetComponent<Collider2D>());
		currentFloor = null;
		dropableBarell = false;
		timeUntilFallDown = int.MaxValue;
		direction *= -1;
	}
		 
}
