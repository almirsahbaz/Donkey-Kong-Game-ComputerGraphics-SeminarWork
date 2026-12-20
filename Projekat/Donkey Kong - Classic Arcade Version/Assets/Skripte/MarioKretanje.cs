using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

public class MarioKretanje : MonoBehaviour 
{
	private Rigidbody2D myRigidBody;

	private Animator myAnimator;

	[SerializeField]
	private float marioSpeed = 2f;

	private float vertical;

	//private float upSpeed = 2f;
	private bool facingLeft;
	private bool heroTop;
	private bool heroBottom;
	private bool isLadderCollision;
	private bool isMove;
	private bool isHammer;
	private GameObject currendLadder;

	public Transform groundCheckPoint;
	public float groundCheckRadius;
	public LayerMask groundLayer;
	public GameObject oilBarell;

	public Transform topLadderPoint;
	public Transform bottomLadderPoint;
	public float bottomLadderRadius;
	public LayerMask bottomLadderLayer;

	private bool canJump;
	private bool isJump;
	private bool isInAir;
	//private float jumpSpeed = 4f;
	public bool isTouchingGround;
	public bool isReachTop;
	public bool isMovingLadders;

	private Vector2 point;

	public AudioSource walkSnd;
	public AudioSource jumpSnd;
	public AudioSource deadSnd;
	public AudioSource smashSnd;


	public GameObject textInfo;
	public TextInfoScript textInfoScript;

	private bool pointsCollide;

	public Transform scoreObject100;
	public Transform scoreObject300;
	public Transform scoreObject500;
	public Transform scoreObject800;


	public Transform scoreObjectClone;
	public Transform sparkle;
	public Transform sparkleClone;

	public GameObject kong;

	public Level1 level1Script;

	private bool isMovingPlatform;
	private string platformName;
	private Animator fireAnimator;
	private int hammerCounter;

	private int finalPoints = 0;
	private bool ignoreEnemy;

	void Start () 
	{

		myRigidBody = GetComponent<Rigidbody2D>();

		point = myRigidBody.velocity;

		myAnimator = GetComponent<Animator>();

		facingLeft = true;

		isLadderCollision = false;

		isMove = true;

		canJump = true;

		heroBottom = false;

		heroTop = false;

		walkSnd.Stop ();
		jumpSnd.Stop ();
		deadSnd.Stop ();

		textInfoScript = textInfo.GetComponent<TextInfoScript>();

		scoreObjectClone = null;
		sparkleClone = null;

		hammerCounter = 7;
	}

	// Update is called once per frame
	void FixedUpdate () 
	{
		if(finalPoints==8)
		{
		
			GameVariables.Instance.isGame = false;
			GameVariables.Instance.isWin = true;
			GameVariables.Instance.isFinalWin = true;
			isMove = false;
		}
		if (GameVariables.Instance.isPause) 
		{
			return;
		}

		if (GameVariables.Instance.isGame) 
		{
			isTouchingGround = Physics2D.OverlapCircle (groundCheckPoint.position, groundCheckRadius, groundLayer);

			heroBottom = Physics2D.OverlapCircle (bottomLadderPoint.position, bottomLadderRadius, bottomLadderLayer);

			heroTop = Physics2D.OverlapCircle (topLadderPoint.position, bottomLadderRadius, bottomLadderLayer);

			float horizontal = Input.GetAxis ("Horizontal");

			vertical = Input.GetAxis ("Vertical");

			if (Input.GetKey(KeyCode.Space) && isTouchingGround&&!isHammer&&!isLadderCollision) 
			{
				isJump = true;
				isMovingPlatform = false;
			}

			if (isTouchingGround) 
			{
				isInAir = false;

			}
			if (!isTouchingGround) 
			{
				isMovingPlatform = false;
			}
			HandleMovement (horizontal, vertical);

		} else {
			
			isMove = false;
			myRigidBody.velocity = Vector2.zero;
			if (!isReachTop&&!GameVariables.Instance.isFinalWin ) 
			{
				myAnimator.SetBool ("dead", true);
			} else {
				myAnimator.SetFloat ("speed", 0);
			}
		}
	}

	private void HandleMovement(float _direction,float _vertical)
	{

		if (isJump) 
		{
			jumpSnd.Play ();
			myRigidBody.AddForce(new Vector2(0,180f));
			isJump = false;
			isInAir = true;

		}
		if (_vertical == 0 && !isLadderCollision||(_vertical == 0 && heroBottom)) 
		{
			isMove = true;
			myAnimator.SetBool("isClimbing",false);
		}

		if (isLadderCollision && _vertical != 0 && !isHammer) 
		{
			//set Mario exactly on ladders
			this.gameObject.transform.position = new Vector2(currendLadder.transform.position.x,this.gameObject.transform.position.y);

			isMovingPlatform = false;
			myRigidBody.velocity = Vector2.zero;
			float climbVel = 1.5f*Input.GetAxisRaw("Vertical");
			myAnimator.SetBool("isClimbing",true);
			myRigidBody.velocity = new Vector2(myRigidBody.velocity.x, climbVel);
			myRigidBody.gravityScale = 0;
			myRigidBody.isKinematic = true;

			if (heroBottom) 
			{
				myRigidBody.gravityScale = 1;
				myRigidBody.isKinematic = false;
				isMove = true;
				isLadderCollision = false;
			}
			if (heroTop&&_vertical>0) 
			{
				isLadderCollision = false;
				myRigidBody.velocity = Vector2.zero;

				StartCoroutine(MarioClimbUp ());

			}
		}
		if (isMove) 
		{
			isLadderCollision = false;
			if (_direction != 0) 
			{
				if (!walkSnd.isPlaying) 
				{
					walkSnd.Play ();
				}
			}
			myRigidBody.velocity = new Vector2 (marioSpeed * _direction, myRigidBody.velocity.y);
			myAnimator.SetFloat ("speed", Mathf.Abs (_direction));

			Flip(_direction);
		}
		if (isMovingPlatform) 
		{
			float vel;
			if (platformName == "MovingPlatform1"||platformName == "MovingPlatform5") {
				vel = myRigidBody.velocity.x - 1f;
			} else {

				vel = myRigidBody.velocity.x + 1f;
			}
			//float vel = myRigidBody.velocity.x + 1f;
			myRigidBody.velocity = new Vector2 (vel, myRigidBody.velocity.y);
		}
	}

	public void Flip (float horizontal)
	{
		if(horizontal < 0 && !facingLeft || horizontal > 0 && facingLeft)
		{
			facingLeft = !facingLeft;

			Vector2 scale = transform.localScale;

			scale.x *= -1;

			transform.localScale = scale;

		}

	}

	void OnCollisionEnter2D(Collision2D collision)
	{


		if (collision.collider.gameObject.tag.Contains ("Enemy")&&!isHammer||collision.collider.gameObject.name.Contains("yellow_brick_up")) 
		{
			if(!ignoreEnemy)
				HeroDead ();
		}

		if (collision.collider.gameObject.name.Contains ("MovingPlatform")) 
		{
			platformName = collision.collider.gameObject.name;
			isMovingPlatform = true;
		}

		if (collision.collider.gameObject.name.Contains("Kong")||collision.collider.gameObject.name.Contains("Barell")||collision.collider.gameObject.name.Contains("Fire")||collision.collider.gameObject.name.Contains("Pie")) 
		{
			if (isHammer) 
			{
				
				GameVariables.Instance.isPause = true;
				myRigidBody.velocity = Vector2.zero;
				sparkleClone=Instantiate (sparkle, collision.collider.gameObject.transform.position, Quaternion.identity);
				Destroy (collision.collider.gameObject);

				if (collision.collider.gameObject.tag.Contains ("Bolts")) 
				{
					scoreObjectClone = Instantiate (scoreObject100, collision.collider.gameObject.transform.position, Quaternion.identity);
					GameVariables.Instance.IncreaseScore (100);

				}else if (collision.collider.gameObject.name.Contains ("BlueRollBarell")) 
				{
					scoreObjectClone = Instantiate (scoreObject500, collision.collider.gameObject.transform.position, Quaternion.identity);
					GameVariables.Instance.IncreaseScore (500);
				}else if (collision.collider.gameObject.name.Contains ("Barell")) 
				{
					scoreObjectClone = Instantiate (scoreObject300, collision.collider.gameObject.transform.position, Quaternion.identity);
					GameVariables.Instance.IncreaseScore (300);

				} else {
					scoreObjectClone = Instantiate (scoreObject500, collision.collider.gameObject.transform.position, Quaternion.identity);
					GameVariables.Instance.IncreaseScore (500);
				}
				smashSnd.Play ();

				textInfoScript.UpdateScore (GameVariables.Instance.score);
				StartCoroutine(ContinueGame(smashSnd.clip.length));
				return;
			}
			if (!pointsCollide) 
			{
				HeroDead ();
			}
		}


	}


	void OnTriggerStay2D(Collider2D other) 
	{

		if (Input.GetAxis ("Vertical") < 0 || Input.GetAxis ("Vertical") > 0) 
		{
			if (!isHammer)
			{
				if (other.gameObject.name.Contains ("Ladder")) {

					isLadderCollision = true;
					canJump = false;
					isMove = false;

				}
			}
		}

		if (other.gameObject.name.Contains("Fire")) 
		{
			HeroDead ();
		}

		if (other.gameObject.name == "BarellCollider") 
		{
			if (!isTouchingGround&&!isLadderCollision) 
			{
				Barell bar = other.transform.parent.gameObject.GetComponent<Barell>();

				if (bar.direction == 1) 
				{
					if (bar.transform.position.x> this.gameObject.transform.position.x+0.5) 
					{

						pointsCollide = true;

						if(other.gameObject.transform.parent.name.Contains("BlueRollBarell"))
						{
								if(scoreObjectClone==null)
								{	scoreObjectClone = Instantiate (scoreObject300, other.transform.parent.gameObject.transform.position, Quaternion.identity);
								}
						}else{
								
							if(scoreObjectClone==null)
							{	scoreObjectClone = Instantiate (scoreObject100, other.transform.parent.gameObject.transform.position, Quaternion.identity);
								}
						}
						GameVariables.Instance.IncreaseScore ();

						smashSnd.Play ();

						textInfoScript.UpdateScore (GameVariables.Instance.score);
						StartCoroutine(ContinueGame(smashSnd.clip.length));
					}
				} else {

					if (bar.transform.position.x+0.6 < this.gameObject.transform.position.x) {
						pointsCollide = true;

						if(other.gameObject.transform.parent.name.Contains("BlueRollBarell"))
						{
							if(scoreObjectClone==null)
							{	scoreObjectClone = Instantiate (scoreObject300, other.transform.parent.gameObject.transform.position, Quaternion.identity);
							}
						}else{

							if(scoreObjectClone==null)
							{	scoreObjectClone = Instantiate (scoreObject100, other.transform.parent.gameObject.transform.position, Quaternion.identity);
							}
						}
						GameVariables.Instance.IncreaseScore ();

						smashSnd.Play ();

						textInfoScript.UpdateScore (GameVariables.Instance.score);
						StartCoroutine(ContinueGame(smashSnd.clip.length));
					}
				}


			}
		}if (other.gameObject.name == "PieCollider") 
		{
			if (!isTouchingGround && !isLadderCollision) 
			{
				PieScript pieScript = other.transform.parent.gameObject.GetComponent<PieScript> ();
				//pieScript.movingDirection = -1;
				if (pieScript.movingDirection == 1) 
				{
					if (pieScript.transform.position.x > this.gameObject.transform.position.x) 
					{
						pointsCollide = true;

						if (scoreObjectClone == null)
							scoreObjectClone = Instantiate (scoreObject100, other.transform.parent.gameObject.transform.position, Quaternion.identity);

						GameVariables.Instance.IncreaseScore ();

						smashSnd.Play ();

						textInfoScript.UpdateScore (GameVariables.Instance.score);
						StartCoroutine (ContinueGame (smashSnd.clip.length));
					}
				} else {
					if (pieScript.transform.position.x < this.gameObject.transform.position.x) {
						pointsCollide = true;

						if (scoreObjectClone == null)
							scoreObjectClone = Instantiate (scoreObject100, other.transform.parent.gameObject.transform.position, Quaternion.identity);

						GameVariables.Instance.IncreaseScore ();

						smashSnd.Play ();

						textInfoScript.UpdateScore (GameVariables.Instance.score);
						StartCoroutine (ContinueGame (smashSnd.clip.length));
					}
				}
			}
		}
			


	}

	void OnTriggerEnter2D(Collider2D otherCollider)
	{


		if (otherCollider.gameObject.name.Contains ("BottomLadderCollider")) 
		{
			if (vertical != 0 && isLadderCollision) 
			{
				isLadderCollision = false;
			}
		}

		if (otherCollider.gameObject.name.Contains ("SarafWinPoint")) 
		{
			ignoreEnemy = true;
			scoreObjectClone = Instantiate (scoreObject100, otherCollider.gameObject.transform.position, Quaternion.identity);
			GameVariables.Instance.IncreaseScore (100);

			Destroy (otherCollider.transform.parent.gameObject);

			smashSnd.Play ();

			textInfoScript.UpdateScore (GameVariables.Instance.score);
			StartCoroutine(ContinueGame(smashSnd.clip.length));

			finalPoints++;

			if (otherCollider.transform.parent.gameObject.name == "saraf7"&&finalPoints==8) 
			{
				if (this.gameObject.transform.position.x > otherCollider.gameObject.transform.position.x) {

					this.gameObject.transform.position = new Vector2 (this.gameObject.transform.position.x - 1, this.gameObject.transform.position.y);
				} else {
					this.gameObject.transform.position = new Vector2 (this.gameObject.transform.position.x - 0.5f, this.gameObject.transform.position.y);
				}
			}
			if (otherCollider.transform.parent.gameObject.name == "saraf8"&&finalPoints==8) 
			{
				if (this.gameObject.transform.position.x < otherCollider.gameObject.transform.position.x) {

					this.gameObject.transform.position = new Vector2 (this.gameObject.transform.position.x + 1, this.gameObject.transform.position.y);
				} else {

					this.gameObject.transform.position = new Vector2 (this.gameObject.transform.position.x + 0.5f, this.gameObject.transform.position.y);
				}
			}

		}
		if (otherCollider.gameObject.tag.Contains ("Enemy")&&!isHammer) 
		{
			if(!ignoreEnemy)
				HeroDead ();
		}
		if (otherCollider.gameObject.tag.Contains ("PickableItem")) 
		{
			GameVariables.Instance.isPause = true;

			if(scoreObjectClone==null)
				scoreObjectClone = Instantiate (scoreObject300, otherCollider.gameObject.transform.position, Quaternion.identity);

			Destroy (otherCollider.gameObject);
			GameVariables.Instance.IncreaseScore (300);

			smashSnd.Play ();

			textInfoScript.UpdateScore (GameVariables.Instance.score);
			StartCoroutine(ContinueGame(smashSnd.clip.length));
		}
		if (otherCollider.gameObject.name.Contains ("MovingLadders")) 
		{
			//isMovingLadders = true;
		}
		if (otherCollider.gameObject.name.Contains ("Ladder")) 
		{
			currendLadder = (GameObject)otherCollider.gameObject;
			//isLadderCollision = true;
		}	
		if (otherCollider.gameObject.name.Contains ("TopLadderCollider")) 
		{
			//heroTop = true;
		}
		if (otherCollider.gameObject.name.Contains("Hammer"))
		{
			
			level1Script.PlaySound ("hammer");

			isHammer = true;
			hammerCounter = 7;
			myRigidBody.velocity = Vector2.zero;
			myAnimator.SetBool ("isHammer", true);
			Destroy(otherCollider.gameObject);
			StartCoroutine(SetHammerOff(1f));

			if (GameVariables.Instance.currentLevel < 4) {
				OilBarell oBarel = oilBarell.GetComponent<OilBarell> ();
				oBarel.FireHammerTime ();
			} else {

				level1Script.FireHammerTime ();
			}
				
		}

		if (otherCollider.gameObject.name == "BottomLadderCollider") 
		{
			isLadderCollision = false;
		}

		if (otherCollider.gameObject.name.Contains("ReachTopPoint")) 
		{
			GameVariables.Instance.isGame = false;
			GameVariables.Instance.isWin = true;
			isMove = false;
			isReachTop = true;
			//level1Script.PlaySound ("win");
			StartCoroutine (PlayAdditionalSound(level1Script.PlaySound("win")));
		}

	}

	void OnTriggerExit2D (Collider2D other) 
	{

		if (other.gameObject.name.Contains ("Ladder")) 
		{
			isLadderCollision = false; 
		}
		if (other.gameObject.name.Contains ("MovingLadders")) 
		{
			isMovingLadders = false;
			heroTop = true;
		}
	}

	IEnumerator MarioClimbUp()
	{
		myAnimator.SetBool("climb", true);
		myAnimator.SetBool("isClimbing",false);

		yield return new WaitForSeconds(0.5f);

		myAnimator.SetBool("climb", false);
		isMove = true;
		myRigidBody.gravityScale = 1;
		myRigidBody.isKinematic = false;

	}

	IEnumerator PlayAdditionalSound(float delay)
	{
		yield return new WaitForSeconds(delay);

		StartCoroutine (SetMarioDefault (level1Script.PlaySound ("winadd")));
	}

	IEnumerator SetMarioDefault(float delay)
	{
		yield return new WaitForSeconds(delay);

		if (GameVariables.Instance.isWin) 
		{
			GameVariables.Instance.IncreaseLevel ();
		}
		if (GameVariables.Instance.playerLife == 0) {

			kong.GetComponent<Kong> ().ShowGameOver ();
			//level1Script.PlaySound ("GameOver");
			StartCoroutine (GoToMainMenu (level1Script.PlaySound("GameOver")));
		} else {

			GameVariables.Instance.LoadScene ("MiddleScene");
		}

	}

	IEnumerator SetHammerOff(float delay)
	{
		yield return new WaitForSeconds(delay);

		if (hammerCounter == 3) 
		{
			myAnimator.SetBool ("isYellowHammer", true);
		}

		if (hammerCounter >0) 
		{
			hammerCounter--;
			StartCoroutine (SetHammerOff (1f));
		}

		if (hammerCounter == 0) 
		{	
			level1Script.StopSound ("hammer");
			isHammer = false;
			myAnimator.SetBool ("isHammer", false);
			myAnimator.SetBool ("isYellowHammer", false);
			if (GameVariables.Instance.currentLevel < 4) 
			{
				OilBarell oBarel = oilBarell.GetComponent<OilBarell> ();
				oBarel.FireHammerTimeOff ();
			} else {

				level1Script.FireHammerTimeOff ();
				 
			}

		}

	}

	IEnumerator ContinueGame(float delay)
	{

		yield return new WaitForSeconds(delay);

		if (ignoreEnemy)
			ignoreEnemy = false;
		
		if (scoreObjectClone) {
			DestroyImmediate (scoreObjectClone.gameObject,true);
			scoreObjectClone = null;
		}
		if (sparkleClone!=null) {
			Destroy (sparkleClone.gameObject);
		}
		pointsCollide = false;
		GameVariables.Instance.isPause = false;

	}

	IEnumerator GoToMainMenu(float delay)
	{
		yield return new WaitForSeconds(delay);

		GameVariables.Instance.ResetValues ();
		GameVariables.Instance.LoadScene ("Menu");
	}

	private void HeroDead()
	{
		//GameVariables.Instance.ResetScore ();
		GameVariables.Instance.isGame = false;
		GameVariables.Instance.DecreasePlayerLife ();
		myRigidBody.velocity = Vector2.zero;
		myRigidBody.isKinematic = true;

		myRigidBody.velocity = Vector2.zero;
		myAnimator.SetBool ("dead", true);
		level1Script.StopSound ("bcg");
		deadSnd.Play ();
		StartCoroutine (SetMarioDefault (deadSnd.clip.length));

	}
}
