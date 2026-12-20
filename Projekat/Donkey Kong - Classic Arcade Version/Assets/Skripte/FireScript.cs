using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireScript : MonoBehaviour 
{

	private float fireSpeed = 1.2f;

	private float fireUpSpeed = .2f;

	private int direction = 1;

	private int ladderDirection = 1;

	Rigidbody2D fireRigidBody;

	public float fireLife = int.MaxValue;

	private bool fireGoUp;
	private bool fireGoDown;

	public Transform fire;
	public GameObject firePoint;
 
	private bool ignoreLadderCollision;

	void Start () {

		fireRigidBody = GetComponent<Rigidbody2D> ();

		firePoint = GameObject.Find ("FirePositionPoint");

		if (GameVariables.Instance.currentLevel == 3) 
		{
			fireSpeed = .8f;
		}


		ChangeScale ();
	}
	
	// Update is called once per frame
	void Update () 
	{
		if (GameVariables.Instance.isPause) 
		{
			return;
		}
		if (GameVariables.Instance.isGame == true) {
			MoveFire ();
		} else {
			Destroy (this.gameObject);
		}

		//StartCoroutine (StartCountdown ());
	}

	void MoveFire()
	{
		if (!fireGoUp&&!fireGoDown) 
		{
			fireRigidBody.velocity = new Vector2 (fireSpeed * direction, fireRigidBody.velocity.y);
		} else 
		{
			fireRigidBody.velocity = new Vector2 (fireRigidBody.velocity.x,fireUpSpeed * ladderDirection);
		}
	}

	void OnCollisionEnter2D(Collision2D collision)
	{
		
		if (collision.collider.gameObject.name.Contains("Barell")||collision.collider.gameObject.name.Contains ("Fire")) 
		{
			Physics2D.IgnoreCollision (collision.collider.gameObject.GetComponent<Collider2D> (), GetComponent<Collider2D> ());
		}
		if (collision.collider.gameObject.name.Contains ("Zid")||collision.collider.gameObject.name.Contains ("Bure")) 
		{
			
			direction *= -1;

			ChangeScale ();
				
		}

	}
	void OnTriggerStay2D(Collider2D other)
	{
		if (fireGoUp) 
		{
			if (other.gameObject.name.Contains ("TopLadderCollider")) 
			{
				if (this.gameObject.transform.position.y > other.gameObject.transform.position.y) 
				{
					ignoreLadderCollision = true;

					 
					direction *= -1;
					ChangeScale ();

					fireRigidBody.isKinematic = false;
					fireRigidBody.gravityScale = 1;
					fireGoUp = false;

				}
			}

			StartCoroutine(SetFireLadderColision(1f));
		}
		if (fireGoDown) 
		{
			if (other.gameObject.name.Contains ("BottomLadderCollider")) 
			{
				ignoreLadderCollision = true;

				direction *= -1;
				ChangeScale ();

				fireRigidBody.isKinematic = false;
				fireRigidBody.gravityScale = 1;
				fireGoDown = false;
			}
			StartCoroutine(SetFireLadderColision(1f));
		}
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (GameVariables.Instance.currentLevel == 3) 
		{
			if (otherCollider.gameObject.name.Contains ("Vatrawall")) 
			{
				direction *= -1;
				ChangeScale ();
			}
		}

		if (otherCollider.gameObject.name.Contains("Ladder")) 
		{
			if (fireGoUp || fireGoDown)
				return;
			

			int ranNum = Random.Range (0, 10);

			if (GameVariables.Instance.currentLevel != 3) 
			{
				/*if (ranNum > 7 && direction == 1) {
					direction = -1;
					ChangeScale ();
				}
				if (ranNum < 5 && direction == -1) {
					direction = 1;
					ChangeScale ();
				}*/

				if (ranNum >= 5 && ranNum <= 7)//5 7 
				{
					if (ignoreLadderCollision) 
					{

						return;
					}

					if (otherCollider.gameObject.name.Contains("TopLadderCollider")) 
					{
						fireGoDown = true;
						ladderDirection = -1;	
					}else if(otherCollider.gameObject.name.Contains("BottomLadderCollider"))
					{
						fireGoUp = true;
						ladderDirection = 1;
					}

					this.gameObject.transform.position = new Vector3(otherCollider.gameObject.transform.position.x,this.gameObject.transform.position.y);

					fireRigidBody.velocity = Vector2.zero;
					fireRigidBody.isKinematic = true;
					fireRigidBody.gravityScale = 0;


				}
			}
			if (GameVariables.Instance.currentLevel == 3) 
			{
				if (ranNum >= 2 && ranNum <= 9) 
				{
					this.gameObject.transform.position = new Vector3(otherCollider.gameObject.transform.position.x,this.gameObject.transform.position.y);

					fireRigidBody.velocity = Vector2.zero;
					fireRigidBody.isKinematic = true;
					fireRigidBody.gravityScale = 0;
					//fireGoUp = true;
					if (otherCollider.gameObject.name.Contains("TopLadderCollider")) 
					{
						fireGoDown = true;
						ladderDirection = -1;	
					}else if(otherCollider.gameObject.name.Contains("BottomLadderCollider"))
					{
						fireGoUp = true;
						ladderDirection = 1;
					}
				}
			}
		}

		if (GameVariables.Instance.currentLevel == 2) 
		{
			if (otherCollider.gameObject.name == "FPoint3"||otherCollider.gameObject.name == "FPoint4") 
			{
				direction *= -1;
				ChangeScale ();
			}
		}
		if (GameVariables.Instance.currentLevel == 3) 
		{
			if (otherCollider.gameObject.name.Contains("FPoint")) 
			{
				direction *= -1;
				ChangeScale ();
			}
		}

		if (otherCollider.gameObject.name == "OilBarell")
		{
			direction *=-1;
			ChangeScale ();
		}

	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (fireGoUp || fireGoDown)
			return;
		 
		if (other.gameObject.name.Contains ("Ladder")) 
		{
			fireGoUp = false;
			fireGoDown=false;
			fireRigidBody.isKinematic = false;
			fireRigidBody.gravityScale = 1;
		}
	}

	public IEnumerator StartCountdown(float countdownValue = 20)
	{
		fireLife = countdownValue;


		while (fireLife > 0)
		{
			//Debug.Log (fireLife);
			yield return new WaitForSeconds(1.0f);
			fireLife--;
			if (fireLife == 0) 
			{
				fireLife = -1;
				Destroy (this.gameObject);
				StartCoroutine(CreateNewFire());
			}
		}
			
	}

	public IEnumerator CreateNewFire()
	{
		yield return new WaitForSeconds(1.0f);
		//Instantiate (this.gameObject, firePoint.transform.position, Quaternion.identity);
	}

	public IEnumerator ChangeFireDirection(float delay)
	{
		yield return new WaitForSeconds(delay);

		direction *= -1;

		ChangeScale ();
	}

	private void ChangeScale()
	{
		Vector2 scale = transform.localScale;
	
		scale.x *= -1;
		transform.localScale = scale;

	}

	private IEnumerator SetFireLadderColision(float delay)
	{
		yield return new WaitForSeconds(delay);

		ignoreLadderCollision = false;
	}
}
