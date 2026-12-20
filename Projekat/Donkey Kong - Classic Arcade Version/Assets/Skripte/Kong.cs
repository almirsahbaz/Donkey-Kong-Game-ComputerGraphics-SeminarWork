using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kong : MonoBehaviour {

	// Use this for initialization

	Animator myAnimator;

	Rigidbody2D kongRigidBody;

	private float ySpeed = 2f;

	public Transform Barell;
	public Transform Barell1;
	public Transform Barell2;
	public Transform BureBlue;
	public Transform BureRollBlue;
	public Transform YellowRollBarell;

	private int[] blueBarellsArray;

	GameObject bp;
	GameObject bp1;
	private bool isBlueBarell = true;

	private bool isKongDance;
	private int kongDanceDirection = 1;

	public Transform kongUpPoint;
	public Transform kongUpColider;

	private bool isMovingUp;
	private bool isInClimbPosition;

	private GameObject staticBarell;

	public GameObject pauline;

	private GameObject gOver;

	private int blueBarellCounter = 0;
	private int yellowBarellCounter = 0;
	private int yellowBarellCounterGoal = 5;//counter for yellow vertical barel
	private int kongFallCounter=3;

	private bool isStart = true;
	private bool kongSimpleDance;

	public Transform gameOverImg;

	void Start () {

		myAnimator = GetComponent<Animator>();

		kongRigidBody = GetComponent<Rigidbody2D> ();

		bp = GameObject.Find ("BarellPoint");

		bp1 = GameObject.Find ("BarellPoint1");

		gOver = GameObject.Find ("GameOverImg");
		gOver.SetActive (false);

		if (bp1) 
		{
			Transform t = Instantiate (Barell1, bp1.transform.position, Quaternion.identity);
			staticBarell = t.gameObject;
			staticBarell.SetActive (false);
		}
		isMovingUp = false;

		if (GameVariables.Instance.currentLevel == 1) 
		{
			StartCoroutine (StartKong (1f));
		}else if(GameVariables.Instance.currentLevel == 2)
		{
			isKongDance = true;
		}else if(GameVariables.Instance.currentLevel == 4)
		{
			kongSimpleDance = true;
			StartCoroutine(KongSimpleDance (4f));
		}

		blueBarellsArray = new int[]{ 0, 1, 0, 1, 0, 1 };
	}
	
	// Update is called once per frame
	void Update () 
	{
		if (GameVariables.Instance.isFinalWin) 
		{

			//Kong die
			return;
		}
		if (GameVariables.Instance.isPause) 
		{
			return;
		}
		if (!GameVariables.Instance.isGame) 
		{
			if (isKongDance) 
			{
				//for level 2
				myAnimator.SetBool ("PlatformDance", false);
				isKongDance = false;
			}

			if (GameVariables.Instance.isWin&&!GameVariables.Instance.isFinalWin) 
			{
				if (!isInClimbPosition) 
				{
					isInClimbPosition = true;
					StartCoroutine (PlayKongAnimation (1f));
				}
				if (isMovingUp) 
				{
					kongRigidBody.velocity = new Vector2 (kongRigidBody.velocity.x, ySpeed * 0.9f);

					if (this.gameObject.transform.position.y > kongUpColider.transform.position.y) {
						
					}

				}
			}
		}

		if(isKongDance)
		{
			StartKongDance ();
		}
	}

	public void ShowGameOver()
	{
		gOver.SetActive (true);
	}

	public void PrintEvent(string s) 
	{
		
		if (isBlueBarell) 
		{
			if (blueBarellCounter == 4) 
			{
				Transform instance = (Transform)Instantiate (BureRollBlue, bp.transform.position, Quaternion.identity); 
				//blueBarellCounter = 0;
			} 
			isBlueBarell = false;
		} else {
			if (yellowBarellCounter != yellowBarellCounterGoal) 
			{
				Instantiate (Barell, bp.transform.position, Quaternion.identity);
				//Transform instance = (Transform)Instantiate (BureRollBlue, bp.transform.position, Quaternion.identity); 
			}
		}

	}

	//First animation in row
	public void CatcheBarell(string s) 
	{
		if (isBlueBarell) 
		{
			if (isStart) 
			{
				isStart = false;
				Transform instance = (Transform)Instantiate (BureBlue, bp1.transform.position, Quaternion.identity); 
			} else {


				if (blueBarellCounter == 4) 
				{
					staticBarell.SetActive(true); 
					//Transform instance = (Transform)Instantiate (BureRollBlue, bp1.transform.position, Quaternion.identity); 
				} else {
					Transform instance = (Transform)Instantiate (BureBlue, bp1.transform.position, Quaternion.identity); 
				}
			}
		} else {

			if (yellowBarellCounter == yellowBarellCounterGoal) 
			{
				Instantiate (YellowRollBarell, bp1.transform.position, Quaternion.identity);

			} else 
			{
				staticBarell.SetActive(true); 
			}

		}
	}

	//second animation in a row
	public void DropBarell()
	{
		if (isBlueBarell) 
		{
			if (blueBarellCounter != 4) 
			{
				isBlueBarell = false;
				myAnimator.SetBool ("catch", false);
			}
		}
		if (yellowBarellCounter == yellowBarellCounterGoal) 
		{
			myAnimator.SetBool ("catch", false);
			yellowBarellCounter = 0;
		}
		if(staticBarell)
			staticBarell.SetActive(false); 
	}

	public void AnimationEnd()
	{
		myAnimator.SetBool ("catch", false);
	}

	void OnTriggerStay2D(Collider2D other) 
	{
		if (other.gameObject.name.Contains ("KongCrash")) 
		{
			this.gameObject.transform.position = new Vector2 (this.gameObject.transform.position.x,other.transform.position.y);
			kongRigidBody.gravityScale = 0;
		}
	}
	void OnTriggerEnter2D(Collider2D otherCollider)
	{
		if (otherCollider.gameObject.name.Contains ("KongCrash")) 
		{
			//this.gameObject.GetComponent<BoxCollider2D> ().isTrigger = false;
			//kongRigidBody.gravityScale = 0;
		}
		if (otherCollider.gameObject.name.Contains("KongGrabPrincessPoint")) 
		{
			myAnimator.SetBool ("climb", false);
			pauline.GetComponent<PaulineScript> ().HidePauline ();
		}

		if (otherCollider.gameObject.name.Contains ("KongRightPoint")) 
		{
			kongDanceDirection *= -1;

		}
	}

	IEnumerator StartKong(float delay)
	{
		yield return new WaitForSeconds(delay);

		if (GameVariables.Instance.isGame) 
		{
			blueBarellCounter++;

			if(blueBarellCounter==4||blueBarellCounter==7)
			{
				isBlueBarell = true;

			}
			if (blueBarellCounter == 8) 
			{
				blueBarellCounter = 0;
			}
			myAnimator.SetBool ("catch", true);

			StartCoroutine (StartKong (5f));


			yellowBarellCounter++;

		}
	}

	IEnumerator PlayKongAnimation(float delay)
	{
		yield return new WaitForSeconds (delay);

		this.gameObject.transform.position = kongUpPoint.transform.position;

		StartCoroutine (KongClimbe (1f));

	}

	IEnumerator KongClimbe(float delay)
	{
		yield return new WaitForSeconds (delay);

		myAnimator.SetBool ("climb", true);
		kongRigidBody.isKinematic = true;
		kongRigidBody.gravityScale = 0;
		isMovingUp = true;
	}

	private void StartKongDance()
	{
		
		myAnimator.SetBool ("PlatformDance", true);
		float pos = this.gameObject.transform.position.x + (0.01f*kongDanceDirection);
		this.gameObject.transform.position = new Vector2 (pos, this.gameObject.transform.position.y);
	}

	IEnumerator KongSimpleDance(float delay)
	{
		yield return new WaitForSeconds (delay);
		if (kongSimpleDance) 
		{
			if (!myAnimator.GetBool ("PlatformDance")) 
			{
				myAnimator.SetBool ("PlatformDance", true);
			} else {
				myAnimator.SetBool ("PlatformDance", false);
			}
			StartCoroutine(KongSimpleDance (4f));
		}
	}

	public void KongEndDance()
	{
		kongSimpleDance = false;
		myAnimator.SetBool ("PlatformDance", true);
		StartCoroutine (CheckForKongFall (1f));
	}

	IEnumerator CheckForKongFall(float delay)
	{
		yield return new WaitForSeconds (delay);

		if (kongFallCounter == 0) 
		{
			myAnimator.SetBool ("PlatformDance", false);
			myAnimator.SetBool ("KongEnd", true);
			kongRigidBody.velocity = Vector2.zero;
			this.gameObject.GetComponent<BoxCollider2D> ().isTrigger = true;
			kongRigidBody.gravityScale = .6f;

		} else {
			kongFallCounter--;
			StartCoroutine (CheckForKongFall (1f));
		}

	}
}
