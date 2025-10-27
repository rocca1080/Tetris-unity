using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;
using UnityEngine.UIElements;

using UnityEngine;

public class BlockControl : MonoBehaviour
{
    public float delay = 0.5f;
	public GameObject dummyObjectPrefab;

	public bool isFocus = false;
	public UnityEvent focusEvent;

	private Dictionary<GameObject, GameObject> blocks = new Dictionary<GameObject, GameObject>();
	
	private List<GameObject> colideDownList = new List<GameObject>();
	private List<Transform> childList= new List<Transform>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(Transform child in transform){
			childList.Add(child);
			if(child.CompareTag("Block")){
				blocks.Add(child.gameObject, null);
				foreach(Transform grandChild in child){
					grandChild.gameObject.layer = LayerMask.NameToLayer("Collider");
					if(grandChild.gameObject.name == "collide_down"){
						colideDownList.Add(child.gameObject.name == "collider_down");
					}
				}
				
			}
		}
		StartCoroutine("Fall");

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftArrow)){
			if(CheckLeftRight(-1) == 0){
				transform.position += Vector3.left;
			}	
		}
		if(Input.GetKeyDown(KeyCode.RightArrow)){
			if(CheckLeftRight(1) == 0){
				transform.position -= Vector3.right;
			}	
		}

    }

    IEnumerator Fall(){
		while(true){
			yield return new WaitForSeconds(delay);

			transform.position += Vector3.down;
		}
	}

    private int CheckLeftRight(int direction){
        RaycastHit2D hit = Physics2D.Raycast(
            child.transform.position, 
            Vector2.right*direction, 
            0.5f,
            LayerMask.GetMask("Z", "Tetrominoes")
            );

            if(hit.collider == null){
                status = 1;
            }
    }
}
