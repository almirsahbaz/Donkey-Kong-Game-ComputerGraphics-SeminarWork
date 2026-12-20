using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyPlatformScript : MonoBehaviour {

	Rigidbody2D platformRigidBody;
	private int direction = -1;

	public Transform platformPoint;

	private Transform[] platformPoints;
	// Use this for initialization
	void Start () {
		
		platformRigidBody = GetComponent<Rigidbody2D> ();

		platformPoints = new Transform[4];
		string[] ptStr = new string[]{"FlayPlatformPt1","FlayPlatformPt2","FlayPlatformPt3","FlayPlatformPt4"};
		int counter = 0;
		foreach (string str in ptStr) 
		{
			Transform newTransform = platformPoint.Find (str);
			platformPoints[counter] = newTransform;

			counter++;
		}

		if(this.gameObject.name == "FlayingPlatform4"||this.gameObject.name == "FlayingPlatform5"||this.gameObject.name == "FlayingPlatform6")
		{
			direction = 1;
		}
	}
	
	// Update is called once per frame
	void Update () {
		if (GameVariables.Instance.isGame) {
			MovePlatform ();
		} else {
			platformRigidBody.velocity = Vector2.zero;
		}
	}

	private void MovePlatform()
	{
		float posY =  0.9f*direction;
			platformRigidBody.velocity = new Vector2 (platformRigidBody.velocity.x, posY);
	}

	void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.collider.gameObject.name.Contains ("Platform")) 
		{
			Physics2D.IgnoreCollision(collision.collider, this.gameObject.GetComponent<Collider2D>());
		}
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (otherCollider.gameObject.name.Contains ("FlayPlatformPt")) 
		{
			if (otherCollider.gameObject.name == "FlayPlatformPt1") 
			{
				this.gameObject.transform.position = new Vector2 (this.gameObject.transform.position.x, platformPoints [1].gameObject.transform.position.y);
			}
			if (otherCollider.gameObject.name == "FlayPlatformPt4") 
			{
				this.gameObject.transform.position = new Vector2 (this.gameObject.transform.position.x, platformPoints [2].gameObject.transform.position.y);
			}
		}
	}

}
