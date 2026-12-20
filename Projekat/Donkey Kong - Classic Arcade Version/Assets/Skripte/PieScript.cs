using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieScript : MonoBehaviour {

	Rigidbody2D pieRigidBody;
	private bool isMovingPlatform;

	public Transform piePoints;
	public int movingDirection;

	public Transform[] pointArray = new Transform[4];

	private float pieLife = 30;


	void Start () {

		pieRigidBody = GetComponent<Rigidbody2D> ();

		movingDirection = 1;
	}
	
	// Update is called once per frame
	void Update () 
	{
		StartCoroutine (StartCountdown ());
		if (GameVariables.Instance.isGame == false) 
		{
			Destroy (this.gameObject);
		}
	}

	void FixedUpdate()
	{
		if (isMovingPlatform) 
		{
			float vel =  0.9f*movingDirection;
			pieRigidBody.velocity = new Vector2 (vel, pieRigidBody.velocity.y);
		}
	}

	void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.collider.gameObject.name.Contains ("OilBure"))
		{
				isMovingPlatform=false;
				Destroy(this.gameObject);
		}
		if (collision.collider.gameObject.name.Contains ("ZidLijevi")||collision.collider.gameObject.name.Contains ("ZidDesni")||collision.collider.gameObject.name.Contains ("Fire")) 
		{
			Physics2D.IgnoreCollision(collision.collider, this.gameObject.GetComponent<Collider2D>());
		}
		if (collision.collider.gameObject.name.Contains ("MovingPlatform")) 
		{
			if (collision.collider.gameObject.name == "MovingPlatform1"&&movingDirection ==1) {
				movingDirection = -1;
			}
			if (collision.collider.gameObject.name == "MovingPlatform5"&&movingDirection ==1) {
				movingDirection = -1;
			}
			isMovingPlatform = true;
		}


	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (otherCollider.gameObject.name.Contains ("PiePoint")) 
		{
			Transform randomPoint = pointArray [Random.Range (0, 4)];

			Vector3 pt1 = otherCollider.gameObject.transform.TransformPoint (0, 0, 0);
			Vector3 pt2 = otherCollider.gameObject.transform.TransformPoint (1, 1, 0);

			float w = pt2.x - pt1.x;

			if (otherCollider.gameObject.name == "PiePoint1"||otherCollider.gameObject.name == "PiePoint3") 
			{
				if (otherCollider.gameObject.name == "PiePoint1") {
					randomPoint = pointArray [1];
				} else if (otherCollider.gameObject.name == "PiePoint3") {
					randomPoint = pointArray [3];
				}
				this.gameObject.transform.position = new Vector2 (randomPoint.transform.position.x+w+1, randomPoint.transform.position.y);
			}
			if (otherCollider.gameObject.name == "PiePoint2"||otherCollider.gameObject.name == "PiePoint4") 
			{
				if (otherCollider.gameObject.name == "PiePoint2") {
					randomPoint = pointArray [0];
				} else if (otherCollider.gameObject.name == "PiePoint4") {
					randomPoint = pointArray [2];
				}
				 
				this.gameObject.transform.position = new Vector2 (randomPoint.transform.position.x-w, randomPoint.transform.position.y);
			}
				
		}

		if (otherCollider.gameObject.name.Contains ("OilBarell")) 
		{
			isMovingPlatform = false;
			Destroy(this.gameObject);
		}
	}

	public IEnumerator StartCountdown(float countdownValue = 20)
	{
		pieLife = countdownValue;


		while (pieLife > 0)
		{

			yield return new WaitForSeconds(1.0f);
			pieLife--;
			if (pieLife == 0) 
			{
				pieLife = -1;
				Destroy (this.gameObject);

			}
		}

	}
}
