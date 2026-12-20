using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingLaddersScript : MonoBehaviour {

	private float ladderSpeed = 0.007f;
	private Vector2 laderPoint; 
	private float defultLadderTop;

	public Transform ladder1;
	public Transform ladder2;
	public Transform ladder3;
	public Transform ladder4;

	private int direction;

	private bool shouldLaddersMove;

	private int ladderState = 1;

	void Start () 
	{

		laderPoint = this.gameObject.transform.position;

		defultLadderTop = laderPoint.y;

		direction = -1;

		shouldLaddersMove = true;

		if (this.gameObject.name == "MovingLadders") 
		{
			ladder2.gameObject.SetActive (false);
		}
		if (this.gameObject.name == "MovingLadders2") 
		{
			ladder4.gameObject.SetActive (false);
		} 

	}

	void Update () 
	{
		if (ladderState == 1) 
		{
			if (ladder1.gameObject.activeSelf&&this.gameObject.transform.position.y<defultLadderTop) 
			{
				ladder1.gameObject.SetActive (false);
			}
		}
		if (shouldLaddersMove) 
		{
			if (direction == 1) 
			{
				laderPoint.y += ladderSpeed;
			} else {
				laderPoint.y -= ladderSpeed;
			}

			this.gameObject.transform.position = new Vector2 (this.gameObject.transform.position.x, laderPoint.y);

			if (laderPoint.y < 0.30 || laderPoint.y > defultLadderTop) 
			{
				direction *= -1;
				shouldLaddersMove = false;
				SwitchLadders ();
				StartCoroutine(SetLadderMovable(3f));
			}
		}	
	}

	void SwitchLadders()
	{

		if (this.gameObject.name == "MovingLadders") 
		{
			if (ladderState == 1) 
			{
				ladder1.gameObject.SetActive (false);
				ladder2.gameObject.SetActive (true);
				ladderState = 0;
			} else {

				ladder1.gameObject.SetActive (true);
				ladder2.gameObject.SetActive (false);
				ladderState = 1;
			}
		}

		if (this.gameObject.name == "MovingLadders2") 
		{
			if (ladderState == 1) 
			{
				ladder3.gameObject.SetActive (false);
				ladder4.gameObject.SetActive (true);
				ladderState = 0;
			} else {

				ladder3.gameObject.SetActive (true);
				ladder4.gameObject.SetActive (false);
				ladderState = 1;
			}
		}
	 
	}


	IEnumerator SetLadderMovable(float delay)
	{
		yield return new WaitForSeconds (delay);

		shouldLaddersMove = true;
	}
}
