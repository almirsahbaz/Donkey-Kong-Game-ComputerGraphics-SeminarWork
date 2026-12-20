using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DanceKongScript : MonoBehaviour {

	public AudioSource damageSnd;
	// Use this for initialization
	public GameObject constr1;
	public GameObject constr2;
	public GameObject constr3;
	public GameObject constr4;
	public GameObject constr5;
	public GameObject constr6;

	public GameObject constr1Down;
	public GameObject constr2Down;
	public GameObject constr3Down;
	public GameObject constr4Down;
	public GameObject constr5Down;
	public GameObject constr6Down;

	int counter = 1;

	//public GameObject kong;

	private Rigidbody2D kongRigidBody;

	public GameObject kongRage;

	void Start () {
	

		kongRigidBody = this.gameObject.GetComponent<Rigidbody2D> ();
	}
	
	// Update is called once per frame
	void Update () {


	}
	public void OnDanceDone()
	{
		damageSnd.Play ();

		switch (counter) 
		{
		case 1:
			constr6.SetActive (false);
			constr6Down.SetActive (true);
			break;

		case 2:
			constr5.SetActive (false);
			constr5Down.SetActive (true);
			break;
		case 3:
			constr4.SetActive (false);
			constr4Down.SetActive (true);
			break;
		case 4:
			constr3.SetActive (false);
			constr3Down.SetActive (true);
			break;

		case 5:
			constr2.SetActive (false);
			constr2Down.SetActive (true);
			break;
		case 6:
			constr1.SetActive (false);
			constr1Down.SetActive (true);
			this.gameObject.SetActive (false);
			kongRage.SetActive (true);
			kongRage.GetComponent<KongRageScript> ().CallEnd ();


			break;
		}

		counter++;
	}


}
