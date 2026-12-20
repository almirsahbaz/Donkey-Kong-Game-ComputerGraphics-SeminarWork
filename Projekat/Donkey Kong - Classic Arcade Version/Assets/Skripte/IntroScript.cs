using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroScript : MonoBehaviour {

	public GameObject ladder;

	public GameObject kong;
	public GameObject kongDance;

	public GameObject princess;

	private Animator kongAnimator;
	private Rigidbody2D kongRigid;



	float ladderY = 0;
	private bool shouldMove;

	public GameObject constr1Down;
	public GameObject constr2Down;
	public GameObject constr3Down;
	public GameObject constr4Down;
	public GameObject constr5Down;
	public GameObject constr6Down;

	int counter=1;

	public GameObject kongRage;

	void Start () 
	{
		kongRage.SetActive (false);

		constr1Down.SetActive (false);
		constr2Down.SetActive (false);
		constr3Down.SetActive (false);
		constr4Down.SetActive (false);
		constr5Down.SetActive (false);
		constr6Down.SetActive (false);

		kongRigid = kong.GetComponent<Rigidbody2D> ();
		kongAnimator = kong.GetComponent<Animator> ();
		ladderY = ladder.transform.position.y;
		shouldMove = true;
		princess.SetActive (false);

		kongDance.SetActive (false);
	
	}
	
	// Update is called once per frame
	void Update () {

		if (shouldMove) {
			kongRigid.velocity = new Vector2 (kongRigid.velocity.x, 1.3f * 1);
	
			ladderY += 0.02f;
			//kong.transform.position=new Vector3 (kong.transform.position.x, -3);
			ladder.transform.position = new Vector3 (ladder.transform.position.x, ladderY);
		} else {
			princess.SetActive (true);
			ladder.transform.position = new Vector3 (ladder.transform.position.x, ladder.transform.position.y);
			kongRigid.velocity = Vector2.zero;
			kongAnimator.SetBool ("Dance", true);
		}
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		//Debug.Log ("Other colliders...."+otherCollider.gameObject.name);
		if (otherCollider.gameObject.name=="KongIntro") 
		{
			shouldMove = false;
			kong.SetActive (false);
			kongDance.SetActive (true);
		}
	}


}
