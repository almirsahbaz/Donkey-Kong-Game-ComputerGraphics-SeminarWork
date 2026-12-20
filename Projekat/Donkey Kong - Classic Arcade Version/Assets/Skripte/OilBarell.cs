using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OilBarell : MonoBehaviour {

	Animator myAnimator;

	public Transform fire;
	public GameObject firePoint;

	public GameObject firePoint1;
	public GameObject firePoint2;

	private GameObject[] firePoints;
	private float fireInstantiationTime;

	private List<Transform> fireArray;
	// Use this for initialization
	void Start () 
	{
		myAnimator = GetComponent<Animator> ();

		fireArray = new List<Transform>();

		if (GameVariables.Instance.currentLevel == 1) 
		{
			firePoint = GameObject.Find ("FirePositionPoint");

		}else if (GameVariables.Instance.currentLevel == 2) 
		{

			firePoints = new GameObject[4];
			firePoints [0] = firePoint1;
			firePoints [1] = firePoint2;
			firePoints [2] = firePoint1;
			firePoints [3] = firePoint2;

		
			myAnimator.SetBool ("OilBurn", true);

			FireScript fScript = (FireScript)fire.gameObject.GetComponent<FireScript>();
			fireInstantiationTime = fScript.fireLife;
			StartCoroutine(CreateFire (1f));

			fireArray.Add (fire);
		}
			

	}
	
	// Update is called once per frame
	void Update () {
		if (GameVariables.Instance.isWin||!GameVariables.Instance.isGame) 
		{
			myAnimator.SetBool ("OilBurn", false);
		}	
	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{

		if (otherCollider.gameObject.name == "BureBlue(Clone)") 
		{
			myAnimator.SetBool ("OilBurn", true);

			Transform tmpFire=Instantiate (fire, firePoint.transform.position, Quaternion.identity);
			fireArray.Add (tmpFire);

			Debug.Log ("FARRA: " + fireArray.Count);
		}
	}

	IEnumerator CreateFire(float delay)
	{
		yield return new WaitForSeconds (delay);

		GameObject fPoint = firePoints [Random.Range (0, 4)];
		Transform tmpFire = Instantiate (fire, fPoint.transform.position, Quaternion.identity);
		fireArray.Add (tmpFire);

		StartCoroutine (CreateFire (fireInstantiationTime));
	}

	public void FireHammerTime()
	{
		
		foreach(Transform fireItem in fireArray)
		{
			Transform trs = (Transform)fireItem;
			Animator anim = trs.gameObject.GetComponent<Animator> ();
			anim.SetBool ("GoBlue",true);
		}
	}

	public void FireHammerTimeOff()
	{
		
		foreach(Transform fireItem in fireArray)
		{
			Transform trs = (Transform)fireItem;
			if (trs != null) {
				Animator anim = trs.gameObject.GetComponent<Animator> ();
				anim.SetBool ("GoBlue", false);
			}
		}
	}
}
