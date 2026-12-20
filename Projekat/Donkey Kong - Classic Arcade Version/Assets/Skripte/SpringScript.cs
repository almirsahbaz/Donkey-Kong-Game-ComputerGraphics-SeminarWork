using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpringScript : MonoBehaviour {

	Rigidbody2D springRigidBody;


	public AudioSource springJump;
	public AudioSource springFall;
	// Use this for initialization
	void Start () 
	{
		springRigidBody = GetComponent<Rigidbody2D> ();
	}
	
	// Update is called once per frame
	void FixedUpdate () {
		MoveSpring ();
	}


	void MoveSpring()
	{
		if (GameVariables.Instance.isGame) {
			float vel = 1.9f * 1;
			springRigidBody.velocity = new Vector2 (vel, springRigidBody.velocity.y);
		} else {
			 
			springRigidBody.velocity = Vector2.zero;
			 
		}
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (otherCollider.gameObject.tag.Contains("Spring")) 
		{
			if (springJump.isPlaying == false&&GameVariables.Instance.isGame) 
			{
				springJump.Play ();
			}
			springRigidBody.AddForce(new Vector2(0,400f));
		}
		if (otherCollider.gameObject.name=="SpringEndPoint") 
		{
			springJump.Stop ();
			springFall.Play ();
			springRigidBody.velocity = Vector2.zero;
			this.gameObject.transform.position = new Vector2(otherCollider.gameObject.transform.position.x,this.gameObject.transform.position.y);
			springRigidBody.gravityScale = 5;
		}

	}
}
