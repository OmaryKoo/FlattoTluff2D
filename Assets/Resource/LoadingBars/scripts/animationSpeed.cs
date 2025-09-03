using UnityEngine;
using System.Collections;

public class animationSpeed : MonoBehaviour {


	private Animator animator;
	public float Speed = 1.0f;
	

	// Use this for initialization
	void Start () {

		animator = GetComponent<Animator>();
		animator.speed = Speed;
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
